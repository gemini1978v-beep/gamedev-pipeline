// Unity CLI eval_file. Run in Edit Mode, then inspect and save the scene.
const int seed=62604;

var sc=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(sc.path!="Assets/Prototypes/TdPrototype/TdPrototype.unity"||UnityEditor.EditorApplication.isPlaying)return "Open TdPrototype in Edit Mode";
var level=UnityEngine.GameObject.Find("Level").transform;
string dir="Assets/Prototypes/TdPrototype/";
var mat=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(dir+"RiverArt/bank.mat");
if(!mat||UnityEditor.ShaderUtil.ShaderHasError(mat.shader)||!level.Find("Forest"))return "Check RiverArt/bank.mat and Forest";
var type=typeof(TdPrototypeBuilder);
var flags=System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
var canopy=System.Activator.CreateInstance(type.GetNestedType("CanopyCover",System.Reflection.BindingFlags.NonPublic),new object[]{UnityEngine.GameObject.Find("Level/Forest").transform});
var road=(UnityEngine.Vector2[])type.GetMethod("GroundRoad",flags).Invoke(null,null);
var river=(UnityEngine.Vector2[])type.GetField("River",flags).GetValue(null);
var distance=(System.Func<UnityEngine.Vector2,UnityEngine.Vector2[],float>)type.GetMethod("DistToPolyline",flags).CreateDelegate(typeof(System.Func<UnityEngine.Vector2,UnityEngine.Vector2[],float>));
var room=(System.Func<UnityEngine.Vector2,bool>)type.GetMethod("HasRoomForCover",flags).CreateDelegate(typeof(System.Func<UnityEngine.Vector2,bool>));
var ground=(System.Func<UnityEngine.Vector2,UnityEngine.Vector3>)type.GetMethod("W",flags).CreateDelegate(typeof(System.Func<UnityEngine.Vector2,UnityEngine.Vector3>));
var shade=(System.Func<UnityEngine.Vector2,float>)canopy.GetType().GetMethod("At").CreateDelegate(typeof(System.Func<UnityEngine.Vector2,float>),canopy);
var up=UnityEngine.Vector3.up;


float Clear(UnityEngine.Vector2 p){
 float closest=9;
 if(!room(p)||distance(p,river)<6.92f||distance(p,road)<3.38f)return 0;
 foreach(UnityEngine.Transform obj in level.Find("Forest")){
  var pos=obj.position;
  closest=UnityEngine.Mathf.Min(closest,UnityEngine.Vector2.Distance(new UnityEngine.Vector2(pos.x,pos.z),p));
 }
 foreach(UnityEngine.Transform obj in level){
  if(obj.name.StartsWith("env-neutral-fence")||obj.name=="Tower"||obj.name=="Headquarters"||obj.name.StartsWith("env-neutral-plot")||obj.name=="res-gold-mine"){
   var pos=obj.position;float r=obj.name=="Tower"?2f:obj.name.StartsWith("env-neutral-fence")?.5f:1.7f;
   closest=UnityEngine.Mathf.Min(closest,UnityEngine.Vector2.Distance(new UnityEngine.Vector2(pos.x,pos.z),p)-r);
  }
 }
 var props=level.Find("Roadside Details");
 if(props)foreach(UnityEngine.Transform obj in props){
  var pos=obj.position;closest=UnityEngine.Mathf.Min(closest,UnityEngine.Vector2.Distance(p,new UnityEngine.Vector2(pos.x,pos.z))-.32f);
 }
 return closest;
}

