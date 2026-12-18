// Run in Play Mode only. Does not issue movement commands.
if(!UnityEditor.EditorApplication.isPlaying) return "Enter Play Mode for path testing";
var hero=UnityEngine.GameObject.Find("Swordsman");
if(!hero) return "Swordsman absent";
var move=hero.GetComponent<HeroClickMove>();
if(!move || !move.navigation) return "Navigation absent";
var path=new UnityEngine.AI.NavMeshPath();
var start=new UnityEngine.Vector3(-.8f,0,3.6f);
var end=new UnityEngine.Vector3(-6.4f,0,-8.7f);
bool ok=move.navigation.TryFindPath(start,end,path);
var points=new System.Collections.Generic.List<string>();
foreach(var p in path.corners) points.Add(p.ToString("F2"));
return new{ok,status=path.status.ToString(),points};
