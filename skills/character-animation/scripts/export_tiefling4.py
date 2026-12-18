"""Blender background only. Export to a fresh staging folder, without saving the scene."""
import bpy
from pathlib import Path
import sys
if not bpy.app.background:
    raise RuntimeError("Run on a background copy")
dest = Path(sys.argv[sys.argv.index('--') + 1]).resolve()
dest.mkdir(parents=True, exist_ok=False)
s=bpy.context.scene
a=bpy.data.objects['Tiefling_Armature']
ad=a.animation_data
ad.action=None
for t in list(ad.nla_tracks):
 if t.name=='CLIP_Hit':ad.nla_tracks.remove(t);continue
 t.mute=False
 t.strips[0].name={'CLIP_Idle':'Idle','CLIP_Walk':'Walk','CLIP_Death':'Death','CLIP_Slash_v4_Step':'Attack'}[t.name]
 t.strips[0].extrapolation='NOTHING'
bpy.ops.object.select_all(action='DESELECT')
for o in [a]+list(a.children_recursive):o.select_set(True)
bpy.context.view_layer.objects.active=a
print(bpy.ops.export_scene.fbx(filepath=str(dest / 'Tiefling_v4.fbx'),use_selection=True,object_types={'ARMATURE','MESH'},apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',bake_space_transform=False,add_leaf_bones=False,use_armature_deform_only=False,use_triangles=True,bake_anim=True,bake_anim_use_all_bones=True,bake_anim_use_nla_strips=True,bake_anim_use_all_actions=False,bake_anim_force_startend_keying=True,bake_anim_step=.25,bake_anim_simplify_factor=0,path_mode='COPY',embed_textures=True))
import numpy as np
from pathlib import Path

for mat,label in [('Mat_Tiefling_PBR','Body'),('Mat_Tiefling_Sword_PBR','Sword'),('tripo_mat_ae3535aa','Shield')]:
 maps={e.to_socket.name:n.image for n in bpy.data.materials[mat].node_tree.nodes if n.type=='TEX_IMAGE' for e in n.outputs[0].links}
 for field,suffix in [('Base Color','Color'),('Color','Normal')]:
  im=maps[field]
  buf=im.packed_file.data
  print(label,field,len(buf),buf[:4])
  (dest/(label+suffix+('.jpg' if buf[:2]==bytes([255,216]) else '.png'))).write_bytes(buf)
 pix=np.ones((2048,2048,4),dtype=np.float32)
 for field,ch in [('Metallic',0),('Roughness',3)]:
  im=maps[field];v=np.empty(4096*4096*4,dtype=np.float32);im.pixels.foreach_get(v)
  reduced=v.reshape(2048,2,2048,2,4)[:,:,:,:,0].mean(axis=(1,3))
  pix[:,:,ch]=reduced if ch==0 else 1-reduced
  del v
 im=bpy.data.images.new(label+'Mask',2048,2048,alpha=True)
 im.colorspace_settings.name='Non-Color';im.alpha_mode='CHANNEL_PACKED'
 im.pixels.foreach_set(pix.ravel());im.filepath_raw=str(dest/(label+'Mask.png'));im.file_format='PNG';im.save()
