using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;
namespace AnimeDungeon {
[InitializeOnLoad]public static class SwordContactAudit {
 const string Flag="AD.SwordContactAudit";static int frames;
 static SwordContactAudit(){if(SessionState.GetBool(Flag,false))EditorApplication.update+=Tick;}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Boot(){if(SessionState.GetBool(Flag,false))CampaignProgress.BeginTest();}
 public static void Run(){SessionState.SetBool(Flag,true);EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
 static void Tick(){if(!EditorApplication.isPlaying||++frames<20)return;EditorApplication.update-=Tick;try{
  var game=Object.FindFirstObjectByType<DungeonGame>();game.selected=1;game.Begin();game.enabled=false;game.motion.enabled=false;game.SkillRuntime.enabled=false;game.SkillRuntime.pose.enabled=false;
  var text=new StringBuilder();var sync=typeof(HeroCombatPose).GetMethod("SyncSword",BindingFlags.Instance|BindingFlags.NonPublic);var actor=game.player.transform;
  foreach(string clip in new[]{"Sword_Regular_A","Sword_Regular_B","Sword_Regular_C"}){text.AppendLine(clip);for(int i=0;i<=20;i++){float u=i/20f;game.motion.Pose(clip,u*(game.motion.ClipDuration(clip)-.001f),1);sync.Invoke(game.SkillRuntime.pose,null);var hand=game.motion.Bone("hand_r");text.AppendLine(u.ToString("F2")+" hand="+actor.InverseTransformPoint(hand.position)+" zBlade="+actor.InverseTransformPoint(game.SkillRuntime.pose.SwordTip)+" xBlade="+actor.InverseTransformPoint(hand.position+hand.right*1.15f)+" yBlade="+actor.InverseTransformPoint(hand.position+hand.up*1.15f));}}
  File.WriteAllText("Documentation/SwordContactAudit.txt",text.ToString());SessionState.SetBool(Flag,false);CampaignProgress.EndTest();EditorTaskBridge.Finish(true);
 }catch(Exception ex){Debug.LogException(ex);SessionState.SetBool(Flag,false);EditorTaskBridge.Finish(false);}}
}
}
