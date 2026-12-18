var forest=UnityEngine.GameObject.Find("Level/Forest");
if(UnityEditor.EditorApplication.isPlaying || forest.scene.path!="Assets/Prototypes/TdPrototype/TdPrototype.unity")throw new System.Exception("Open TdPrototype in Edit Mode");
var root="Assets/Prototypes/TdPrototype/TripoForest/";
var sh=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Shader>(root+"Grove.shader");
if(!sh || UnityEditor.ShaderUtil.ShaderHasError(sh))throw new System.Exception("Check Grove.shader");
var map=new System.Collections.Generic.Dictionary<string,UnityEngine.Material>();
var meshes=new System.Collections.Generic.Dictionary<string,UnityEngine.Mesh>();
void Bind(string species,string key,float red,float green,float blue){
 var path=root+"Wild-"+key+".mat";
 var mat=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(path);
 if(!mat){mat=new UnityEngine.Material(sh);UnityEditor.AssetDatabase.CreateAsset(mat,path);}
 mat.shader=sh;mat.enableInstancing=true;
 mat.SetTexture("_BaseMap",UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(root+species+".jpg"));
 mat.SetTexture("_Brush",UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>("Assets/Prototypes/TdPrototype/ForestPaint/"+species+"Brush.png"));
 mat.SetColor("_BaseColor",new UnityEngine.Color(red,green,blue));mat.SetFloat("_Smoothness",.12f);
 if(species!="Oak")mat.EnableKeyword(species.ToUpperInvariant()+"_CROWN");
 UnityEditor.EditorUtility.SetDirty(mat);UnityEditor.AssetDatabase.SaveAssetIfDirty(mat);
 var mesh=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Mesh>(root+species+".fbx");
 if(!mesh||!mat.GetTexture("_Brush")||!mat.GetTexture("_BaseMap")||UnityEngine.Mathf.Abs(mesh.bounds.size.y-1)>.01f)throw new System.Exception(key);
 map[key]=mat;meshes[key]=mesh;
}
Bind("Oak","env-neutral-oak_mat",1,1,1);
Bind("Birch","Birch-Grove",.8f,.96f,1);
Bind("Birch","Birch-Spring",1,1,.87f);
Bind("Birch","Birch-Gold",1.23f,.9f,.68f);
Bind("Spruce","env-neutral-spruce_mat",1,1,.91f);
Bind("Spruce","Spruce-Emerald",.76f,.94f,1.13f);
Bind("Spruce","Spruce-Mint",1.07f,1.16f,1.32f);
int count=0;
foreach(var f in forest.GetComponentsInChildren<UnityEngine.MeshFilter>()){
 var r=f.GetComponent<UnityEngine.MeshRenderer>();var t=f.transform;
 var key=r.sharedMaterial.name.Replace("Wild-","");
 if(!map.ContainsKey(key))continue;
 if(f.GetComponent<UnityEngine.Collider>() || t.childCount>0)throw new System.Exception("Nonvisual "+f.name);
 var items=new UnityEngine.Object[]{f,r,t};
 UnityEditor.Undo.RecordObjects(items,"Plant Tripo grove");
 f.sharedMesh=meshes[key];r.sharedMaterial=map[key];
 var pos=t.parent.position;
 float h=3.24f+.46f*UnityEngine.Mathf.Repeat(UnityEngine.Mathf.Sin(pos.x*7+pos.z*19)*456f,1);
 float w=h*(key.Contains("oak")?.83f:key.Contains("Birch")?1.04f:.89f);
 t.localScale=new UnityEngine.Vector3(w,h,w)/t.parent.lossyScale.y;
 t.localRotation=UnityEngine.Quaternion.identity;
 t.localPosition=UnityEngine.Vector3.down*.105f;
 foreach(var item in items)if(UnityEditor.PrefabUtility.IsPartOfPrefabInstance(item))UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(item);
 count++;
}
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(forest.scene);
return count;
