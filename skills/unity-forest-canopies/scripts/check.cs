var forest=UnityEngine.GameObject.Find("Level/Forest");var summary="";
foreach(bool birch in new[]{true,false}){
 string kind=birch?"birch":"oak";
 var model=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/Models/Nature/env-neutral-"+kind+"/env-neutral-"+kind+".fbx");
 var src=model.GetComponentInChildren<UnityEngine.MeshFilter>().sharedMesh;
 UnityEngine.Vector3[] v,n;UnityEngine.Vector2[] uv;int[] tri;
 using(var data=UnityEditor.MeshUtility.AcquireReadOnlyMeshData(src)){
  var m=data[0];
  using(var a=new Unity.Collections.NativeArray<UnityEngine.Vector3>(m.vertexCount,Unity.Collections.Allocator.Temp)){
   m.GetVertices(a);v=a.ToArray();m.GetNormals(a);n=a.ToArray();
  }
  using(var a=new Unity.Collections.NativeArray<UnityEngine.Vector2>(m.vertexCount,Unity.Collections.Allocator.Temp)){
   m.GetUVs(0,a);uv=a.ToArray();
  }
  using(var a=new Unity.Collections.NativeArray<int>(m.GetSubMesh(0).indexCount,Unity.Collections.Allocator.Temp)){
   m.GetIndices(a,0);tri=a.ToArray();
  }
 }
for(int j=0;j<3;j++){
var m=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Mesh>("Assets/Prototypes/TdPrototype/ForestPaint/Crowns/"+kind+j+".asset");if(!m || m.vertexCount!=v.Length){summary+=kind+j+" missing or mismatched\n";continue;}
var a=m.vertices;
int flip=0,str=0,baseMoved=0;float dist=0;
for(int i=0;i<tri.Length;i+=3){
 int x=tri[i],y=tri[i+1],z=tri[i+2];var before=UnityEngine.Vector3.Cross(v[y]-v[x],v[z]-v[x]);var after=UnityEngine.Vector3.Cross(a[y]-a[x],a[z]-a[x]);
 if(UnityEngine.Vector3.Dot(before,after)<0)flip++;
 if(after.magnitude>before.magnitude*2.5f)str++;
}
for(int i=0;i<v.Length;i++){if(v[i].z<.28f&&v[i]!=a[i])baseMoved++;dist=UnityEngine.Mathf.Max(dist,(a[i]-v[i]).magnitude);}
summary+=kind+j+" flip "+flip+" stretched "+str+" base "+baseMoved+" max "+dist+" height "+m.bounds.size.z+"\n";
}}
if(forest){
 var assigned=new System.Collections.Generic.Dictionary<string,int>();
 foreach(var f in forest.GetComponentsInChildren<UnityEngine.MeshFilter>()){
  if(!UnityEditor.AssetDatabase.GetAssetPath(f.sharedMesh).Contains("/ForestPaint/Crowns/"))continue;
  string key=f.sharedMesh.name;if(!assigned.ContainsKey(key))assigned[key]=0;assigned[key]++;
 }
 foreach(var it in assigned)summary+=it.Key+"="+it.Value+" ";
}
return summary;
