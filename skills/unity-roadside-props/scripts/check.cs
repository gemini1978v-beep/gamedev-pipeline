var go=UnityEngine.GameObject.Find("Level/Roadside Details");
if(!go)return "Missing Roadside Details";
var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static;
var type=typeof(TdPrototypeBuilder);
var road=(UnityEngine.Vector2[])type.GetMethod("GroundRoad",flags).Invoke(null,null);
var distance=(System.Func<UnityEngine.Vector2,UnityEngine.Vector2[],float>)type.GetMethod("DistToPolyline",flags).CreateDelegate(typeof(System.Func<UnityEngine.Vector2,UnityEngine.Vector2[],float>));
int tris=0,invalid=0;float min=100;
foreach(var f in go.GetComponentsInChildren<UnityEngine.MeshFilter>(true)){
 var r=f.GetComponent<UnityEngine.MeshRenderer>();
 if(!f.sharedMesh||!r||!r.sharedMaterial||UnityEditor.ShaderUtil.ShaderHasError(r.sharedMaterial.shader)){invalid++;continue;}
 tris+=(int)f.sharedMesh.GetIndexCount(0)/3;
 foreach(var v in f.sharedMesh.vertices){var p=f.transform.TransformPoint(v);min=UnityEngine.Mathf.Min(min,distance(new UnityEngine.Vector2(p.x,p.z),road));}
}
int count=go.transform.childCount;
int cols=go.GetComponentsInChildren<UnityEngine.Collider>(true).Length;
return new{count,cols,invalid,tris,min};
