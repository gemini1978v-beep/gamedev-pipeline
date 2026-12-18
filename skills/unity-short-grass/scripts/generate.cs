// Unity CLI eval_file. Run in Edit Mode, then inspect and save the scene.
const int seed=19764;
const float density=1f, heightScale=1f;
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

if(!UnityEditor.AssetDatabase.IsValidFolder(dir+"ShortGrass"))UnityEditor.AssetDatabase.CreateFolder(dir.TrimEnd('/'),"ShortGrass");
var root=level.Find("Short Grass");
if(!root){root=new UnityEngine.GameObject("Short Grass").transform;root.SetParent(level,false);}
int total=0;int[] counts=new int[4];
UnityEngine.Color Tint(int rgb)=>new UnityEngine.Color(((rgb>>16)&255)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f,1).linear;
UnityEngine.Vector3 Dir(float a)=>new UnityEngine.Vector3(UnityEngine.Mathf.Cos(a),0,UnityEngine.Mathf.Sin(a));
float Noise(UnityEngine.Vector2 p,float freq)=>UnityEngine.Mathf.PerlinNoise(p.x*freq+72.5f,p.y*freq+49.13f);
bool Clear(UnityEngine.Vector2 p)=>room(p)&&distance(p,road)>2.88f&&distance(p,river)>6.23f;
for(int tile=0;tile<16;tile++){
 var origin=new UnityEngine.Vector2(tile%4,tile/4)*22.5f-UnityEngine.Vector2.one*45;
 var rng=new System.Random(seed+tile*427);
 float R()=> (float)rng.NextDouble();
 var verts=new System.Collections.Generic.List<UnityEngine.Vector3>();
 var normals=new System.Collections.Generic.List<UnityEngine.Vector3>();
 var colors=new System.Collections.Generic.List<UnityEngine.Color>();
 var indices=new System.Collections.Generic.List<int>();
 void Point(UnityEngine.Vector3 pos,UnityEngine.Color c,UnityEngine.Vector3 lean){
   verts.Add(pos);normals.Add((up+lean).normalized);c.a=.15f;colors.Add(c);
 }
 void Tri(int a,int b,int c){indices.Add(a);indices.Add(b);indices.Add(c);}
 for(int z=0;z<27;z++)for(int x=0;x<27;x++){
   var center=origin+new UnityEngine.Vector2(x+.15f+.7f*R(),z+.15f+.7f*R())*(22.5f/27);
   if(!Clear(center))continue;
   float lane=distance(center,road),bank=distance(center,river);
   float shadow=shade(center);
   float patch=.67f*Noise(center,.32f)+.33f*Noise(center,1.15f);
   float reach=1-UnityEngine.Mathf.SmoothStep(0,1,UnityEngine.Mathf.InverseLerp(6,17,UnityEngine.Mathf.Min(lane,bank-2)));
   float chance=(.09f+.83f*UnityEngine.Mathf.SmoothStep(0,1,UnityEngine.Mathf.InverseLerp(.36f,.62f,patch)))*(.17f+.83f*reach);
   if(shadow>.86f||R()>density*chance)continue;
   float roll=R();
   int form=roll<.43f?0:roll<.72f?1:roll<.9f?2:3;
   float dry=UnityEngine.Mathf.Clamp01((Noise(center,.21f)-.39f)*2.5f-shadow*.65f);
   var tone=UnityEngine.Color.Lerp(Tint(0x72a445),Tint(0xc0b253),dry);
   if(form==2)tone=Tint(0x8cb955);
   tone=UnityEngine.Color.Lerp(tone,Tint(0x4c925e),UnityEngine.Mathf.Clamp01(shadow*.94f+(bank<7?.26f:0)));
   float wind=Noise(center,.15f)*9;
   int group=2+(int)(R()*4);
   for(int h=0;h<group;h++){
    var axis=Dir(h*2.4f+wind);
    var p=center+new UnityEngine.Vector2(axis.x,axis.z)*(.19f*UnityEngine.Mathf.Sqrt(h));
    if(!Clear(p))continue;
    var foot=ground(p)-up*.009f;
    float size=(.114f+R()*.109f)*heightScale;
    float phase=R()*6.28f;
    counts[form]++;
    int blades=form==0?7:form==2?3:5;
    for(int j=0;j<blades;j++){
     var d=Dir(phase+j*(form==2?2.0944f:2.4f));
     var side=UnityEngine.Vector3.Cross(up,d);
     var a=foot+d*R()*.092f;
     float height=size*(.62f+.38f*R());
     var b=a+up*height+d*size*(.28f+.55f*R())+Dir(wind)*size*.27f;
     var c=tone*(.68f+.55f*R());
     int i=verts.Count;
     if(form==2){
      var hub=foot+up*size*.53f;
      var mid=hub+d*size*.29f;
      Point(hub,c*.38f,d);Point(mid-side*size*.21f,c*.85f,d);
      Point(mid+d*size*.25f+up*.019f,c*1.18f,d*.3f);
      Point(mid+side*size*.21f,c,d);
      Tri(i,i+1,i+2);Tri(i,i+2,i+3);
      if(j==0){Point(foot-side*.012f,c*.2f,d);Point(foot+side*.012f,c*.2f,d);Tri(i,i+4,i+5);}
      continue;
     }
     float w=form==1?.041f:.021f;
     Point(a-side*w,c*.17f,d);Point(a+side*w,c*.33f,d);
     if(form==1){
      var mid=UnityEngine.Vector3.Lerp(a,b,.6f)+up*.04f;
      Point(mid+side*w*.73f,c*.91f,side*.55f);Point(mid-side*w*.73f,c*.67f,-side*.55f);
      Point(b,c*1.22f,d*.42f);Tri(i,i+1,i+2);Tri(i,i+2,i+3);Tri(i+3,i+2,i+4);
     }else{
      Point(b,c*1.27f,d*.37f);Tri(i,i+1,i+2);
      if(form==3&&j<2){
       Point(b+side*.022f+up*.038f,Tint(0xd5ae59),d*.2f);
       Point(b-side*.022f+up*.038f,Tint(0xb29243),d*.2f);
       Point(b+up*.072f+d*.033f,Tint(0xf6df93),d*.2f);
       Tri(i+2,i+3,i+4);Tri(i+3,i+4,i+5);
      }
     }
    }
   }
 }
 string name="Tufts_"+tile.ToString("D2"),path=dir+"ShortGrass/"+name+".asset";
 var mesh=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Mesh>(path);
 if(!mesh){mesh=new UnityEngine.Mesh();UnityEditor.AssetDatabase.CreateAsset(mesh,path);}
 mesh.Clear();
 mesh.indexFormat=verts.Count>65534?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16;
 mesh.SetVertices(verts);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetTriangles(indices,0);mesh.RecalculateBounds();
 UnityEditor.EditorUtility.SetDirty(mesh);UnityEditor.AssetDatabase.SaveAssetIfDirty(mesh);
 var obj=root.Find(name);
 if(!obj){obj=new UnityEngine.GameObject(name,typeof(UnityEngine.MeshFilter),typeof(UnityEngine.MeshRenderer)).transform;obj.SetParent(root,false);}
 obj.GetComponent<UnityEngine.MeshFilter>().sharedMesh=mesh;
 var r=obj.GetComponent<UnityEngine.MeshRenderer>();
 r.sharedMaterial=mat;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 total+=indices.Count/3;
}
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);
return new{counts,total};
