using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;

public partial class PressureStudio {
 // Evolved-bra displacements relative to the standing solution, retargeted to the
 // active Siroino vertices. In torso space +Z points towards the spine.
 Vector3[] equilibria;
 Vector3 localDown;
 int acrossField,normalField;
 float zeroWeight,pitchWeight,massGain;
 bool settledPose,supportOn;
 float halfPlate,plateLoad;
 void ReadEquilibria(){
  using var reader=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("GravityFields").bytes));
  equilibria=V(reader,free.Count*6);
  if(reader.BaseStream.Position!=reader.BaseStream.Length)throw new InvalidDataException("Rebuild gravity fields for this torso.");
 }
 void GravityWeights(Quaternion inverse){
  localDown=inverse*Vector3.down;
  acrossField=free.Count*(localDown.x>=0?1:2);
  normalField=free.Count*(localDown.z>=0?4:5);
  pitchWeight=Max(0,localDown.y);
  zeroWeight=1-Abs(localDown.x)-Abs(localDown.y)-Abs(localDown.z);
  massGain=Lerp(1,inertialScale,.72f);
 }
 Vector3 RestLoad(int u,Vector3 p,float w){
  // Superpose deviations from zero gravity. The omitted downward sample is zero
  // because both the mesh and all fields already include standing gravity.
  Vector3 g=equilibria[u]*zeroWeight+equilibria[acrossField+u]*Abs(localDown.x)
   +equilibria[free.Count*3+u]*pitchWeight+equilibria[normalField+u]*Abs(localDown.z);
  float spread=Max(0,localDown.z);
  float freeEdge=SmoothStep(0,1,InverseLerp(.090f,.196f,-p.z));
  // Fit the deeper contour of this mesh to the flatter simulation reference.
  g.z*=1+.62f*spread*freeEdge;
  // Flatten the projecting part of the shape towards the chest wall, with
  // material displaced into the surrounding slopes by the volume constraint.
  float towardsBack=spread*w*freeEdge;
  g.z+=towardsBack*Clamp((-.105f-p.z)*.15f,0,.020f);
  g.y+=towardsBack*(p.y+.062f)*.14f;
  g.x+=Sign(p.x)*.008f*w*spread*freeEdge*SmoothStep(0,1,Abs(p.x)/.073f);
  g.x*=SmoothStep(.04f,1,Abs(p.x)/.040f);
  return g*massGain;
 }
 void PlaceSupport(){
  // Approach the underside gradually after rotation so the platform never
  // sweeps through the fixed waist during a transition into the prone pose.
  float blend=Ease(InverseLerp(.895f,.996f,-localDown.z));
  float limit=(tips[0].z+tips[1].z)*.5f;
  float worldY=pivot.y+limit-pivot.z+Lerp(-.099f,.038f,blend);
  planeNormal=transform.InverseTransformDirection(Vector3.up);
  plate.SetPositionAndRotation(new Vector3(0,worldY-.0035f,0),Quaternion.LookRotation(Vector3.up,Vector3.forward));
  planeCenter=plate.localPosition;
  rightAxis=plate.localRotation*Vector3.right;upAxis=plate.localRotation*Vector3.up;
  halfPlate=.268f;
  plate.localScale=new Vector3(2*halfPlate,2*halfPlate,.007f);
  plateLoad=Max(0,-Min(PlaneDistance(tips[0]),PlaneDistance(tips[1])));
  actualDepth=plateLoad;
 }
}
