using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace AnimeDungeon {
[InitializeOnLoad]public static class DungeonVerify {
 static DungeonGame game;static int frames,stage,heroIndex,attacks;static float started,nextAttack,stageTime,nextLog;static double absoluteStart;static bool errors;static bool survival;static int dodges;static float minHp=999;static readonly HashSet<int> bossPatterns=new();static readonly List<string> checks=new();static FieldInfo yaw=typeof(DungeonGame).GetField("yaw",BindingFlags.Instance|BindingFlags.NonPublic);
 static DungeonVerify(){survival=SessionState.GetBool("AD.Survival",false);if(SessionState.GetBool("AD.Verify",false)){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}}
 static void Log(string text,string stack,LogType type){if(type==LogType.Exception||type==LogType.Error)errors=true;}
 public static void RunSurvival(){SessionState.SetBool("AD.Survival",true);Run();}
 public static void Run(){HeadlessTestGraphics.Apply();EditorSceneManager.OpenScene("Assets/AnimeDungeon/Scenes/MainMenu.unity");SessionState.SetBool("AD.Verify",true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
 static void Check(bool ok,string text){if(!ok)throw new Exception("CHECK FAILED: "+text);checks.Add(text);Debug.Log("PLAYTEST_PASS "+text);}
 static void Keys(bool forward){if(game)game.movementProvider=()=>forward?Vector2.up:Vector2.zero;}
 static void Tick(){if(!EditorApplication.isPlaying)return;HeadlessTestGraphics.Apply();if(++frames<80)return;try{
 if(stage==0){game=UnityEngine.Object.FindFirstObjectByType<DungeonGame>();CampaignProgress.BeginTest();Check(game!=null,"Game scene loaded");started=Time.realtimeSinceStartup;absoluteStart=EditorApplication.timeSinceStartup;game.OpenSelect();Check(game.screen==DungeonGame.Screen.Select,"Menu to roster");heroIndex=0;game.Select(0);stage=1;stageTime=Time.time;}
 else if(stage==1&&Time.time-stageTime>.3f){int i=heroIndex;game.Select(i);game.Begin();Check(game.player!=null,"Spawn hero "+game.names[i]);var skin=game.player.GetComponentsInChildren<SkinnedMeshRenderer>().OrderByDescending(s=>s.bones.Length).First();Check(skin&&skin.bones.Length>10,"Real skinned mesh "+game.names[i]);var renderers=game.player.GetComponentsInChildren<Renderer>();Check(!renderers.Any(r=>r.name=="Cylinder"),"No pedestal "+game.names[i]);var rig=game.motion;rig.Pose("Idle_Loop",.5f);var bone=skin.bones.FirstOrDefault(t=>t.name=="DEF-upper_arm.L"||t.name=="mixamorig:LeftArm");var elbow=skin.bones.FirstOrDefault(t=>t.name=="DEF-forearm.L"||t.name=="mixamorig:LeftForeArm");Check(bone&&elbow&&(elbow.position-bone.position).normalized.y<-.45f,"Relaxed arm "+game.names[i]);heroIndex++;stageTime=Time.time;if(heroIndex>=3){game.selected=0;game.Begin();float before=game.hp;game.Hurt(10);Check(game.hp==before-10,"Player takes damage");game.energy=100;Check(game.UseSkill(3)&&game.hp==game.maxHp,"F heals");Check(!game.UseSkill(3),"Cooldown prevents repeated cast");game.Show(DungeonGame.Screen.Pause);Check(Time.timeScale==0,"Pause freezes game");game.TogglePause();Check(Time.timeScale==1,"Resume restores time");game.testing=!survival;stage=2;}}
 else if(stage==2){if(EditorApplication.timeSinceStartup-absoluteStart>140)throw new Exception("Playthrough timeout");if(Time.realtimeSinceStartup>nextLog){nextLog=Time.realtimeSinceStartup+5;Debug.Log("E2E_PROGRESS wave="+game.wave+" foes="+game.foes.Count+" pos="+game.player.transform.position+" t="+Time.time+" state="+game.screen+" patterns="+string.Join(",",bossPatterns));}CheckGround();minHp=Mathf.Min(minHp,game.hp);if(survival&&game.screen==DungeonGame.Screen.Lost)throw new Exception("Normal-health playthrough defeated");if(survival&&game.hp<85&&game.energy>=35)game.UseSkill(3);if(game.screen==DungeonGame.Screen.Win){Keys(false);Check(bossPatterns.Count==3,"All 3 Cerberus attack patterns observed");Check(game.kills>=8,"Two waves and Cerberus defeated");if(survival)Check(dodges>0,"Dodging with normal health");VisualProbe.Capture(survival?"Survival_Victory":"Playtest_Victory");game.Begin();Check(game.hp==game.maxHp&&game.wave==1&&game.foes.Count==3,"Restart resets state");game.testing=false;game.hp=1;game.Hurt(300);Check(game.screen==DungeonGame.Screen.Lost,"Death screen");VisualProbe.Capture("Playtest_Defeat");game.Begin();Check(game.screen==DungeonGame.Screen.Play,"Retry from death");stage=3;stageTime=Time.time;}
 else{var f=game.foes.Where(f=>!f.dead&&f.go).OrderBy(f=>(f.go.transform.position-game.player.transform.position).sqrMagnitude).FirstOrDefault();if(f==null){var delta=new Vector3(0,0,44)-game.player.transform.position;delta.y=0;if(delta.sqrMagnitude>.3f){yaw.SetValue(game,Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg);Keys(true);}else Keys(false);}else{
 if(survival&&f.attacking&&f.windup-Time.time<.2f&&f.windup>Time.time&&game.energy>=15){game.Dodge();dodges++;}
 var delta=f.go.transform.position-game.player.transform.position;delta.y=0;yaw.SetValue(game,Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg);game.player.transform.rotation=Quaternion.LookRotation(delta.sqrMagnitude>.01f?delta:Vector3.forward);Keys(delta.magnitude>2.3f);
 if(f.boss){if(f.attacking)bossPatterns.Add(f.pattern);if(bossPatterns.Count<3)return;}
 if(Time.time>=nextAttack){nextAttack=Time.time+.37f;game.Attack();attacks++;if(game.energy>(survival?60:35))game.UseSkill(0);if(game.energy>(survival?75:35))game.UseSkill(1);if(game.energy>(survival?95:70))game.UseSkill(2);}
 }}}
 else if(stage==3&&Time.time-stageTime>.5f){Keys(false);var p=game.player;var cc=p.GetComponent<CharacterController>();cc.enabled=false;p.transform.position=new Vector3(6.3f,.17f,8);cc.enabled=true;yaw.SetValue(game,-90f);game.UpdateCamera(true);var target=p.transform.position+Vector3.up*1.35f;Check(!Physics.Linecast(target,game.view.transform.position,1<<0),"Camera not occluded near building");Check(Vector3.Distance(target,game.view.transform.position)<5,"Camera stays near hero");Finish();}
 if(Time.realtimeSinceStartup-started>160)throw new Exception("Playthrough timeout wave="+game.wave+" hp="+game.hp+" enemies="+game.foes.Count);
 }catch(Exception e){Debug.LogException(e);Finish(false);}}
 static float minY=100,maxY=-100;static void CheckGround(){minY=Mathf.Min(minY,game.player.transform.position.y);maxY=Mathf.Max(maxY,game.player.transform.position.y);if(minY<-.5f||maxY>1)throw new Exception("Grounding out of range "+minY+"/"+maxY);}
 static void Finish(bool success=true){CampaignProgress.EndTest();SessionState.SetBool("AD.Verify",false);SessionState.SetBool("AD.Survival",false);EditorApplication.update-=Tick;Keys(false);bool passed=success&&!errors;Directory.CreateDirectory("Documentation");File.WriteAllText(survival?"Documentation/SurvivalPlaytestReport.txt":"Documentation/PlaytestReport.txt","NormalHealth="+survival+"\nMinimumHP="+minHp+"\nDodgeRequests="+dodges+"\nPassed="+passed+"\nElapsed="+(Time.realtimeSinceStartup-started)+"\nAttacks="+attacks+"\nPlayerY="+minY+".."+maxY+"\nBossPatterns="+string.Join(",",bossPatterns)+"\n"+string.Join("\n",checks));Debug.Log("ANIME_DUNGEON_E2E_"+(passed?"PASS":"FAIL"));EditorApplication.Exit(passed?0:1);}
}
}








