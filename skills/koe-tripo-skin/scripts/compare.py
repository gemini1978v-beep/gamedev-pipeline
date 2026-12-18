import bpy
from mathutils import Vector
from pathlib import Path
import tempfile
path=str(Path(__file__).resolve().parents[4]/"Models"/"Goblin")+"/"
output=tempfile.mkdtemp(prefix="koe-goblin-")+"/"
print("OUTPUT",output,flush=True)
bpy.ops.wm.open_mainfile(filepath=path+'Originals.blend')
import bpy,bmesh
a=bpy.data.objects['tripo_node_07af8619']
b=bpy.data.objects['tripo_node_d100d63b']
assert len(b.data.materials)==1 and len(b.data.vertices)==28296
assert len(a.data.vertices)==len(b.data.vertices)
assert all((v.co-w.co).length<1e-6 for v,w in zip(a.data.vertices,b.data.vertices))
assert len(a.data.loops)==len(b.data.loops)
assert all((v.uv-w.uv).length<1e-6 for v,w in zip(a.data.uv_layers.active.data,b.data.uv_layers.active.data))
o=b.copy()
o.data=b.data.copy()
o.name='Goblin_Matte'
o.data.name='Goblin_Matte_Mesh'
bpy.context.scene.collection.objects.link(o)
m=b.active_material.copy()
m.name='Goblin_Skin_Matte'
o.data.materials.append(m)
bm=bmesh.new()
bm.from_mesh(o.data)
start=max(bm.verts,key=lambda v:v.co.z)
seen={start}
todo=[start]
while todo:
 v=todo.pop()
 for edge in v.link_edges:
  q=edge.other_vert(v)
  if q not in seen:
   seen.add(q)
   todo.append(q)
print('skin',len(seen))
assert len(seen)==16224
for v in seen:
 for f in v.link_faces:f.material_index=1
bm.to_mesh(o.data)
bm.free()
nt=m.node_tree
bs=next(n for n in nt.nodes if n.type=='BSDF_PRINCIPLED')
for key,val in [('Metallic',0.0),('Roughness',0.58),('Specular IOR Level',0.32)]:
 sock=bs.inputs[key]
 for link in list(sock.links):nt.links.remove(link)
 sock.default_value=val
for n in nt.nodes:
 if n.type=='NORMAL_MAP':n.inputs['Strength'].default_value=.52
o.hide_set(False)
o.hide_viewport=False
o.hide_render=False

sc=bpy.context.scene
sword=bpy.data.objects['rusty sword 3d model']
sword.hide_render=True;sword.hide_set(True)
a.hide_render=True;b.hide_render=True;a.hide_set(True);b.hide_set(True)
bpy.ops.object.select_all(action='DESELECT');o.select_set(True);bpy.context.view_layer.objects.active=o
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=output+'Goblin_Matte.blend',compress=True)

bpy.ops.wm.open_mainfile(filepath=output+'Goblin_Matte.blend')
a,b,o=[bpy.data.objects[n] for n in ['tripo_node_07af8619','tripo_node_d100d63b','Goblin_Matte']]
print([(g.name,g.hide_get(),g.hide_render) for g in [a,b,o]])
print([(n.image.name,bool(n.image.packed_file)) for m in o.data.materials for n in m.node_tree.nodes if n.type=='TEX_IMAGE'])
sc=bpy.context.scene
sc.render.engine='CYCLES';sc.cycles.samples=5;sc.cycles.use_denoising=True;sc.cycles.max_bounces=2
sc.world=bpy.data.worlds.new('Studio');sc.world.color=(.18,.18,.18)
def aim(obj,p,target):
 sc.collection.objects.link(obj);obj.location=p;obj.rotation_euler=(Vector(target)-Vector(p)).to_track_quat('-Z','Y').to_euler()
for p,power,size in [((-1.4,-2,2.5),3.45,.36),((1.5,-1,.9),.83,.66),((1,1,2),1.8,.36)]:
 l=bpy.data.lights.new('Soft','SUN');l.energy=power;l.angle=size
 aim(bpy.data.objects.new('Panel',l),p,(0,0,.65))
c=bpy.data.cameras.new('QA');c.type='ORTHO';c.ortho_scale=3.1
sc.camera=bpy.data.objects.new('QA',c);aim(sc.camera,(0,-4,.65),(0,0,.5))
sc.render.resolution_x=1350;sc.render.resolution_y=465;sc.render.resolution_percentage=100
for i,g in enumerate([a,b,o]):
 g.hide_set(False);g.hide_render=False;g.location.x=(i-1)*1.024
 # Crop the outer arms to compare the torsos.
sc.render.filepath=output+'Full.png';bpy.ops.render.render(write_still=True)

