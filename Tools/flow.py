from bake import *
from scipy.sparse import coo_matrix,diags
from scipy.sparse.linalg import spsolve
for i in [0]:
 a=np.load('Tools/profile%d.npz'%i)
 v=a['v'];m=tr.Trimesh(v,a['f'],process=False)
 e=m.edges_unique;p,q=e.T;d=v[q]-v[p];n=m.vertex_normals[p]+m.vertex_normals[q]
 n/=np.maximum(np.linalg.norm(n,axis=1,keepdims=True),1e-8)
 # Transport a front-facing tangent frame around the surface.
 x,y,z=n.T
 k=1/np.maximum(1-z,.08)
 target=np.c_[d[:,0]*(1-x*x*k)-d[:,1]*x*y*k+d[:,2]*x,
              d[:,1]*(1-y*y*k)-d[:,0]*x*y*k+d[:,2]*y]
 w=np.clip(-z+.32,.035,1)
 D=coo_matrix((np.tile([-1.,1.],len(e)),(np.repeat(np.arange(len(e)),2),e.ravel())),shape=(len(e),len(v))).tocsr()
 W=diags(w);H=D.T@W
 c=np.where(v[:,2]<-.028,.00065,.009)
 uv=spsolve(H@D+diags(c),H@target+c[:,None]*v[:,:2])
 save('Flow%d'%i,np.c_[uv,np.clip((.014-v[:,2])/.066,0,1)])
