// Read-only fragment for Unity CLI eval_file. No asset writes or movement commands.
var sc=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
string root="Assets/Prototypes/TdPrototype/";
var issues=new System.Collections.Generic.List<string>();
if(sc.path!=root+"TdPrototype.unity")return "Open TdPrototype first";
var level=UnityEngine.GameObject.Find("Level");
if(!level || level.scene!=sc)return "Check active Level";
var ground=level.transform.Find("Ground");
if(!ground || !ground.GetComponent<UnityEngine.MeshCollider>())issues.Add("Ground MeshCollider");
if(!level.transform.Find("env-neutral-bridge"))issues.Add("env-neutral-bridge");
if(typeof(TdPrototypeBuilder).GetMethod("GroundRoad",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)==null)issues.Add("GroundRoad");
var shader=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Shader>(root+"StoneRoad/Sandstone.shader");
if(!shader || !shader.isSupported || UnityEditor.ShaderUtil.ShaderHasError(shader))issues.Add("Sandstone.shader");
int count=0,triangles=0,colliders=0;
foreach(UnityEngine.Transform child in level.transform){
 if(child.name!="Worn Pavers")continue;
 count++;
 var f=child.GetComponent<UnityEngine.MeshFilter>();
 var r=child.GetComponent<UnityEngine.MeshRenderer>();
 if(!f || !f.sharedMesh || UnityEditor.AssetDatabase.GetAssetPath(f.sharedMesh)!=root+"StoneRoad/Pavers.asset")issues.Add("Mesh binding");
 else triangles+=(int)f.sharedMesh.GetIndexCount(0)/3;
 if(!r || !r.enabled || !child.gameObject.activeInHierarchy || !r.sharedMaterial || r.sharedMaterial.shader!=shader)issues.Add("Renderer or shader");
 else {
  var m=r.sharedMaterial;
  if(UnityEditor.AssetDatabase.GetAssetPath(m)!=root+"StoneRoad/Sandstone.mat")issues.Add("Material binding");
  if(UnityEditor.AssetDatabase.GetAssetPath(m.GetTexture("_BaseMap"))!=root+"RiverArt/Ripples.asset")issues.Add("Ripples");
  if(UnityEditor.AssetDatabase.GetAssetPath(m.GetTexture("_Terrain"))!=root+"Generated/ground-baked.png")issues.Add("Terrain");
 }
 colliders+=child.GetComponentsInChildren<UnityEngine.Collider>(true).Length;
}
if(count!=1 || colliders!=0 || triangles==0)issues.Add("Check object count, colliders and geometry");
var paths=new System.Collections.Generic.List<string>();
if(UnityEditor.EditorApplication.isPlaying){
 var hero=UnityEngine.GameObject.Find("Swordsman");
 var move=hero?hero.GetComponent<HeroClickMove>():null;
 if(!move || !move.navigation)issues.Add("Navigation unavailable");
 else foreach(var target in new[]{new UnityEngine.Vector3(3,0,6),new UnityEngine.Vector3(7,0,16),new UnityEngine.Vector3(19,0,21)}){
  var path=new UnityEngine.AI.NavMeshPath();
  bool ok=move.navigation.TryFindPath(new UnityEngine.Vector3(-12,0,-14),target,path);
  paths.Add(target.ToString()+" "+path.status);
  if(!ok || path.status!=UnityEngine.AI.NavMeshPathStatus.PathComplete)issues.Add("Route "+target.ToString());
 }
}
return new{sc.isDirty,playing=UnityEditor.EditorApplication.isPlaying,count,triangles,colliders,issues,paths};
