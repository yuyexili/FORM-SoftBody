using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
public partial class PressureStudio {
 int tab,demo=-1;
 bool loop=true,slow,pinned;
 float travel,elapsed,after,returnMM,highest;
 bool measuring,recorded;
 string[] demos={"按下再释放","抛球撞击","落球","侧向按压","玻璃板压","上下振动","俯卧轻晃","左右翻滚","仰卧轻晃","双侧内收","站姿轻晃","向前俯身"};
 bool testInput;
 void Layout(){
  scale=Max(.12f,Min(Screen.height/822f,Screen.width/1160f));
  high=Screen.height/scale;wide=Screen.width/scale;view=wide-368;
 }
 void Release(){
  held=pinned=sliding=auto=false;active=-1;delta=Vector3.zero;
  sphereOn=planeOn=supportOn=false;settledPose=false;travel=0;actualDepth=0;
 }
 void MeasureRelease(){
  measuring=true;recorded=false;after=0;
 }
 void MotionClear(){
  Release();demo=-1;running=false;dual=false;phase=0;paused=false;
  tracking=false;shear=Vector3.zero;
 }
 void SelectTool(int next){
  MotionClear();mode=next;highest=0;recorded=measuring=false;
  if(mode==1){horizontal=false;yawPlate=0;plateTravel=.054f;}
 }
 void ResetAll(){
  MotionClear();mode=0;size=90;drop=spacing=fullness=0;
  ResetMotion();depth=.050f;radius=.050f;pin=slow=horizontal=false;
  yawPlate=0;plateTravel=.054f;zoom=.315f;yaw=6;pitch=12;
  highest=peak=left=right=0;recorded=measuring=false;
  ResizeBody();System.Array.Clear(history,0,history.Length);
 }
 void StartDemo(int id){
  MotionClear();actionTime=0;mode=id==4?1:id>=5?3:0;auto=true;demo=id;elapsed=0;
  if(id==4){horizontal=false;yawPlate=0;}
  if(id>=6){yaw=id==9?6:32;pitch=id==6?-14:14;}
  if(id==6||id==8||id==7){yaw=54;pitch=id==6?-16:32;zoom=.346f;}
  recorded=measuring=false;highest=0;
 }
 void Aim(Ray ray){
  // Recompute contact from the current ray as the cursor traverses curved surfaces.
  axis=ray.direction;
  aim=ray.origin+axis*Vector3.Dot(-ray.origin,axis);
 }
 void Pointer(){
  var mouse=Mouse.current;if(mouse==null)return;
  var p=mouse.position.ReadValue();var d=mouse.delta.ReadValue();
  bool inside=cam.pixelRect.Contains(p);
  if(inside){
   if(mouse.rightButton.isPressed){Orbit(d.x*.30f,d.y*.28f);}
   zoom=Clamp(zoom-mouse.scroll.ReadValue().y*.00026f,.16f,.68f);
  }
  if(mode==3)return;
  var worldRay=cam.ScreenPointToRay(p);
  var ray=new Ray(transform.InverseTransformPoint(worldRay.origin),transform.InverseTransformDirection(worldRay.direction));
  if(inside&&mouse.leftButton.wasPressedThisFrame){
   if(auto){auto=false;demo=-1;}
   paused=false;recorded=measuring=false;highest=0;pinned=false;
   if(mode==1||(dual&&Keyboard.current!=null&&Keyboard.current.shiftKey.isPressed))sliding=true;
   else if(mode==0){held=true;travel=0;Aim(ray);}
   else{
    float best=100;active=-1;
    foreach(int i in free){
     Vector3 off=pos[i]-ray.origin;float t=Vector3.Dot(off,ray.direction);
     float lateral=(off-ray.direction*t).sqrMagnitude;
     if(weights[i]>.15f&&lateral<.00048f&&t+lateral*180<best){best=t+lateral*180;active=i;}
    }
    if(active>=0){axis=ray.direction;anchor=rest[active];start=ray.origin;held=true;}
   }
  }
  if((mode==1||dual)&&inside&&mouse.middleButton.isPressed){
   horizontal=false;yawPlate=Clamp(yawPlate+d.x*.42f,-90,90);paused=auto=false;demo=-1;
  }
  if(!mouse.leftButton.isPressed){
   sliding=false;
   if(held){held=false;pinned=pin;if(!pin){travel=0;MeasureRelease();}}
  }
  if(sliding)plateTravel=Clamp(plateTravel+(d.x+d.y)*.00027f,-.05f,.072f);
  if(held&&!inside&&mode==0){held=false;MeasureRelease();}
  if(held&&inside){
   if(mode==0)Aim(ray);
   if(mode==2)delta=Vector3.ClampMagnitude(ray.origin-start,.055f);
  }
 }
 void Animate(float dt){
  actionTime+=dt;
  float t=elapsed+=dt;
  if(t>=Period){
   if(!loop){MotionClear();mode=0;return;}
   elapsed=t-=Period;highest=0;
  }
  if(demo>=5)return;
  axis=Vector3.forward;aim=tips[1];
  float pulse=Window(t,.10f,.78f,1.43f,1.71f);
  travel=Lerp(-.058f,depth,pulse);
  if(demo==1||demo==2){
   bool dropBall=demo==2;
   axis=dropBall?new Vector3(0,-1,.32f).normalized:new Vector3(-.35f,0,1).normalized;
   if(dropBall)aim+=Vector3.forward*.012f;
   // Timed rebound, a slower departure and a smaller second contact for a drop.
   float time=t-.83f;
   float a=time<0?-time:time*.69f;
   travel=depth-.14f*(Sqrt(a*a+.0016f)-.04f)*6.7f;
   if(dropBall&&time>.18f)travel=Max(travel,.24f*depth-.61f*Abs(time-.50f));
   travel=Max(-.20f,travel);
  }
  if(demo==3){axis=Vector3.left;aim=tips[1]+Vector3.forward*.031f;}
  if(demo==4)plateTravel=Lerp(-.05f,Min(.069f,depth*1.16f),pulse);
  float releaseAt=demo==1?.98f:demo==2?1.38f:1.61f;
  if(t-dt<releaseAt&&t>=releaseAt)MeasureRelease();
 }
 void Update(){
  Layout();
  float dt=paused?0:Min(Time.deltaTime,.034f)*(slow?.28f:1);
  if(testInput)dt=1f/60;
  if(auto&&dt>0)Animate(dt);
  cam.rect=new Rect(0,bottom/high,view/wide,(high-top-bottom)/high);
  cam.orthographicSize=zoom;
  cam.transform.rotation=Quaternion.Euler(pitch,yaw,0);
  cam.transform.position=new Vector3(0,-.023f,-.044f)-cam.transform.forward*2;
  if(!testInput){
   Pointer();
   if(Keyboard.current!=null&&Keyboard.current.rKey.wasPressedThisFrame)ResetAll();
  }
  if(!paused){
   StepMotion(dt);
   if(!auto)travel=MoveTowards(travel,depth,.36f*dt);
   sphereOn=false;planeOn=mode==1||dual;actualDepth=reach=0;
   supportOn=demo==6&&localDown.z<-.895f;
   if(supportOn){planeOn=true;PlaceSupport();}
   else if(planeOn)LocatePlate(plateTravel);
   if(mode==0&&(held||pinned||auto))LocateBall(travel);
   TrackSurface(dt);
   bool grab=mode==2&&(held||pinned);
   ball.gameObject.SetActive(sphereOn);plate.gameObject.SetActive(planeOn);
   ball.localScale=Vector3.one*radius*2;

   Simulate(dt,sphereOn||mode==1||grab,mode==1?actualDepth:reach);
   if(sphereOn){
    ClearanceBall();
    Vector3 n=transform.TransformDirection(ballAxis);
    ballSurface.SetVector("_Approach",new Vector4(n.x,n.y,n.z,Clamp01(actualDepth/.035f)));
   }
   Feedback();
   highest=Max(highest,peak);
   if(measuring&&(after+=dt)>=.50f){returnMM=peak;recorded=true;measuring=false;}
   if((sample+=dt)>=1f/30){
    sample%=1f/30;history[0,cursor]=contactArea;history[1,cursor]=left;history[2,cursor]=right;
    history[3,cursor]=loss;cursor=(cursor+1)%160;
   }
  }
 }
}
