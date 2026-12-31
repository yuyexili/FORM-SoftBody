using UnityEngine;
using static UnityEngine.Mathf;
public partial class PressureStudio {
 // Requested travel and actual travel are separate. Depth is measured from first touch.
 float reach,actualDepth,contactArea,skinLimit,plateTravel=.025f;
 Vector3 ballAxis,contactPoint,planeNormal,planeCenter;
 bool sphereOn,planeOn,horizontal,pin,dual;
 float yawPlate;
 int touchNode;
 Vector3 aim;
 Vector3[] keys;
 float drop,spacing,fullness;
 void Morph(){
  int n=original.Length;
  float low=Clamp01((85-size)/25),highKey=Clamp01((size-85)/15),extra=Max(0,(size-100)/16);
  for(int i=0;i<n;i++){
   var p=original[i];float sign=Sign(p.x);
   Vector3 d=keys[i]*low+keys[n+i]*(1-low-highKey)+keys[n*2+i]*highKey;
   d+=(keys[n*2+i]-keys[n+i])*(extra*.54f);
   d+=keys[n*3+i]*(spacing/100)+keys[n*4+i]*(drop/20);
   // Redistribute fullness between the upper slope and lower pole.
   float w=weights[i],t=Clamp((p.y+.043f)/.075f,-1,1);
   d.z-=fullness*.001f*w*t;
   d.x+=sign*fullness*.00033f*w*t;
   d.y+=fullness*.00038f*w;
   var q=p+d;
   q.x=sign*Max(Abs(p.x)*.52f,q.x*sign);
   rest[i]=q;
   vel[i]=Vector3.zero;
  }
  for(int j=0;j<2;j++){
   Vector3 tip=new Vector3(0,0,1);
   foreach(int i in free)if((rest[i].x<0?0:1)==j&&rest[i].z<tip.z)tip=rest[i];
   tips[j]=tip;
   for(int k=j*5;k<j*5+5;k++)centres[k]=baseCentres[k]+tip-baseTips[j];
  }
 }
 bool FindSurface(Vector3 through,Vector3 dir){
  float first=float.PositiveInfinity,safe=float.PositiveInfinity;
  int closest=-1;
  // Roll a sphere over the rest surface every frame, including the immobile torso.
  for(int i=0;i<rest.Length;i++){
   Vector3 r=rest[i]-through;float along=Vector3.Dot(r,dir);
   float lateral=Max(0,r.sqrMagnitude-along*along);
   if(lateral>=radius*radius)continue;
   float limit=along-Sqrt(radius*radius-lateral);
   if(limit<first){first=limit;closest=i;}
   safe=Min(safe,limit+.069f*weights[i]);
  }
  if(closest<0||weights[closest]<.045f)return false;
  touchNode=closest;ballAxis=dir;
  contactPoint=through+dir*first;
  skinLimit=Max(0,Min(safe-first,radius*.98f));
  return true;
 }
 void LocateBall(float command){
  sphereOn=FindSurface(aim,axis);
  if(!sphereOn){actualDepth=reach=0;return;}
  float displacement=Min(command,skinLimit);
  reach=Max(0,displacement);
  center=contactPoint+ballAxis*displacement;
  anchor=rest[touchNode];delta=Vector3.zero;
 }
 Vector3 shear,lastContact;
 bool tracking;
 void TrackSurface(float dt){
  // Friction builds tangential displacement over a short drag and slips on a long one.
  bool follow=sphereOn&&reach>.001f&&!auto;
  if(follow&&tracking){
   Vector3 slide=Vector3.ProjectOnPlane(contactPoint-lastContact,ballAxis);
   shear=slide.sqrMagnitude>.0036f?Vector3.zero:
    Vector3.ClampMagnitude(shear*Exp(-dt*4.8f)+slide*.60f,.014f);
  }else shear=Vector3.zero;
  lastContact=contactPoint;tracking=follow;
 }
 Vector3 BallSpread(Vector3 p,float w){
  Vector3 rel=p-anchor;
  float axial=Vector3.Dot(rel,ballAxis);
  Vector3 radial=rel-axial*ballAxis;
  float r=radial.magnitude;
  float patch=Sqrt(Max(.00002f,reach*(2*radius-reach)));
  float bite=SmoothStep(0,1,InverseLerp(.005f,.052f,reach));
  float fade=1-SmoothStep(0,1,InverseLerp(.040f,.091f,Abs(axial)));
  // The free rim sits outside the contact circle. Never pull a spring
  // target through the equator: the ball needs to seat before the edge rises.
  float x=(r-patch*1.20f)/(.016f+patch*.37f);
  float rim=Exp(-x*x);
  float top=Clamp(radial.y/Max(.015f,r),-1,1);
  float lift=Lerp(.14f,.31f,bite)*(1+.16f*top)*rim*reach;
  Vector3 fromBall=p-center;
  float z=Vector3.Dot(fromBall,ballAxis);
  float rr=Max(0,fromBall.sqrMagnitude-z*z);
  float skin=radius+.0012f;
  float minZ=Sqrt(Max(0,skin*skin-rr));
  float allowed=Max(0,z-minZ);
  float clear=SmoothStep(0,1,InverseLerp(skin,skin+.016f,Sqrt(rr)));
  lift=Lerp(Min(lift,allowed),lift,clear);
  Vector3 outflow=radial/Max(.012f,r)*(.10f*reach*rim)-ballAxis*lift;
  Vector3 drag=shear*(Clamp01(reach/.024f)*Exp(-r*r/(.0015f+patch*patch)));
  return (outflow+drag)*(w*fade);
 }
 Vector3 PlateSpread(Vector3 p,float w){
  float depthNow=Vector3.Dot(planeCenter-p,planeNormal)+.0035f;
  if(depthNow<-.073f||depthNow>.11f)return Vector3.zero;
  Vector3 r=p-planeCenter;
  float edge=1-SmoothStep(0,1,InverseLerp(halfPlate-.024f,halfPlate+.005f,
    Max(Abs(Vector3.Dot(r,rightAxis)),Abs(Vector3.Dot(r,upAxis)))));
  Vector3 side=Vector3.ProjectOnPlane(p-tips[p.x<0?0:1],planeNormal);
  float strength=SmoothStep(0,1,InverseLerp(-.066f,.008f,depthNow));
  float spread=Clamp01(plateLoad/.056f);
  // Flow in the plate tangent plane. Concentrate displaced volume along
  // the unconfined band at the edge of the patch rather than moving the base.
  float ring=Exp(-Pow((depthNow+.010f)/.025f,2));
  float rolling=Min(plateLoad,.068f)*ring*.19f;
  return (Vector3.ClampMagnitude(side,.076f)*(.32f*strength*spread)-planeNormal*rolling)*edge*w;
 }
 void LocatePlate(float command){
  planeNormal=horizontal?Vector3.up:Quaternion.Euler(0,yawPlate,0)*Vector3.forward;
  var mid=(tips[0]+tips[1])*.5f;
  plate.localRotation=Quaternion.LookRotation(planeNormal,horizontal?Vector3.forward:Vector3.up);
  rightAxis=plate.localRotation*Vector3.right;upAxis=plate.localRotation*Vector3.up;
  // A horizontal tool slides under the free surface and stops in front of the abdomen.
  if(horizontal)mid.z=-.160f-.123f;
  else if(Abs(yawPlate)>55)mid.z=Lerp(mid.z,-.255f,InverseLerp(55,90,Abs(yawPlate)));
  halfPlate=horizontal||Abs(yawPlate)>40?.16f:.196f;
  plate.localScale=new Vector3(2*halfPlate,2*halfPlate,.007f);
  float origin=1;
  foreach(int i in free){
   var r=rest[i]-mid;
   if(weights[i]>.14f&&Abs(Vector3.Dot(r,rightAxis))<halfPlate-.001f&&Abs(Vector3.Dot(r,upAxis))<halfPlate-.001f)
    origin=Min(origin,Vector3.Dot(rest[i],planeNormal));
  }
  if(origin==1)origin=Vector3.Dot(mid,planeNormal);
  if(horizontal)command=Min(command,.036f);
  if(Abs(yawPlate)>60&&!horizontal)command=Min(command,.032f);
  if(!horizontal&&Abs(yawPlate)<=40){
   // Stop before reaching the fixed thorax on a smaller shape.
   foreach(var p in rest){
    if(p.z<-.105f)continue;
    Vector3 d=p-mid;
    if(Abs(Vector3.Dot(d,rightAxis))<halfPlate&&Abs(Vector3.Dot(d,upAxis))<halfPlate)
     command=Min(command,Max(0,Vector3.Dot(p,planeNormal)-origin-.006f));
   }
  }
  plateLoad=Max(0,command);
  planeCenter=mid+planeNormal*(origin+command-.0035f-Vector3.Dot(mid,planeNormal));
  plate.localPosition=planeCenter;
  if(mode==1){anchor=mid;axis=planeNormal;center=planeCenter;delta=Vector3.zero;actualDepth=Max(0,command);}
 }
 float PlaneDistance(Vector3 p){
  Vector3 d=p-planeCenter;float t=Vector3.Dot(d,planeNormal);
  if((!supportOn&&t<-.098f)||Abs(Vector3.Dot(d,rightAxis))>halfPlate||Abs(Vector3.Dot(d,upAxis))>halfPlate)return 1;
  return t-.0035f;
 }
 float Gap(Vector3 p){
  float a=planeOn?PlaneDistance(p):1;
  return sphereOn?Min(a,(p-center).magnitude-radius):a;
 }
 void Constrain(int i){
  var p=pos[i];
  const float shell=.0012f;
  if(planeOn){
   float h=PlaneDistance(p);
   if(h<shell){
    p+=planeNormal*(shell-h);
    vel[i]-=planeNormal*Min(0,Vector3.Dot(vel[i],planeNormal));
   }
  }
  if(sphereOn){
   Vector3 d=p-center;float z=Vector3.Dot(d,ballAxis);
   float lateral=Max(0,d.sqrMagnitude-z*z),r=radius+shell;
   if(lateral<r*r && z>-.008f){
    float h=Sqrt(r*r-lateral)-z;
    if(h>0){
     // Slip along the curved flank instead of forcing every point parallel to the tool.
     Vector3 n=(d+ballAxis*(1.72f*r)).normalized;
     float v=Vector3.Dot(d,n);
     float step=Sqrt(Max(0,v*v+r*r-d.sqrMagnitude))-v;
     p+=n*Min(h,step);
     vel[i]-=n*Min(0,Vector3.Dot(vel[i],n));
    }
   }
  }
  pos[i]=p;
 }
 // Closest point test includes edges and triangle interiors, not just simulated vertices.
 static Vector3 Nearest(Vector3 p,Vector3 a,Vector3 b,Vector3 c){
  Vector3 ab=b-a,ac=c-a,ap=p-a;
  float d1=Vector3.Dot(ab,ap),d2=Vector3.Dot(ac,ap);
  if(d1<=0&&d2<=0)return a;
  Vector3 bp=p-b;float d3=Vector3.Dot(ab,bp),d4=Vector3.Dot(ac,bp);
  if(d3>=0&&d4<=d3)return b;
  float vc=d1*d4-d3*d2;
  if(vc<=0&&d1>=0&&d3<=0)return a+ab*(d1/Max(1e-16f,d1-d3));
  Vector3 cp=p-c;float d5=Vector3.Dot(ab,cp),d6=Vector3.Dot(ac,cp);
  if(d6>=0&&d5<=d6)return c;
  float vb=d5*d2-d1*d6;
  if(vb<=0&&d2>=0&&d6<=0)return a+ac*(d2/Max(1e-16f,d2-d6));
  float va=d3*d6-d5*d4;
  if(va<=0&&d4>=d3&&d5>=d6)return b+(c-b)*((d4-d3)/Max(1e-16f,d4-d3+d5-d6));
  return a+(ab*vb+ac*vc)/Max(1e-25f,va+vb+vc);
 }
 float Retreat(Vector3[] vertices,int[] indices){
  float retreat=0,r=radius+.0004f;
  for(int j=0;j<indices.Length;j+=3){
   var a=vertices[indices[j]];var b=vertices[indices[j+1]];var c=vertices[indices[j+2]];
   var lo=Vector3.Min(a,Vector3.Min(b,c));var hi=Vector3.Max(a,Vector3.Max(b,c));
   if(center.x<lo.x-r||center.x>hi.x+r||center.y<lo.y-r||center.y>hi.y+r||center.z<lo.z-r||center.z>hi.z+r)continue;
   Vector3 d=Nearest(center,a,b,c)-center;
   if(d.sqrMagnitude>=r*r)continue;
   float z=Vector3.Dot(d,ballAxis);
   retreat=Max(retreat,Sqrt(Max(0,r*r-d.sqrMagnitude+z*z))-z);
  }
  return retreat;
 }
 void ClearanceBall(){
  for(int it=0;it<7;it++){
   float correction=Retreat(pos,faces);

   if(correction<.000002f)break;
   center-=ballAxis*(correction+.00003f);
  }
  ball.localPosition=center;
  actualDepth=Max(0,Vector3.Dot(center-contactPoint,ballAxis));
 }
 float patchW,patchH,sinkMM,widthMM;
 void Feedback(){
  Vector2 lo=Vector2.one,hi=-Vector2.one;
  Vector3 lateral=planeOn?rightAxis:Vector3.Cross(Vector3.up,ballAxis).normalized;
  if(lateral.sqrMagnitude<.1f)lateral=Vector3.right;
  Vector3 vertical=planeOn?upAxis:Vector3.Cross(ballAxis,lateral);
  Vector3 l=Vector3.zero,r=Vector3.zero;
  float lw=0,rw=0;
  contactArea=penetration=bulge=0;
  foreach(int i in free){
   float gap=Gap(pos[i]);
   if(gap<.004f){
    Vector2 uv=new Vector2(Vector3.Dot(pos[i],lateral),Vector3.Dot(pos[i],vertical));
    lo=Vector2.Min(lo,uv);hi=Vector2.Max(hi,uv);
   }
   int side=rest[i].x<0?0:1;
   float t=Max(0,1-(rest[i]-tips[side]).sqrMagnitude/.0004f);
   if(side==0){l+=t*(pos[i]-rest[i]);lw+=t;}else{r+=t*(pos[i]-rest[i]);rw+=t;}
   marks[i].r=(byte)(255*Clamp01((gap-.0016f)/.004f));
   marks[i].g=(byte)(255*(sphereOn?SmoothStep(0,1,InverseLerp(.001f,.025f,(pos[i]-center).magnitude-radius)):1));
   penetration=Max(penetration,-gap*1000);
   if(gap>.006f)bulge=Max(bulge,1000*Vector3.Dot(pos[i]-rest[i],skinNormals[i]));
  }
  if(sphereOn||planeOn)for(int j=0;j<faces.Length;j+=3){
   int a=faces[j],b=faces[j+1],c=faces[j+2];
   float mask=(765-marks[a].r-marks[b].r-marks[c].r)/765f;
   if(mask>0)contactArea+=Vector3.Cross(pos[b]-pos[a],pos[c]-pos[a]).magnitude*5000*mask;
  }
  l/=Max(.0001f,lw);r/=Max(.0001f,rw);
  sinkMM=(l.z+r.z)*500;widthMM=(r.x-l.x)*1000;
  patchW=Max(0,hi.x-lo.x)*1000;patchH=Max(0,hi.y-lo.y)*1000;
  mesh.colors32=marks;
 }
}
