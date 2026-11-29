using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;
namespace AnimeDungeon {
[InitializeOnLoad]public static class LocomotionReview {
 const string Flag="AD.Locomotion";static DungeonGame game;static int frame,last=-1;static float previousY,maxYStep,maxAngle,travel;static Vector3 previousPosition;static Transform[] bones;static Quaternion[] prior;static bool error;static int oldMip;
 static LocomotionReview(){if(SessionState.GetBool(Flag,false)){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}}
 public static void Run(){SessionState.SetInt("AD.MotionMip",QualitySettings.globalTextureMipmapLimit);QualitySettings.globalTextureMipmapLimit=1;EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);SessionState.SetBool(Flag,true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
 static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)error=true;}
 static void Tick(){if(!EditorApplication.isPlaying||last==Time.frameCount)return;last=Time.frameCount;frame++;Time.captureDeltaTime=1f/60;HeadlessTestGraphics.Apply();try{
  if(frame==40){CampaignProgress.BeginTest();game=Object.FindFirstObjectByType<DungeonGame>();game.OpenSelect();game.Select(1);game.Begin();game.enabled=false;game.testing=true;game.SendMessage("OnApplicationFocus",false);bones=game.motion.GetComponentsInChildren<SkinnedMeshRenderer>().SelectMany(s=>s.bones).Where(b=>b&&(b.name.Contains("thigh")||b.name.Contains("shin")||b.name.Contains("upper_arm")||b.name.Contains("upperarm")||b.name.Contains("foot"))).Distinct().ToArray();prior=bones.Select(b=>b.localRotation).ToArray();previousY=game.motion.transform.localPosition.y;previousPosition=game.player.transform.position;}
  if(frame<41||!game)return;int t=frame-41;float dt=1f/60;bool moving=t>=50&&t<650;bool sprint=t>=290&&t<470;
  // Avoid the end of the map: turn through a wide rectangle without teleporting.
  float yaw=t<240?0:t<400?90:t<550?180:270;typeof(DungeonGame).GetField("yaw",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(game,yaw);
  game.Move(moving?Vector2.up:Vector2.zero,dt);
  if(game.velocity.magnitude>.4f){game.motion.Locomotion(game.velocity.magnitude,sprint);}else game.motion.Play("Idle_Loop");
  if(t>55){maxYStep=Mathf.Max(maxYStep,Mathf.Abs(game.motion.transform.localPosition.y-previousY));for(int i=0;i<bones.Length;i++)maxAngle=Mathf.Max(maxAngle,Quaternion.Angle(prior[i],bones[i].localRotation));travel+=Vector3.Distance(previousPosition,game.player.transform.position);}
  previousY=game.motion.transform.localPosition.y;previousPosition=game.player.transform.position;for(int i=0;i<bones.Length;i++)prior[i]=bones[i].localRotation;
  if(t==220||t==380||t==520){game.UpdateCamera(true);if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)MenuRealmReview.CaptureGame(game,"Sasuke_Run_"+t);}
  if(t>710)Finish();
 }catch(Exception ex){Debug.LogException(ex);error=true;Finish();}}
 // Updated with the controller's base sprint speed after the baseline audit.
 public static float SprintBase=3;
 static void Finish(){SessionState.SetBool(Flag,false);EditorApplication.update-=Tick;QualitySettings.globalTextureMipmapLimit=SessionState.GetInt("AD.MotionMip",0);CampaignProgress.EndTest();File.WriteAllText("Documentation/SasukeLocomotionReport.txt","Passed="+(!error)+"\nPeakVerticalStep="+maxYStep+"\nPeakBoneFrameAngle="+maxAngle+"\nTravel="+travel+"\nFrames="+frame);Debug.Log("SASUKE_MOTION_DONE y="+maxYStep+" angle="+maxAngle);EditorTaskBridge.Finish(!error);}
}
}
