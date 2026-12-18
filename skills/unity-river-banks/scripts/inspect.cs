// Read-only Unity CLI eval_file fragment. Run from the Unity project.
var sc = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var issues = new System.Collections.Generic.List<string>();
var missing = new System.Collections.Generic.List<string>();
string root = "Assets/Prototypes/TdPrototype/";
string dir = root + "RiverArt/";
var river = UnityEngine.GameObject.Find("Level/River");
var ground = UnityEngine.GameObject.Find("Level/Ground");
var bridge = UnityEngine.GameObject.Find("Level/env-neutral-bridge");
if (sc.path != root+"TdPrototype.unity") missing.Add("Open TdPrototype");
if (!river || river.scene != sc || !river.GetComponent<UnityEngine.MeshFilter>() ||
    !river.GetComponent<UnityEngine.MeshRenderer>() || !river.GetComponent<UvScroll>()) missing.Add("Level/River + MeshFilter, MeshRenderer, UvScroll");
if (!ground || ground.scene != sc || !ground.GetComponent<UnityEngine.MeshCollider>()) missing.Add("Level/Ground + MeshCollider");
if (!bridge || bridge.scene != sc) missing.Add("Level/env-neutral-bridge");
var source = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Mesh>(root+"Generated/River.asset");
if (!source || !source.isReadable || source.vertexCount<4 || source.vertexCount%2!=0 || source.uv.Length!=source.vertexCount)
    missing.Add("Readable source pairs + UV");
else {
    var uv=source.uv;
    for(int i=0;i<uv.Length;i+=2)
        if(UnityEngine.Mathf.Abs(uv[i].y-uv[i+1].y)>.001f || (i>0 && uv[i].y<=uv[i-2].y)){
            missing.Add("Check source distance UV");break;
        }
}
foreach(var file in new[]{root+"Generated/ground-baked.png","Assets/Textures/Ground/ground-neutral-water.png"})
    if (!UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(file)) missing.Add(file);
foreach(var file in new[]{"water","bank"}){
    var shader=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Shader>(dir+file+".shader");
    if(!shader || !shader.isSupported || UnityEditor.ShaderUtil.ShaderHasError(shader)) missing.Add(file+".shader");
}
int triangles=0;
void Check(UnityEngine.GameObject go,string model,string material){
    if(!go){issues.Add(model+" object absent");return;}
    var f=go.GetComponent<UnityEngine.MeshFilter>();
    var r=go.GetComponent<UnityEngine.MeshRenderer>();
    if(!f || !f.sharedMesh || UnityEditor.AssetDatabase.GetAssetPath(f.sharedMesh)!=dir+model+".asset") issues.Add(model+" mesh");
    else if(model=="Banks") triangles=(int)f.sharedMesh.GetIndexCount(0)/3;
    if(!r || !r.sharedMaterial || UnityEditor.AssetDatabase.GetAssetPath(r.sharedMaterial)!=dir+material+".mat"){
        issues.Add(material+" material");return;
    }
    var m=r.sharedMaterial;
    if(UnityEditor.AssetDatabase.GetAssetPath(m.shader)!=dir+material+".shader"){issues.Add(material+" shader");return;}
    foreach(var slot in new[]{"_BaseMap",material=="water"?"_Flow":"_Terrain"})
        if(!m.GetTexture(slot)) issues.Add(material+" "+slot);
    if(material=="water" && (m.GetFloat("_PreviewTime")>=0 || m.GetFloat("_Speed")<=0)) issues.Add("Clock or speed");
}
Check(river,"Channel","water");
Check(UnityEngine.GameObject.Find("Level/River/Riverbank"),"Banks","bank");
if(river && river.GetComponent<UvScroll>() && river.GetComponent<UvScroll>().enabled) issues.Add("UvScroll enabled");
if(river && river.GetComponentsInChildren<UnityEngine.Collider>(true).Length>0) issues.Add("Inspect colliders");
var rp=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
return new{sc.path,sc.isDirty,playing=UnityEditor.EditorApplication.isPlaying,missing,issues,triangles,
    pipeline=rp?rp.name:"other",depth=rp&&rp.supportsCameraDepthTexture,opaque=rp&&rp.supportsCameraOpaqueTexture};
