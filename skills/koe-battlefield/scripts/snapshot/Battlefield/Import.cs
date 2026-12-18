UnityEditor.AssetDatabase.Refresh();var root="Assets/Prototypes/TdPrototype/Battlefield/";
var ids=UnityEditor.AssetDatabase.FindAssets("t:Texture2D",new[]{root.TrimEnd('/')});
UnityEditor.AssetDatabase.StartAssetEditing();try{foreach(var id in ids){
 var p=UnityEditor.AssetDatabase.GUIDToAssetPath(id);
 var imp=(UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(p);
 imp.maxTextureSize=1024;imp.mipmapEnabled=true;if(p.Contains("_Normal")){imp.textureType=UnityEditor.TextureImporterType.NormalMap;imp.sRGBTexture=false;}
 imp.SaveAndReimport();
}}finally{UnityEditor.AssetDatabase.StopAssetEditing();}return ids.Length;
