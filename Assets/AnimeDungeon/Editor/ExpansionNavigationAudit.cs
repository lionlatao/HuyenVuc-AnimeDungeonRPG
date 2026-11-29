using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;
namespace AnimeDungeon {
public static class ExpansionNavigationAudit {
 public static void Run(){var notes=new List<string>();
  for(int chapter=3;chapter<7;chapter++){
   EditorSceneManager.OpenScene(CampaignProgress.Scenes[chapter]);var game=Object.FindFirstObjectByType<DungeonGame>();var stage=game.Expansion;Physics.SyncTransforms();
   var targets=new List<Vector3>();foreach(var objective in stage.objectives)targets.Add(objective.marker.position+Vector3.back*2);targets.Add(stage.chest.position+Vector3.back*2);
   foreach(var target in targets)if(!Reachable(chapter,game.spawn.position,target))throw new Exception("Blocked authored route chapter="+chapter+" target="+target);
   stage.gate.SetActive(false);Physics.SyncTransforms();if(!Reachable(chapter,game.spawn.position,stage.bossCheckpoint.position)||!Reachable(chapter,stage.bossCheckpoint.position,stage.bossTrigger.position))throw new Exception("Boss route blocked chapter="+chapter);
   notes.Add("Chapter "+(chapter+1)+": 2m grid capsule route to all objectives, chest, boss checkpoint and arena PASS");
  }
  File.WriteAllText("Documentation/ExpansionNavigationReport.txt","Passed=True\nMethod=Static floor/capsule BFS; not a full controller playthrough\n"+string.Join("\n",notes));EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);Debug.Log("EXPANSION_NAVIGATION_PASS");
 }
 static bool Reachable(int chapter,Vector3 start,Vector3 goal){
  Vector2Int Cell(Vector3 p)=>new Vector2Int(Mathf.RoundToInt(p.x/2),Mathf.RoundToInt(p.z/2));
  bool Free(Vector2Int c){float y=chapter==3?Mathf.Clamp(c.y*2,0,100)*.045f:0;var p=new Vector3(c.x*2,y,c.y*2);if(!Physics.Raycast(p+Vector3.up*2,Vector3.down,out var floor,3,1<<0))return false;p.y=floor.point.y;return !Physics.CheckCapsule(p+Vector3.up*.4f,p+Vector3.up*1.5f,.3f,1<<0);}
  var from=Cell(start);var to=Cell(goal);var queue=new Queue<Vector2Int>();var seen=new HashSet<Vector2Int>{from};queue.Enqueue(from);
  while(queue.Count>0){var current=queue.Dequeue();if(current==to)return true;foreach(var step in new[]{Vector2Int.left,Vector2Int.right,Vector2Int.up,Vector2Int.down}){var next=current+step;if(Mathf.Abs(next.x)>15||next.y< -3||next.y>54||seen.Contains(next))continue;seen.Add(next);if(Free(next))queue.Enqueue(next);}}
  return false;
 }
}
}
