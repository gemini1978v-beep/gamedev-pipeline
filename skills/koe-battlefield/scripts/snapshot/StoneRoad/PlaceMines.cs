var sc=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(sc.path!="Assets/Prototypes/TdPrototype/TdPrototype.unity"||UnityEditor.EditorApplication.isPlaying)return "Edit Mode required";
var level=UnityEngine.GameObject.Find("Level").transform;
var names=new[]{"res-mine-1","res-mine-2","res-mine-3","res-stone-quarry","res-gold-mine"};
var poses=new[]{new[]{39.65f,6.9f,222f,.8f},new[]{-12.6f,34.8f,174f,.89f},new[]{-26.1f,38.95f,134f,.83f},new[]{26.95f,4.65f,111f,.65f}};
for(int i=0;i<poses.Length;i++){
var t=level.Find(names[i]);
if(!t){var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/Prefabs/Env/"+names[i]+".prefab");
var go=(UnityEngine.GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab,level);
UnityEditor.Undo.RegisterCreatedObjectUndo(go,"Place mine");t=go.transform;}
var p=poses[i];UnityEditor.Undo.RecordObject(t,"Orient mine");t.SetPositionAndRotation(new UnityEngine.Vector3(p[0],0,p[1]),UnityEngine.Quaternion.Euler(0,p[2],0));t.localScale=UnityEngine.Vector3.one*p[3];
UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(t);
}
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(sc);return "ok";