const int beds=70;
var names=new[]{"Daisy","Poppy","Cornflower","Bellflower","Buttercup","Lavender","RowanBerry","SnowSpirea","GoldenBroom","Heather"};
var petals=new[]{0xfff5db,0xed4930,0x658aff,0xb49cf4,0xffbe27,0xb48ce5,0xe84321,0xffe5e0,0xffc74e,0xe478ab};
UnityEngine.Color C(int rgb)=>new UnityEngine.Color(((rgb>>16)&255)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f,1).linear;
UnityEngine.Vector3 D(float a)=>new UnityEngine.Vector3(UnityEngine.Mathf.Cos(a),0,UnityEngine.Mathf.Sin(a));
var random=new System.Random(seed);
float Roll()=> (float)random.NextDouble();
var lengths=new float[road.Length];
for(int j=1;j<road.Length;j++)lengths[j]=lengths[j-1]+UnityEngine.Vector2.Distance(road[j-1],road[j]);
var points=new System.Collections.Generic.List<UnityEngine.Vector2>();
var species=new System.Collections.Generic.List<int>();
var numbers=new int[10];
for(int attempt=0;attempt<3500&&points.Count<beds;attempt++){
 float s=Roll()*lengths[lengths.Length-1];
 int j=1;while(j<lengths.Length-1&&lengths[j]<s)j++;
 var tangent=(road[j]-road[j-1]).normalized;
 var p=road[j-1]+tangent*(s-lengths[j-1])+new UnityEngine.Vector2(tangent.y,-tangent.x)*(Roll()>.5f?1:-1)*(3.48f+Roll()*2.67f);
 if(Clear(p)<1.16f||shade(p)>.64f||ground(p).y<-.03f)continue;
 int id=points.Count<10?points.Count:(int)(Roll()*10);
 bool ok=true;
 for(int k=0;k<points.Count;k++){
  float limit=id==species[k]?4.1f:(id>=6||species[k]>=6?1.85f:1.44f);
  if(UnityEngine.Vector2.Distance(p,points[k])<limit){ok=false;break;}
 }
 if(ok){points.Add(p);species.Add(id);numbers[id]++;}
}
if(points.Count<10)return "Not enough clear ground";
var root=level.Find("Wildflowers");
if(!root){root=new UnityEngine.GameObject("Wildflowers").transform;root.SetParent(level,false);}
if(!UnityEditor.AssetDatabase.IsValidFolder(dir+"Wildflowers"))UnityEditor.AssetDatabase.CreateFolder(dir.TrimEnd('/'),"Wildflowers");
int total=0;
for(int id=0;id<10;id++){
 var rng=new System.Random(seed+179*id);
 float R()=> (float)rng.NextDouble();
 var v=new System.Collections.Generic.List<UnityEngine.Vector3>();var n=new System.Collections.Generic.List<UnityEngine.Vector3>();
 var colors=new System.Collections.Generic.List<UnityEngine.Color>();var t=new System.Collections.Generic.List<int>();
 void Pt(UnityEngine.Vector3 p,UnityEngine.Vector3 normal,UnityEngine.Color c){v.Add(p);n.Add(normal.normalized);c.a=.18f;colors.Add(c);}
 void Tri(int a,int b,int c){t.Add(a);t.Add(b);t.Add(c);}
 void Stem(UnityEngine.Vector3 a,UnityEngine.Vector3 b,float w,UnityEngine.Color color){
  var side=new UnityEngine.Vector3(w,0,.27f*w);int i=v.Count;
  Pt(a-side,up,color*.35f);Pt(a+side,up,color*.38f);Pt(b,up,color);
  Tri(i,i+1,i+2);
 }
 void Leaf(UnityEngine.Vector3 a,UnityEngine.Vector3 b,float width,UnityEngine.Color color){
  var side=UnityEngine.Vector3.Cross(up,b-a).normalized;
  var mid=UnityEngine.Vector3.Lerp(a,b,.56f)+up*width*.66f;int i=v.Count;
  Pt(a,up,color*.26f);Pt(mid+side*width,up+side*.5f,color*.93f);Pt(b,up,color*1.37f);
  Pt(mid-side*width,up-side*.5f,color*.65f);Pt(mid+up*width*.41f,up,color*1.16f);
  for(int j=0;j<4;j++)Tri(i+j,i+4,i+(j+1)%4);
 }
 void Bud(UnityEngine.Vector3 p,float r,UnityEngine.Color color){
  int i=v.Count;
  Pt(p+up*r,up,color*1.4f);Pt(p-up*r,up,color*.38f);
  for(int j=0;j<5;j++){
   var d=D(j*1.256637f);Pt(p+d*r,up+d,color);
   Tri(i,i+2+j,i+2+(j+1)%5);Tri(i+1,i+2+(j+1)%5,i+2+j);
  }
 }
 void Bloom(UnityEngine.Vector3 p,float r,UnityEngine.Color color,int lobes,float cup){
  float angle=R()*6.28f;var lean=D(angle)*.35f;
  for(int j=0;j<lobes;j++){
   var d=D(angle+j*6.283185f/lobes);
   var side=UnityEngine.Vector3.Cross(up,d)*r*(id==0?.184f:id==2?.235f:.39f);
   var h=up*r*(cup+UnityEngine.Vector3.Dot(lean,d));
   var end=p+d*r+h;
   var mid=p+d*.71f*r+h*.48f;
   int i=v.Count;
   Pt(p,up,color*.52f);Pt(mid-side,up-d*cup,color*.85f);Pt(end,up-d*cup,color*1.3f);Pt(mid+side,up-d*cup,color);
   Tri(i,i+1,i+2);Tri(i,i+2,i+3);
  }
  if(id<5||id==7)Bud(p+up*r*.16f,r*.27f,id==1||id==2?C(0x4b2e45):C(0xffad16));
 }
 for(int k=0;k<points.Count;k++){
  if(species[k]!=id)continue;
  var p=ground(points[k])-up*.009f;
  float angle=R()*6.28f,size=.77f+.44f*R();
  var green=UnityEngine.Color.Lerp(C(0x4b8938),C(0xa6b436),.72f*R());
  if(id==6||id==9)green=C(0x43805a);
  if(id==8)green=C(0x879a33);
  var tint=C(petals[id])*(.8f+.31f*R());
  int stems=id>=6?13:id==5?8:5+(int)(R()*4);
  for(int j=0;j<stems;j++){
   var d=D(j*2.4f+angle);
   var foot=p+d*(id>=6?.065f:.165f)*UnityEngine.Mathf.Sqrt(j)*size;
   float h=size*(id>=6?.44f+.38f*R():.22f+.21f*R());
   if(id==4||id==9)h*=.71f;
   var head=foot+up*h+d*(id>=6?.34f:.087f)*size;
   Stem(foot,head,id>=6?.038f:.017f,green);
   if(id<6){
    Leaf(foot,foot+d*.19f+up*h*.51f,.052f*size,green);
    Leaf(foot,foot-d*.15f+up*h*.62f,.046f*size,green);
    if(id==5){
     for(int l=0;l<4;l++)Bud(head+up*.053f*l,(.056f-.007f*l)*size,tint*(.8f+.18f*l));
    }else{
     float r=(id==1?.157f:id==4?.093f:.121f)*size*(.74f+.43f*R());
     Bloom(head,r,tint,id==0?9:id==2?8:5,id==3?1.18f:id==1?.51f:.16f);
    }
   }else{
    for(int l=0;l<7;l++){
     var start=UnityEngine.Vector3.Lerp(foot,head,.08f+.12f*l);
     var axis=D(j*2.4f+angle+(l%2==0?1:-1)*(.42f+.85f*R()));
     var tip=start+(axis*(.17f+.14f*R())+up*(.1f+.13f*R()))*size;
     Leaf(start,tip,(id==8?.052f:.102f)*size,green*(.68f+.55f*R()));
    }
    if(id==6){
     if(j%2==0)for(int l=0;l<4;l++)Bud(head+D(l*2.4f)*.05f+up*.027f*l,.047f*size,tint);
    }else if(id==7){
     if(j%2==0)for(int l=0;l<3;l++)Bloom(head+D(l*2.09f)*.066f,.079f*size,tint,5,.24f);
    }else if(id==8){
     if(j%3!=0)Bloom(head,.094f*size,tint,4,.55f);
    }else for(int l=0;l<4;l++)Bud(head+up*.049f*l+d*.029f*l,.043f*size,tint*(.83f+.13f*l));
   }
  }
 }
 string path=dir+"Wildflowers/"+names[id]+".asset";
 var mesh=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Mesh>(path);
 if(!mesh){mesh=new UnityEngine.Mesh();UnityEditor.AssetDatabase.CreateAsset(mesh,path);}
 mesh.Clear();mesh.SetVertices(v);mesh.SetNormals(n);mesh.SetColors(colors);mesh.SetTriangles(t,0);mesh.RecalculateBounds();
 UnityEditor.EditorUtility.SetDirty(mesh);UnityEditor.AssetDatabase.SaveAssetIfDirty(mesh);
 var child=root.Find(names[id]);
 if(!child){child=new UnityEngine.GameObject(names[id],typeof(UnityEngine.MeshFilter),typeof(UnityEngine.MeshRenderer)).transform;child.SetParent(root,false);}
 child.GetComponent<UnityEngine.MeshFilter>().sharedMesh=mesh;
 var renderer=child.GetComponent<UnityEngine.MeshRenderer>();renderer.sharedMaterial=mat;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 total+=t.Count/3;
}
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);
return new{numbers,total,bedsPlaced=points.Count};
