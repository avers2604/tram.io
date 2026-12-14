#!/usr/bin/env python3
"""Static ARM64 ELF LOAD/RELRO checks for a standalone Unity APK; no extraction."""
import argparse, struct, zipfile
PAGE=16384
ELF=struct.Struct('<16sHHIQQQIHHHHHH')
PH=struct.Struct('<IIQQQQQQ')
LOAD=1
RELRO=0x6474e552

def inspect_elf(stream,size):
    errors=[]
    raw=stream.read(ELF.size)
    if len(raw)!=ELF.size: return ['Truncated ELF header']
    ident,kind,machine,version,entry,phoff,shoff,flags,ehsize,entsize,count,*_=ELF.unpack(raw)
    if ident[:7]!=b'\x7fELF\x02\x01\x01' or kind!=3 or machine!=183 or version!=1:
        return ['Expected little-endian AArch64 ELF64 shared object']
    if ehsize!=ELF.size or entsize!=PH.size or not 1<=count<65535 or phoff<ehsize or phoff+count*entsize>size:
        return ['Invalid ELF program header table']
    stream.seek(phoff)
    data=stream.read(count*entsize)
    if len(data)!=count*entsize: return ['Truncated program header table']
    loads=[]; relros=[]
    for i,(kind,flags,off,va,pa,fs,ms,align) in enumerate(PH.iter_unpack(data)):
        if kind==LOAD:
            if fs>ms or off+fs>size or va+ms>2**64: errors.append(f'LOAD {i}: invalid range')
            if align<PAGE or align&(align-1) or (va-off)%align: errors.append(f'LOAD {i}: incompatible 16 KiB alignment (0x{align:x})')
            loads.append((va,va+ms,flags))
        elif kind==RELRO:
            if ms==0 or va+ms>2**64: errors.append(f'RELRO {i}: invalid range')
            relros.append((va,va+ms))
    if not loads: errors.append('No PT_LOAD segment')
    for start,end in relros:
        containing=[(a,b,f) for a,b,f in loads if a<=start<end<=b]
        if not containing:
            errors.append('GNU_RELRO not contained in LOAD');continue
        if end%PAGE and any(f&2 and a<((end+PAGE-1)//PAGE)*PAGE and b>end for a,b,f in loads):
            errors.append(f'GNU_RELRO ends at 0x{end:x}; subsequent writable LOAD data shares its 16 KiB page')
    return errors

def inspect_archive(file):
    errors=[]; seen=set();count=0
    with zipfile.ZipFile(file) as z:
        for info in z.infolist():
            name=info.filename
            if not name.startswith('lib/') or not name.endswith('.so'): continue
            if name in seen: errors.append('Duplicate library: '+name);continue
            seen.add(name);count+=1
            parts=name.split('/')
            if len(parts)!=3 or parts[1]!='arm64-v8a': errors.append('Unexpected ABI or library path: '+name);continue
            with z.open(info) as s:
                errors.extend(name+': '+e for e in inspect_elf(s,info.file_size))
        for lib in ('libunity.so','libil2cpp.so'):
            if 'lib/arm64-v8a/'+lib not in seen: errors.append('Missing '+lib)
    return count,errors

def main():
    p=argparse.ArgumentParser();p.add_argument('apk');a=p.parse_args()
    try: count,errors=inspect_archive(a.apk)
    except (OSError,ValueError,RuntimeError,zipfile.BadZipFile,NotImplementedError) as e:
        print('ERROR:',e);return 1
    for e in errors: print('ERROR:',e)
    print(f'Native libraries checked: {count}; errors: {len(errors)}')
    return int(bool(errors))
if __name__=='__main__': raise SystemExit(main())
