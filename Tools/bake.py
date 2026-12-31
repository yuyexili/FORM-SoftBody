from pathlib import Path
import json,sys,os
import numpy as np, trimesh as tr
from scipy.spatial import cKDTree
from scipy.spatial.transform import Rotation
from scipy.ndimage import gaussian_filter,maximum_filter
sys.path.insert(0, str(Path(os.getenv('NATUPY_DIR','Tools/NatuPy-main'))/'src'))
from natupy import SwayModel,drive_from_poses
out=Path('Tools/output')
out.mkdir(exist_ok=True)
src=Path(os.getenv('EVOLVED_DIR','Tools/evolved-bra-main'))/'web/data'
def read(p):return json.loads((src/(p+'.json')).read_text(encoding='utf8'))
flip=np.array([1,1,-1])
def crop(m,limits):
 for norm,off in limits:
  norm=np.array(norm,dtype=float)
  v,f=tr.intersections.slice_faces_plane(m.vertices,m.faces,norm,norm*off)[:2];m=tr.Trimesh(v,f)
 m.merge_vertices();m.remove_unreferenced_vertices()
 return m
def make(i):
 if i!=0: raise ValueError(i)
 d=np.load('Tools/siro.npz')
 v=(d['v'][:,[0,2,1]]-[0,.93,-.017])*1.52
 weights=np.load('Tools/weights.npz')
 x,y,z=v.T.copy();a=np.abs(x)
 w=weights['w'];u=weights['u']
 # Shift the mass down, holding the attachment at the chest wall.
 sag=w**.85
 v[:,1]=y-sag*(.066-.25*y)
 v[:,2]=z-sag*(.032-.14*y)+.017*np.exp(-((y+.134)/.102)**2)*(1-w)*np.clip(-z/.08,0,1)
 v[:,0]=x*(1+.083*sag)
 # Rotate upper arms around shoulder pivots and preserve the base mesh skinning falloff.
 c,sn=np.cos(1.16),np.sin(1.16)
 v[:,0]+=np.sign(x)*u*((a-.158)*(c-1)+(y-.137)*sn)
 v[:,1]+=u*((y-.137)*(c-1)-(a-.158)*sn)
 v[:,1]-=.016*np.clip((a-.035)/.097,0,1)*np.clip((y-.065)/.066,0,1)
 v[:,0]*=1-.132*np.clip((-y-.114)/.126,0,1)
 v[:,0]*=1+.092*np.clip((y-.16)/.044,0,1)
 v[:,2]-=.006*np.exp(-((y-.12)/.055)**2)*np.clip(-z/.05,0,1)
 # Cut the arms on the rest pose along full edge rings.

 sel=np.all((a[d['f']]<.325),axis=1)
 m=tr.Trimesh(v,d['f'][sel,::-1])
 m=crop(m,[([0,1,0],-.245),([0,-1,0],-.212)])
 # level the cut rings
 v=m.vertices.copy()
 k=(abs(v[:,0])>.168)&(v[:,1]<.048)&(v[:,2]>-.057)
 q=(abs(v[:,0])-.158)*c-(v[:,1]-.121)*sn
 e=np.clip((q-.122)/.019,0,1)*k*(.145-q)
 v[:,0]+=np.sign(v[:,0])*c*e;v[:,1]-=sn*e
 m.vertices=v
 m=max(m.split(only_watertight=False,repair=False),key=lambda a:len(a.faces))
 print(i,m.bounds,m.vertices[m.vertices[:,2].argmin()],m.faces.shape)
 v,f=tr.remesh.subdivide_loop(m.vertices,m.faces,iterations=1)
 return tr.Trimesh(v,f,process=False)
def save(file,*blocks):
 with (out/(file+'.bytes')).open('wb') as o:
  for b in blocks:
   a=np.asarray(b)
   assert np.isfinite(a).all()
   a.astype('<f4' if a.dtype.kind=='f' else '<i4').tofile(o)
chest=np.array(read('info')['chest'])
drives=drive_from_poses(chest[:,:3].tolist(),Rotation.from_quat(chest[:,3:]).as_matrix().tolist(),60/.72,loop=True)
def sway(side,kind):
 model=SwayModel(400,kind,adult=True,side=side)
 samples=[]
 for j in range(4*60):
  step=model.step(.72/60,drives[j%60])
  if j>=180:samples.append(np.array(list(step.values()))*flip)
 return np.array(list(model.rest.values()))*flip-model.rest['N3']*flip,np.array(samples)

if __name__=='__main__':
 m=make(0)
 np.savez('Tools/profile0.npz',v=m.vertices,f=m.faces)
