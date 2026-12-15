"""Independent checks of the actual embedded mask bytes; not C# or Unity tests."""
from pathlib import Path
import base64, re, json
import numpy as np
from scipy import ndimage as ndi
N=96
root=Path(__file__).resolve().parents[1]
source=(root/'Assets/TramIO/Core/CountryMasks.cs').read_text()
xx,yy=np.meshgrid(np.arange(N)+.5,np.arange(N)+.5)
masks={'Square':np.ones((N,N),bool),'Circle':(xx-48)**2+(yy-48)**2<=48**2,'Diamond':abs(xx-48)+abs(yy-48)<=48}
for encoded,key in re.findall(r'FromBase64String\("([A-Za-z0-9+/=]+)"\), // (\w+)',source):
    data=base64.b64decode(encoded,validate=True); assert len(data)==N*N//8
    masks[key]=np.unpackbits(np.frombuffer(data,dtype=np.uint8),bitorder='little').reshape(N,N).astype(bool)
abstract=(root/'Assets/TramIO/Core/AbstractArenas.cs').read_text()
angle=np.arctan2((yy-48)/48,(xx-48)/48)
r2=((xx-48)/48)**2+((yy-48)/48)**2
for row,key in re.findall(r'\{([.0-9,]+)\}, // (\w+)',abstract):
    a,b,c,d,e,f,g=map(float,row.split(','));limit=a+b*np.cos(c*angle+d)+e*np.cos(f*angle+g)
    masks[key]=r2<=limit**2
assert len(masks)==23
report={}
for name,mask in masks.items():
    assert ndi.label(mask)[1]==1, name
    assert np.array_equal(mask,ndi.binary_fill_holes(mask)),name
    candidates=np.argwhere(ndi.binary_erosion(mask,np.ones((9,9),bool)))
    chosen=[];owner=np.zeros((N,N),int)
    for i in range(6):
        assert len(candidates)>0,name
        scores=-np.sum((candidates-47.5)**2,axis=1) if i==0 else np.min([np.sum((candidates-p)**2,axis=1) for p in chosen],axis=0)
        p=candidates[np.argmax(scores)];chosen.append(p);y,x=p
        assert mask[y-3:y+4,x-3:x+4].all();assert not owner[y-3:y+4,x-3:x+4].any();owner[y-3:y+4,x-3:x+4]=i+1
        candidates=candidates[np.max(abs(candidates-p),axis=1)>=10]
    for i in range(1,7):
        assert (owner==i).sum()==49
        # Empty capture: flood reachable non-owned cells from every exterior edge.
        free=mask&(owner!=i); boundary=mask&~ndi.binary_erosion(mask);reachable=ndi.binary_propagation(boundary&free,mask=free)
        assert np.array_equal(reachable,free), (name,i)
    report[name]={'cells':int(mask.sum()),'starts':[[int(p[1]),int(p[0])] for p in chosen]}
    print(name,report[name]['cells'],'connected, 6 x 49, empty capture OK')
(root/'Tools/verified_arenas.json').write_text(json.dumps(report,indent=2)+'\n')
if __name__=='__main__':
    import sys
    if len(sys.argv)>1:
        from PIL import Image,ImageDraw,ImageFont
        labels=['Квадрат','Круг','Ромб','Италия','Япония','Австралия','Великобритания','Мадагаскар','Индия','Исландия','Мексика','Франция','Бразилия','Амёба','Клякса','Клевер','Волна','Комета','Коралл','Лепестки','Раковина','Рябь','Туманность']
        f='/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf'; fb='/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'
        im=Image.new('RGB',(960,1800),'#181c2a');d=ImageDraw.Draw(im);d.text((30,22),'TRAM.IO  /  WORLD + ABSTRACT',font=ImageFont.truetype(fb,31),fill='#f2effa');d.text((31,67),'23 игровые арены · реальные маски 96 × 96',font=ImageFont.truetype(f,20),fill='#bfc0d6')
        for i,((key,m),label) in enumerate(zip(masks.items(),labels)):
            x=24+(i%3)*309;y=110+(i//3)*207;d.rounded_rectangle((x,y,x+294,y+190),radius=15,fill='#262c40')
            pix=np.zeros((N,N,4),np.uint8);pix[m]=[178,138,238,255];tile=Image.fromarray(pix[::-1]).resize((144,144),Image.Resampling.NEAREST);im.paste(tile,(x+75,y+5),tile)
            d.text((x+147,y+151),label,font=ImageFont.truetype(fb,20),fill='#f5f2ff',anchor='mt')
        im.save(sys.argv[1])
