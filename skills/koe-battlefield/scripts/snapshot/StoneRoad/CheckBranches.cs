if(!UnityEditor.EditorApplication.isPlaying)return "Play Mode required";
var paths=new[]{new[]{7f,20f,4f,22.6f,1.55f,24f,1.05f,26.5f,-1f,29.6f,-7f,31f,-13f,30f,-19f,32f,-24f,35f},new[]{24f,21f,25.6f,18f,28.6f,16.4f,29.05f,13.1f,30f,9f,32f,6f,37f,4f}};var move=UnityEngine.GameObject.Find("Swordsman").GetComponent<HeroClickMove>();var s="";
foreach(var points in paths){
 var a=new UnityEngine.Vector3(-12,0,-14);
 for(int i=0;i<points.Length;i+=2){
 var b=new UnityEngine.Vector3(points[i],0,points[i+1]);var path=new UnityEngine.AI.NavMeshPath();
 var ok=move.navigation.TryFindPath(a,b,path);s+=ok&&path.status==UnityEngine.AI.NavMeshPathStatus.PathComplete?"✓":"FAIL"+b;
 if(i>0&&path.corners.Length>2)s+=string.Join(" ",System.Array.ConvertAll(path.corners,x=>x.ToString("F1")));
 a=b;}
 var longPath=new UnityEngine.AI.NavMeshPath();move.navigation.TryFindPath(new UnityEngine.Vector3(-12,0,-14),a,longPath);s+=longPath.status.ToString();}
 return s;
