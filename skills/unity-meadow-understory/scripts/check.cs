// Read-only Unity CLI eval_file check for meadow shader, handmade oak leaves, and ground cover.
var sc = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
string root = "Assets/Prototypes/TdPrototype/";
var issues = new System.Collections.Generic.List<string>();

if (sc.path != root + "TdPrototype.unity") issues.Add("Open TdPrototype");

var groundMat = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(root + "Generated/ground-baked_mat.mat");
var oakMat = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(root + "HandmadeOak/Oak-Handmade-Leaves.mat");

string meadowShader = groundMat && groundMat.shader ? groundMat.shader.name : "missing";
string oakShader = oakMat && oakMat.shader ? oakMat.shader.name : "missing";

if (!groundMat || meadowShader != "Kind of Evil/Meadow" || UnityEditor.ShaderUtil.ShaderHasError(groundMat.shader))
    issues.Add("ground-baked_mat shader");
if (groundMat && !groundMat.GetTexture("_Brush"))
    issues.Add("ground-baked_mat _Brush");

if (!oakMat || oakShader != "Kind of Evil/Painted Canopy" || UnityEditor.ShaderUtil.ShaderHasError(oakMat.shader))
    issues.Add("Oak-Handmade-Leaves shader");
else {
    if (!oakMat.IsKeywordEnabled("HANDMADE_CROWN")) issues.Add("Oak missing HANDMADE_CROWN");
    if (!oakMat.IsKeywordEnabled("_ALPHATEST_ON")) issues.Add("Oak missing _ALPHATEST_ON");
    if (!oakMat.GetTexture("_Brush")) issues.Add("Oak missing _Brush");
}

int coverPatches = 0, coverTris = 0;
var coverGo = UnityEngine.GameObject.Find("Level/Ground Cover");
int coverColliders = coverGo ? coverGo.GetComponentsInChildren<UnityEngine.Collider>(true).Length : -1;
if (!coverGo) {
    issues.Add("Missing Level/Ground Cover");
} else {
    foreach (var mf in coverGo.GetComponentsInChildren<UnityEngine.MeshFilter>(true)) {
        if (!mf.sharedMesh) continue;
        coverPatches++;
        for (int s = 0; s < mf.sharedMesh.subMeshCount; s++)
            coverTris += (int)mf.sharedMesh.GetIndexCount(s) / 3;
    }
    if (coverColliders > 0) issues.Add("Ground Cover has colliders");
}

return new { meadowShader, oakShader, coverPatches, coverTris, coverColliders, issues };
