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
// Integration checks exercise real runtime objects with isolated progress.
// Teleport and forced damage deliberately test flow, not difficulty/balance.
[InitializeOnLoad]public static class ExpansionReview {
 const string Flag="AD.ExpansionReview";static IEnumerator routine;static double began;static int frame=-1;static bool finishing;
 static readonly List<string> notes=new(),errors=new();static DungeonGame game;
 static ExpansionReview(){if(SessionState.GetBool(Flag,false))Subscribe();}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void IsolateProfile(){if(SessionState.GetBool(Flag,false))CampaignProgress.BeginTest();}
 static void Subscribe(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;began=EditorApplication.timeSinceStartup;}
 public static void Run(){EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);SessionState.SetBool(Flag,true);Subscribe();EditorApplication.isPlaying=true;}
 static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors.Add(message);}
 static void Check(bool passed,string label){if(!passed)throw new Exception(label);notes.Add(label);Debug.Log("EXPANSION_CHECK "+label);}
 static void Tick(){if(finishing)return;if(EditorApplication.timeSinceStartup-began>600){Finish(false,"Timeout");return;}if(!EditorApplication.isPlaying||frame==Time.frameCount)return;frame=Time.frameCount;Time.captureDeltaTime=1f/60;HeadlessTestGraphics.Apply();try{routine??=Scenario();if(!routine.MoveNext())Finish(true,"");}catch(Exception ex){Finish(false,ex.ToString());}}
 static void Damage(DungeonGame.Foe foe,float value)=>typeof(DungeonGame).GetMethod("Damage",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(game,new object[]{foe,value});
 static void Place(Vector3 position){var cc=game.player.GetComponent<CharacterController>();cc.enabled=false;game.player.transform.position=position;cc.enabled=true;Physics.SyncTransforms();}
 static IEnumerator Frames(int count){for(int i=0;i<count;i++)yield return null;}
 static IEnumerator Travel(int chapter,int hero){CampaignProgress.Destination=chapter;CampaignProgress.Hero=hero;CampaignProgress.AutoStart=true;CampaignProgress.ResumeRequested=false;var op=UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(CampaignProgress.Scenes[chapter]);while(!op.isDone)yield return null;for(int i=0;i<8;i++)yield return null;game=Object.FindFirstObjectByType<DungeonGame>();game.testing=true;game.movementProvider=()=>Vector2.zero;game.SendMessage("OnApplicationFocus",false);game.Show(DungeonGame.Screen.Play);}
 static IEnumerator Scenario(){
  for(int i=0;i<15;i++)yield return null;CampaignProgress.BeginTest();
  for(int chapter=0;chapter<3;chapter++)CampaignProgress.Complete(chapter);
  Check(CampaignProgress.Unlocked==3,"Completing original campaign unlocks mountain chapter");
  for(int chapter=3;chapter<7;chapter++)CampaignProgress.Complete(chapter);
  for(int chapter=3;chapter<7;chapter++)for(int hero=0;hero<3;hero++){
   var travel=Travel(chapter,hero);while(travel.MoveNext())yield return null;var stage=game.Expansion;string tag="Chapter "+(chapter+1)+" / "+game.names[hero];
   Check(game.IsPlaying&&stage&&stage.Completed==0&&!stage.GateOpen,tag+" fresh run starts with closed gate");
   Check(stage.objectives.Length==(chapter==5?3:2),tag+" authored objective count");
   if(hero==1){
    CheckSword(tag+" idle");game.Attack();
    for(int i=0;i<45;i++){yield return null;CheckSword(tag+" attack",false);}
    game.movementProvider=()=>Vector2.up;for(int i=0;i<25;i++){yield return null;CheckSword(tag+" locomotion",false);}game.movementProvider=()=>Vector2.zero;
    notes.Add(tag+" sword stays metre-sized and follows hand through attack and locomotion");
   }
   Check(Physics.Raycast(game.spawn.position+Vector3.up*2,Vector3.down,out var floor,4,1<<0),tag+" entrance has collision floor");
   Check(!Physics.CheckCapsule(game.spawn.position+Vector3.up*.4f,game.spawn.position+Vector3.up*1.5f,.26f,1<<0),tag+" entrance has player clearance");
   if(chapter==6){var entrance=game.player.transform.position;Place(new Vector3(8.4f,.08f,12));for(int angle=0;angle<360;angle+=15){typeof(DungeonGame).GetField("yaw",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(game,(float)angle);game.UpdateCamera(true);Check(!Physics.CheckSphere(game.view.transform.position,.07f,1<<0),tag+" wall camera clearance yaw="+angle);}Place(entrance);typeof(DungeonGame).GetField("yaw",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(game,0f);game.UpdateCamera(true);}
   Check(!stage.TryInteract(),tag+" objectives cannot activate remotely");
   foreach(var objective in stage.objectives){
    Place(objective.marker.position+Vector3.back*2);stage.TickRun();
    Check(objective.spawned&&objective.enemies.Count==3,tag+" guards spawn on approach: "+objective.title);
    Check(!stage.TryInteract(),tag+" live guards block objective");
    game.Show(DungeonGame.Screen.Pause);Check(!stage.TryInteract(),tag+" pause blocks interaction");game.Show(DungeonGame.Screen.Play);
    foreach(var foe in objective.enemies.ToArray())Damage(foe,99999);
    Check(stage.TryInteract(),tag+" cleared objective activates");
    int completed=stage.Completed;
    game.Show(DungeonGame.Screen.Pause);game.RetryCheckpoint();for(int i=0;i<3;i++)yield return null;
    Check(stage.Completed==completed,tag+" retry keeps objective snapshot");
   }
   Check(stage.GateOpen&&!stage.gate.activeSelf&&CampaignProgress.CheckpointWave==3,tag+" objectives open gate and save boss checkpoint");
   Check(Vector3.Distance(game.player.transform.position,stage.bossCheckpoint.position)<2,tag+" retry restores authored boss position");
   Place(stage.chest.position+Vector3.back*2);stage.TickRun();
   if(!stage.ChestClaimed){Check(!stage.TryInteract(),tag+" treasure guard blocks reward");foreach(var foe in game.foes.Where(f=>!f.dead&&f.optional).ToArray())Damage(foe,99999);Check(stage.TryInteract(),tag+" treasure can be collected");}
   Check(stage.ChestClaimed&&!stage.TryInteract(),tag+" treasure cannot be collected twice");
   game.Show(DungeonGame.Screen.Pause);game.RetryCheckpoint();for(int i=0;i<2;i++)yield return null;Check(stage.ChestClaimed,tag+" treasure state survives retry");
   game.testing=false;game.hp=game.maxHp;game.Hurt(5);Check(game.hp<game.maxHp,tag+" real damage remains enabled outside test protection");game.testing=true;
   Place(stage.bossTrigger.position);stage.TickRun();Check(game.foes.Count(f=>f.boss&&!f.dead)==1&&game.wave==3,tag+" final encounter spawns exactly one boss");stage.TickRun();Check(game.foes.Count(f=>f.boss&&!f.dead)==1,tag+" boss trigger cannot duplicate spawn");
   var boss=game.foes.First(f=>f.boss&&!f.dead);Damage(boss,99999);Check(game.IsFinishing,tag+" boss death starts finisher");
   var cinematicBone=game.motion.Bone("hand_r");var previousRotation=cinematicBone.rotation;float cinematicTravel=0;while(game.IsFinishing&&game.FinisherAge<.55f){yield return null;cinematicTravel+=Quaternion.Angle(previousRotation,cinematicBone.rotation);previousRotation=cinematicBone.rotation;}Check(cinematicTravel>1,tag+" cinematic rig continues animating after combat input is suspended");game.SkipFinisher();for(int i=0;i<3;i++)yield return null;
   Check(game.screen==DungeonGame.Screen.Win&&CampaignProgress.IsCompleted(chapter),tag+" finisher completes chapter");
   Check(game.HasNextChapter==(chapter<6),tag+" next chapter availability");
  }
  var original=Travel(0,0);while(original.MoveNext())yield return null;
  Check(!game.Expansion&&game.wave==1&&game.foes.Count(f=>!f.optional)==3,"Original village retains first wave");
  foreach(var foe in game.foes.ToArray())Damage(foe,99999);for(int i=0;i<170;i++)yield return null;
  Check(game.wave==2&&CampaignProgress.CheckpointWave==2,"Original village retains wave progression");
 }
 static void CheckSword(string label,bool report=true){var sword=game.player.GetComponentsInChildren<Transform>().First(t=>t.name=="Kusanagi / hand-mounted blade");var renderer=sword.GetComponent<MeshRenderer>();float length=Vector3.Distance(sword.TransformPoint(Vector3.up*1.16f),sword.TransformPoint(Vector3.down*.22f));float grip=Vector3.Distance(sword.position,game.motion.Bone("hand_r").position);bool valid=Mathf.Abs(length-1.38f)<.02f&&grip<.08f&&renderer.bounds.size.magnitude<1.5f;if(!valid)throw new Exception(label+" sword length="+length+" grip="+grip+" bounds="+renderer.bounds.size);if(report)notes.Add(label+" sword length="+length+" m; grip="+grip+" m; inherited hand scale="+game.motion.Bone("hand_r").lossyScale);}
 static void Finish(bool passed,string reason){if(finishing)return;finishing=true;SessionState.SetBool(Flag,false);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;Time.captureDeltaTime=0;CampaignProgress.EndTest();
  bool success=passed&&errors.Count==0;File.WriteAllText("Documentation/ExpansionReviewReport.txt","Passed="+success+"\nUTC="+DateTime.UtcNow.ToString("O")+"\nMethod=Runtime flow, teleports and forced enemy damage; not balance or full traversal testing\nUserProgress=TestMode isolated\nReason="+reason+"\n"+string.Join("\n",notes)+"\nERRORS\n"+string.Join("\n",errors));Debug.Log("EXPANSION_REVIEW_"+(success?"PASS":"FAIL"));EditorTaskBridge.Finish(success);
 }
}
}
