using UnityEngine;
using static UnityEngine.Mathf;
public partial class PressureStudio {
 // Torso space is shared by the solver and tools. The camera stays independent.
 readonly Vector3 pivot=new Vector3(0,-.058f,-.035f);
 Vector3 pose,poseRate,shift,shiftRate,orbitStep,turnSpeed,turnAccel;
 Vector3[] lastRoot=new Vector3[2],rootSpeed=new Vector3[2],inertia=new Vector3[2];
 bool primed;
 float closure,closureRate,actionTime;
 // Dimensionless size proxy, never a cup size or an anatomical mass measurement.
 float inertialScale=>size<90?Lerp(.72f,1,InverseLerp(60,90,size)):Lerp(1,1.28f,InverseLerp(90,116,size));
 const float Period=3.60f;

 void ResetMotion(){
  transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
  pose=poseRate=shift=shiftRate=orbitStep=turnSpeed=turnAccel=Vector3.zero;
  inertia[0]=inertia[1]=rootSpeed[0]=rootSpeed[1]=Vector3.zero;
  primed=false;closure=closureRate=0;
  shear=Vector3.zero;tracking=false;
 }
 void Orbit(float dx,float dy){
  float next=Clamp(pitch+dy,-86,86);
  if(!paused)orbitStep+=new Vector3(next-pitch,dx,0)*Deg2Rad;
  yaw+=dx;pitch=next;
 }
 static float Ease(float t){
  t=Clamp01(t);return t*t*t*(t*(6*t-15)+10);
 }
 static float Window(float t,float a,float b,float c,float d){
  return Ease((t-a)/(b-a))*(1-Ease((t-c)/(d-c)));
 }
 void PoseTarget(out Vector3 rot,out Vector3 offset,out float gather){
  rot=offset=Vector3.zero;gather=0;
  if(running){
   float f=phase*2*PI;
   rot=new Vector3(-6+1.5f*Cos(2*f),6*Sin(f),2.7f*Sin(f-.7f));
   offset=new Vector3(.009f*Sin(f+.8f),.016f*Sin(2*f-.4f),.004f*Sin(2*f));
   return;
  }
  if(!auto||demo<5)return;
  float t=elapsed,u=t*2*PI/Period;
  float weight=Window(t,0,.57f,Period-.66f,Period);
  if(demo>=6&&demo<=8)weight=Ease(actionTime/.95f)*(loop?1:Ease((Period-t)/.89f));
  float swing=Sin(3*u+.24f*Sin(3*u)),step=Sin(5*u-.24f*Cos(u)),lift=Sin(7*u+.18f*Sin(2*u));
  switch(demo){
   case 5:
    offset=new Vector3(.005f*swing,.038f*lift+.005f*Cos(14*u),0);
    rot=new Vector3(2.6f*Sin(7*u-.68f),0,2*swing);break;
   case 6:
    rot=new Vector3(-85+2*step,8*Sin(3*u-.3f),-8*swing);
    offset=new Vector3(.033f*swing,.009f*step,0);break;
   case 7:
    // A roll follows the torso's longitudinal axis, with lateral weight transfer.
    rot=new Vector3(69+4*Sin(2*u),64*Sin(u-.23f*Sin(2*u)),4*Cos(u));
    offset=new Vector3(.043f*Sin(u-.36f),-.012f*Cos(2*u),0);break;
   case 8:
    rot=new Vector3(87+2*step,-10*Sin(3*u-.4f),-3*step);
    offset=new Vector3(.036f*swing,.015f*step,0);break;
   case 9:
    gather=.028f*Window(t,.12f,.78f,1.88f,2.32f);
    rot=new Vector3(-7,3*swing,0);
    offset=new Vector3(0,.013f*step+.019f*Window(t,1.62f,1.91f,1.93f,2.18f),-.016f*gather/.028f);break;
   case 10:
    // Drive the rib cage first. Translation and counter-rotation accelerate the
    // suspended mass together during a turn, then reverse at slightly different times.
    float turnPhase=6*u+.21f*Sin(2*u);
    float arc=Sin(turnPhase)+.082f*Sin(2*turnPhase-.4f);
    rot=new Vector3(2.2f*Sin(turnPhase+.9f),-7.6f*Sin(turnPhase-.38f),-4.1f*Sin(turnPhase-.66f));
    offset=new Vector3(.026f*arc,.009f*Sin(turnPhase+.74f),.006f*Cos(turnPhase));break;
   case 11:
    float lean=Window(t,.05f,1.20f,1.77f,3.20f);
    rot=new Vector3((-53+3*step)*lean,7*swing*lean,-4*lean);
    offset=new Vector3(.012f*Sin(u)*lean,-.031f*lean,-.058f*lean);break;
  }
  if(settledPose&&(demo==6||demo==8)){
   rot=new Vector3(demo==6?-90:90,0,0);
   offset=Vector3.zero;
  }
  rot*=weight;offset*=weight;
 }
 void StepMotion(float dt){
  if(dt<=0)return;
  if(running)phase=Repeat(phase+dt/.72f,1);
  PoseTarget(out Vector3 angles,out Vector3 move,out float gather);
  float lag=running?.07f:!auto&&pose.sqrMagnitude>10?.255f:demo==5||demo==10?.061f:.090f;
  pose=Vector3.SmoothDamp(pose,angles,ref poseRate,lag,1000,dt);
  shift=Vector3.SmoothDamp(shift,move,ref shiftRate,lag,1,dt);
  closure=SmoothDamp(closure,gather,ref closureRate,.11f,1,dt);
  Quaternion q=Quaternion.Euler(pose.x,0,pose.z)*Quaternion.Euler(0,pose.y,0),inv=Quaternion.Inverse(q);
  BendSpine();
  transform.SetPositionAndRotation(pivot+shift-q*pivot,q);
  // Only a real drag adds a virtual turning impulse. Snapping views produces no kick.
  Vector3 next=Vector3.Lerp(turnSpeed,Vector3.ClampMagnitude(orbitStep/dt,6),1-Exp(-dt/.045f));
  turnAccel=Vector3.ClampMagnitude((next-turnSpeed)/dt,75);
  turnSpeed=next;orbitStep=Vector3.zero;
  GravityWeights(inv);
  float mass=inertialScale;
  float leverDepth=Clamp(-.5f*(tips[0].z+tips[1].z)-.06f,.095f,.163f);
  for(int s=0;s<2;s++){
   Vector3 lever=new Vector3(tips[s].x,-.018f,-leverDepth);
   Vector3 world=shift+q*lever;
   Vector3 speed=primed?Vector3.Lerp(rootSpeed[s],(world-lastRoot[s])/dt,1-Exp(-dt/.041f)):Vector3.zero;
   Vector3 acc=(speed-rootSpeed[s])/dt;
   rootSpeed[s]=speed;lastRoot[s]=world;
   Vector3 turn=Vector3.Cross(inv*turnAccel,lever);
   // Keep camera impulses independent from real movement of the torso.
   Vector3 baseForce=-(inv*acc)*(running?.0010f:.00395f);
   Vector3 lagTarget=Vector3.ClampMagnitude(turn*.00255f+baseForce,.029f);
   inertia[s]=Vector3.ClampMagnitude(lagTarget*mass,.044f);
  }
  primed=true;
 }
 // A partial rig for the open torso. Counter-rotate the waist and offset each shoulder
 // without adding the entire skeletal trajectory to the elastic displacement readout.
 Vector3[] bentBody;
 Quaternion waist;
 float shoulderLag,breath;
 bool posing;
 void BendSpine(){
  posing=(running||demo>=5)&&mode==3;
  if(!posing)return;
  float lean=demo==11?.40f:.07f;
  waist=Quaternion.Euler(-pose.x*lean,-pose.y*.42f,-pose.z*.55f);
  shoulderLag=Clamp(poseRate.y*.000063f,-.013f,.013f);
  breath=.002f*Sin(2*PI*(running?phase:elapsed/Period));
 }
 Vector3[] SpinePose(Vector3[] src,Vector3[] bind,ref Vector3[] result){
  if(!posing)return src;
  result??=new Vector3[src.Length];
  Vector3 hinge=new Vector3(0,-.088f,-.012f);
  for(int i=0;i<src.Length;i++){
   Vector3 p=src[i],r=bind[i];
   float lower=SmoothStep(0,1,InverseLerp(-.068f,-.227f,r.y))*
    SmoothStep(0,1,InverseLerp(-.17f,-.075f,r.z));
   float shoulder=SmoothStep(0,1,InverseLerp(.107f,.215f,Abs(r.x)))*
    SmoothStep(0,1,InverseLerp(-.102f,.075f,r.y));
   p+=lower*(waist*(p-hinge)-(p-hinge));
   p.z+=shoulder*(shoulderLag*Sign(r.x)-closure*.9f);
   p.y+=shoulder*(breath+closure*.29f);
   result[i]=p;
  }
  return result;
 }
 Vector3 BodyGoal(Vector3 p,float w){
  Vector3 d=inertia[p.x<0?0:1];
  d.x-=Sign(p.x)*Min(closure,Abs(p.x)*.54f);
  d.y+=closure*.27f;
  // Off-centre acceleration also rolls the surface about the root. The outer
  // edge and lower pole respond differently without a second global oscillator.
  Vector3 offset=p-tips[p.x<0?0:1];
  float twist=Clamp((d.x*.85f+d.y*Sign(p.x)*.18f)/.14f,-.22f,.22f);
  d+=Vector3.Cross(Vector3.forward,offset)*twist;
  // Allow outer and lower tissue to follow the chest wall with a longer delay.
  d.x*=SmoothStep(.06f,1,InverseLerp(.001f,.047f,Abs(p.x)));
  return d*(w*Lerp(.67f,1.10f,InverseLerp(.045f,-.115f,p.y)));
 }
}
