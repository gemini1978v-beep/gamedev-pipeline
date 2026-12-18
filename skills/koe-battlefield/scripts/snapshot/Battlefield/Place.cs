UnityEditor.AssetDatabase.Refresh();var sc=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(sc.path!="Assets/Prototypes/TdPrototype/TdPrototype.unity"||UnityEditor.EditorApplication.isPlaying)return "Edit Mode required";
var level=UnityEngine.GameObject.Find("Level").transform;
var root="Assets/Prototypes/TdPrototype/Battlefield/";
var keys=new[]{"Outpost/Forge","Outpost/Watchtower","Nature/MossRock","Supplies/Logs","Nature/Boulders","Supplies/Hay","Markers/NeutralFlag","Markers/EvilFlag","Markers/RuneCircle","Supplies/Chest","Mining/OreCart","Nature/Spire","Nature/MossCliff","Supplies/Handcart","Mining/Warning","Nature/Pine"};
var poses=new[]{new[]{-30f,-19f,5.4f,129f},new[]{-35f,-16f,5.6f,150f},new[]{-7f,27f,2.45f,15f},new[]{-26f,-19f,2.2f,9f},new[]{-18.9f,36.5f,2.1f,26f},new[]{-24f,-22f,1.85f,162f},new[]{-21.8f,37.3f,2.45f,165f},new[]{-7.4f,33.9f,2.4f,155f},new[]{-15f,24.3f,4.3f,158f},new[]{-12f,24.6f,1.4f,202f},new[]{-18.2f,33.7f,2.28f,10f},new[]{-31f,34.3f,4.8f,142f},new[]{39f,13.9f,4.65f,195f},new[]{34.4f,7.9f,2.45f,140f},new[]{36.8f,1.8f,2.1f,170f},new[]{-19f,26.3f,4.3f,164f}};
UnityEngine.Transform Group(UnityEngine.Transform parent,string name){
 var g=parent.Find(name);if(g)return g;
 g=new UnityEngine.GameObject(name).transform;g.SetParent(parent,false);UnityEditor.Undo.RegisterCreatedObjectUndo(g.gameObject,"Battlefield");return g;
}
var group=Group(level,"Battlefield");
var s="";
for(int i=0;i<keys.Length;i++){
 var parts=keys[i].Split('/');var n=parts[1];var p=root+keys[i]+"/"+n;
 var mesh=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Mesh>(p+".fbx");
 var color=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(p+"_Color.jpg");
 var normal=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(p+"_Normal.jpg");
 if(!mesh||!color)throw new System.Exception(n);
 var mat=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(p+".mat");
 if(!mat){mat=new UnityEngine.Material(UnityEngine.Shader.Find("Universal Render Pipeline/Lit"));UnityEditor.AssetDatabase.CreateAsset(mat,p+".mat");}
 if(i==0)mat.SetFloat("_Cull",0);mat.SetTexture("_BaseMap",color);mat.SetFloat("_Smoothness",.16f);mat.enableInstancing=true;
 if(normal){mat.SetTexture("_BumpMap",normal);mat.SetFloat("_BumpScale",.56f);mat.EnableKeyword("_NORMALMAP");}
 UnityEditor.EditorUtility.SetDirty(mat);UnityEditor.AssetDatabase.SaveAssetIfDirty(mat);
 var t=Group(Group(group,parts[0]),n);var o=t.gameObject;
 var mf=o.GetComponent<UnityEngine.MeshFilter>();if(!mf)mf=o.AddComponent<UnityEngine.MeshFilter>();mf.sharedMesh=mesh;
 var mr=o.GetComponent<UnityEngine.MeshRenderer>();if(!mr)mr=o.AddComponent<UnityEngine.MeshRenderer>();mr.sharedMaterial=mat;
 var a=poses[i];t.SetPositionAndRotation(new UnityEngine.Vector3(a[0],i==8?-.028f:-.024f,a[1]),UnityEngine.Quaternion.Euler(0,a[3],0));t.localScale=UnityEngine.Vector3.one*a[2];
 if(i!=8){
 var box=o.GetComponent<UnityEngine.BoxCollider>();if(!box)box=o.AddComponent<UnityEngine.BoxCollider>();var b=mesh.bounds;box.center=b.center;
 var w=i==15?.14f:i==6||i==7?.2f:i==14?.73f:.8f;
 box.size=new UnityEngine.Vector3(b.size.x*w,b.size.y,i==15?.14f:b.size.z*w);}
 s+=n+" "+color.width+" ";
}
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);UnityEngine.Physics.SyncTransforms();return s;
