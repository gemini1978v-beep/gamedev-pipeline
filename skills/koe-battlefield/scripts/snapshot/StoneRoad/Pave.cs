var sc=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(sc.path!="Assets/Prototypes/TdPrototype/TdPrototype.unity"||UnityEditor.EditorApplication.isPlaying) return "Open TdPrototype in Edit Mode";
string dir="Assets/Prototypes/TdPrototype/StoneRoad/";
var level=UnityEngine.GameObject.Find("Level").transform;
var br=level.Find("env-neutral-bridge");
var ground=level.Find("Ground").GetComponent<UnityEngine.MeshCollider>();
var type=typeof(TdPrototypeBuilder);
var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static;
var road=(UnityEngine.Vector2[])type.GetMethod("GroundRoad",flags).Invoke(null,null);
UnityEditor.AssetDatabase.ImportAsset(dir+"Sandstone.shader",UnityEditor.ImportAssetOptions.ForceSynchronousImport);
var shader=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Shader>(dir+"Sandstone.shader");
var grit=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>("Assets/Prototypes/TdPrototype/RiverArt/Ripples.asset");
if(!grit||!shader||UnityEditor.ShaderUtil.ShaderHasError(shader))return "Check RiverArt";
var rng=new System.Random(314217);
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
float FloorAt(UnityEngine.Vector3 p){if(Gap(p)>7)return 0;if(ground.Raycast(new UnityEngine.Ray(p+up*4,-up),out var h,6))return h.point.y;return 0;}
int bricks=0,tufts=0;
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
float s0=.13f;
for(int row=0;s0<length-.23f;row++){
 float span=Rand(.52f,.73f);
 float s=s0+span*.5f;
 float x0=-3.05f+(row%2)*.49f+Rand(-.12f,.12f);
 while(x0<2.7f){
  float wide=Rand(.79f,1.21f);
  float x=x0+wide*.5f;x0+=wide;
  if(UnityEngine.Mathf.Abs(x)>2.55f)continue;
  var p=Edge(s,x);
  float gap=Gap(p);
  if(gap<5.48f||(gap<6.76f&&UnityEngine.Mathf.Abs(x)>1.39f)||!ground.Raycast(new UnityEngine.Ray(p+up*4,-up),out var hit,6)||hit.point.y<-.21f)continue;
  float verge=S(1.06f,2.61f,UnityEngine.Mathf.Abs(x));
  float patch=N(.16f*s,.48f*x+3);
  float close=1-S(7,10,gap);
  float decay=.48f+.62f*UnityEngine.Mathf.Cos((gap-6.6f)*.74f)+.22f*UnityEngine.Mathf.Sin(s*.39f);
  float exposed=.47f*decay+1.03f*(patch-.36f)+.4f*close+.27f-.59f*verge+Rand(-.175f,.16f);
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
  int firstIndex=idx.Count; int oldTufts=tufts; int start=v.Count;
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
  if(gap<6.49f){int count=v.Count-start;v.RemoveRange(start,count);norm.RemoveRange(start,count);col.RemoveRange(start,count);idx.RemoveRange(firstIndex,idx.Count-firstIndex);bricks--;tufts=oldTufts;}
 }
 s0+=span;
}
// Bridge apron: follow the sloping deck into staggered sandstone courses.
var deck=br.GetComponentInChildren<UnityEngine.MeshCollider>();
foreach(int side in new[]{-1,1}){
 var forward=br.right*side;var across=br.forward;
 UnityEngine.Vector3 At(float d,float x){
   var p=br.position+forward*d+across*x;
   float y=FloorAt(p);
   var ray=new UnityEngine.Ray(p+up*5,-up);
   if(UnityEngine.Mathf.Abs(x)<1.32f&&deck.Raycast(ray,out var hit,9)&&hit.point.y<.07f)y=UnityEngine.Mathf.Max(y,hit.point.y);
   // Interpolate through the terrain/deck intersection to avoid a sharp kink.
   float blend=S(4.88f,6.16f,d);
   p.y=UnityEngine.Mathf.Max(y,UnityEngine.Mathf.Lerp(-.246f,.002f,blend));return p;
 }
 // Make a soft bed of wet mortar, widening toward the road.
 int baseIndex=v.Count;
 for(int j=0;j<=14;j++){
   float d=4.90f+j*.115f;
   float half=1.16f+.34f*S(5.65f,6.5f,d);
   for(int k=0;k<=8;k++){
    float x=(k-4)*half/4;
    var p=At(d,x);
    p.y+=.018f-.074f*(1-S(4.9f,5.35f,d)+S(6.03f,6.49f,d)+S(.76f,1f,UnityEngine.Mathf.Abs(x)/half));
    var color=UnityEngine.Color.Lerp(ColorOf(0x9d744a),ColorOf(0x897144),S(5.1f,6.05f,d));
    Point(p,up,color,.25f);
    int i=v.Count-1;if(k>0&&j>0){Tri(i-10,i-9,i);Tri(i-10,i,i-1);}
   }
 }
 for(int row=0;row<3;row++){
  float[] edges=row==0?new[]{-1.21f,-.43f,.42f,1.21f}:row==1?new[]{-1.26f,-.75f,.04f,.73f,1.26f}:new[]{-1.40f,-.46f,.49f,1.40f};
  for(int k=1;k<edges.Length;k++){
   float x=(edges[k]+edges[k-1])*.5f;
   float d0=row==0?4.84f+.10f*Rand(-1,1):row==1?5.42f:5.84f;
   float d1=row==0?5.42f:row==1?5.84f:(side>0?6.58f:6.34f)+Rand(-.06f,.105f);
   float d=(d0+d1)*.5f;
   var stone=UnityEngine.Color.Lerp(ColorOf(0xdca577),ColorOf(0xb29873),row*.45f)*Rand(.90f,1.09f);
   int start=v.Count;
   for(int ring=0;ring<3;ring++){
    float inset=ring==0?.007f:ring==1?.017f:.053f;
    float w=(edges[k]-edges[k-1])*.5f-inset,h=(d1-d0)*.5f-inset;
    for(int i=0;i<8;i++){
     int corner=i/2;
     float sx=corner==0||corner==3?-1:1,sz=corner<2?-1:1;
     bool flat=i==1||i==2||i==5||i==6;
     float dx=sx*(w-(flat?.063f:0)),dz=sz*(h-(flat?0:.052f));
     var p=At(d+dz,x+dx);
     p.y+=ring==0?-.072f:ring==1?.032f:.056f;
     var outward=(across*dx+forward*dz).normalized;
     var color=stone*(ring==0?.28f:ring==1?.62f:1.06f);
     Point(p,up+outward*(ring==2?.09f:.75f),color,ring==2?.98f:.32f);
     int a=start+ring*8+i,b=start+ring*8+(i+1)%8;
     if(ring>0){Tri(a-8,b-8,a);Tri(b-8,b,a);}
    }
   }
   int mid=v.Count;Point(At(d,x)+up*.061f,up,stone,1);
   for(int i=0;i<8;i++)Tri(mid,start+16+i,start+16+(i+1)%8);
   if(row==2){var sprig=At(d1-.015f,edges[k]-.025f);Grass(sprig,.105f);}
   bricks++;
  }
 }
}

