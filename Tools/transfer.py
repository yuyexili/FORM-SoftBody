from bake import *
def encode(i):
 a=np.load('Tools/profile%d.npz'%i);v=a['v']
 srcm=np.load('Tools/warp_modes.npz');P=srcm['P']*flip
 fields=srcm['D']*flip;centers=srcm['A'][::3]*flip
 assert len(fields)==30
 fields=fields/np.linalg.norm(fields,axis=2).max(axis=1)[:,None,None]
 fields[1::3]*=-1;fields[2::3]*=-1
 s=np.sign(v[:,0]);tips=np.array([min(v[(s==sg)&(abs(v[:,1])<.105)],key=lambda r:r[2]) for sg in [-1,1]])
 delta=v-tips[(s>0).astype(int)]
 fade=np.clip((.177-np.linalg.norm(delta*[1,1,.94],axis=1))/.068,0,1)*np.clip((-v[:,2]-.021)/.065,0,1)
 fade*=np.clip((.17-abs(v[:,0]))/.049,0,1)
 fade*=fade*(3-2*fade)
 ids=np.where(fade>.0001)[0];masked=fade[ids,None]
 proj=v[ids].copy();proj[:,0]*=1.28;proj[:,1]-=.018+tips[:,1].mean();proj[:,2]+=(-.157-tips[:,2].mean())
 d,k=cKDTree(P).query(proj,k=6)
 w=1/(.00005+d*d);w/=w.sum(1,keepdims=True)
 modes=np.einsum('mnkd,nk->mnd',fields[:,k],w)*masked
 centers[:,0]/=1.28;centers[:,1]+=.018+tips[:,1].mean();centers[:,2]-=(-.157-tips[:,2].mean())
 u=np.zeros((60,len(ids),3))
 for sg,side in [(-1,'R'),(1,'L')]:
  subset=s[ids]==sg
  points,disp=sway(side,'none')
  distances=np.linalg.norm(delta[ids[subset],None,:]-points[None,:,:],axis=2)
  w=np.exp(-.5*(distances/.025)**2)
  w/=w.sum(1,keepdims=True)
  u[:,subset]=np.einsum('fkc,nk->fnc',disp,w)
 # Quantize before applying the abdominal mask to match the runtime asset.
 vertices=v.astype('<f4')
 weights=masked[:,0].astype('<f4')
 motion=(u*masked).astype('<f4')
 x,y,z=vertices[ids].T
 def smooth(x):
  x=np.clip(x,0,1)
  return x*x*(3-2*x)
 mask=1-smooth((-.042-y)/.061)*(1-smooth((-.105-z)/.029))
 keep=mask*weights>.0001
 assert not ((y[keep]<-.104)&(z[keep]>=-.105)).any()
 save('Torso',[len(v),a['f'].size,keep.sum()],vertices,a['f'],ids[keep],(weights*mask)[keep],
      tips,centers,modes.astype('<f4')[:,keep]*mask[keep,None],motion[:,keep]*mask[keep,None])
if __name__=='__main__':
 encode(0)
