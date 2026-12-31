import bpy, numpy as np, sys
from pathlib import Path
if not bpy.app.background: raise RuntimeError('Run in a new Blender background process')
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(Path(sys.argv[sys.argv.index('--') + 1]).resolve(strict=True)))
o=next(o for o in bpy.context.scene.objects if o.type=='MESH')
for k in o.data.shape_keys.key_blocks:
 if k.name in ('Breasts_LLL','Chest_L','Breasts_In'):k.value={'Breasts_LLL':.9,'Chest_L':.52,'Breasts_In':.32}[k.name]
bpy.context.view_layer.update()
e=o.evaluated_get(bpy.context.evaluated_depsgraph_get())
v=np.array([e.matrix_world@p.co for p in e.data.vertices])
print(v.min(0),v.max(0))
np.savez('Tools/siro.npz',v=v,f=[p.vertices[:] for p in e.data.polygons])
w=np.array([sum(g.weight for g in p.groups if o.vertex_groups[g.group].name.startswith("Breast")) for p in o.data.vertices])
u=np.array([sum(g.weight for g in p.groups if "Arm" in o.vertex_groups[g.group].name) for p in o.data.vertices])
np.savez("Tools/weights.npz",w=w,u=u)

variants={}
for label,keys in [('L',{'Breasts_L':1}),('LL',{'Breasts_LL':1}),('LLL',{'Breasts_LLL':1}),('inward',{'Breasts_LLL':.9,'Breasts_In':1}),('neutral',{'Breasts_LLL':.9})]:
 for k in o.data.shape_keys.key_blocks:
  if k.name!='Basis':k.value=.52 if k.name=='Chest_L' else keys.get(k.name,0)
 bpy.context.view_layer.update()
 e=o.evaluated_get(bpy.context.evaluated_depsgraph_get())
 v=variants[label]=np.array([e.matrix_world@p.co for p in e.data.vertices])
 print(label,v[v[:,1].argmin()])
np.savez('Tools/keys.npz',**variants)
