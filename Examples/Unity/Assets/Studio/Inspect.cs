#if UNITY_EDITOR
using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;
public partial class PressureStudio {
 // Drive the same fixed-step coroutine in headless editor sessions. Avoid
 // starting Play mode before the editor has initialized its search databases.
 public static void RunHeadless(){
  if(!Application.isBatchMode)throw new System.InvalidOperationException("Use the FORM menu outside batch mode.");
  var studio=new GameObject("FORM checks").AddComponent<PressureStudio>();
  studio.InitializeStudio();
  var checks=studio.Inspect();
  while(checks.MoveNext())studio.Update();
 }
 static void CaptureTestFrame(string path){
  if(!Application.isBatchMode)ScreenCapture.CaptureScreenshot(path);
 }
 System.Collections.IEnumerator Inspect(){
  bool passed=true;

  testInput=true;
  Directory.CreateDirectory("Screenshots/Studio");
  using var log=new StreamWriter("Screenshots/Studio/checks.csv",false);
  log.AutoFlush=true;
  log.WriteLine("scenario,hitFrames,maxTravelMM,peakMM,minTriangleGapMM,maxTurnedFaces,post500msMM");
  using var transients=new StreamWriter("Screenshots/Studio/response.csv",false);
  transients.AutoFlush=true;
  transients.WriteLine("test,frame,peakMM,tipXmm,tipZmm,travelMM,areaCM2,bulgeMM,lossML");
  foreach(string trial in new[]{"Turn","Press","Glass"}){
   ResetAll();bool turn=trial=="Turn";
   mode=turn?3:trial=="Press"?0:1;
   axis=Vector3.forward;aim=tips[1];held=mode==0;yaw=trial=="Glass"?38:18;
   if(mode==1)plateTravel=.047f;
   int tip=free[0];foreach(int i in free)if((rest[i]-aim).sqrMagnitude<(rest[tip]-aim).sqrMagnitude)tip=i;
   for(int j=-36;j<60;j++){
    if(turn&&j>=-12&&j<0)Orbit(3,0);
    if(j==0){MotionClear();mode=3;MeasureRelease();}
    yield return null;
    Vector3 d=(pos[tip]-rest[tip])*1000;
    transients.WriteLine(System.FormattableString.Invariant($"{trial},{j},{peak:F3},{d.x:F3},{d.z:F3},{actualDepth*1000:F3},{contactArea:F3},{bulge:F3},{loss:F3}"));
    if(j==-4||j==7)CaptureTestFrame($"Screenshots/Studio/{trial}{j}.png");
   }
  }
  foreach(string scenario in new[]{"Oblique","Under","BigSphere","Deep","Plate","Slim","Soft","Grab","MaxBall","MaxPlate","Dual","Flat","Lateral"}){
   ResetAll();size=107;depth=.028f;radius=.050f;
   bool big=scenario=="BigSphere";
   if(big){radius=.071f;depth=.044f;}
   if(scenario=="Deep"){depth=.048f;size=90;radius=.05f;}
   yaw=big?-49:scenario=="Under"?57:scenario=="Oblique"?48:12;pitch=scenario=="Under"?-50:6;
   if(scenario=="Slim"){size=60;spacing=-25;drop=-6;}
   if(scenario=="Soft"){size=116;spacing=28;drop=10;}
   tab=scenario=="Slim"||scenario=="Soft"?1:0;
   if(scenario=="Plate"||scenario=="Flat"||scenario=="Lateral"){mode=1;plateTravel=.031f;horizontal=scenario=="Flat";yawPlate=scenario=="Lateral"?90:0;}

   if(scenario=="MaxBall"){depth=.058f;radius=.05f;yaw=0;pitch=5;}
   if(scenario=="MaxPlate"){mode=1;plateTravel=.072f;yaw=39;pitch=16;}
   if(scenario=="Dual"){dual=true;yawPlate=38;plateTravel=.012f;}
   if(scenario=="Grab"){mode=2;delta=new Vector3(.023f,.029f,0);}
   ResizeBody();held=mode!=1;
   axis=Quaternion.Euler(pitch,yaw,0)*Vector3.forward;
   anchor=tips[big?0:1];
   float maxD=0,minGap=.5f;int turns=0,hits=0;
   for(int j=0;j<45;j++){
    aim=scenario=="MaxBall"?tips[1]:anchor+Quaternion.Euler(pitch,yaw,0)*new Vector3(Sin(j*.14f)*.038f,Cos(j*.14f)*.021f,0);
    yield return null;
    maxD=Max(maxD,actualDepth);
    if(sphereOn||planeOn)hits++;
    {
     int bad=0;
     for(int k=0;k<faces.Length;k+=3){
      int a=faces[k],b=faces[k+1],c=faces[k+2];
      if(sphereOn)minGap=Min(minGap,(Form.Physics.SoftBodyMath.Nearest(center,pos[a],pos[b],pos[c])-center).magnitude-radius);
      if(weights[a]+weights[b]+weights[c]<.0001f)continue;
      var n=Vector3.Cross(rest[b]-rest[a],rest[c]-rest[a]);
      if(n.sqrMagnitude>1e-14f&&Vector3.Dot(n,Vector3.Cross(pos[b]-pos[a],pos[c]-pos[a]))<=0)bad++;
     }
     turns=Max(turns,bad);
    }
    if(j==25)CaptureTestFrame("Screenshots/Studio/"+scenario+".png");
   }
   float hi=highest;MotionClear();mode=0;MeasureRelease();
   for(int j=0;j<32;j++)yield return null;
   passed &= turns==0 && minGap>=0 && float.IsFinite(hi) && hi>0 && (scenario=="Grab" || hits>0);
   log.WriteLine(System.FormattableString.Invariant($"{scenario},{hits},{maxD*1000:F2},{hi:F2},{(minGap>.49f?"-":(minGap*1000).ToString("F3", System.Globalization.CultureInfo.InvariantCulture))},{turns},{returnMM:F2}"));
  }
  using var traces=new StreamWriter("Screenshots/Studio/motion.csv",false);
  traces.WriteLine("demo,size,frame,localPeakMM,tipXMM,tipYMM,tipZMM,abdominalDriftMM,bodyShiftXMM,turnedFaces,sinkMM,widthDeltaMM,areaCM2,penetrationMM,lossML");
  for(int s=0;s<17;s++){
   ResetAll();tab=2;loop=true;
   if(s==13||s==14){size=s==13?65:107;ResizeBody();}
   if(s==12){mode=3;running=true;}else if(s>=15){StartDemo(s==15?8:6);settledPose=true;}else StartDemo(s>12?10:s);
   int probe=free[0];
   foreach(int i in free)if((rest[i]-tips[1]).sqrMagnitude<(rest[probe]-tips[1]).sqrMagnitude)probe=i;
   float biggest=0;int frames=0;bool ok=true;
   for(int j=0;j<218;j++){
    yield return null;
    if((j==75||j==127)||(j==49&&(s==1||s==2)))CaptureTestFrame($"Screenshots/Studio/Demo{s}_{j}.png");
    float drift=0;
    for(int i=0;i<pos.Length;i++)
     if(original[i].y<=-.104f&&original[i].z>=-.105f)
      drift=Max(drift,1000*(pos[i]-rest[i]).magnitude);
    int turned=0;
    for(int f=0;f<faces.Length;f+=3){
     int a=faces[f],b=faces[f+1],c=faces[f+2];var n=restFace[f/3];
     if(n.sqrMagnitude>1e-14f&&Vector3.Dot(n,Vector3.Cross(pos[b]-pos[a],pos[c]-pos[a]))<=0)turned++;
    }
    Vector3 diff=(pos[probe]-rest[probe])*1000;
    traces.WriteLine(System.FormattableString.Invariant($"{s},{size},{j},{peak:F3},{diff.x:F3},{diff.y:F3},{diff.z:F3},{drift:F5},{shift.x*1000:F3},{turned},{sinkMM:F3},{widthMM:F3},{contactArea:F3},{penetration:F4},{loss:F3}"));
    if(turned>0||drift>.0001f)ok=false;
    biggest=Max(biggest,peak);if(contactArea>.01f)frames++;if(!float.IsFinite(peak)||!float.IsFinite(loss))ok=false;}
   passed &= ok;
   log.WriteLine(System.FormattableString.Invariant($"demo{s}_{ok},{frames},-,{biggest:F2},-,-,-"));
  }
  traces.Flush();
  ResetAll();tab=2;StartDemo(0);yaw=36;pitch=14;
  for(int i=0;i<70;i++)yield return null;
  CaptureTestFrame("Screenshots/Studio/Actions.png");
  for(int i=0;i<65;i++)yield return null;
  ResetAll();tab=0;testInput=false;loop=true;
  log.Flush();transients.Flush();
  if(passed)Debug.Log("FORM checks passed");
  else Debug.LogError("FORM checks failed. See Screenshots/Studio/checks.csv");
  if(Application.isBatchMode){
   UnityEditor.EditorApplication.Exit(passed?0:1);
   yield break;
  }
  if(File.Exists("Tools/showcase.once")){
   File.Move("Tools/showcase.once","Tools/showcase."+System.DateTime.UtcNow.Ticks);
   yield return Showcase();
  }
 }
}
#endif
