import sys,os
sys.path.insert(0,os.getenv('EVOLVED_DIR','Tools/evolved-bra-main'))
import warp as wp
wp.config.kernel_cache_dir=os.path.join(os.environ.get('TEMP','Tools'),'StudioWarp','cache')
import numpy as np, model as M, run as R, multi,solver
print('GPU',solver.DEV,wp.__version__)
assert solver.DEV!='cpu'
M.set_size('l');M.set_side(multi.body_of('11')[0]);b=M.Body()
X=R.reference(b,log=print)
s=R.bare(b,X)
P=R.settle(s,R.G,.5)
print('stand',P[b.tip])
@wp.kernel
def apply(f:wp.array(dtype=wp.vec3),load:wp.array(dtype=wp.vec3),off:int):
 i=wp.tid()
 f[i+off]=f[i+off]+load[i]
load=wp.zeros(len(P)-b.off,dtype=wp.vec3,device=solver.DEV)
orig=s.forces
def forces():
 orig()
 wp.launch(apply,dim=len(load),inputs=[s.f,load,b.off],device=solver.DEV)
s.forces=forces;s.graphs={};s.set(alpha=19.)
def solve(F):
 s.x.assign(P.astype('f'));s.v.zero_();load.assign(F.astype('f'))
 s.run(4200)
 return s.pos()[b.off:]
skin=P[b.off:];base=solve(skin*0)
A=[];D=[]
for t in P[b.tip]:
 for x,y in [(0,0),(-.05,0),(.05,0),(0,.055),(0,-.045)]:
  c=skin[np.argmin(((skin-t-[x,y,0])**2*[1,1,.13]).sum(1))]
  w=np.exp(-((skin-c)**2).sum(1)/(.035**2))
  for j in [2,1,0]:
   F=w[:,None]/w.sum()*np.eye(3)[j]*(-2.8)
   d=solve(F)-base
   print(c,j,np.max(np.linalg.norm(d,axis=1)))
   A.append(c);D.append(d)
  np.savez('Tools/warp_modes.npz',A=A,D=D,P=skin)
