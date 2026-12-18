"""Run on a background copy of Evil_Studio.blend. Uses v4 mesh island indices."""
import bpy
import numpy as np
a=bpy.data.objects['Tiefling_Armature']
p=a.pose.bones
s=bpy.context.scene
a.animation_data.action=bpy.data.actions['Tiefling_Walk']
b=bpy.data.objects['Tiefling_Body']
m=b.data
V=m.vertices
adj=[[] for v in V]
for e in m.edges:
 i,j=e.vertices
 adj[i].append(j);adj[j].append(i)
seen=set();parts=[]
for i in range(len(V)):
 if i in seen:continue
 part=[i];seen.add(i)
 for j in part:
  for k in adj[j]:
   if k not in seen:seen.add(k);part.append(k)
 parts.append(part)
parts.sort(key=len,reverse=True)

assert len(m.edges)==58593 and s.render.fps==24
import numpy as np
edges=np.array([e.vertices[:] for e in m.edges])
xyz=np.empty(len(V)*3,dtype=np.float32)
def coords(mesh):
 mesh.vertices.foreach_get('co',xyz)
 return xyz.reshape(-1,3).copy()
def lens(x):return np.linalg.norm(x[edges[:,0]]-x[edges[:,1]],axis=1)
rest=coords(m); L=lens(rest)
idx=np.zeros(len(V),int)
for j,t in enumerate(parts):idx[t]=j
I=idx[edges[:,0]]

sw=bpy.data.objects['Tiefling_Sword'];sh=bpy.data.objects['Tiefling_Shield']
def points(o):return np.array([v.co[:] for v in o.data.vertices])
sword=points(sw);shield=points(sh)
def world(o,verts):
 M=np.array(o.matrix_world)
 return verts@M[:3,:3].T+M[:3,3]
def body():return coords(b.evaluated_get(bpy.context.evaluated_depsgraph_get()).data)
def B(n):return p['mixamorig:'+n]
def mm(v):return np.round(np.array(v)*1000).astype(int)
from mathutils.bvhtree import BVHTree
def tree(v,fac):return BVHTree.FromPolygons(v.tolist(),fac)
def faces(ob):return [t.vertices[:] for t in ob.data.polygons]
allfaces=faces(b)
def partfaces(j):return [t for t in allfaces if idx[t[0]]==j]
pf=partfaces(10);lf=partfaces(2);rf=partfaces(4)
sf=faces(sh);wf=faces(sw)
def check(clip):
 a.animation_data.action=clip
 floor=[];coll=[];slip=[];rat=[];D=[];hand=[];delta=[]
 for f in range(1,int(clip.frame_range[1])+1):
  s.frame_set(f);v=body();w=world(sw,sword);h1=world(sh,shield)
  if f==1:first=v.copy()
  floor.append([v[t,2].min()*1000 for t in (parts[2],parts[4])])
  if tree(h1,sf).overlap(tree(v,pf)):coll.append(('sh',f))
  if tree(v,lf).overlap(tree(v,rf)):coll.append(('boots',f))
  if f>1 and 'Walk' in clip.name:
   for j in [2,4]:
    i=parts[j][np.argmin(v[parts[j],2]+old[parts[j],2])]
    if v[parts[j],2].min()<.005 and old[parts[j],2].min()<.005:
     delta.append((v[i]-old[i])[:2]*1000)
     slip.append((np.linalg.norm(delta[-1]-[0,60]),f,j))
  old=v;rat.append(lens(v)/L)
  hand.append(np.array((B('RightHand').matrix.inverted()@p['Weapon_R'].matrix).translation))
 R=np.array(rat)
 print(clip.name,'floor',np.round(np.min(floor,0),3),'coll',coll[:10],len(coll),'seam',np.max(np.abs(first-v))*1000)
 assert not coll and max(slip)[0]<.05 and np.max(np.abs(first-v))<.00001
 assert np.max(abs(R[:,np.isin(I,[2,4])]-1))<.001
 if slip:print('slip',max(slip),'velocity',np.round(np.median(delta,0),1),'grip',np.max(np.abs(np.array(hand)-hand[0]))*1000)
 print('zones low/high',[(int(j),round(float(R[:,I==j].min()),3),round(float(R[:,I==j].max()),3)) for j in [0,1,2,4,14]],'over',sum(R.max(0)>1.6),'under',sum(R.min(0)<.55))
 if 'Walk' in clip.name:
  for i in R.max(0).argsort()[-4:]:print('peak',mm(rest[edges[i,0]]),R[:,i].argmax()+1,round(float(R[:,i].max()),2))
  print('clearance',np.round(floor[:16]).T)

check(a.animation_data.action)
rr=[];md=[];hand=[]
for f in range(1,33):
 for ss in np.arange(0,1,.125):
  s.frame_set(f,subframe=ss);v=body()
  md.append(min(v[parts[2]+parts[4],2])*1000)
  hand.append(np.array((B('RightHand').matrix.inverted()@p['Weapon_R'].matrix).translation))
  rr.append(lens(v)/L)
R=np.array(rr)
print('minZ',min(md),'maxZ',max(md),'grip slip',1000*np.linalg.norm(np.array(hand)-hand[0],axis=1).max())

print('stretch',R.min(),R.max())
sash_group=b.vertex_groups['Sash_Fall'].index
sash={v.index for v in V if any(g.group==sash_group and g.weight>.001 for g in v.groups)}
cloth=[face for face in allfaces if any(i in sash for i in face)]
trousers=[face for face in allfaces if idx[face[0]]==1]
assert cloth and trousers
last={};drift=[]
for k in range(257):
 s.frame_set(1+k//8,subframe=(k%8)/8);v=body()
 points=v.tolist()
 hits=BVHTree.FromPolygons(points,cloth).overlap(BVHTree.FromPolygons(points,trousers))
 assert not hits, ('Sash_Fall / trousers',1+k/8,len(hits))
 for j in [2,4]:
  t=parts[j];cur=v[t].copy()
  if j in last and max(cur[:,2].min(),last[j][:,2].min())<.0006:
   i=(cur[:,2]+last[j][:,2]).argmin()
   drift.append(np.linalg.norm((cur[i,:2]-last[j][i,:2])*1000-[0,60/8]))
  last[j]=cur
print('substep drift mm',max(drift))
assert 0<=min(md)<=max(md)<.6 and max(drift)<.2
assert R.min()>.55 and R.max()<1.6
print('Walk QA passed')
