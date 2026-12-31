using UnityEngine;
using static UnityEngine.Mathf;
public partial class PressureStudio {
 Vector3[] original,baseTips,baseCentres,sums;
 int[] degree;
 float size=90,loss,penetration,bulge;
 bool sliding;Color32[] marks;
 float[] targetV=new float[2];
 void InitVolume(){
  original=(Vector3[])rest.Clone();
  baseTips=(Vector3[])tips.Clone();baseCentres=(Vector3[])centres.Clone();
  marks=new Color32[rest.Length];System.Array.Fill(marks,new Color32(255,255,255,255));degree=new int[rest.Length];sums=new Vector3[rest.Length];
  foreach(int i in faces)degree[i]+=2;
  ResizeBody();
 }
 void ResizeBody(){
  Morph();System.Array.Copy(rest,pos,pos.Length);PrepareAreas();
  mesh.vertices=pos;mesh.RecalculateNormals();skinNormals=mesh.normals;
  Measure(rest,targetV);paused=false;
 }
 // Signed tetrahedral volumes relative to a fixed origin. Unchanged boundary caps cancel in the difference.
 void Measure(Vector3[] p,float[] output){
  double l=0,r=0;
  for(int k=0;k<faces.Length;k+=3){
   int a=faces[k],b=faces[k+1],c=faces[k+2];
   if(weights[a]+weights[b]+weights[c]==0)continue;
   double value=Form.Physics.SoftBodyMath.SignedVolume6(p[a],p[b],p[c]);
   if(rest[a].x+rest[b].x+rest[c].x<0)l+=value;else r+=value;
  }
  output[0]=(float)(l/6);output[1]=(float)(r/6);
 }
 float[] volume=new float[2],area=new float[2];
 float[] mobility;
 Vector3 rightAxis,upAxis;
 // Project triangles with too little signed area in the local rest tangent plane.
 // This protects grazing contact, where vertex-to-sphere distances can all be positive.
 Vector3[] restFace;
 void PrepareAreas(){
  if(restFace==null)restFace=new Vector3[faces.Length/3];
  for(int f=0;f<faces.Length;f+=3){
   Vector3 a=rest[faces[f]];
   restFace[f/3]=Vector3.Cross(rest[faces[f+1]]-a,rest[faces[f+2]]-a);
  }
 }
 // At the plate, correct element orientation within its tangent plane.
 // Pushing a flipped face through the plate would defeat the contact solve.
 Vector3 SafeDirection(int i,Vector3 g){
  if(!planeOn||Vector3.Dot(g,planeNormal)>=0||PlaneDistance(pos[i])>.0025f)return g;
  return Vector3.ProjectOnPlane(g,planeNormal);
 }
 void KeepOrientation(){
  for(int pass=0;pass<36;pass++){
   int count=0;
   for(int f=0;f<faces.Length;f+=3){
    int a=faces[f],b=faces[f+1],c=faces[f+2];
    if(weights[a]+weights[b]+weights[c]<.0001f)continue;
    Vector3 ab=pos[b]-pos[a],ac=pos[c]-pos[a],n=restFace[f/3];
    float shortfall=.105f*n.sqrMagnitude-Vector3.Dot(Vector3.Cross(ab,ac),n);
    if(shortfall<=0)continue;
    Vector3 gb=Vector3.Cross(ac,n),gc=Vector3.Cross(n,ab),ga=-gb-gc;
    if(planeOn){
     ga=SafeDirection(a,ga);gb=SafeDirection(b,gb);gc=SafeDirection(c,gc);
    }
    float wa=Min(1,weights[a]*12),wb=Min(1,weights[b]*12),wc=Min(1,weights[c]*12);
    float step=shortfall/Max(1e-24f,wa*ga.sqrMagnitude+wb*gb.sqrMagnitude+wc*gc.sqrMagnitude);
    step=Min(step,.002f/Max(1e-15f,Max(ga.magnitude,Max(gb.magnitude,gc.magnitude))));
    pos[a]+=ga*(step*wa);pos[b]+=gb*(step*wb);pos[c]+=gc*(step*wc);
    count++;
   }
   if(count==0)break;
  }
 }

 void Project(bool hit,float dt){
  float smooth=1-Pow(.71f,dt*60);
  if(mobility==null||mobility.Length!=pos.Length)mobility=new float[pos.Length];
  int last=hit?9:4;
  for(int it=0;it<=last;it++){
   if(it<3){
    System.Array.Clear(sums,0,sums.Length);
    for(int j=0;j<faces.Length;j+=3){
     int a=faces[j],b=faces[j+1],c=faces[j+2];
     Vector3 x=pos[a]-rest[a],y=pos[b]-rest[b],z=pos[c]-rest[c];
     sums[a]+=y+z;sums[b]+=x+z;sums[c]+=x+y;
    }
    foreach(int i in free)pos[i]=Vector3.Lerp(pos[i],rest[i]+sums[i]/Max(1,degree[i]),smooth);
   }
   area[0]=area[1]=0;
   foreach(int i in free){
    if(hit)Constrain(i);
    if(Abs(rest[i].x)>.001f&&pos[i].x*Sign(rest[i].x)<.0005f)
     pos[i].x=.0005f*Sign(rest[i].x);
    float gap=hit?Gap(pos[i]):1;
    mobility[i]=weights[i]*Clamp01((gap-.0015f)/.016f)*Clamp01((Abs(rest[i].x)-.008f)/.045f);
   }
   Measure(pos,volume);
   if(it==last)break;
   if(it>=4&&Abs(volume[0]-targetV[0])+Abs(volume[1]-targetV[1])<.0000005f)break;
   for(int j=0;j<faces.Length;j+=3){
    int a=faces[j],b=faces[j+1],c=faces[j+2];
    float w=mobility[a]+mobility[b]+mobility[c];if(w<=0)continue;
    float ar=Vector3.Cross(pos[b]-pos[a],pos[c]-pos[a]).magnitude;
    area[rest[a].x+rest[b].x+rest[c].x<0?0:1]+=ar*w/6;
   }
   foreach(int i in free){
    int side=rest[i].x<0?0:1;
    float pressure=Clamp((targetV[side]-volume[side])/Max(.0001f,area[side]),-.004f,.004f);
    pos[i]+=skinNormals[i]*(pressure*.84f*mobility[i]);
   }
  }
  KeepOrientation();Measure(pos,volume);
  loss=(Abs(volume[0]-targetV[0])+Abs(volume[1]-targetV[1]))*1e6f;
 }
}
