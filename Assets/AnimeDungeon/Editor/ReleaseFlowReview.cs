using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;
namespace AnimeDungeon {
[InitializeOnLoad]public static class ReleaseFlowReview {
 const string Flag="AD.ReleaseFlow";static IEnumerator routine;static DungeonGame game;static int last=-1,oldUnlocked;static double started;static bool finishing;static readonly List<string> notes=new(),errors=new();
 static ReleaseFlowReview(){if(SessionState.GetBool(Flag,false)){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;started=EditorApplication.timeSinceStartup;}}
 public static void Run(){SessionState.SetInt("AD.ReleaseMip",QualitySettings.globalTextureMipmapLimit);QualitySettings.globalTextureMipmapLimit=1;EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);SessionState.SetBool(Flag,true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;started=EditorApplication.timeSinceStartup;EditorApplication.isPlaying=true;}
 static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors.Add(message);}
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);notes.Add(message);Debug.Log("RELEASE_FLOW_PASS "+message);}
 static void Tick(){if(finishing)return;if(EditorApplication.timeSinceStartup-started>500){Finish(false,"Timeout");return;}if(!EditorApplication.isPlaying||last==Time.frameCount)return;last=Time.frameCount;Time.captureDeltaTime=1f/60;HeadlessTestGraphics.Apply();try{if(routine==null){game=Object.FindFirstObjectByType<DungeonGame>();if(!game)return;routine=Scenario();}if(!routine.MoveNext())Finish(true);}catch(Exception ex){Debug.LogException(ex);Finish(false,ex.GetBaseException().Message);}}
 static IEnumerator Wait(float seconds){float end=Time.unscaledTime+seconds;while(Time.unscaledTime<end)yield return null;}
 static Button B(string name)=>Object.FindObjectsByType<Button>(FindObjectsSortMode.None).First(b=>b.name==name&&b.gameObject.activeInHierarchy);
 static object Call(string method,params object[] args)=>typeof(DungeonGame).GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(game,args);
 static void Capture(string name,int width=1920,int height=1080){if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)MenuRealmReview.CaptureGame(game,name,width,height);}
 static IEnumerator Scenario(){
  for(int i=0;i<45;i++)yield return null;oldUnlocked=CampaignProgress.Unlocked;CampaignProgress.BeginTest();
  game.OpenHelp();var wait=Wait(.5f);while(wait.MoveNext())yield return null;Check(game.screen==DungeonGame.Screen.Help,"Main menu opens Vietnamese controls");Capture("Release_Help");game.CloseHelp();Check(game.screen==DungeonGame.Screen.Menu,"Help returns to originating menu");
  game.OpenSelect();game.Select(0);game.Begin();game.SendMessage("OnApplicationFocus",false);game.movementProvider=()=>Vector2.zero;Check(CampaignProgress.CheckpointWave==1,"Fresh run checkpoints wave one");
  // Clear the first wave through damage, then leave during the between-wave delay.
  foreach(var foe in game.foes.ToArray())Call("Damage",foe,9999f);for(int i=0;i<3;i++)yield return null;
  Check(CampaignProgress.CheckpointWave==2,"Defeating wave one saves the next checkpoint immediately");game.ReturnToMainMenu();game.ContinueJourney();for(int i=0;i<20;i++)yield return null;
  Check(game.IsPlaying&&game.wave==2&&game.foes.Count==4&&game.hp==game.maxHp&&game.energy>95,"Continue resumes wave two with full health, not the start of the chapter");
  Check(game.player.transform.position.z>20,"Checkpoint restores a safe forward position");
  var victim=game.foes[0];Call("Damage",victim,1f);for(int i=0;i<3;i++)yield return null;Capture("Release_Checkpoint_HUD");
  game.Show(DungeonGame.Screen.Pause);float time=Time.time,health=game.hp,mp=game.energy;Vector3 pos=victim.go.transform.position;Capture("Release_Pause");
  game.OpenSettings();wait=Wait(.5f);while(wait.MoveNext())yield return null;Check(game.SimulationPaused&&Mathf.Approximately(Time.time,time),"Opening in-game settings keeps simulation paused");
  game.Attack();game.Dodge();game.Hurt(40);Check(!game.UseSkill(0)&&game.hp==health&&game.energy==mp&&victim.go.transform.position==pos,"Pause blocks attacks, damage, dodge and skill costs");
  Check(B("Settings.Display")&&B("Settings.Resolution")&&B("Settings.Quality"),"Real display, resolution and quality controls exist");Capture("Release_Settings_1080");Capture("Release_Settings_1440",2560,1440);game.CloseSettings();Check(game.screen==DungeonGame.Screen.Pause,"Settings returns to pause, not the main menu");
  game.OpenHelp();wait=Wait(.35f);while(wait.MoveNext())yield return null;Check(game.SimulationPaused&&Mathf.Approximately(Time.time,time),"Help keeps battle paused");game.CloseHelp();Check(game.screen==DungeonGame.Screen.Pause,"Combat help returns to pause");game.TogglePause();
  for(int i=0;i<12;i++)yield return null;Check(Time.time>time,"Resume advances simulation");
  game.testing=false;typeof(DungeonGame).GetField("invulnerable",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(game,0f);game.hp=1;game.Hurt(999);Check(game.screen==DungeonGame.Screen.Lost,"Real player death opens result screen");wait=Wait(.5f);while(wait.MoveNext())yield return null;Capture("Release_Defeat");
  B("TRY AGAIN").onClick.Invoke();for(int i=0;i<12;i++)yield return null;Check(game.IsPlaying&&game.wave==2&&game.hp==game.maxHp,"Retry returns to checkpoint two with clean combat state");
  foreach(var foe in game.foes.ToArray())Call("Damage",foe,9999f);for(int i=0;i<3;i++)yield return null;Check(CampaignProgress.CheckpointWave==3,"Wave two unlocks boss checkpoint");Capture("Release_Route_Guidance");
  game.ReturnToMainMenu();game.ContinueJourney();for(int i=0;i<50;i++)yield return null;Check(game.wave==3&&game.foes.Count==1&&game.foes[0].boss,"Boss checkpoint spawns only the boss");Capture("Release_Boss_Checkpoint");
  wait=Wait(1.8f);while(wait.MoveNext())yield return null;Call("Damage",game.foes[0],9999f);
  if(game.IsFinishing){wait=Wait(.55f);while(wait.MoveNext())yield return null;game.SkipFinisher();}
  for(int i=0;i<5;i++)yield return null;Check(game.screen==DungeonGame.Screen.Win&&CampaignProgress.Unlocked==1,"Boss victory unlocks the next chapter");wait=Wait(.5f);while(wait.MoveNext())yield return null;Capture("Release_Victory");
  Check(!Object.FindObjectsByType<EnemyChargeGlow>(FindObjectsSortMode.None).Any(),"Victory cleans hostile effects");
  game.ReturnToMainMenu();game.ContinueJourney();for(float deadline=Time.realtimeSinceStartup+30;Time.realtimeSinceStartup<deadline;){yield return null;var loaded=Object.FindFirstObjectByType<DungeonGame>();if(loaded&&loaded.LevelIndex==1&&loaded.IsPlaying){game=loaded;break;}}
  Check(game.LevelIndex==1&&game.wave==1&&game.selected==0,"Continue after victory travels to the unlocked scene");
  CampaignProgress.RecordCheckpoint(1,0,3);game.ReturnToMainMenu();for(float deadline=Time.realtimeSinceStartup+30;Time.realtimeSinceStartup<deadline;){yield return null;var loaded=Object.FindFirstObjectByType<DungeonGame>();if(loaded&&loaded.LevelIndex==0&&loaded.screen==DungeonGame.Screen.Menu){game=loaded;break;}}
  game.ContinueJourney();for(float deadline=Time.realtimeSinceStartup+30;Time.realtimeSinceStartup<deadline;){yield return null;var loaded=Object.FindFirstObjectByType<DungeonGame>();if(loaded&&loaded.LevelIndex==1&&loaded.IsPlaying){game=loaded;break;}}
  Check(game.LevelIndex==1&&game.wave==3&&game.foes.Count==1,"Checkpoint wave survives a cross-scene continue");
  game.ReturnToMainMenu();for(float deadline=Time.realtimeSinceStartup+30;Time.realtimeSinceStartup<deadline;){yield return null;var loaded=Object.FindFirstObjectByType<DungeonGame>();if(loaded&&loaded.LevelIndex==0&&loaded.screen==DungeonGame.Screen.Menu){game=loaded;break;}}
  wait=Wait(.7f);while(wait.MoveNext())yield return null;Capture("Release_MainMenu_Save");
 }
 static void Finish(bool passed,string reason=""){if(finishing)return;finishing=true;SessionState.SetBool(Flag,false);EditorApplication.update-=Tick;QualitySettings.globalTextureMipmapLimit=SessionState.GetInt("AD.ReleaseMip",0);CampaignProgress.EndTest();GamePreferences.ResetTest();bool save=oldUnlocked==CampaignProgress.Unlocked;bool success=passed&&errors.Count==0&&save;File.WriteAllText("Documentation/ReleaseFlowReport.txt","Passed="+success+"\nPlayerSaveUnchanged="+save+"\nGraphics="+SystemInfo.graphicsDeviceName+"\nReason="+reason+"\n"+string.Join("\n",notes)+"\nERRORS\n"+string.Join("\n",errors));Debug.Log("RELEASE_FLOW_"+(success?"PASS":"FAIL"));EditorTaskBridge.Finish(success);}
}
}
