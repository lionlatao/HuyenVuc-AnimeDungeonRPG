using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;
namespace AnimeDungeon {
[InitializeOnLoad]public static class MenuVisual {
 static DungeonGame game;static int frames,last=-1,phase;static float since;static bool errors;static readonly List<string> report=new();
 static MenuVisual(){if(SessionState.GetBool("AD.MenuVisual",false)){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}}
 public static void Run(){QualitySettings.globalTextureMipmapLimit=1;EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);SessionState.SetBool("AD.MenuVisual",true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
 static void Log(string text,string stack,LogType type){if(type==LogType.Exception||type==LogType.Error)errors=true;}
 public static void Capture(string name,int width,int height){
 Directory.CreateDirectory("Documentation/Screenshots");var c=Object.FindFirstObjectByType<DungeonGame>().view;var previous=c.targetTexture;var active=RenderTexture.active;var rt=new RenderTexture(width,height,24);c.targetTexture=rt;var ui=Object.FindFirstObjectByType<DungeonUI>();if(ui.UICamera)ui.UICamera.targetTexture=rt;
 foreach(var scale in Object.FindObjectsByType<CanvasScaler>(FindObjectsSortMode.None))typeof(CanvasScaler).GetMethod("Handle",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(scale,null);
 Canvas.ForceUpdateCanvases();c.Render();RenderTexture.active=rt;var tex=new Texture2D(width,height,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,width,height),0,0);tex.Apply();File.WriteAllBytes("Documentation/Screenshots/"+name+".png",tex.EncodeToPNG());
 foreach(var t in Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Where(t=>t.gameObject.activeInHierarchy&&!string.IsNullOrWhiteSpace(t.text))){if(t.preferredHeight>t.rectTransform.rect.height+2)report.Add("OVERFLOW "+name+": "+t.text.Replace('\n',' ') +" needs="+t.preferredHeight+" available="+t.rectTransform.rect.height);}
 c.targetTexture=previous;if(ui.UICamera)ui.UICamera.targetTexture=null;RenderTexture.active=active;Object.DestroyImmediate(tex);Object.DestroyImmediate(rt);report.Add("CAPTURE "+name+" "+width+"x"+height);Debug.Log("CAPTURED "+name);
 }
 static void CaptureBoth(string name){Capture(name+"_1080",1920,1080);Capture(name+"_1440",2560,1440);}
 static void Next(){since=Time.unscaledTime;phase++;}
 static void Tick(){if(!EditorApplication.isPlaying||last==Time.frameCount)return;last=Time.frameCount;frames++;Time.captureDeltaTime=1f/60;try{
 if(phase==0&&frames>45){CampaignProgress.BeginTest();game=Object.FindFirstObjectByType<DungeonGame>();game.Show(DungeonGame.Screen.Menu);Next();}
 else if(Time.unscaledTime-since>1){
 if(phase==1){CaptureBoth("MainMenu_Premium");game.OpenChapters();Next();}
 else if(phase==2){CaptureBoth("Campaign_Locked");CampaignProgress.Complete(0);CampaignProgress.RecordWave(1,1);game.Show(DungeonGame.Screen.Chapters);Next();}
 else if(phase==3){CaptureBoth("Campaign_Progress");CampaignProgress.Complete(1);CampaignProgress.Complete(2);game.Show(DungeonGame.Screen.Chapters);Next();}
 else if(phase==4){CaptureBoth("Campaign_Completed");game.Show(DungeonGame.Screen.Settings);Next();}
 else if(phase==5){CaptureBoth("Settings_Premium");game.OpenSelect();game.Select(0);Next();}
 else if(phase==6){CaptureBoth("CharacterSelect_Typography");game.Begin();game.testing=true;Next();}
 else if(phase==7||phase==8||phase==9){CaptureBoth(game.names[game.selected]+"_SkillHUD");Object.FindFirstObjectByType<DungeonUI>().ShowSkillTooltip(phase==8?3:0);Capture(game.names[game.selected]+"_SkillTooltip",1920,1080);if(phase<9){game.OpenSelect();game.Select(phase-6);game.Begin();game.testing=true;}Next();}
 else if(phase==10){game.Show(DungeonGame.Screen.Loading);Next();}
 else if(phase==11){CaptureBoth("Loading_Premium");Finish();}
 }
 if(frames>2500)throw new Exception("Menu render timed out");
 }catch(Exception ex){Debug.LogException(ex);Finish(false);}}
 static void Finish(bool passed=true){SessionState.SetBool("AD.MenuVisual",false);EditorApplication.update-=Tick;CampaignProgress.EndTest();bool pass=passed&&!errors;File.WriteAllText("Documentation/MenuVisualReport.txt","RuntimeErrors="+errors+"\nGraphics="+SystemInfo.graphicsDeviceType+"\nTestTextureMipmapLimit="+QualitySettings.globalTextureMipmapLimit+"\n"+string.Join("\n",report));Debug.Log("MENU_VISUAL_"+(pass?"PASS":"FAIL"));EditorApplication.Exit(pass?0:1);}
}
}
