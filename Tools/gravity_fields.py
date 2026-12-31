"""Bake bare equilibrium shapes for different gravity directions using Yu-muimi/evolved-bra."""
from pathlib import Path
import sys, os
root=Path(__file__).resolve().parents[1]
sys.path.insert(0,os.getenv('EVOLVED_DIR',str(root/'Tools/evolved-bra-main')))
import numpy as np
from scipy.spatial import cKDTree
import warp as wp
wp.config.kernel_cache_dir=os.path.join(os.environ.get('TEMP','Tools'),'StudioWarp','cache')
import model as M, run as R, multi, solver
if solver.DEV=='cpu':
    raise RuntimeError("Use a Warp CUDA environment for this bake")
M.set_size('l')
M.set_side(multi.body_of('11')[0])
b=M.Body()
s=R.bare(b,R.reference(b))
P=R.settle(s,R.G,.5)
print('stand',P[b.tip])
flip=np.array([1,1,-1])
# Torso asset is in left-handed Unity coordinates with forward in negative Z.
data=root/'Tools/output'
with (data/'Torso.bytes').open('rb') as f:
    n,nf,k=np.fromfile(f,'<i4',3)
    verts=np.fromfile(f,'<f4',n*3).reshape(n,3)
    f.seek(nf*4,1)
    ids=np.fromfile(f,'<i4',k)
    weight=np.fromfile(f,'<f4',k)
    tips=np.fromfile(f,'<f4',6).reshape(2,3)
mapped=verts[ids].astype(float)
mapped[:,0]*=1.28
mapped[:,1]-=.018+tips[:,1].mean()
mapped[:,2]+=-.157-tips[:,2].mean()
dist,idx=cKDTree(P[b.off:]*flip).query(mapped,k=10)
w=1/(.00008+dist**2)**1.5
w/=w.sum(1,keepdims=True)
probes=[np.linalg.norm(verts[ids]-t,axis=1).argmin() for t in tips]
# Relative to standing, not relative to an unloaded, idealized rest pose.
directions=[[0,0,0],[1,0,0],[-1,0,0],[0,1,0],[0,0,1],[0,0,-1]]
out=[]
for g in directions:
    s.x.assign(P.astype('f'));s.v.zero_()
    new=R.settle(s,np.array(g)*flip*9.81,.50)
    d=(new[b.off:]-P[b.off:])*flip
    d[:,0]/=1.28
    field=np.einsum('ijk,ij->ik',d[idx],w)*weight[:,None]
    print(g,'tips mm',(field[probes]*1000).round(1),'peak mm',np.linalg.norm(field,axis=1).max()*1000,flush=True)
    out.append(field)
out=np.asarray(out,dtype='<f4')
assert np.isfinite(out).all() and np.max(abs(out))<.18
out.tofile(data/'GravityFields.bytes')
