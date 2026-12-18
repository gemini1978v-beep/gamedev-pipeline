var root=UnityEngine.GameObject.Find("Level/Short Grass");
if(!root)return "Short Grass missing";
int tris=0,invalid=0;
foreach(var mf in root.GetComponentsInChildren<UnityEngine.MeshFilter>(true)){
 var r=mf.GetComponent<UnityEngine.MeshRenderer>();
 if(!r||!r.enabled||!r.sharedMaterial||UnityEditor.ShaderUtil.ShaderHasError(r.sharedMaterial.shader)||!mf.sharedMesh){invalid++;continue;}
 tris+=(int)mf.sharedMesh.GetIndexCount(0)/3;
}
var count=root.transform.childCount;
var blockers=root.GetComponentsInChildren<UnityEngine.Collider>(true).Length;
return new{count,tris,invalid,blockers};
