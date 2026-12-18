// Unity CLI eval_file. Read-only inspection in Edit Mode.
var sc=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(sc.path!="Assets/Prototypes/TdPrototype/TdPrototype.unity")return "Open TdPrototype";
var level=UnityEngine.GameObject.Find("Level");
if(!level)return "Missing Level";
var issues=new System.Collections.Generic.List<string>();
foreach(var n in new[]{"Battlefield","Side Trails","Worn Pavers","Forest","res-mine-1","res-mine-2","res-mine-3","res-gold-mine","res-stone-quarry"})
 if(!level.transform.Find(n))issues.Add("Missing "+n);
var group=level.transform.Find("Battlefield");
if(!group)return string.Join(", ",issues);
var keys=new[]{"Outpost/Forge","Outpost/Watchtower","Nature/MossRock","Supplies/Logs","Nature/Boulders","Supplies/Hay","Markers/NeutralFlag","Markers/EvilFlag","Markers/RuneCircle","Supplies/Chest","Mining/OreCart","Nature/Spire","Nature/MossCliff","Supplies/Handcart","Mining/Warning","Nature/Pine"};
foreach(var key in keys){
 var t=group.Find(key);
 if(!t){issues.Add("Missing "+key);continue;}
 var f=t.GetComponent<UnityEngine.MeshFilter>();
 var r=t.GetComponent<UnityEngine.MeshRenderer>();
 if(!f||!f.sharedMesh||!r||!r.enabled||!r.sharedMaterial||!r.sharedMaterial.mainTexture||!r.sharedMaterial.shader.isSupported)issues.Add("Visual "+key);
 if((bool)t.GetComponent<UnityEngine.Collider>()==key.EndsWith("/RuneCircle"))issues.Add("Collider "+key);
}
UnityEngine.Physics.SyncTransforms();
var boxes=group.GetComponentsInChildren<UnityEngine.BoxCollider>();
foreach(var box in boxes){
 var t=box.transform;
 foreach(var hit in UnityEngine.Physics.OverlapBox(t.TransformPoint(box.center),UnityEngine.Vector3.Scale(box.size*.5f,t.lossyScale),t.rotation))
  if(hit!=box&&hit.name!="Ground")issues.Add(t.name+" intersects "+hit.name);
}
var trails=level.transform.Find("Side Trails");
if(trails&&trails.GetComponentsInChildren<UnityEngine.Collider>().Length!=0)issues.Add("Trail collider");
int trees=0;
var forest=level.transform.Find("Forest");
if(forest)foreach(var r in forest.GetComponentsInChildren<UnityEngine.MeshRenderer>())
 if(r.sharedMaterial&&r.sharedMaterial.name.StartsWith("Wild-"))trees++;
return new{sc.isDirty,playing=UnityEditor.EditorApplication.isPlaying,trees,objects=group.GetComponentsInChildren<UnityEngine.MeshFilter>().Length,boxes=boxes.Length,issues};
