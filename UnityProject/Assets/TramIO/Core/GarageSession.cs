namespace TramIO {
 public enum SessionMode { Garage, Playing, Paused, Result }
 public sealed class GarageSession {
  static readonly string[] Names={"ЛВС-86К","Богатырь-М","Львёнок","Поларис","ЛМ-68М","ЛМ-99"};
  public int Selected{get;private set;}
  public SessionMode Mode{get;private set;}=SessionMode.Garage;
  public bool IsRunning=>Mode==SessionMode.Playing;
  public GarageSession(int saved){Selected=Valid(saved)?saved:1;}
  static bool Valid(int id)=>id>=1&&id<=TramCatalog.Count;
  public static string DisplayName(int id)=>Valid(id)?Names[id-1]:Names[0];
  public bool Select(int id){if(Mode!=SessionMode.Garage||!Valid(id))return false;Selected=id;return true;}
  public bool Cycle(int delta){if(Mode!=SessionMode.Garage)return false;int n=TramCatalog.Count;return Select((int)(((long)Selected-1+delta)%n+n)%n+1);}
  public int TramForSlot(int slot){if(slot<0||slot>=TramCatalog.Count)throw new System.ArgumentOutOfRangeException(nameof(slot));return (Selected-1+slot)%TramCatalog.Count+1;}
  public bool Start(){if(Mode!=SessionMode.Garage&&Mode!=SessionMode.Result)return false;Mode=SessionMode.Playing;return true;}
  public bool Pause(){if(!IsRunning)return false;Mode=SessionMode.Paused;return true;}
  public bool Resume(){if(Mode!=SessionMode.Paused)return false;Mode=SessionMode.Playing;return true;}
  public bool Finish(){if(!IsRunning)return false;Mode=SessionMode.Result;return true;}
  public void Garage(){Mode=SessionMode.Garage;}
 }
}
