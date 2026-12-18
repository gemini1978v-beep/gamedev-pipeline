var sc=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(sc.path!="Assets/Prototypes/TdPrototype/TdPrototype.unity"||UnityEditor.EditorApplication.isPlaying) return "Open TdPrototype in Edit Mode";
string dir="Assets/Prototypes/TdPrototype/StoneRoad/";
var level=UnityEngine.GameObject.Find("Level").transform;
var br=level.Find("env-neutral-bridge");
var ground=level.Find("Ground").GetComponent<UnityEngine.MeshCollider>();
UnityEditor.AssetDatabase.Refresh();
var dust=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Shader>(dir+"TrailDust.shader");
if(!dust||UnityEditor.ShaderUtil.ShaderHasError(dust))return "Check TrailDust";
var shader=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Shader>(dir+"Sandstone.shader");
var grit=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>("Assets/Prototypes/TdPrototype/RiverArt/Ripples.asset");
if(!grit||!shader||UnityEditor.ShaderUtil.ShaderHasError(shader))return "Check RiverArt";
var rng=new System.Random(714217);
float R()=> (float)rng.NextDouble();
float Rand(float a,float b)=>a+(b-a)*R();
float S(float a,float b,float t)=>UnityEngine.Mathf.SmoothStep(0,1,UnityEngine.Mathf.InverseLerp(a,b,t));
float N(float a,float b)=>UnityEngine.Mathf.PerlinNoise(a+84.17f,b+151.48f);
UnityEngine.Color ColorOf(int rgb)=>new UnityEngine.Color(((rgb>>16)&255)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f,1).linear;
var up=UnityEngine.Vector3.up;
var v=new System.Collections.Generic.List<UnityEngine.Vector3>();
var norm=new System.Collections.Generic.List<UnityEngine.Vector3>();
var col=new System.Collections.Generic.List<UnityEngine.Color>();
var idx=new System.Collections.Generic.List<int>();
void Point(UnityEngine.Vector3 pos,UnityEngine.Vector3 normal,UnityEngine.Color color,float amount){
 v.Add(pos);norm.Add(normal.normalized);color.a=amount;col.Add(color);
}
void Tri(int a,int b,int c){idx.Add(a);idx.Add(b);idx.Add(c);}
var forest=UnityEngine.GameObject.Find("Level/Forest");
int moved=0;
foreach(var b in forest.GetComponentsInChildren<BodyBlock>()){
 var t=b.transform;var p=t.position;
 foreach(var a in new[]{new[]{2.78f,26.19f,2.8f,31.1f},new[]{-.08f,23.47f,-2.7f,23.5f},new[]{28.8f,13.32f,33.4f,10.7f},new[]{28.63f,15.83f,24f,9f}}){
 if(UnityEngine.Vector3.Distance(p,new UnityEngine.Vector3(a[0],0,a[1]))>.06f)continue;
 if(!UnityEditor.EditorApplication.isPlaying)UnityEditor.Undo.RecordObject(t,"Clear fork");
 t.position=new UnityEngine.Vector3(a[2],p.y,a[3]);moved++;
 if(UnityEditor.PrefabUtility.IsPartOfPrefabInstance(t))UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(t);
 }}

