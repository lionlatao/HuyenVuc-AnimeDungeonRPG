using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEditor;
using Object=UnityEngine.Object;
using UnityEditor.SceneManagement;
namespace AnimeDungeon {
[InitializeOnLoad] public static class CampaignVerify {
 // This bot traverses the original wave chapters. Objective chapters use
 // ExpansionReview; do not report its teleports as a normal-health playthrough.
 const int WaveChapterCount=3;
 static int Hero=>SessionState.GetInt("AD.CampaignHero",0);
 public static void RunSasuke(){SessionState.SetInt("AD.CampaignHero",1);Run();}
 public static void RunReze(){SessionState.SetInt("AD.CampaignHero",2);Run();}
 static DungeonGame game;static int frame,last=-1,chapter=-1,phase;static float attackAt,started,minimum=120;static bool error;static Vector2 move;static readonly List<string> checks=new();static readonly HashSet<int> patterns=new();
 static readonly FieldInfo Yaw=typeof(DungeonGame).GetField("yaw",BindingFlags.NonPublic|BindingFlags.Instance);
 static CampaignVerify(){if(SessionState.GetBool("AD.CampaignTest",false)){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void IsolateProfile(){if(SessionState.GetBool("AD.CampaignTest",false))CampaignProgress.BeginTest();}
 public static void Run(){EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);SessionState.SetBool("AD.CampaignTest",true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
 static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)error=true;}
 static void Check(bool condition,string message){if(!condition)throw new Exception(message);checks.Add(message);Debug.Log("CAMPAIGN_PASS "+message);}
 static Button ButtonNamed(string name)=>Object.FindObjectsByType<Button>(FindObjectsSortMode.None).First(b=>b.name==name);
 static void Tick(){if(!EditorApplication.isPlaying||last==Time.frameCount)return;last=Time.frameCount;frame++;Time.captureDeltaTime=1f/60;HeadlessTestGraphics.Apply();try{
 if(phase==0&&frame>45){game=Object.FindFirstObjectByType<DungeonGame>();CampaignProgress.BeginTest();Check(CampaignProgress.Unlocked==0&&!CampaignProgress.IsUnlocked(1),"Fresh campaign locks later chapters");game.OpenChapters();Check(ButtonNamed("Chapter 1").interactable&&!ButtonNamed("Chapter 2").interactable&&!ButtonNamed("Chapter 3").interactable,"Chapter cards show lock state");ButtonNamed("Chapter 1").onClick.Invoke();game.Select(Hero);ButtonNamed("START GAME    →").onClick.Invoke();Check(game.IsPlaying,"Chapter select to hero select to gameplay");started=Time.time;phase=1;}
 else if(phase==1){var current=Object.FindFirstObjectByType<DungeonGame>();if(!current)return;game=current;if(game.screen==DungeonGame.Screen.Win){ProcessVictory();return;}if(!game.IsPlaying)return;if(chapter!=game.LevelIndex){chapter=game.LevelIndex;patterns.Clear();attackAt=Time.time;game.SendMessage("OnApplicationFocus",false);Check(game.selected==Hero&&game.player.name=="Player","Hero survives chapter transition "+(chapter+1));Check(game.layout&&game.layout.chapter==chapter,"Saved stage layout "+(chapter+1));Check(SceneManager.GetActiveScene().path==CampaignProgress.Scenes[chapter],"Correct scene loaded "+(chapter+1));Check(game.foes.Count==3+chapter,"First wave population "+(chapter+1));Check(game.layout.mobs.Length==(chapter==2?2:1),"Chapter-specific enemy roster "+chapter);if(chapter==2)Check(game.foes.Any(f=>f.skin&&f.skin.zombieMotion)&&game.foes.Any(f=>f.skin&&!f.skin.zombieMotion),"Station uses both real humanoid monster rigs");Check(!game.testing,"Normal health, no invulnerability test flag "+(chapter+1));
 if(chapter>0){game.hp=1;game.Hurt(500);Check(game.screen==DungeonGame.Screen.Lost,"Death UI on chapter "+(chapter+1));ButtonNamed("TRY AGAIN").onClick.Invoke();Check(game.IsPlaying&&game.LevelIndex==chapter&&game.hp==game.maxHp,"Retry stays in chapter "+(chapter+1));}
 game.movementProvider=()=>move;RouteGroundCheck();}
 if(game.screen==DungeonGame.Screen.Lost)throw new Exception("Normal-health bot died in chapter "+(chapter+1));
 float y=game.player.transform.position.y;CheckWithoutLog(y>-.25f&&y<.7f,"Grounding failed chapter "+chapter+" y="+y);minimum=Mathf.Min(minimum,game.hp);
 if(game.hp<90&&game.energy>=35)game.UseSkill(3);
 var foe=game.foes.Where(f=>!f.dead&&f.go).OrderBy(f=>(f.go.transform.position-game.player.transform.position).sqrMagnitude).FirstOrDefault();
 if(foe==null){var destination=new Vector3(0,0,game.layout.bossGate+5);var d=destination-game.player.transform.position;d.y=0;Aim(d);move=d.magnitude>1?Vector2.up:Vector2.zero;}
 else {if(foe.boss&&foe.attacking)patterns.Add(foe.pattern);var d=foe.go.transform.position-game.player.transform.position;d.y=0;Aim(d);move=d.magnitude>2.3f?Vector2.up:Vector2.zero;if(foe.attacking&&foe.windup-Time.time<.18f&&foe.windup>Time.time&&game.energy>=15)game.Dodge();
 if((!foe.boss||patterns.Count==3)&&Time.time>=attackAt){attackAt=Time.time+.37f;game.Attack();if(game.energy>60)game.UseSkill(0);if(game.energy>75)game.UseSkill(1);if(game.energy>95)game.UseSkill(2);}}
 if(game.screen==DungeonGame.Screen.Win)throw new Exception("Victory unexpectedly processed inside play branch");
 }
 if(phase==1&&game&&game.screen==DungeonGame.Screen.Win){move=Vector2.zero;Check(patterns.Count==3,"Three boss patterns in chapter "+(chapter+1));Check(game.kills==8+chapter*2,"All waves and boss defeated in chapter "+(chapter+1));Check(CampaignProgress.Unlocked==Mathf.Min(CampaignProgress.Scenes.Length-1,chapter+1),"Next chapter unlocked "+(chapter+1));if(chapter+1<WaveChapterCount){ButtonNamed("NEXT CHAPTER  →").onClick.Invoke();Check(CampaignProgress.Loading,"Next chapter loads from victory button");}else{game.OpenChapters();Check(Enumerable.Range(1,WaveChapterCount+1).All(i=>ButtonNamed("Chapter "+i).interactable),"Wave chapters and first objective chapter unlocked");Finish();}}
 if(frame>20000)throw new Exception("Campaign test exceeded simulation budget");
 }catch(Exception exception){Debug.LogException(exception);Finish(false);}}
 static void ProcessVictory(){move=Vector2.zero;Check(patterns.Count==3,"Three boss patterns in chapter "+(chapter+1));Check(game.kills==8+chapter*2,"All waves and boss defeated in chapter "+(chapter+1));Check(CampaignProgress.Unlocked==Mathf.Min(CampaignProgress.Scenes.Length-1,chapter+1),"Next chapter unlocked "+(chapter+1));if(chapter+1<WaveChapterCount){ButtonNamed("NEXT CHAPTER  →").onClick.Invoke();Check(CampaignProgress.Loading,"Next chapter loads from victory button");}else{game.OpenChapters();Check(Enumerable.Range(1,WaveChapterCount+1).All(i=>ButtonNamed("Chapter "+i).interactable),"Wave chapters and first objective chapter unlocked");Finish();}}
 static void Aim(Vector3 d){if(d.sqrMagnitude<.001f)return;Yaw.SetValue(game,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg);game.player.transform.rotation=Quaternion.LookRotation(d);}
 static void CheckWithoutLog(bool ok,string message){if(!ok)throw new Exception(message);}
 static void RouteGroundCheck(){for(float z=0;z<=game.layout.bossPosition.z;z+=3){CheckWithoutLog(Physics.Raycast(new Vector3(0,2,z),Vector3.down,out var hit,3,1<<0)&&hit.point.y>-.2f&&hit.point.y<.5f,"Route has floor at "+z);}Check(true,"Continuous collider floor along chapter "+(chapter+1));}
 static void Finish(bool success=true){SessionState.SetBool("AD.CampaignTest",false);EditorApplication.update-=Tick;move=Vector2.zero;bool passed=success&&!error;File.WriteAllText("Documentation/CampaignPlaytest_"+new[]{"Naruto","Sasuke","Reze"}[Hero]+".txt","Passed="+passed+"\nNormalHealth=True\nScope=Original wave chapters 1-3; objective flow covered separately by ExpansionReview\nChosenHero="+new[]{"Naruto","Sasuke","Reze"}[Hero]+"\nMinimumHP="+minimum+"\nSimulatedSeconds="+(Time.time-started)+"\n"+string.Join("\n",checks));CampaignProgress.EndTest();Debug.Log("CAMPAIGN_VERIFY_"+(passed?"PASS":"FAIL"));EditorApplication.Exit(passed?0:1);}
}
}

