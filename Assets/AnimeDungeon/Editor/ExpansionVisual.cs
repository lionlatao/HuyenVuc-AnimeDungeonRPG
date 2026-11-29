using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace AnimeDungeon {
[InitializeOnLoad]public static class ExpansionVisual {
 const string Flag="AD.ExpansionVisual";static IEnumerator routine;static bool finishing;static int frame=-1;static double began;static readonly List<string> errors=new();
 static ExpansionVisual(){if(SessionState.GetBool(Flag,false))Subscribe();}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void IsolateProfile(){if(SessionState.GetBool(Flag,false))CampaignProgress.BeginTest();}
 static void Subscribe(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;began=EditorApplication.timeSinceStartup;}
 public static void Run(){EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);SessionState.SetBool(Flag,true);Subscribe();EditorApplication.isPlaying=true;}
 static void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors.Add(text);}
 static void Tick(){if(finishing)return;if(EditorApplication.timeSinceStartup-began>400){Finish(false,"Timeout");return;}if(!EditorApplication.isPlaying||frame==Time.frameCount)return;frame=Time.frameCount;try{routine??=Scenario();if(!routine.MoveNext())Finish(true,"");}catch(Exception ex){Finish(false,ex.ToString());}}
 static IEnumerator Scenario(){
  for(int i=0;i<12;i++)yield return null;CampaignProgress.BeginTest();for(int i=0;i<7;i++)CampaignProgress.Complete(i);QualitySettings.globalTextureMipmapLimit=1;Directory.CreateDirectory("Assets/AnimeDungeon/Resources/ChapterPreviews");
  for(int chapter=3;chapter<7;chapter++){
   CampaignProgress.Destination=chapter;CampaignProgress.Hero=(chapter-3)%3;CampaignProgress.AutoStart=true;var operation=SceneManager.LoadSceneAsync(CampaignProgress.Scenes[chapter]);while(!operation.isDone)yield return null;for(int i=0;i<30;i++)yield return null;
   var game=Object.FindFirstObjectByType<DungeonGame>();game.testing=true;game.SendMessage("OnApplicationFocus",false);game.Show(DungeonGame.Screen.Play);
   var cc=game.player.GetComponent<CharacterController>();cc.enabled=false;game.player.transform.position=new Vector3(0,chapter==3?.72f:.08f,16);cc.enabled=true;game.UpdateCamera(true);
   for(int i=0;i<8;i++)yield return null;Capture(game,"Expansion_"+(chapter+1)+"_Gameplay");
   var camera=game.view;camera.transform.position=new Vector3(43,62,14);camera.transform.LookAt(new Vector3(0,chapter==3?3:0,51));camera.orthographic=true;camera.orthographicSize=57;camera.nearClipPlane=.1f;camera.farClipPlane=300;
   var rt=new RenderTexture(960,540,24);var old=camera.targetTexture;var active=RenderTexture.active;camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;var image=new Texture2D(960,540,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,960,540),0,0);image.Apply();var bytes=image.EncodeToPNG();File.WriteAllBytes("Documentation/Screenshots/Expansion_"+(chapter+1)+"_Overview.png",bytes);camera.targetTexture=old;RenderTexture.active=active;Object.Destroy(rt);Object.Destroy(image);
  }
  // Campaign UI is captured separately to verify clipping, scroll and thumbnails.
  AssetDatabase.Refresh();var last=Object.FindFirstObjectByType<DungeonGame>();last.OpenChapters();for(int i=0;i<5;i++)yield return null;Capture(last,"Expansion_ChapterMenu");
 }
 static void Capture(DungeonGame game,string name){var ui=Object.FindFirstObjectByType<DungeonUI>();var content=Array.Find(ui.GetComponentsInChildren<RectTransform>(),r=>r.name=="Safe UI content");var scale=content.localScale;var size=content.sizeDelta;var pos=content.anchoredPosition;try{content.localScale=Vector3.one;content.sizeDelta=new Vector2(1280,720);content.anchoredPosition=Vector2.zero;MenuRealmReview.CaptureGame(game,name,1280,720);}finally{content.localScale=scale;content.sizeDelta=size;content.anchoredPosition=pos;}}
 static void Finish(bool passed,string reason){finishing=true;SessionState.SetBool(Flag,false);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;CampaignProgress.EndTest();File.WriteAllText("Documentation/ExpansionVisualReport.txt","Passed="+(passed&&errors.Count==0)+"\nGraphics="+SystemInfo.graphicsDeviceName+"\nReason="+reason+"\n"+string.Join("\n",errors));EditorTaskBridge.Finish(passed&&errors.Count==0);}
}
}
