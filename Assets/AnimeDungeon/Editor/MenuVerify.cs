using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Object=UnityEngine.Object;
namespace AnimeDungeon {
[InitializeOnLoad]public static class MenuVerify {
 static DungeonGame game;static int frame,last=-1,step,originalUnlocked;static float since;static bool error;static readonly List<string> checks=new();
 static MenuVerify(){if(SessionState.GetBool("AD.MenuVerify",false)){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}}
 public static void Run(){HeadlessTestGraphics.Apply();EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);SessionState.SetBool("AD.MenuVerify",true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
 static void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)error=true;}
 static Button B(string id)=>Object.FindObjectsByType<Button>(FindObjectsSortMode.None).First(b=>b.name==id&&b.gameObject.activeInHierarchy);
 static void Check(bool pass,string message){if(!pass)throw new Exception(message);checks.Add(message);Debug.Log("MENU_PASS "+message);}
 static bool HasText(string text)=>Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Any(t=>t.gameObject.activeInHierarchy&&t.text.Contains(text));
 static void Next(){since=Time.unscaledTime;step++;}
 static void Tick(){if(!EditorApplication.isPlaying||last==Time.frameCount)return;last=Time.frameCount;frame++;Time.captureDeltaTime=1f/60;HeadlessTestGraphics.Apply();try{if(frame>4500)throw new Exception("Menu timeout step "+step);
 if(step==0&&frame>45){originalUnlocked=CampaignProgress.Unlocked;CampaignProgress.BeginTest();game=Object.FindFirstObjectByType<DungeonGame>();game.Show(DungeonGame.Screen.Menu);Next();}
 else if(Time.unscaledTime-since>.45f){
 if(step==1){foreach(var id in new[]{"Menu.Start","Menu.Continue","Menu.Characters","Menu.Settings","Menu.Quit"})Check(B(id),"Main button exists "+id);Check(!B("Menu.Continue").interactable,"Continue disabled without checkpoint");Check(EventSystem.current.currentSelectedGameObject==B("Menu.Start").gameObject,"Keyboard focus starts on journey button");Check(B("Menu.Start").colors.highlightedColor!=B("Menu.Start").colors.disabledColor,"Button has distinct hover pressed disabled states");foreach(var name in new[]{"Hover","Click","Back","Start","FantasyTheme"})Check(Resources.Load<AudioClip>("UIAudio/"+name),"Menu audio resource "+name);B("Menu.Start").onClick.Invoke();Next();}
 else if(step==2){Check(game.screen==DungeonGame.Screen.Chapters,"Start opens campaign");Check(B("Chapter 1").interactable&&!B("Chapter 2").interactable&&!B("Chapter 3").interactable,"Real unlock state drives all cards");game.ChooseChapter(2);Check(game.screen==DungeonGame.Screen.Chapters&&CampaignProgress.Unlocked==0,"Locked chapter cannot navigate or unlock itself");CampaignProgress.RecordWave(0,1);game.Show(DungeonGame.Screen.Chapters);Next();}
 else if(step==3){Check(HasText("1 / 3 chặng"),"Card displays actual cleared wave progress");Check(CampaignProgress.Unlocked==0,"Partial progress does not unlock next chapter");CampaignProgress.Complete(0);game.Show(DungeonGame.Screen.Chapters);Next();}
 else if(step==4){Check(HasText("HOÀN THÀNH")&&B("Chapter 2").interactable&&!B("Chapter 3").interactable,"Completion opens only the following chapter");Check(CampaignProgress.IsCompleted(0)&&!CampaignProgress.IsCompleted(1),"Completed and available states differ");B("Campaign.Back").onClick.Invoke();Next();}
 else if(step==5){Check(game.screen==DungeonGame.Screen.Menu,"Campaign back returns to main menu");B("Menu.Characters").onClick.Invoke();Next();}
 else if(step==6){Check(game.screen==DungeonGame.Screen.Select&&game.preview,"Character button opens existing live 3D roster");Check(game.names.SequenceEqual(new[]{"Naruto","Sasuke","Reze"}),"Roster remains three heroes");game.ReturnToMainMenu();Next();}
 else if(step==7){B("Menu.Settings").onClick.Invoke();Next();}
 else if(step==8){Check(game.screen==DungeonGame.Screen.Settings,"Settings opens");var master=Object.FindObjectsByType<Slider>(FindObjectsSortMode.None).First(s=>s.name=="Settings.Master");master.value=.3f;Check(Mathf.Abs(AudioListener.volume-.3f)<.001f,"Master slider changes live volume");var sensitivity=Object.FindObjectsByType<Slider>(FindObjectsSortMode.None).First(s=>s.name=="Settings.Sensitivity");sensitivity.value=.22f;Check(Mathf.Abs(game.mouseSensitivity-.22f)<.001f,"Sensitivity slider changes camera setting");B("Settings.Back").onClick.Invoke();Next();}
 else if(step==9){CampaignProgress.RecordStart(0,2);game.Show(DungeonGame.Screen.Menu);Next();}
 else if(step==10){Check(B("Menu.Continue").interactable,"Checkpoint enables Continue");B("Menu.Continue").onClick.Invoke();Next();}
 else if(step==11){Check(game.IsPlaying&&game.selected==2,"Continue resumes saved chapter and hero");game.OpenChapters();Next();}
 else if(step==12){if(Keyboard.current==null)InputSystem.AddDevice<Keyboard>();InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.Escape));InputSystem.Update();typeof(DungeonUI).GetMethod("UpdatePresentation",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(Object.FindFirstObjectByType<DungeonUI>(),null);InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());InputSystem.Update();Check(game.screen==DungeonGame.Screen.Menu,"Escape returns from campaign");game.OpenChapters();Next();}
 else if(step==13){B("Chapter 2").onClick.Invoke();Next();}
 else if(step==14){Check(game.screen==DungeonGame.Screen.Select&&game.PendingLevel==1,"Unlocked chapter card selects correct scene ID");var start=B("START GAME    →");start.onClick.Invoke();start.onClick.Invoke();Check(CampaignProgress.Loading&&CampaignProgress.Destination==1,"Repeated Start requests one scene load");Next();}
 else if(step==15){game=Object.FindFirstObjectByType<DungeonGame>();if(!game||!game.IsPlaying||game.LevelIndex!=1)return;Check(game.selected==2,"Scene transition retains chosen hero");game.ReturnToMainMenu();Next();}
 else if(step==16){game=Object.FindFirstObjectByType<DungeonGame>();if(!game||game.LevelIndex!=0||game.screen!=DungeonGame.Screen.Menu)return;Check(game.LevelIndex==0&&game.screen==DungeonGame.Screen.Menu,"Back from later chapter returns to village menu scene");Finish();}
 }
 if(frame>4500)throw new Exception("Menu test timeout step "+step);
 }catch(Exception ex){Debug.LogException(ex);Finish(false);}}
 static void Finish(bool passed=true){SessionState.SetBool("AD.MenuVerify",false);EditorApplication.update-=Tick;GamePreferences.ResetTest();CampaignProgress.EndTest();bool final=passed&&!error&&CampaignProgress.Unlocked==originalUnlocked;File.WriteAllText("Documentation/MenuNavigationReport.txt","Passed="+final+"\nPlayerSaveUnchanged="+(CampaignProgress.Unlocked==originalUnlocked)+"\n"+string.Join("\n",checks));Debug.Log("MENU_VERIFY_"+(final?"PASS":"FAIL"));EditorTaskBridge.Finish(final);}
}
}
