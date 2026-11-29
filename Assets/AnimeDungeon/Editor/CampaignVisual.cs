using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Object=UnityEngine.Object;
namespace AnimeDungeon {
[InitializeOnLoad]public static class CampaignVisual {
 static DungeonGame game;static int frame,last=-1,step,chapter=-1;static float since;static bool error;
 static CampaignVisual(){if(SessionState.GetBool("AD.CampaignVisual",false)){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}}
 public static void Run(){QualitySettings.globalTextureMipmapLimit=1;EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);SessionState.SetBool("AD.CampaignVisual",true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
 static void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)error=true;}
 static void Warp(float z){var cc=game.player.GetComponent<CharacterController>();cc.enabled=false;game.player.transform.position=new Vector3(0,.2f,z);cc.enabled=true;game.UpdateCamera(true);}
 static void Tick(){if(!EditorApplication.isPlaying||last==Time.frameCount)return;last=Time.frameCount;frame++;Time.captureDeltaTime=1f/60;try{
 if(step==0&&frame>45){CampaignProgress.BeginTest();CampaignProgress.Complete(0);CampaignProgress.Complete(1);game=Object.FindFirstObjectByType<DungeonGame>();game.OpenSelect();game.Select(0);game.Begin();step=1;}
 if(step==1){var current=Object.FindFirstObjectByType<DungeonGame>();if(!current||!current.IsPlaying)return;game=current;if(chapter!=game.LevelIndex){chapter=game.LevelIndex;game.testing=true;game.noticeUntil=0;game.enabled=false;since=Time.time;step=2;}}
 else if(step==2&&Time.time-since>.5f){game.UpdateCamera(true);VisualProbe.Capture("Chapter"+(chapter+1)+"_Entrance");var canvases=Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);foreach(var c in canvases)c.enabled=false;game.view.transform.position=chapter==2?new Vector3(5,3.4f,-2):new Vector3(0,6.5f,-6);game.view.transform.LookAt(new Vector3(0,chapter==2?2:3,chapter==2?19:25));VisualProbe.Capture("Chapter"+(chapter+1)+"_Overview");foreach(var c in canvases)c.enabled=true;Warp(chapter==0?30:chapter==1?40:36);since=Time.time;step=3;}
 else if(step==3&&Time.time-since>.4f){VisualProbe.Capture("Chapter"+(chapter+1)+"_Midpoint");foreach(var f in game.foes)if(f.go)Object.Destroy(f.go);game.foes.Clear();game.wave=3;Warp(game.layout.bossPosition.z-9);game.SpawnEnemy(game.layout.bossPosition,true,0);var boss=game.foes[0];boss.anim.Play(boss.anim.boss?"idleBreathe":"idle");game.Show(DungeonGame.Screen.Play);since=Time.time;step=4;}
 else if(step==4&&Time.time-since>.6f){VisualProbe.Capture("Chapter"+(chapter+1)+"_BossArena");if(chapter<2){game.enabled=true;game.OpenChapters();game.ChooseChapter(chapter+1);game.Begin();step=1;}else Finish();}
 if(frame>3600)throw new Exception("Campaign visual timed out at "+step);
 }catch(Exception ex){Debug.LogException(ex);Finish(false);}}
 static void Finish(bool pass=true){SessionState.SetBool("AD.CampaignVisual",false);EditorApplication.update-=Tick;CampaignProgress.EndTest();File.WriteAllText("Documentation/CampaignVisualReport.txt","Passed="+(pass&&!error)+"\nGraphics="+SystemInfo.graphicsDeviceType+"\nMipmapLimit="+QualitySettings.globalTextureMipmapLimit);Debug.Log("CAMPAIGN_VISUAL_"+(pass&&!error?"PASS":"FAIL"));EditorTaskBridge.Finish(pass&&!error);}
}
}


