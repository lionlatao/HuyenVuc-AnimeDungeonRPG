using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace AnimeDungeon {
[InitializeOnLoad] public static class VisualProbe {
 static int frames,lastFrame=-1;static DungeonGame game;static bool error;
 static VisualProbe(){if(SessionState.GetBool("AD.Visual",false)){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}}
 static void Log(string text,string stack,LogType type){if(type==LogType.Exception||type==LogType.Error)error=true;}
 public static void Run(){EditorSceneManager.OpenScene("Assets/AnimeDungeon/Scenes/MainMenu.unity");SessionState.SetBool("AD.Visual",true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
 static void Tick(){if(!EditorApplication.isPlaying||Time.frameCount==lastFrame)return;lastFrame=Time.frameCount;frames++;try{
 if(frames==90){game=UnityEngine.Object.FindFirstObjectByType<DungeonGame>();Capture("Menu");game.OpenSelect();}
 if(frames==180){Capture("CharacterSelect");game.Select(1);}if(frames==250){Capture("SasukeSelect");game.Select(2);}if(frames==320){Capture("RezeSelect");game.Select(0);}if(frames==370)game.Begin();
 if(frames==400){game.testing=true;typeof(DungeonGame).GetField("attackEnd",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(game,Time.time+20);game.motion.Play("Jog_Fwd_Loop");}if(frames==425)Capture("Naruto_RunPose");if(frames==430)game.motion.Play("Punch_Jab");if(frames==450)Capture("Naruto_AttackPose");if(frames==455){typeof(DungeonGame).GetField("attackEnd",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(game,0f);}if(frames==465)Capture("Gameplay");
 if(frames==470){game.energy=100;game.UseSkill(0);}if(frames==482)Capture("Skill_Q");
 if(frames==500){game.energy=100;game.UseSkill(1);}if(frames==510)Capture("Skill_E");
 if(frames==560){game.energy=100;game.UseSkill(2);}if(frames==570)Capture("Skill_R");
 if(frames==650){foreach(var f in game.foes)if(f.go)UnityEngine.Object.Destroy(f.go);game.foes.Clear();game.wave=3;game.SpawnEnemy(new Vector3(0,.15f,9),true,0);}
 if(frames==710)Capture("Boss");if(frames==730){var boss=game.foes.Find(f=>f.boss);CombatFX.FireBreath(boss.go.transform.position+Vector3.up*1.4f,-Vector3.forward);CombatFX.ConeWarning(boss.go.transform.position,-Vector3.forward,11,1);}
 if(frames==760)Capture("Boss_Fire");if(frames==810){game.Show(DungeonGame.Screen.Win);}if(frames==860){Capture("Victory");SessionState.SetBool("AD.Visual",false);EditorApplication.update-=Tick;Debug.Log("VISUAL_PROBE_COMPLETE errors="+error);EditorApplication.Exit(error?1:0);}
 }catch(Exception ex){Debug.LogException(ex);EditorApplication.Exit(1);}} public static void Capture(string name){if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null){Debug.Log("CAPTURE_SKIPPED_NO_GRAPHICS "+name);return;}Directory.CreateDirectory("Documentation/Screenshots");Canvas.ForceUpdateCanvases();if(!game)game=UnityEngine.Object.FindFirstObjectByType<DungeonGame>();var c=game.view;var rt=new RenderTexture(1280,720,24);c.targetTexture=rt;var ui=UnityEngine.Object.FindFirstObjectByType<DungeonUI>();if(ui&&ui.UICamera)ui.UICamera.targetTexture=rt;Canvas.ForceUpdateCanvases();c.Render();RenderTexture.active=rt;var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();File.WriteAllBytes("Documentation/Screenshots/"+name+".png",tex.EncodeToPNG());c.targetTexture=null;if(ui&&ui.UICamera)ui.UICamera.targetTexture=null;RenderTexture.active=null;UnityEngine.Object.DestroyImmediate(tex);UnityEngine.Object.DestroyImmediate(rt);Debug.Log("CAPTURED "+name);}
}
}