var mesh=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Mesh>(dir+"Pavers.asset");
if(!mesh){mesh=new UnityEngine.Mesh();UnityEditor.AssetDatabase.CreateAsset(mesh,dir+"Pavers.asset");}
mesh.Clear();mesh.SetVertices(v);mesh.SetNormals(norm);mesh.SetColors(col);mesh.SetTriangles(idx,0);mesh.RecalculateBounds();
var mat=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(dir+"Sandstone.mat");
if(!mat){mat=new UnityEngine.Material(shader);UnityEditor.AssetDatabase.CreateAsset(mat,dir+"Sandstone.mat");}
mat.shader=shader;
mat.SetVector("_Bridge",new UnityEngine.Vector4(br.position.x,br.position.z,br.right.x,br.right.z));
mat.SetTexture("_Terrain",UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>("Assets/Prototypes/TdPrototype/Generated/ground-baked.png"));mat.SetTexture("_BaseMap",grit);
foreach(var a in new UnityEngine.Object[]{mesh,mat}){UnityEditor.EditorUtility.SetDirty(a);UnityEditor.AssetDatabase.SaveAssetIfDirty(a);}
var child=level.Find("Worn Pavers");
if(!child){var go=new UnityEngine.GameObject("Worn Pavers",typeof(UnityEngine.MeshFilter),typeof(UnityEngine.MeshRenderer));child=go.transform;child.SetParent(level,false);}
child.GetComponent<UnityEngine.MeshFilter>().sharedMesh=mesh;
var r=child.GetComponent<UnityEngine.MeshRenderer>();r.sharedMaterial=mat;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);
return new{bricks,tufts,tris=idx.Count/3,length};

