"""Map the original FBX keys to the cropped Siroino mesh using its pre-subdivision topology."""
from bake import *
src=np.load('Tools/siro.npz')
keys=np.load('Tools/keys.npz')
wt=np.load('Tools/weights.npz')
def pose(raw,drop):
 v=(raw[:,[0,2,1]]-[0,.93,-.017])*1.52
 x,y,z=v.T.copy();a=abs(x);w,u=wt['w'],wt['u']
 sag=w**.85
 v[:,1]=y-sag*(drop-.25*y)
 v[:,2]=z-sag*(.032-.14*y)+.017*np.exp(-((y+.134)/.102)**2)*(1-w)*np.clip(-z/.08,0,1)
 v[:,0]=x*(1+.083*sag)
 c,sn=np.cos(1.16),np.sin(1.16)
 v[:,0]+=np.sign(x)*u*((a-.158)*(c-1)+(y-.137)*sn)
 v[:,1]+=u*((y-.137)*(c-1)-(a-.158)*sn)
 v[:,1]-=.016*np.clip((a-.035)/.097,0,1)*np.clip((y-.065)/.066,0,1)
 v[:,0]*=1-.132*np.clip((-y-.114)/.126,0,1)
 v[:,0]*=1+.092*np.clip((y-.16)/.044,0,1)
 v[:,2]-=.006*np.exp(-((y-.12)/.055)**2)*np.clip(-z/.05,0,1)
 return v
base=pose(src['v'],.066)
# Only use the Siroino branch, preserving the order of the saved mesh.
sub=tr.remesh.subdivide_loop
def capture(vertices,faces,**kwargs):
 global coarse,tri
 coarse=vertices.copy();tri=faces.copy()
 return sub(vertices,faces,**kwargs)
tr.remesh.subdivide_loop=capture
m=make(0)
ref=np.load('Tools/profile0.npz')['v']
assert np.max(abs(ref-m.vertices))<1e-6
dist,idx=cKDTree(base).query(coarse)
def mapped(v):
 shift=v[idx]-base[idx];shift[dist>.0001]=0
 return sub(coarse+shift,tri,iterations=1)[0]-ref
in_delta=keys['inward']-keys['neutral']
small=mapped(pose(keys['L']+.32*in_delta,.018))
middle=mapped(pose(keys['LL']+.32*in_delta,.04))
large=mapped(pose(keys['LLL']+.32*in_delta,.064))
inward=mapped(pose(keys['inward'],.066))-mapped(pose(keys['neutral'],.066))
sag=mapped(pose(src['v'],.086))
for d in [small,middle,large,inward,sag]:
 print('range',d.min(0),d.max(0))
save('SiroShapes',small,middle,large,inward,sag)
