using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;
using System.Collections.Generic;
using static UnityEngine.Mathf;

public partial class PressureStudio : MonoBehaviour {
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){
  if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="SampleScene")
   new GameObject("Pressure Studio").AddComponent<PressureStudio>();
 }
 Camera cam;
 Mesh mesh;
 Vector3[] rest,pos,vel;
 float[] weights;
 Transform ball,plate;
 Material glass,ballSurface;
 float yaw=6,pitch=12,zoom=.315f,depth=.050f,radius=.05f;
 float scale,wide,high,view,top=58,bottom=150;
 int mode,active=-1;
 bool held,auto,paused;
 float peak,left,right,sample;
 Vector3 start,axis,anchor,delta,center;
 List<int> free=new List<int>();
 float[,] history=new float[4,160];
 int cursor;
 Font font;
 GUIStyle label;
 Color ink=Hex("202C46"),teal=Hex("087E79"),muted=Hex("5B6C82"),pale=Hex("EDF2F6"),orange=Hex("D66D28");
 static Color Hex(string s){ColorUtility.TryParseHtmlString("#"+s,out var c);return c;}
 Material Mat(string color,float m){
  var mat=new Material(Resources.Load<Shader>("Weave"));
  mat.SetColor("_Tint",Hex(color));mat.SetFloat("_Mode",m);mat.renderQueue=m==4?1000:m==2?3100:2000+(int)m;
  return mat;
 }
 Transform Tool(PrimitiveType type,Material mat){
  var g=GameObject.CreatePrimitive(type);g.GetComponent<Renderer>().sharedMaterial=mat;
  if(mat.renderQueue==1000||mat.renderQueue>3000)
   g.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  if(Application.isPlaying)Destroy(g.GetComponent<Collider>());
  return g.transform;
 }
 void InitializeStudio(){
  cam=Camera.main;cam.orthographic=true;cam.clearFlags=CameraClearFlags.SolidColor;
  cam.backgroundColor=Hex("34465A");cam.allowHDR=false;cam.nearClipPlane=.02f;cam.farClipPlane=5.6f;
  var key=GameObject.Find("Directional Light");
  if(key!=null)key.transform.rotation=Quaternion.LookRotation(new Vector3(.48f,-.84f,.61f));
  font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},24);
  mesh=new Mesh{name="Anatomy"};mesh.MarkDynamic();
  gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
  gameObject.AddComponent<MeshRenderer>().sharedMaterial=Mat("E5E9ED",0);
  LoadSiroino();ReadEquilibria();
  var bg=Tool(PrimitiveType.Quad,Mat("FFFFFF",4));bg.SetParent(cam.transform,false);bg.localPosition=Vector3.forward*5;bg.localScale=Vector3.one*20;
  ballSurface=Mat("FFAA5C",1);ball=Tool(PrimitiveType.Sphere,ballSurface);glass=Mat("ACE4E9",2);
  plate=Tool(PrimitiveType.Cube,glass);plate.localScale=new Vector3(.32f,.32f,.007f);
  ball.SetParent(transform,false);plate.SetParent(transform,false);
  for(int i=0;i<4;i++){
   var edge=Tool(PrimitiveType.Cube,Mat("A1E0E1",1));edge.SetParent(plate,false);
   float k=i%2==0?.5f:-.5f;
   edge.localPosition=i<2?new Vector3(k,0,0):new Vector3(0,k,0);
   edge.localScale=i<2?new Vector3(.0045f,1,1):new Vector3(1,.0045f,1);
  }
  Debug.Log("Studio ready: "+free.Count+" movable vertices");
 }
 void Start(){
  InitializeStudio();
#if UNITY_EDITOR
  if(!File.Exists("Tools/inspect.once")&&File.Exists("Tools/showcase.once")){
   File.Move("Tools/showcase.once","Tools/showcase."+System.DateTime.UtcNow.Ticks);
   StartCoroutine(Showcase());
  }
  else if(File.Exists("Tools/inspect.once")){
   File.Move("Tools/inspect.once","Tools/inspect."+System.DateTime.UtcNow.Ticks);
   StartCoroutine(Inspect());
  }
#endif
 }
 bool running;
 float phase;
 int[] faces;
 Vector3[] modes,centres,tips,motion,skinNormals;
 readonly float[] blend=new float[10];
 static Vector3[] V(BinaryReader r,int n){
  var a=new Vector3[n];for(int i=0;i<n;i++)a[i]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());return a;
 }
 static int[] I(BinaryReader r,int n){
  var a=new int[n];for(int i=0;i<n;i++)a[i]=r.ReadInt32();return a;
 }
 static void Setup(Mesh m,Vector3[] v,int[] f){
  m.Clear();m.vertices=v;m.triangles=f;m.RecalculateNormals();m.SetUVs(0,v);m.SetUVs(1,m.normals);m.SetUVs(2,new Vector3[v.Length]);
 }
 void LoadSiroino(){
  mode=0;Release();running=false;phase=0;free.Clear();
  using var r=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Torso").bytes));
  int n=r.ReadInt32(),nf=r.ReadInt32(),k=r.ReadInt32();
  vel=new Vector3[n];weights=new float[n];
  rest=V(r,n);faces=I(r,nf);free.AddRange(I(r,k));
  for(int j=0;j<k;j++)weights[free[j]]=r.ReadSingle();
  tips=V(r,2);centres=V(r,10);modes=V(r,k*30);motion=V(r,k*60);
  if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException();
  pos=(Vector3[])rest.Clone();
  Setup(mesh,pos,faces);
  using var formData=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("SiroShapes").bytes));
  keys=V(formData,n*5);
  InitVolume();
  using var flow=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Flow0").bytes));
  mesh.SetUVs(2,V(flow,n));
  paused=false;zoom=.315f;yaw=6;pitch=12;
  System.Array.Clear(history,0,history.Length);peak=left=right=0;
  Debug.Log("FORM Siroino "+" / "+n+" vertices / "+k+" linked");
 }
 void Simulate(float dt,bool contact,float push){
  peak=left=right=0;

  {
   int count=free.Count;
   Vector3 origin=mode==2?anchor:anchor+delta;
   float sum=0;
   if(contact)for(int j=0;j<10;j++){
    float width=mode==1?.115f:.036f+.18f*radius;
    sum+=blend[j]=Exp(-(centres[j]-origin).sqrMagnitude/(width*width));
   }
   Vector3 move=mode==2?Vector3.ClampMagnitude(delta,.071f):axis*Max(0,push);
   float t=phase*60;int a=FloorToInt(t)%60,b=(a+1)%60;

   // One material for every shape and tool. The chest attachment responds faster than the free edge.
   const float damping=.345f;
   float responseRate=1/Sqrt(inertialScale);
   int sub=Max(1,CeilToInt(dt*150));float h=dt/sub;
   for(int u=0;u<count;u++){
    int i=free[u];var p=rest[i];float w=weights[i];Vector3 goal=Vector3.zero;
    if(running)goal=Vector3.Lerp(motion[a*count+u],motion[b*count+u],t-a);
    float freedom=w*InverseLerp(.065f,-.113f,p.y);
    float omega=Lerp(28.5f,19.4f*responseRate,freedom);
    if(running)goal*=Lerp(1,inertialScale,.65f);
    goal+=BodyGoal(p,w)+RestLoad(u,p,w);
    if(contact&&sum>1e-7f){
     Vector3 response=Vector3.zero;
     for(int j=0;j<10;j++){
      if(blend[j]<sum*.012f)continue;
      int ix=3*j*count+u;
      response+=(move.z*modes[ix]+move.y*modes[ix+count]+move.x*modes[ix+2*count])*(blend[j]/sum);
     }
     if(mode==2)goal+=response*.78f+move*(Exp(-(p-origin).sqrMagnitude/.004f)*w*.58f);
     else goal+=response*(mode==1?.24f:.21f);
    }
    if(sphereOn&&reach>0)goal+=BallSpread(p,w);
    if(planeOn)goal+=PlateSpread(p,w);
    goal=Vector3.ClampMagnitude(goal,.077f*w);
    for(int j=0;j<sub;j++){
     vel[i]+=((p+goal-pos[i])*omega*omega-2*omega*damping*vel[i])*h;
     pos[i]+=vel[i]*h;
    }
   }

   Project(sphereOn||planeOn,dt);
  }
  for(int i=0;i<pos.Length;i++){
   float m=(pos[i]-rest[i]).magnitude*1000;
   if(rest[i].x<0)left=Max(m,left);else right=Max(m,right);
  }
  peak=Max(left,right);mesh.vertices=SpinePose(pos,rest,ref bentBody);mesh.RecalculateNormals();
 }
}
