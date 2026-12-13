namespace TramIO {
 public static class UiPresentation {
  public static bool Heading(int size)=>size>=22;
  public static float ButtonFade(bool reduced)=>reduced?0f:.08f;
  public static float MenuOpacity(double age,bool reduced)=>reduced?1f:GarageMotion.Opacity(age);
  public static float PreviewScale(double age,bool reduced)=>reduced?1f:GarageMotion.Scale(age);
  public static float PreviewDegrees(float dt,bool reduced)=>reduced?0f:22f*dt;
 }
}
