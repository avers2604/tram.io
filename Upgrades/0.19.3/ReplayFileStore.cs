using System;
using System.IO;
namespace TramIO {
 // Single-writer persistence. Never discard the last readable committed copy
 // before a new, fully serialized replay has been promoted into the main path.
 public static class ReplayFileStore {
  static bool IsReadable(string path){
   try{using(var stream=File.OpenRead(path))ReplayCodec.Read(stream);return true;}
   catch(EndOfStreamException){return false;}catch(InvalidDataException){return false;}
   // Other I/O failures are not proof of corruption: abort rather than delete.
  }
  static void TryDelete(string path){try{if(File.Exists(path))File.Delete(path);}catch(IOException){}catch(UnauthorizedAccessException){}}
  public static void Save(string path,ReplayData data){string tmp=path+".tmp",bak=path+".bak";
   try{
    using(var stream=new FileStream(tmp,FileMode.Create,FileAccess.Write,FileShare.None)){ReplayCodec.Write(stream,data);stream.Flush(true);}
    if(File.Exists(path)){
     if(File.Exists(bak)&&!IsReadable(path))File.Delete(path); // Preserve existing backup, not the corrupt primary.
     else{if(File.Exists(bak))File.Delete(bak);File.Move(path,bak);} // Preserve newest readable primary.
    }
    File.Move(tmp,path); // Commit. Backup cleanup must not turn a successful commit into a reported failure.
    TryDelete(bak);
   }finally{TryDelete(tmp);}
  }
 }
}
