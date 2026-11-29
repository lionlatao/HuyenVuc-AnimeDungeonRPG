using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;
namespace AnimeDungeon {
// Exercise actual screens and capture the runtime canvas above the world render.
[InitializeOnLoad] public static class Presentation044Review {
 const string Flag="AD.Presentation044",Output="Documentation/Presentation044";
 static IEnumerator routine;static DungeonGame game;static int last=-1,checks,captures;static double start;static bool finishing;
 static readonly List<string> notes=new(),errors=new(),overflow=new();
 static Presentation044Review(){if(SessionState.GetBool(Flag,false))Subscribe();}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Isolate(){if(SessionState.GetBool(Flag,false)){CampaignProgress.BeginTest();GamePreferences.Set("AD.Audio.Master",0);}}
 public static void Run(){SessionState.SetBool(Flag,true);SessionState.SetInt(Flag+"Mip",QualitySettings.globalTextureMipmapLimit);EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);Subscribe();EditorApplication.isPlaying=true;}
 public static void RunMotion(){SessionState.SetBool(Flag+"Motion",true);Run();}
 static void Subscribe(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;start=EditorApplication.timeSinceStartup;}
 static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors.Add(message);}
 static void Tick(){if(finishing)return;if(EditorApplication.timeSinceStartup-start>1200){Finish(false,"Timeout");return;}if(!EditorApplication.isPlaying||last==Time.frameCount)return;last=Time.frameCount;Time.captureDeltaTime=1f/60;try{routine??=SessionState.GetBool(Flag+"Motion",false)?MotionScenario():Scenario();if(!routine.MoveNext())Finish(true,"");}catch(Exception ex){Finish(false,ex.ToString());}}
 static IEnumerator Frames(int count=36){for(int i=0;i<count;i++)yield return null;}
 static Button B(string name)=>Object.FindObjectsByType<Button>(FindObjectsSortMode.None).First(b=>b.name==name&&b.gameObject.activeInHierarchy);
 static void Check(bool ok,string message){checks++;if(!ok)throw new Exception(message);notes.Add(message);}
 static void Capture(string name){
  foreach(int width in new[]{1280,1920}){string file="044_"+name+"_"+width;MenuRealmReview.CaptureGame(game,file,width,width*9/16);File.Copy("Documentation/Screenshots/"+file+".png",Output+"/UI/"+file+".png",true);captures++;}
  Canvas.ForceUpdateCanvases();var ui=Object.FindFirstObjectByType<DungeonUI>();foreach(var t in ui.GetComponentsInChildren<Text>().Where(t=>t.gameObject.activeInHierarchy&&!string.IsNullOrWhiteSpace(t.text))){if(t.preferredHeight>t.rectTransform.rect.height+2)overflow.Add(name+" / "+t.text.Replace('\n',' ')+" requires="+t.preferredHeight+" available="+t.rectTransform.rect.height);}
 }
 static IEnumerator Show(DungeonGame.Screen screen,string name){game.Show(screen);var wait=Frames();while(wait.MoveNext())yield return null;Capture(name);}
 static IEnumerator Fresh(int hero){game.selected=hero;game.Begin();game.enabled=false;game.testing=true;game.SendMessage("OnApplicationFocus",false);foreach(var f in game.foes)if(f.go)Object.Destroy(f.go);game.foes.Clear();foreach(var r in Object.FindObjectsByType<EnemyRespawnPoint>(FindObjectsSortMode.None))r.enabled=false;game.UpdateCamera(true);var wait=Frames();while(wait.MoveNext())yield return null;}
 static IEnumerator Scenario(){
  Directory.CreateDirectory(Output+"/UI");QualitySettings.globalTextureMipmapLimit=1;var wait=Frames(80);while(wait.MoveNext())yield return null;game=Object.FindFirstObjectByType<DungeonGame>();Check(game&&CampaignProgress.TestMode,"Test profile isolated before Start");
  Capture("Menu");Check(B("Menu.Start")&&!B("Menu.Continue").interactable,"Fresh profile menu actions");B("Menu.Start").onClick.Invoke();wait=Frames();while(wait.MoveNext())yield return null;Capture("Chapters_Locked");Check(!B("Chapter 7").interactable,"Locked chapter remains unavailable");
  for(int i=0;i<7;i++)CampaignProgress.Complete(i);wait=Show(DungeonGame.Screen.Chapters,"Chapters_Open");while(wait.MoveNext())yield return null;B("Campaign.Next").onClick.Invoke();B("Campaign.Next").onClick.Invoke();B("Campaign.Next").onClick.Invoke();B("Campaign.Next").onClick.Invoke();wait=Frames();while(wait.MoveNext())yield return null;Capture("Chapters_Last");Check(B("Chapter 7").interactable,"Completed profile opens final chapter");
  for(int hero=0;hero<3;hero++){game.OpenSelect();game.Select(hero);wait=Frames();while(wait.MoveNext())yield return null;Capture("Select_"+game.names[hero]);Check(B("START GAME    →").interactable,"Hero start available "+hero);}
  game.ReturnToMainMenu();game.OpenSettings();wait=Frames();while(wait.MoveNext())yield return null;Capture("Settings_Menu");Check(Object.FindObjectsByType<Slider>(FindObjectsSortMode.None).Count(s=>s.gameObject.activeInHierarchy)==4,"Four settings sliders available");game.CloseSettings();game.OpenHelp();wait=Frames();while(wait.MoveNext())yield return null;Capture("Help");game.CloseHelp();
  for(int hero=0;hero<3;hero++){
   wait=Fresh(hero);while(wait.MoveNext())yield return null;Capture("HUD_"+game.names[hero]);var ui=Object.FindFirstObjectByType<DungeonUI>();ui.ShowSkillTooltip(2);wait=Frames();while(wait.MoveNext())yield return null;Capture("Tooltip_"+game.names[hero]);ui.HideSkillTooltip(2);
   wait=ComboFrames(hero);while(wait.MoveNext())yield return null;
  }
  wait=Show(DungeonGame.Screen.Pause,"Pause");while(wait.MoveNext())yield return null;Check(B("Pause.Skills")&&B("Pause.Inventory")&&B("Pause.Shop"),"Pause opens all preparation screens");game.OpenSettings();wait=Frames();while(wait.MoveNext())yield return null;Capture("Settings_Combat");Check(game.SimulationPaused,"Combat settings stay paused");game.CloseSettings();
  wait=Show(DungeonGame.Screen.Skills,"Skills");while(wait.MoveNext())yield return null;Check(B("Equip.Skill.3").interactable,"Unlocked skill can fill final slot");
  wait=Show(DungeonGame.Screen.Inventory,"Inventory");while(wait.MoveNext())yield return null;bool weapon=CombatInventory.WeaponEquipped;B("Inventory.Weapon").onClick.Invoke();Check(CombatInventory.WeaponEquipped!=weapon,"Inventory equipment toggle works");B("Inventory.Weapon").onClick.Invoke();
  CombatInventory.Award(5000,12);wait=Show(DungeonGame.Screen.Shop,"Shop");while(wait.MoveNext())yield return null;int flasks=CombatInventory.Flasks;B("Shop.Buy.0").onClick.Invoke();Check(CombatInventory.Flasks==flasks+1,"Shop purchase works");while(CombatInventory.Armor<CombatInventory.MaxArmorLevel)Check(CombatInventory.Buy("Armor"),"Armor upgrade works");wait=Show(DungeonGame.Screen.Shop,"Shop_MaxArmor");while(wait.MoveNext())yield return null;Check(!B("Shop.Buy.2").interactable,"Maximum armor cannot be purchased again");
  wait=Show(DungeonGame.Screen.Lost,"Lost");while(wait.MoveNext())yield return null;Check(B("TRY AGAIN")&&B("HERO ROSTER"),"Defeat retains retry and hero selection");wait=Show(DungeonGame.Screen.Win,"Win");while(wait.MoveNext())yield return null;Check(B("Result.Menu"),"Victory retains menu action");
  wait=Show(DungeonGame.Screen.Loading,"Loading");while(wait.MoveNext())yield return null;wait=Show(DungeonGame.Screen.Finisher,"Finisher");while(wait.MoveNext())yield return null;
  Check(errors.Count==0,"No runtime errors across all screens");
 }
 static IEnumerator ComboFrames(int hero){
  const int size=240,columns=9;var atlas=new Texture2D(columns*size,size*3,TextureFormat.RGB24,false);var rt=new RenderTexture(size,size,24);var cam=game.view;var oldRT=cam.targetTexture;var pos=cam.transform.position;var rot=cam.transform.rotation;float fov=cam.fieldOfView,aspect=cam.aspect;int mask=cam.cullingMask;
  try{cam.targetTexture=rt;cam.fieldOfView=37;cam.aspect=1;cam.cullingMask&=~(1<<10);
   for(int step=1;step<=3;step++){
    string[] pairs={"upperarm_l","lowerarm_l","lowerarm_l","hand_l","upperarm_r","lowerarm_r","lowerarm_r","hand_r","thigh_l","calf_l","calf_l","foot_l","thigh_r","calf_r","calf_r","foot_r"};float[] lengths=new float[pairs.Length/2];for(int i=0;i<lengths.Length;i++)lengths[i]=Vector3.Distance(game.motion.Bone(pairs[i*2]).position,game.motion.Bone(pairs[i*2+1]).position);float maxStretch=0,maxLean=0;
    Check(game.SkillRuntime.Basic(step),"Pose sequence starts "+hero+" / "+step);
    for(int sample=0;sample<columns;sample++){
     for(int frame=0;frame<4;frame++){
      yield return null;
      for(int i=0;i<lengths.Length;i++){float length=Vector3.Distance(game.motion.Bone(pairs[i*2]).position,game.motion.Bone(pairs[i*2+1]).position);maxStretch=Mathf.Max(maxStretch,Mathf.Abs(length/lengths[i]-1));}
      maxLean=Mathf.Max(maxLean,Vector3.Angle(Vector3.up,game.motion.Bone("neck_01").position-game.motion.Bone("spine_01").position));
     }
     var actor=game.player.transform;cam.transform.position=actor.position+actor.right*2.65f+actor.forward*2.65f+Vector3.up*1.5f;cam.transform.LookAt(actor.position+Vector3.up*1.02f+actor.forward*.15f);cam.Render();var active=RenderTexture.active;RenderTexture.active=rt;atlas.ReadPixels(new Rect(0,0,size,size),sample*size,(3-step)*size,false);RenderTexture.active=active;
    }
    notes.Add("POSE "+hero+" step="+step+" peakLimbStretch="+maxStretch+" peakTorsoLean="+maxLean);Check(maxStretch<.10f,"Limb lengths remain stable "+hero+" / "+step);Check(maxLean<34,"Torso avoids deep folding "+hero+" / "+step);
    while(game.SkillRuntime.Busy)yield return null;game.motion.Play("Idle_Loop");for(int i=0;i<12;i++)yield return null;
   }
   atlas.Apply();File.WriteAllBytes(Output+"/"+game.names[hero]+"_ComboSequence.png",atlas.EncodeToPNG());
  }finally{cam.targetTexture=oldRT;cam.fieldOfView=fov;cam.aspect=aspect;cam.cullingMask=mask;cam.transform.SetPositionAndRotation(pos,rot);Object.Destroy(atlas);Object.Destroy(rt);}
 }
 static IEnumerator MotionScenario(){Directory.CreateDirectory(Output);var wait=Frames(45);while(wait.MoveNext())yield return null;game=Object.FindFirstObjectByType<DungeonGame>();QualitySettings.globalTextureMipmapLimit=1;for(int hero=0;hero<3;hero++){wait=Fresh(hero);while(wait.MoveNext())yield return null;wait=ComboFrames(hero);while(wait.MoveNext())yield return null;}}
 static void Finish(bool passed,string reason){if(finishing)return;finishing=true;SessionState.SetBool(Flag,false);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;Time.captureDeltaTime=0;Time.timeScale=1;QualitySettings.globalTextureMipmapLimit=SessionState.GetInt(Flag+"Mip",0);CampaignProgress.EndTest();GamePreferences.ResetTest();bool success=passed&&errors.Count==0;Directory.CreateDirectory(Output);File.WriteAllText(Output+"/VisualReport.txt","Passed="+success+"\nUTC="+DateTime.UtcNow.ToString("O")+"\nChecks="+checks+"\nCaptures="+captures+"\nGraphics="+SystemInfo.graphicsDeviceName+"\nReason="+reason+"\n"+string.Join("\n",notes)+"\nTEXT OVERFLOW\n"+string.Join("\n",overflow.Distinct())+"\nERRORS\n"+string.Join("\n",errors.Distinct()));EditorTaskBridge.Finish(success);}
}
}
