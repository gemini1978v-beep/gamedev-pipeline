if(UnityEditor.EditorApplication.isPlaying)return "Edit Mode";
var routes=new[]{new[]{7f,20f,4f,22.6f,1.55f,24f,1.05f,26.5f,-1f,29.6f,-7f,31f,-13f,30f,-19f,32f,-24f,35f},new[]{24f,21f,25.6f,18f,28.6f,16.4f,29.05f,13.1f,30f,9f,32f,6f,37f,4f}};
var level=UnityEngine.GameObject.Find("Level").transform;
var dir="Assets/Prototypes/TdPrototype/StoneRoad/Verge";
if(!UnityEditor.AssetDatabase.IsValidFolder(dir))UnityEditor.AssetDatabase.CreateFolder("Assets/Prototypes/TdPrototype/StoneRoad","Verge");
var log=level.Find("Roadside Details/FallenTrunk");
UnityEditor.Undo.RecordObject(log,"Place log by fork");log.position=new UnityEngine.Vector3(2.85f,0,20.7f);
int changes=0;
foreach(var layer in new[]{"Wildflowers","Short Grass","Ground Cover"})
foreach(var f in level.Find(layer).GetComponentsInChildren<UnityEngine.MeshFilter>()){
 var m=f.sharedMesh;
 if(UnityEditor.AssetDatabase.GetAssetPath(m).StartsWith(dir)||m.subMeshCount!=1)continue;
 var vs=m.vertices;bool changed=false;
 var end=new int[vs.Length];var tris=m.triangles;
 for(int t=0;t<tris.Length;t+=3){
  int lo=System.Math.Min(tris[t],System.Math.Min(tris[t+1],tris[t+2]));
  end[lo]=System.Math.Max(end[lo],System.Math.Max(tris[t],System.Math.Max(tris[t+1],tris[t+2])));
 }
 for(int i=0,j;i<vs.Length;i=j){
  var mid=vs[i];j=i+1;
  float size=layer=="Wildflowers"?1.42f:.76f;
  for(int last=end[i];j<vs.Length&&(j<=last||(vs[j]-vs[i]).sqrMagnitude<size*size);j++){mid+=vs[j];last=System.Math.Max(last,end[j]);}
  mid=f.transform.TransformPoint(mid/(j-i));mid.y=0;
  if(mid.z<1||mid.x< -28)continue;
  var offset=UnityEngine.Vector3.one*999;
  foreach(var path in routes)for(int k=2;k<path.Length;k+=2){
   var a=new UnityEngine.Vector3(path[k-2],0,path[k-1]);var d=new UnityEngine.Vector3(path[k],0,path[k+1])-a;
   var delta=mid-a-d*UnityEngine.Mathf.Clamp01(UnityEngine.Vector3.Dot(mid-a,d)/d.sqrMagnitude);
   if(delta.sqrMagnitude<offset.sqrMagnitude)offset=delta;
  }
  float radius=layer=="Wildflowers"?1.85f:1.37f;
  if(offset.magnitude>radius)continue;
  var shift=f.transform.InverseTransformVector(offset.normalized*(radius+.18f+.37f*UnityEngine.Mathf.Abs(UnityEngine.Mathf.Sin(mid.z*9))-offset.magnitude));
  for(int k=i;k<j;k++)vs[k]+=shift;
  changed=true;changes++;
 }
 if(!changed)continue;
 var pathName=dir+"/"+f.name+".asset";
 var clone=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Mesh>(pathName);
 if(!clone){clone=UnityEngine.Object.Instantiate(m);UnityEditor.AssetDatabase.CreateAsset(clone,pathName);}
 clone.vertices=vs;clone.RecalculateBounds();UnityEditor.EditorUtility.SetDirty(clone);UnityEditor.AssetDatabase.SaveAssetIfDirty(clone);
 UnityEditor.Undo.RecordObject(f,"Move plants to verge");f.sharedMesh=clone;
}
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(level.gameObject.scene);return changes;