var routes=new[]{new[]{7f,20f,4f,22.6f,1.55f,24f,1.05f,26.5f,-1f,29.6f,-7f,31f,-13f,30f,-19f,32f,-24f,35f},new[]{24f,21f,25.6f,18f,28.6f,16.4f,29.05f,13.1f,30f,9f,32f,6f,37f,4f}};
var bed=new System.Collections.Generic.List<int>();
int bricks=0,tufts=0;
float total=0;
foreach(var pts in routes){
var road=new UnityEngine.Vector2[pts.Length/2];
for(int j=0;j<road.Length;j++)road[j]=new UnityEngine.Vector2(pts[j*2],pts[j*2+1]);
var dist=new float[road.Length];
for(int i=1;i<road.Length;i++)dist[i]=dist[i-1]+UnityEngine.Vector2.Distance(road[i],road[i-1]);
float length=dist[dist.Length-1];
UnityEngine.Vector3 Linear(float s){
 int i=1;while(i<road.Length-1&&dist[i]<s)i++;
 var p=UnityEngine.Vector2.LerpUnclamped(road[i-1],road[i],(s-dist[i-1])/(dist[i]-dist[i-1]));
 return new UnityEngine.Vector3(p.x,0,p.y);
}
UnityEngine.Vector3 Path(float s){
 var p=UnityEngine.Vector3.zero;
 for(int k=-6;k<=6;k++)p+=Linear(s+k*.45f)*(7-UnityEngine.Mathf.Abs(k));
 return p/49f;
}
UnityEngine.Vector3 Edge(float s,float x){
 var side=UnityEngine.Vector3.Cross(up,Path(s+.47f)-Path(s-.47f)).normalized;
 return Path(s)+side*x;
}
float Gap(UnityEngine.Vector3 p)=>UnityEngine.Mathf.Abs(UnityEngine.Vector3.Dot(p-br.position,br.right));
float FloorAt(UnityEngine.Vector3 p){if(ground.Raycast(new UnityEngine.Ray(p+up*4,-up),out var h,6))return h.point.y;return 0;}
total+=length;
void Grass(UnityEngine.Vector3 root,float h){
 tufts++;root.y=FloorAt(root);
 var tint=UnityEngine.Color.Lerp(ColorOf(0x769132),ColorOf(0xacb84e),R());
 for(int j=0;j<6;j++){
   float a=Rand(0,6.28f);
   var d=new UnityEngine.Vector3(UnityEngine.Mathf.Cos(a),0,UnityEngine.Mathf.Sin(a));
   var p=root+d*Rand(.006f,.045f)-up*.008f;
   var w=UnityEngine.Vector3.Cross(up,d)*Rand(.021f,.039f);
   int k=v.Count;
   Point(p-w,up,tint*.23f,-1);Point(p+w,up,tint*.33f,-1);
   Point(p+d*Rand(.074f,.164f)+up*h*Rand(.6f,1.3f),up+d*.36f,tint*1.48f,-1);
   Tri(k,k+1,k+2);
 }
}
int steps=UnityEngine.Mathf.CeilToInt(length*3);
for(int j=0;j<=steps;j++){
 float d=length*j/steps;
 for(int k=-6;k<=6;k++){
  float u=k/6f;
  var pt=Edge(d,u*(2.24f+.54f*(N(d*.41f,k*.04f)-.5f)));
  pt.y=FloorAt(pt)+.006f;
  float a=(1-S(.31f,1,UnityEngine.Mathf.Abs(u)))*S(0,2.65f,d)*S(0,2.7f,length-d);
  int b=v.Count;
  Point(pt,up,UnityEngine.Color.Lerp(ColorOf(0x876544),ColorOf(0xb79a68),N(pt.x*.52f,pt.z*.52f)),a*.91f);
  if(k>-6&&j>0)bed.AddRange(new[]{b-14,b-1,b,b,b-13,b-14});
 }
}
float s0=2.4f;
for(int row=0;s0<length-.8f;row++){
 float span=Rand(.52f,.73f);
 float s=s0+span*.5f;
 float x0=-2.17f+(row%2)*.37f+Rand(-.12f,.12f);
 while(x0<1.6f){
  float wide=Rand(.63f,.91f);
  float x=x0+wide*.5f;x0+=wide;
  if(UnityEngine.Mathf.Abs(x)>1.39f)continue;
  var p=Edge(s,x);
  float gap=s+8;
  float verge=S(.55f,1.59f,UnityEngine.Mathf.Abs(x));
  float patch=N(.16f*s,.48f*x+3);
  float close=1-S(7,10,gap);
  float decay=.48f+.62f*UnityEngine.Mathf.Cos((gap-6.6f)*.74f)+.22f*UnityEngine.Mathf.Sin(s*.39f);
  float exposed=.47f*decay+1.03f*(patch-.36f)+.4f*close+.32f-.52f*verge-.55f*(1-S(0,3,length-s))+Rand(-.175f,.16f);
  if(exposed<.23f)continue;
  float levelOfStone=S(.17f,.89f,exposed);
  float hw=wide*.5f-Rand(.018f,.056f),hh=span*.5f-Rand(.018f,.041f);
  float angle=Rand(-.055f,.055f)*(1+.48f*verge);
  float lift=Rand(.038f,.057f)*levelOfStone-.009f;
  float tiltX=Rand(-.015f,.015f),tiltY=Rand(-.013f,.013f);
  float moss=S(.48f,.75f,N(s*.43f,x*.77f)+.12f*verge);
  var stone=UnityEngine.Color.Lerp(ColorOf(0x997e5e),ColorOf(0xd6b284),R());
  stone=UnityEngine.Color.Lerp(stone,ColorOf(0x918876),Rand(0,.51f));
  stone=UnityEngine.Color.Lerp(ColorOf(0x98835e),stone,.36f+.64f*levelOfStone);
  var tint=UnityEngine.Color.Lerp(ColorOf(0x637836),ColorOf(0x94923b),R());
  int start=v.Count;
  var cuts=new float[4];
  for(int j=0;j<4;j++)cuts[j]=Rand(.055f,.155f);
  float bevel=Rand(.042f,.069f);
  for(int ring=0;ring<3;ring++){
   float inset=ring==2?bevel:ring==1?.011f:0;
   float w=hw-inset,h=hh-inset;
   for(int j=0;j<8;j++){
    int corner=j/2;
    int sx=(corner==0||corner==3)?-1:1, sy=corner<2?-1:1;
    float cut=UnityEngine.Mathf.Min(h*.64f,cuts[corner]*(1-inset*4));
    bool horizontal=(j==1||j==2||j==5||j==6);
    float dx=sx*(w-(horizontal?cut:0)),dy=sy*(h-(horizontal?0:cut));
    var pos=Edge(s+dy+angle*dx,x+dx-angle*dy);
    var outward=(pos-p).normalized;
    float visible=lift+tiltX*dx/hw+tiltY*dy/hh;
    pos.y=FloorAt(pos)+(ring==0?-.068f:visible+(ring==1?-.026f:0));
    var normal=ring==0?outward+up*.14f:ring==1?up+outward*.86f:up+outward*.075f;
    float green=moss*S(.31f,.71f,N(pos.x*1.45f,pos.z*1.45f))*(ring==2?.37f:1);
    var c=UnityEngine.Color.Lerp(stone,tint,green)*(ring==0?.09f:ring==1?.40f:1.2f);
    Point(pos,normal,c,ring==2?.83f:.01f);
    int a=start+ring*8+j,b=start+ring*8+(j+1)%8;
    if(ring>0){Tri(a-8,b-8,a);Tri(b-8,b,a);}
   }
  }
  int mid=v.Count;
  Point(p+up*(FloorAt(p)+lift+.006f),up,stone,1);
  for(int j=0;j<8;j++)Tri(mid,start+16+j,start+16+(j+1)%8);
  bricks++;
  if(R()<.16f+.75f*moss+.34f*verge){
   var root=Edge(s+Rand(-.18f,.18f),x+wide*.5f);
   Grass(root,Rand(.14f,.235f));
   if(R()<.55f)Grass(root+(Path(s+.12f)-Path(s)),Rand(.11f,.17f));
  }

 }
 s0+=span;
}

}
var mesh=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Mesh>(dir+"Branches.asset");
if(!mesh){mesh=new UnityEngine.Mesh();UnityEditor.AssetDatabase.CreateAsset(mesh,dir+"Branches.asset");}
mesh.Clear();mesh.SetVertices(v);mesh.SetNormals(norm);mesh.SetColors(col);mesh.subMeshCount=2;mesh.SetTriangles(idx,0);mesh.SetTriangles(bed,1);mesh.RecalculateBounds();
var mat=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(dir+"Sandstone.mat");
var soil=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(dir+"TrailDust.mat");
if(!soil){soil=new UnityEngine.Material(dust);UnityEditor.AssetDatabase.CreateAsset(soil,dir+"TrailDust.mat");}
soil.SetTexture("_BaseMap",grit);
foreach(var a in new UnityEngine.Object[]{mesh,soil}){UnityEditor.EditorUtility.SetDirty(a);UnityEditor.AssetDatabase.SaveAssetIfDirty(a);}
var child=level.Find("Side Trails");
if(!child){var go=new UnityEngine.GameObject("Side Trails",typeof(UnityEngine.MeshFilter),typeof(UnityEngine.MeshRenderer));child=go.transform;child.SetParent(level,false);}
child.GetComponent<UnityEngine.MeshFilter>().sharedMesh=mesh;
var r=child.GetComponent<UnityEngine.MeshRenderer>();r.sharedMaterials=new[]{mat,soil};r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);
return new{bricks,tufts,tris=(idx.Count+bed.Count)/3,total,moved};



