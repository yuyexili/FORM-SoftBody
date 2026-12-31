#if UNITY_EDITOR
using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;
public partial class PressureStudio {
 // Offline capture of actual Game view frames. No control is injected unless explicitly requested.
 System.Collections.IEnumerator Showcase(){
  if(File.Exists("Tools/compare.once")){
   File.Move("Tools/compare.once","Tools/compare."+System.DateTime.UtcNow.Ticks);
   yield return CompareTake();
   yield break;
  }
  testInput=true;int frame=0;
  Directory.CreateDirectory("Temp/StudioGravityB");
  foreach(int part in new[]{0,1,2,3,4}){
   ResetAll();tab=part<2?0:2;
   if(part==0){yaw=-12;pitch=20;zoom=.302f;size=99;ResizeBody();axis=Vector3.forward;}
   if(part==1){mode=1;yaw=43;pitch=14;plateTravel=-.025f;}
   if(part==2){StartDemo(8);settledPose=true;}
   if(part==3){StartDemo(6);settledPose=true;}
   if(part==4)StartDemo(7);
   int length=part<2?180:216;
   for(int j=0;j<length;j++){
    float t=j/60f;
    if(part==0){
     aim=tips[1]+new Vector3(-.010f*Sin(t*4),.028f-.052f*Window(t,.46f,1.09f,1.18f,1.70f),0);
     if(j==14){held=true;travel=0;}
     if(j==99){held=false;MeasureRelease();}
    }
    if(part==1){
     plateTravel=Lerp(-.029f,.061f,Window(t,.15f,.94f,1.79f,2.04f));
     if(j==120)MeasureRelease();
    }
    if(part==0)yaw=-12-37*Window(t,.5f,1.55f,2.25f,3f);
    if(part==2)yaw=54-34*Window(t,1.36f,2.97f,3.66f,4f);
    yield return null;
    if(j%2==1)ScreenCapture.CaptureScreenshot($"Temp/StudioGravityB/{frame++:D4}.png");
   }
  }
  yield return null;
  ResetAll();tab=0;testInput=false;
  Debug.Log($"FORM preview complete {frame} frames");
 }
 // For the comparison only, film the supine transition in torso coordinates.
 // This changes the view without adding an artificial orbit impulse.
 System.Collections.IEnumerator CompareTake(){
  testInput=true;int frame=0;
  Directory.CreateDirectory("Temp/StudioMatched");
  for(int part=0;part<3;part++){
   ResetAll();tab=part==2?2:0;
   if(part==0){size=99;ResizeBody();axis=Vector3.forward;yaw=0;pitch=15;zoom=.318f;}
   if(part==1){mode=1;pitch=14;zoom=.323f;}
   if(part==2){StartDemo(8);settledPose=true;zoom=.328f;}
   for(int j=0;j<(part==2?216:180);j++){
    float t=j/60f;
    if(part==0){
     aim=tips[1]+new Vector3(.049f*Ease((t-1.26f)/.98f),-.027f+.055f*Window(t,.33f,.84f,1.25f,1.84f),0);
     if(j==12){held=true;travel=0;}
     if(j==126){held=false;MeasureRelease();}
    }
    if(part==1){
     yaw=6+69*Ease((t-.18f)/2.6f);
     pitch=14+16*Window(t,.5f,1.85f,2f,3.3f);
     plateTravel=Lerp(-.012f,.066f,Ease(t/.60f));
    }
    yield return null;
    if(part==2){
     Quaternion q=transform.rotation*Quaternion.Euler(Lerp(6,-6,Ease(t/1.4f)),0,0);
     cam.transform.SetPositionAndRotation(transform.TransformPoint(new Vector3(0,-.023f,-.044f))-q*Vector3.forward*2,q);
    }
    if(j%2==1)ScreenCapture.CaptureScreenshot($"Temp/StudioMatched/{frame++:D4}.png");
   }
  }
  yield return null;ResetAll();tab=0;testInput=false;
  Debug.Log($"FORM comparison complete {frame} frames");
 }
}
#endif
