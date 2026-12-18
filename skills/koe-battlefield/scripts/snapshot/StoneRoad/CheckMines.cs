var info="";foreach(var n in new[]{"res-mine-1","res-mine-2","res-mine-3","res-stone-quarry","res-gold-mine"}){var t=UnityEngine.GameObject.Find("Level/"+n).transform;var box=t.GetComponent<UnityEngine.BoxCollider>();var p=t.TransformPoint(new UnityEngine.Vector3(n=="res-mine-3"?1.6f:n=="res-mine-2"?.9f:n=="res-mine-1"?-1f:0,0,box.size.z*.5f))+t.forward*1.18f;
var hit=UnityEngine.Physics.OverlapBox(t.TransformPoint(box.center),UnityEngine.Vector3.Scale(box.size*.495f,t.lossyScale),t.rotation);
info+=n+" "+p.ToString("F2")+" "+string.Join(",",System.Array.ConvertAll(hit,x=>x.name));
if(UnityEditor.EditorApplication.isPlaying){
var path=new UnityEngine.AI.NavMeshPath();var move=UnityEngine.GameObject.Find("Swordsman").GetComponent<HeroClickMove>();bool ok=move.navigation.TryFindPath(new UnityEngine.Vector3(-12,0,-14),p,path);info+=path.status.ToString()+" "+(path.corners.Length>0?UnityEngine.Vector3.Distance(p,path.corners[path.corners.Length-1]):999);}
info+=" | ";}return info;
