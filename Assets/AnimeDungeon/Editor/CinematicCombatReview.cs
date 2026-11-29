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
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace AnimeDungeon {
[InitializeOnLoad] public static class CinematicCombatReview {
 const string Flag="AD.CinematicReview";
 static DungeonGame game;static IEnumerator routine;static int last=-1,originalUnlocked;static double began;static bool ending;
 static readonly List<string> checks=new(),errors=new();
 static CinematicCombatReview(){if(SessionState.GetBool(Flag,false)){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;began=EditorApplication.timeSinceStartup;}}
 public static void Run(){SessionState.SetInt("AD.CinematicMip",QualitySettings.globalTextureMipmapLimit);QualitySettings.globalTextureMipmapLimit=1;EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);SessionState.SetBool(Flag,true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;began=EditorApplication.timeSinceStartup;EditorApplication.isPlaying=true;}
 static void Log(string message,string stack,LogType type){if(type==LogType.Exception||type==LogType.Error)errors.Add(message);}
 static void Check(bool pass,string message){if(!pass)throw new Exception(message);checks.Add(message);Debug.Log("CINEMATIC_PASS "+message);}
 static void Tick(){if(ending)return;if(EditorApplication.timeSinceStartup-began>500){Finish(false,"Timeout");return;}if(!EditorApplication.isPlaying||last==Time.frameCount)return;last=Time.frameCount;Time.captureDeltaTime=1f/60;HeadlessTestGraphics.Apply();try{if(routine==null){game=Object.FindFirstObjectByType<DungeonGame>();if(!game)return;routine=Scenario();}if(!routine.MoveNext())Finish(true);}catch(Exception ex){Debug.LogException(ex);Finish(false,ex.GetBaseException().Message);}}
 static IEnumerator Wait(float seconds){float stop=Time.unscaledTime+seconds;while(Time.unscaledTime<stop)yield return null;}
 static void Capture(string name,int width=1920,int height=1080){if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;foreach(var camera in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))if(camera.enabled&&camera.targetTexture)camera.Render();MenuRealmReview.CaptureGame(game,name,width,height);}
 static object Call(string name,params object[] args)=>typeof(DungeonGame).GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(game,args);
 static IEnumerator Scenario(){
  for(int i=0;i<40;i++)yield return null;originalUnlocked=CampaignProgress.Unlocked;CampaignProgress.BeginTest();
  for(int hero=0;hero<3;hero++){
   if(hero>0){CampaignProgress.Destination=hero;CampaignProgress.Hero=hero;CampaignProgress.AutoStart=true;var op=SceneManager.LoadSceneAsync(CampaignProgress.Scenes[hero]);while(!op.isDone)yield return null;for(int i=0;i<15;i++)yield return null;game=Object.FindFirstObjectByType<DungeonGame>();}
   else{game.OpenSelect();game.Select(hero);game.Begin();}
   game.testing=true;game.movementProvider=()=>Vector2.zero;game.SendMessage("OnApplicationFocus",false);
   foreach(var f in game.foes)f.stagger=Time.time+100;
   var wait=Wait(.6f);while(wait.MoveNext())yield return null;
   var health=Object.FindObjectsByType<RectTransform>(FindObjectsSortMode.None).First(r=>r.name=="Player health");
   Check(health.anchorMin==Vector2.up&&health.anchoredPosition.y<0,"Gold HP/MP portrait HUD anchors at upper left / "+hero);
   Capture("CombatGold_"+game.names[hero]+"_HUD");if(hero==0)Capture("CombatGold_HUD_1440",2560,1440);
   float mp=game.energy,cost=game.Skill(2).mp;game.cooldown[2]=0;
   Check(game.UseSkill(2),"Ultimate activates / "+hero);Check(Mathf.Abs(game.energy-(mp-cost))<.01f,"Ultimate preserves real MP cost / "+hero);
   Check(!game.UseSkill(2),"Cooldown blocks repeated cast / "+hero);
   while(Object.FindFirstObjectByType<HeroCutIn>()&&Object.FindFirstObjectByType<HeroCutIn>().Age<.32f)yield return null;
   var cut=Object.FindFirstObjectByType<HeroCutIn>();Check(cut&&cut.game.selected==hero&&!cut.finisher,"Distinct hero cut-in / "+hero+" state="+game.screen);
   if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)Check(cut.PortraitCamera&&cut.PortraitCamera.targetTexture,"Actual hero model renders in cut-in / "+hero);
   Capture("CombatGold_"+game.names[hero]+"_Ultimate");
   if(hero==0){game.TogglePause();yield return null;yield return null;Check(!Object.FindFirstObjectByType<HeroCutIn>(),"Pause clears ultimate portrait camera and overlay");game.TogglePause();}
   wait=Wait(1.4f);while(wait.MoveNext())yield return null;
   Check(!Object.FindFirstObjectByType<HeroCutIn>(),"Cut-in automatically disappears / "+hero);
   foreach(var f in game.foes){f.dead=true;if(f.go)Object.Destroy(f.go);}game.foes.Clear();game.wave=3;
   game.SpawnEnemy(game.player.transform.position+Vector3.forward*4,true,0);var boss=game.foes[0];boss.hp=1;boss.next=Time.time+100;boss.stagger=Time.time+100;
   int unlocked=CampaignProgress.Unlocked;game.energy=100;Array.Clear(game.cooldown,0,4);
   Check(game.UseSkill(2),"Lethal ultimate on chapter boss / "+hero);
   float deadline=Time.unscaledTime+2;while(!game.IsFinishing&&Time.unscaledTime<deadline)yield return null;
   Check(game.IsFinishing&&boss.dead&&boss.go,"Boss death enters cinematic and retains real model / "+hero);
   Check(Time.timeScale<1&&CampaignProgress.Unlocked==unlocked,"Slow motion precedes victory/save / "+hero);
   Check(!game.UseSkill(0)&&!game.Jump(),"Combat actions blocked during finisher / "+hero);
   var position=game.player.transform.position;float hp=game.hp;game.Hurt(999);game.Attack();game.Dodge();
   Check(game.hp==hp&&game.player.transform.position==position,"Cinematic blocks combat damage and dash / "+hero);
   wait=Wait(.36f);while(wait.MoveNext())yield return null;Capture("CombatGold_"+game.names[hero]+"_Finisher_Start");
   while(game.IsFinishing&&game.FinisherAge<1.14f)yield return null;
   Check(game.IsFinishing&&game.FinisherImpact,"Final strike, death pose and VFX fire / "+hero);Capture("CombatGold_"+game.names[hero]+"_Finisher_Impact");
   if(hero==1){game.SkipFinisher();Check(game.screen==DungeonGame.Screen.Win,"Skipping finisher still completes campaign");}
   else{deadline=Time.realtimeSinceStartup+30;while(game.IsFinishing&&Time.realtimeSinceStartup<deadline)yield return null;}
   Check(game.screen==DungeonGame.Screen.Win&&Mathf.Approximately(Time.timeScale,1),"Victory restores time and scene flow / "+hero);
   Check(CampaignProgress.IsUnlocked(Mathf.Min(2,hero+1)),"Correct next chapter unlock / "+hero);
   yield return null;yield return null;Check(!Object.FindFirstObjectByType<HeroCutIn>(),"No cut-in camera/model leak after finisher / "+hero);
  }
 }
 static void Finish(bool passed,string reason=""){
  if(ending)return;ending=true;SessionState.SetBool(Flag,false);EditorApplication.update-=Tick;Time.timeScale=1;CampaignProgress.EndTest();
  bool unchanged=CampaignProgress.Unlocked==originalUnlocked,ok=passed&&unchanged&&errors.Count==0;QualitySettings.globalTextureMipmapLimit=SessionState.GetInt("AD.CinematicMip",0);
  File.WriteAllText("Documentation/CinematicCombatReport.txt","Passed="+ok+"\nPlayerSaveUnchanged="+unchanged+"\nGraphics="+SystemInfo.graphicsDeviceName+"\nReason="+reason+"\n"+string.Join("\n",checks)+"\nERRORS\n"+string.Join("\n",errors));Debug.Log("CINEMATIC_REVIEW_"+(ok?"PASS":"FAIL"));EditorTaskBridge.Finish(ok);
 }
}
}
