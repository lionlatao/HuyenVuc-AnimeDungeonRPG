using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
namespace AnimeDungeon {
[InitializeOnLoad] public static class EnemyCombatReview {
 const string Flag="AD.EnemyCombatReview";static IEnumerator routine;static DungeonGame game;static bool finishing;static int last=-1,originalUnlocked;static double started;
 static readonly List<string> notes=new(),errors=new();
 static EnemyCombatReview(){if(SessionState.GetBool(Flag,false)){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;started=EditorApplication.timeSinceStartup;}}
 public static void Run(){SessionState.SetInt("AD.EnemyReviewMip",QualitySettings.globalTextureMipmapLimit);QualitySettings.globalTextureMipmapLimit=1;EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);SessionState.SetBool(Flag,true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;started=EditorApplication.timeSinceStartup;EditorApplication.isPlaying=true;}
 static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors.Add(message);}
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);notes.Add(message);Debug.Log("ENEMY_PASS "+message);}
 static object Call(string name,params object[] args)=>typeof(DungeonGame).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(game,args);
 static void Set(string name,object value)=>typeof(DungeonGame).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(game,value);
 static void Tick(){if(finishing)return;if(EditorApplication.timeSinceStartup-started>900){Finish(false,"Timeout");return;}if(!EditorApplication.isPlaying||last==Time.frameCount)return;last=Time.frameCount;Time.captureDeltaTime=1f/60;HeadlessTestGraphics.Apply();try{if(routine==null){game=Object.FindFirstObjectByType<DungeonGame>();if(!game)return;routine=Scenario();}if(!routine.MoveNext())Finish(true);}catch(Exception ex){Debug.LogException(ex);Finish(false,ex.GetBaseException().Message);}}
 static IEnumerator Wait(float seconds){float end=Time.time+seconds;while(Time.time<end)yield return null;}
 static void Capture(string name){if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)MenuRealmReview.CaptureGame(game,name);}
 static void PlacePlayer(Vector3 pos){var cc=game.player.GetComponent<CharacterController>();cc.enabled=false;game.player.transform.position=pos;cc.enabled=true;Set("yaw",0f);Set("vertical",0f);game.player.transform.rotation=Quaternion.identity;game.UpdateCamera(true);}
 static void Clear(){foreach(var f in game.foes){f.dead=true;if(f.go)Object.Destroy(f.go);}game.foes.Clear();Call("ClearEnemyEffects");}
 static void PrepareAttack(DungeonGame.Foe foe,int pattern,float range,bool miss=false){
  Call("CancelEnemyAttack",foe);foe.moveVelocity=Vector3.zero;foe.recoverUntil=foe.stagger=0;foe.next=Time.time+1000;
  var cc=foe.controller;cc.enabled=false;foe.go.transform.position=new Vector3(0,.08f,22);cc.enabled=true;foe.go.transform.rotation=Quaternion.Euler(0,180,0);
  PlacePlayer(new Vector3(0,.08f,22-range));game.hp=game.maxHp;Set("invulnerable",0f);
  Call("BeginEnemyAttack",foe,pattern);
 }
 static IEnumerator Scenario(){
  for(int i=0;i<40;i++)yield return null;
  originalUnlocked=CampaignProgress.Unlocked;CampaignProgress.BeginTest();
  for(int chapter=0;chapter<3;chapter++){
   if(chapter>0){CampaignProgress.Destination=chapter;CampaignProgress.Hero=0;CampaignProgress.AutoStart=true;var op=SceneManager.LoadSceneAsync(CampaignProgress.Scenes[chapter]);while(!op.isDone)yield return null;for(int i=0;i<12;i++)yield return null;game=Object.FindFirstObjectByType<DungeonGame>();}
   else {game.OpenSelect();game.Select(0);game.Begin();}
   game.SendMessage("OnApplicationFocus",false);game.movementProvider=()=>Vector2.zero;
   Check(game.IsPlaying&&!game.testing,"Chapter "+chapter+": actual damage enabled, original scene");
   Clear();PlacePlayer(new Vector3(0,.08f,15));game.wave=3;game.SpawnEnemy(new Vector3(0,.08f,22),true,0);var boss=game.foes[0];boss.next=Time.time+1000;
   Check(boss.introUntil>Time.time&&boss.go.GetComponentsInChildren<SkinnedMeshRenderer>().Length>0,"Boss entrance uses real rig: "+boss.go.name);
   var wait=Wait(.65f);while(wait.MoveNext())yield return null;Capture("Enemy_C"+(chapter+1)+"_Entrance");
   Check(Object.FindObjectsByType<EnemyChargeGlow>(FindObjectsSortMode.None).Any(x=>x.entrance),"Boss arrival particles and ribbons active "+chapter);
   wait=Wait(1.5f);while(wait.MoveNext())yield return null;
   for(int pattern=0;pattern<3;pattern++){
    PrepareAttack(boss,pattern,pattern==0?3.4f:6);
    wait=Wait(.4f);while(wait.MoveNext())yield return null;
    Check(boss.attacking&&boss.windupEffect,"Readable boss windup "+chapter+" / "+pattern);
    if(pattern==1)Capture("Enemy_C"+(chapter+1)+"_Skill_Windup");
    wait=Wait(Mathf.Max(0,boss.windup-Time.time)+.09f);while(wait.MoveNext())yield return null;
    Vector3 chargeStart=boss.go.transform.position;
    Capture("Enemy_C"+(chapter+1)+"_Attack"+pattern);
    if(pattern==1){wait=Wait(.32f);while(wait.MoveNext())yield return null;Capture("Enemy_C"+(chapter+1)+"_Skill_Active");notes.Add("Active enemy particles "+chapter+": "+string.Join(",",Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None).Where(p=>p.name.StartsWith("Enemy / flame")).Select(p=>p.name+"="+p.particleCount)));
     float pausedAt=Time.time,pausedHP=game.hp;Vector3 pausedPosition=boss.go.transform.position;game.Show(DungeonGame.Screen.Pause);for(int i=0;i<30;i++)yield return null;
     Check(Mathf.Approximately(Time.time,pausedAt)&&game.hp==pausedHP&&boss.go.transform.position==pausedPosition,"Pause freezes boss attacks and damage "+chapter);game.Show(DungeonGame.Screen.Play);
    }
    if(pattern==2){Check(Vector3.Distance(chargeStart,new Vector3(0,.08f,22))<2.2f,"Charge starts with continuous motion, no teleport "+chapter);}
    wait=Wait(1.35f);while(wait.MoveNext())yield return null;
    Check(game.hp<game.maxHp,"Boss skill deals actual damage "+chapter+" / "+pattern+" hp="+game.hp);
    Check(!boss.attacking&&boss.recoverUntil<=Time.time+.7f,"Boss attack ends and recovers "+chapter+" / "+pattern);
    if(pattern==2)Check(boss.travel>3&&boss.travel<9,"Charge travels through controller "+chapter+" distance="+boss.travel);
    // Move after the aim locks; all three attacks must be avoidable.
    PrepareAttack(boss,pattern,pattern==0?3.4f:6);
    wait=Wait(Mathf.Max(0,boss.windup-Time.time)-.15f);while(wait.MoveNext())yield return null;
    PlacePlayer(new Vector3(5.5f,.08f,16));
    wait=Wait(1.7f);while(wait.MoveNext())yield return null;
    Check(Mathf.Approximately(game.hp,game.maxHp),"Sidestep avoids boss attack "+chapter+" / "+pattern);
   }
   // Test locomotion and close attacks on every actual chapter roster entry.
   for(int mob=0;mob<game.layout.mobs.Length;mob++){
    Clear();game.wave=1;PlacePlayer(new Vector3(0,.08f,10));game.SpawnEnemy(new Vector3(0,.08f,20),false,mob);var foe=game.foes[0];foe.next=Time.time+1000;
    var bones=foe.go.GetComponentsInChildren<SkinnedMeshRenderer>().SelectMany(s=>s.bones).Where(t=>t).Distinct().ToArray();var poses=bones.Select(b=>b.localRotation).ToArray();float peak=0;Vector3 start=foe.go.transform.position;
    for(int i=0;i<120;i++){yield return null;for(int j=0;j<bones.Length;j++)peak=Mathf.Max(peak,Quaternion.Angle(poses[j],bones[j].localRotation));}
    Check(peak>1&&foe.anim.ActiveClip!="procedural","Real locomotion animation "+chapter+" / "+mob+" clip="+foe.anim.ActiveClip+" peak="+peak);
    Check(Vector3.Distance(start,foe.go.transform.position)>2,"Monster follows with smooth controller movement "+chapter+" / "+mob);
    Check(foe.go.transform.position.y>-.25f,"Monster stays on floor "+chapter+" / "+mob);
    PrepareAttack(foe,0,2);wait=Wait(.25f);while(wait.MoveNext())yield return null;Capture("Enemy_C"+(chapter+1)+"_Mob"+mob+"_Windup");
    wait=Wait(Mathf.Max(0,foe.windup-Time.time)+.07f);while(wait.MoveNext())yield return null;Capture("Enemy_C"+(chapter+1)+"_Mob"+mob+"_Attack");
    wait=Wait(.5f);while(wait.MoveNext())yield return null;Check(game.hp<game.maxHp,"Monster melee connects "+chapter+" / "+mob);
    PrepareAttack(foe,0,2);float health=game.hp;Call("Damage",foe,1f);Check(!foe.attacking,"Player hit interrupts ordinary monster windup "+chapter+" / "+mob);
    wait=Wait(1);while(wait.MoveNext())yield return null;Check(game.hp==health,"Interrupted attack cannot deal late damage "+chapter+" / "+mob);
   }
  }
  Clear();game.ReturnToMainMenu();yield return null;
 }
 static void Finish(bool passed,string reason=""){
  if(finishing)return;finishing=true;SessionState.SetBool(Flag,false);EditorApplication.update-=Tick;QualitySettings.globalTextureMipmapLimit=SessionState.GetInt("AD.EnemyReviewMip",0);
  CampaignProgress.EndTest();bool saveUnchanged=CampaignProgress.Unlocked==originalUnlocked;bool success=passed&&errors.Count==0&&saveUnchanged;
  File.WriteAllText("Documentation/EnemyCombatReviewReport.txt","Passed="+success+"\nSaveUnchanged="+saveUnchanged+"\nGraphics="+SystemInfo.graphicsDeviceName+"\nReason="+reason+"\n"+string.Join("\n",notes)+"\nERRORS\n"+string.Join("\n",errors));Debug.Log("ENEMY_COMBAT_REVIEW_"+(success?"PASS":"FAIL"));EditorTaskBridge.Finish(success);
 }
}
}
