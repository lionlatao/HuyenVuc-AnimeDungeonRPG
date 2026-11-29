using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace AnimeDungeon {
[InitializeOnLoad]public static class SaveSessionReview {
 const string Flag="AD.SaveSessionReview",PathKey="AD.SaveSessionReviewPath";
 static IDisposable profile;static DungeonGame game;static IEnumerator routine;static double started;static int last=-1;static bool finishing;
 static readonly List<string> notes=new(),errors=new();
 [Serializable]class Report {public bool passed;public string utc,method,fixture;public int checks;public string[] results,errors;}
 static SaveSessionReview(){if(SessionState.GetBool(Flag,false))Subscribe();}
 static void Subscribe(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;started=EditorApplication.timeSinceStartup;}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Boot(){if(SessionState.GetBool(Flag,false)&&profile==null)profile=ProfileStore.ReviewProfile(new ProgressRepository(SessionState.GetString(PathKey,"")));}
 public static void Run(){
  string directory=Path.GetFullPath("Documentation/Quota02/RuntimeFixture_"+DateTime.UtcNow.ToString("yyyyMMddHHmmssfff"));Directory.CreateDirectory(directory);SessionState.SetString(PathKey,Path.Combine(directory,"Progress.json"));SessionState.SetBool(Flag,true);EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);Subscribe();EditorApplication.isPlaying=true;
 }
 static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors.Add(message);}
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);notes.Add(label);}
 static void Tick(){if(finishing)return;if(EditorApplication.timeSinceStartup-started>300){Finish(false,"Timeout");return;}if(!EditorApplication.isPlaying||last==Time.frameCount)return;last=Time.frameCount;Time.captureDeltaTime=1f/60;HeadlessTestGraphics.Apply();try{if(routine==null){if(!Object.FindFirstObjectByType<DungeonGame>())return;routine=Scenario();}if(!routine.MoveNext())Finish(true,"");}catch(Exception e){Finish(false,e.ToString());}}
 static IEnumerator Frames(int count){for(int i=0;i<count;i++)yield return null;}
 static IEnumerator At(int chapter,DungeonGame.Screen screen){float deadline=Time.realtimeSinceStartup+35;while(Time.realtimeSinceStartup<deadline){yield return null;var current=Object.FindFirstObjectByType<DungeonGame>();if(current&&current.LevelIndex==chapter&&current.screen==screen){game=current;game.movementProvider=()=>Vector2.zero;game.testing=true;yield break;}}throw new Exception("Scene/state timeout: "+chapter+" / "+screen);}
 static void Damage(DungeonGame.Foe foe)=>typeof(DungeonGame).GetMethod("Damage",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(game,new object[]{foe,99999f});
 static void Place(Vector3 p){var cc=game.player.GetComponent<CharacterController>();cc.enabled=false;game.player.transform.position=p;cc.enabled=true;Physics.SyncTransforms();}
 static void Reload()=>ProfileStore.ReloadReviewProfile(new ProgressRepository(SessionState.GetString(PathKey,"")));
 static IEnumerator Scenario(){
  for(int i=0;i<30;i++)yield return null;game=Object.FindFirstObjectByType<DungeonGame>();
  Check(!CampaignProgress.TestMode&&profile!=null,"Runtime uses file-backed isolated profile, not in-memory TestMode");
  game.OpenSelect();game.Select(1);game.Begin();game.testing=true;game.movementProvider=()=>Vector2.zero;
  Check(game.wave==1&&CampaignProgress.ResumeHero==1,"Fresh run saves selected hero and wave one");
  foreach(var foe in game.foes.ToArray())Damage(foe);for(int i=0;i<170;i++)yield return null;
  Check(game.wave==2&&CampaignProgress.CheckpointWave==2,"Wave clear persists checkpoint two");
  game.Show(DungeonGame.Screen.Pause);game.RetryCheckpoint();for(int i=0;i<4;i++)yield return null;
  Check(game.wave==2&&game.hp==game.maxHp&&game.energy>95&&CampaignProgress.CheckpointWave==2,"Retry restores wave two and never persists a temporary wave one");
  game.ReturnToMainMenu();Reload();game.ContinueJourney();for(int i=0;i<4;i++)yield return null;
  Check(game.wave==2&&game.selected==1&&game.Checkpoint==2,"File reload and Continue restore wave and hero");
  game.testing=false;game.hp=1;typeof(DungeonGame).GetField("invulnerable",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(game,0f);game.Hurt(999);Check(game.screen==DungeonGame.Screen.Lost,"Real HP damage enters death state");game.RetryCheckpoint();game.testing=true;
  Check(game.IsPlaying&&game.wave==2&&game.hp==game.maxHp,"Death retry restores saved wave with full HP");
  game.ReturnToMainMenu();for(int c=0;c<3;c++)CampaignProgress.Complete(c);CampaignProgress.RecordCheckpoint(3,2,1);Reload();game.ContinueJourney();
  var wait=At(3,DungeonGame.Screen.Play);while(wait.MoveNext())yield return null;
  Check(game.selected==2&&game.Expansion.Completed==0,"Cross-scene Continue starts expansion with saved hero");
  var stage=game.Expansion;var objective=stage.objectives[0];Place(objective.marker.position+Vector3.back*2);stage.TickRun();foreach(var foe in objective.enemies.ToArray())Damage(foe);Check(stage.TryInteract()&&stage.Completed==1,"Objective interaction writes partial progress");
  game.ReturnToMainMenu();wait=At(0,DungeonGame.Screen.Menu);while(wait.MoveNext())yield return null;Reload();game.ContinueJourney();wait=At(3,DungeonGame.Screen.Play);while(wait.MoveNext())yield return null;stage=game.Expansion;
  Check(stage.Completed==1&&!stage.GateOpen&&game.selected==2,"Partial objectives survive file reload and both scene transitions");
  objective=stage.objectives[1];Place(objective.marker.position+Vector3.back*2);stage.TickRun();foreach(var foe in objective.enemies.ToArray())Damage(foe);Check(stage.TryInteract()&&stage.GateOpen&&CampaignProgress.CheckpointWave==3,"Final objective and boss checkpoint commit together");
  game.Show(DungeonGame.Screen.Pause);game.RetryCheckpoint();for(int i=0;i<3;i++)yield return null;stage=game.Expansion;
  Check(stage.GateOpen&&Vector3.Distance(game.player.transform.position,stage.bossCheckpoint.position)<2,"Boss retry restores open gate and authored position");
  Place(stage.chest.position+Vector3.back*2);stage.TickRun();foreach(var foe in game.foes.Where(f=>f.optional&&!f.dead).ToArray())Damage(foe);int before=CombatInventory.Coins;
  Check(stage.TryInteract()&&stage.ChestClaimed&&CombatInventory.Coins==before+120,"Runtime chest commits exact chapter reward");int awarded=CombatInventory.Coins;
  game.Show(DungeonGame.Screen.Pause);game.RetryCheckpoint();for(int i=0;i<3;i++)yield return null;Check(game.Expansion.ChestClaimed,"Chest remains claimed after retry");
  game.ReturnToMainMenu();wait=At(0,DungeonGame.Screen.Menu);while(wait.MoveNext())yield return null;Reload();game.ContinueJourney();wait=At(3,DungeonGame.Screen.Play);while(wait.MoveNext())yield return null;
  Check(game.Expansion.ChestClaimed&&CombatInventory.Coins==awarded&&CampaignProgress.CheckpointWave==3,"File restart restores chest, exact currency and boss checkpoint");
  Check(string.IsNullOrEmpty(ProfileStore.ProgressError),"No unresolved persistence error");
 }
 static void Finish(bool passed,string reason){
  if(finishing)return;finishing=true;if(!passed)errors.Add(reason);SessionState.SetBool(Flag,false);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;Time.captureDeltaTime=0;
  bool success=passed&&errors.Count==0;var report=new Report{passed=success,utc=DateTime.UtcNow.ToString("O"),method="File-backed runtime flow; teleports and forced enemy damage for setup, real player death; not balance/traversal/graphics testing",fixture=SessionState.GetString(PathKey,""),checks=notes.Count,results=notes.ToArray(),errors=errors.ToArray()};
  Directory.CreateDirectory("Documentation/Quota02");File.WriteAllText("Documentation/Quota02/SessionReport.json",JsonUtility.ToJson(report,true));profile?.Dispose();profile=null;Debug.Log("SAVE_SESSION_"+(success?"PASS":"FAIL"));EditorTaskBridge.Finish(success);
 }
}
}
