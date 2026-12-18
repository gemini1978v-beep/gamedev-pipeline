var forest=UnityEngine.GameObject.Find("Level/Forest");var summary="";if(!forest||UnityEditor.EditorApplication.isPlaying||!forest.scene.path.EndsWith("/TdPrototype.unity"))return "wrong mode";if(!UnityEditor.AssetDatabase.IsValidFolder("Assets/Prototypes/TdPrototype/ForestPaint/Crowns"))UnityEditor.AssetDatabase.CreateFolder("Assets/Prototypes/TdPrototype/ForestPaint","Crowns");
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
 int[] parent=new int[v.Length];
 int Find(int i){while(parent[i]!=i)i=parent[i];return i;}
 var weld=new System.Collections.Generic.Dictionary<UnityEngine.Vector3,int>();
 for(int i=0;i<v.Length;i++){if(!weld.ContainsKey(v[i]))weld.Add(v[i],i);parent[i]=weld[v[i]];}
 for(int i=0;i<tri.Length;i+=3){
  int root=Find(tri[i]);parent[Find(tri[i+1])]=root;parent[Find(tri[i+2])]=root;
 }
 var groups=new System.Collections.Generic.Dictionary<int,UnityEngine.Bounds>();
 var counts=new int[v.Length];
 for(int i=0;i<v.Length;i++){
  int id=Find(i);counts[id]++;
  if(!groups.ContainsKey(id))groups.Add(id,new UnityEngine.Bounds(v[i],UnityEngine.Vector3.zero));
  var b=groups[id];b.Encapsulate(v[i]);groups[id]=b;
 }

 var weights=new float[v.Length];
 var avg=new UnityEngine.Vector3[v.Length];
 var trunk=0;
 foreach(var pair in groups)if(counts[pair.Key]>counts[trunk])trunk=pair.Key;
 var tex=new UnityEngine.Texture2D(2,2,UnityEngine.TextureFormat.RGB24,false,true);
 if(!birch) UnityEngine.ImageConversion.LoadImage(tex,System.IO.File.ReadAllBytes("Assets/Models/Nature/env-neutral-oak/env-neutral-oak_basecolor.jpg"));
 float smooth(float a,float b,float x)=>UnityEngine.Mathf.SmoothStep(0,1,UnityEngine.Mathf.InverseLerp(a,b,x));
 for(int i=0;i<v.Length;i++){
  int k=weld[v[i]];
  float strength=Find(i)==trunk?0:1;
  if(!birch){
   var col=tex.GetPixelBilinear(uv[i].x,uv[i].y);
   strength=smooth(.28f,.46f,v[i].z)*smooth(-.18f,.02f,(col.g-col.r)/UnityEngine.Mathf.Max(.06f,col.g));
  }
  if(i==k)weights[k]=strength;else weights[k]=UnityEngine.Mathf.Min(strength,weights[k]);
  avg[k]+=n[i];
 }
 UnityEngine.Object.DestroyImmediate(tex);
 var variants=new UnityEngine.Mesh[3];
 int changed=0;
 for(int j=0;j<3;j++){
  var pos=new UnityEngine.Vector3[v.Length];
  var normals=new UnityEngine.Vector3[v.Length];
  var sums=new UnityEngine.Vector3[v.Length];
  float seed=18.17f+j*9.22f;
  for(int i=0;i<v.Length;i++){
    var p=v[i];int k=weld[p];float blend=weights[k];
    if(blend==0){pos[i]=p;continue;}
    if(j==0)changed++;
    var b=groups[Find(i)];
    var dir=avg[k].normalized;
    var delta=UnityEngine.Vector3.zero;
    var q=p*19f;
    float wave=UnityEngine.Mathf.Sin(q.x+.63f*q.z+seed)*UnityEngine.Mathf.Cos(q.y*1.18f-q.z*.76f)+.64f*UnityEngine.Mathf.Cos(q.y+q.z*1.25f-seed)*UnityEngine.Mathf.Sin(q.x*.86f-q.z);
    float detail=UnityEngine.Mathf.Sin(2.31f*q.x-q.y+seed)*UnityEngine.Mathf.Cos(q.y*1.9f+q.z*1.35f+seed);
    if(birch){
      var r=p-b.center;
      float a=UnityEngine.Mathf.Atan2(r.y,r.x),phase=seed+b.center.z*37f;
      float scallop=.079f*UnityEngine.Mathf.Sin(5*a+phase)+.052f*UnityEngine.Mathf.Cos(3*a-phase);
      float rim=smooth(.21f,.88f,new UnityEngine.Vector2(r.x/b.extents.x,r.y/b.extents.y).magnitude);
      delta=new UnityEngine.Vector3(r.x*(.07f+scallop*rim),r.y*(.14f+scallop*rim),-r.z*.14f-rim*b.extents.z*(.12f+.16f*UnityEngine.Mathf.Sin(a*4+phase)));
      delta.x+=r.z*.22f*UnityEngine.Mathf.Cos(phase);
      delta.z+=r.x*.105f*UnityEngine.Mathf.Sin(phase);
      delta+=dir*(wave*.125f+detail*.046f)*b.extents.z;
    }else{
      delta=dir*(.028f*wave+.011f*detail);
      delta.x+=.026f*UnityEngine.Mathf.Sin(p.z*12f+seed);
      delta.y+=p.y*.05f+.014f*UnityEngine.Mathf.Cos(p.x*13f-seed);
      delta.z+=.018f*UnityEngine.Mathf.Sin(p.y*17f+seed)*UnityEngine.Mathf.Cos(p.x*9f)-.065f*(p.z-.61f);
    }
    pos[i]=p+blend*delta;
  }
  // Diffuse the displacement across welded neighbours. Keep bark pinned.
  var links=new System.Collections.Generic.List<int>[v.Length];
  for(int i=0;i<v.Length;i++)links[i]=new System.Collections.Generic.List<int>();
  for(int i=0;i<tri.Length;i+=3)for(int l=0;l<3;l++){
   int a=weld[v[tri[i+l]]],b=weld[v[tri[i+(l+1)%3]]];
   links[a].Add(b);links[b].Add(a);
  }
  for(int pass=0;pass<36;pass++){
    var problem=new bool[v.Length];bool any=false;
    for(int i=0;i<tri.Length;i+=3){
     int a=tri[i],b=tri[i+1],c=tri[i+2];
     var before=UnityEngine.Vector3.Cross(v[b]-v[a],v[c]-v[a]);var after=UnityEngine.Vector3.Cross(pos[b]-pos[a],pos[c]-pos[a]);
     if(before.sqrMagnitude<1e-19f)continue;
     if(UnityEngine.Vector3.Dot(before,after)<before.sqrMagnitude*.18f||after.sqrMagnitude>before.sqrMagnitude*4.6f){
       any=true;problem[weld[v[a]]]=problem[weld[v[b]]]=problem[weld[v[c]]]=true;
     }
    }
    if(!any&&pass>=2)break;
    var next=new UnityEngine.Vector3[v.Length];
    for(int i=0;i<v.Length;i++){
      int k=weld[v[i]];var d=pos[i]-v[i];
      if(weights[k]>0&&links[k].Count>0){
        var mean=UnityEngine.Vector3.zero;foreach(int b in links[k])mean+=pos[b]-v[b];
        mean/=links[k].Count;
        d=UnityEngine.Vector3.Lerp(d,mean,problem[k]?.85f:pass<2?.24f:0);
        if(problem[k]&&pass>=6)d=UnityEngine.Vector3.zero;
      }
      next[i]=v[i]+d;
    }
    pos=next;
  }
  for(int i=0;i<tri.Length;i+=3){
    int a=tri[i],b=tri[i+1],c=tri[i+2];
    var face=UnityEngine.Vector3.Cross(pos[b]-pos[a],pos[c]-pos[a]);
    sums[weld[v[a]]]+=face;sums[weld[v[b]]]+=face;sums[weld[v[c]]]+=face;
  }
  for(int i=0;i<v.Length;i++){
    int k=weld[v[i]];
    normals[i]=UnityEngine.Vector3.Lerp(n[i],sums[k].normalized,.76f*weights[k]).normalized;
  }
  string path="Assets/Prototypes/TdPrototype/ForestPaint/Crowns/"+kind+j+".asset";
  var mesh=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Mesh>(path);
  if(!mesh){mesh=new UnityEngine.Mesh();UnityEditor.AssetDatabase.CreateAsset(mesh,path);}
  mesh.Clear();mesh.vertices=pos;mesh.normals=normals;mesh.uv=uv;mesh.triangles=tri;mesh.RecalculateTangents();mesh.RecalculateBounds();
  UnityEditor.EditorUtility.SetDirty(mesh);UnityEditor.AssetDatabase.SaveAssetIfDirty(mesh);variants[j]=mesh;
 }
 int[] totals=new int[3];
 foreach(var f in forest.GetComponentsInChildren<UnityEngine.MeshFilter>()){
  var mat=f.GetComponent<UnityEngine.MeshRenderer>().sharedMaterial;
  if(birch?!mat.name.StartsWith("Birch-"):mat.name!="env-neutral-oak_mat")continue;
  var p=f.transform.position;
  int j=UnityEngine.Mathf.Abs(UnityEngine.Mathf.RoundToInt(p.x*167+p.z*73))%3;
  f.sharedMesh=variants[j];totals[j]++;
  if(UnityEditor.PrefabUtility.IsPartOfPrefabInstance(f))UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(f);
 }
 summary+=kind+" "+changed+" "+string.Join(",",totals)+" ";
}
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(forest.scene);
return summary;
