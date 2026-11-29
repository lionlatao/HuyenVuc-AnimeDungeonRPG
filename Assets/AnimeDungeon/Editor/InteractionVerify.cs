using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
namespace AnimeDungeon {
[InitializeOnLoad] public static class InteractionVerify {
 static DungeonGame game;static int frame,lastFrame=-1,stage;static float began,y0,peak;static Vector3 startPosition;static Quaternion beforeDrag;static bool errors,doubleChecked,jumpCaptured;static List<string> checks=new();
 static readonly BindingFlags Private=BindingFlags.NonPublic|BindingFlags.Instance;
 static InteractionVerify(){if(SessionState.GetBool("AD.InteractionTest",false)){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}}
 public static void Run(){HeadlessTestGraphics.Apply();Time.captureDeltaTime=1f/60;EditorSceneManager.OpenScene("Assets/AnimeDungeon/Scenes/MainMenu.unity");SessionState.SetBool("AD.InteractionTest",true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
 static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors=true;}
 static void Check(bool value,string message){if(!value)throw new Exception(message);checks.Add(message);Debug.Log("INTERACTION_PASS "+message);}
 static Text[] Texts()=>UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Where(t=>t.gameObject.activeInHierarchy).ToArray();
 static void Keys(params Key[] keys){if(Keyboard.current==null)InputSystem.AddDevice<Keyboard>();InputState.Change(Keyboard.current,new KeyboardState(keys));}
 static void UpdateGame()=>typeof(DungeonGame).GetMethod("Update",Private).Invoke(game,null);
 static float Yaw=>(float)typeof(DungeonGame).GetField("yaw",Private).GetValue(game);
 static void Tick(){if(!EditorApplication.isPlaying||lastFrame==Time.frameCount)return;lastFrame=Time.frameCount;frame++;Time.captureDeltaTime=1f/60;HeadlessTestGraphics.Apply();try{if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)foreach(var camera in Camera.allCameras)camera.enabled=false;
 if(stage==0&&frame>65){game=UnityEngine.Object.FindFirstObjectByType<DungeonGame>();CampaignProgress.BeginTest();Check(game.interfacePrefab,"Scene uses saved UI prefab");Check(game.names.SequenceEqual(new[]{"Naruto","Sasuke","Reze"})&&game.heroes.Length==3&&game.portraits.Length==3,"Roster contains only Naruto Sasuke Reze");game.OpenSelect();began=Time.time;stage=1;}
 else if(stage==1&&Time.time-began>.6f){var texts=Texts();string joined=string.Join("|",texts.Select(t=>t.text));Check(!new[]{"RASENGAN","CHIDORI","LIBERATION","Q  BOLT","SIGNATURE","CHAKRA NOVA"}.Any(joined.Contains),"No skill names or skill instructions in roster");foreach(var stat in new[]{"HP","ATTACK","DEFENSE","SPEED"})Check(texts.Any(t=>t.text==stat),"Visible stat "+stat);Check(texts.Count(t=>t.text=="SELECTED")==1,"Exactly one selected hero");Check(UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Any(b=>b.name=="START GAME    →"&&b.interactable),"Large START GAME button available");VisualProbe.Capture("CharacterSelect_Redesign");beforeDrag=game.preview.transform.rotation;var drag=UnityEngine.Object.FindFirstObjectByType<HeroPreviewDrag>();var data=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,delta=new Vector2(120,0)};ExecuteEvents.Execute(drag.gameObject,data,ExecuteEvents.dragHandler);began=Time.time;stage=2;}
 else if(stage==2&&Time.time-began>.12f){Check(Quaternion.Angle(beforeDrag,game.preview.transform.rotation)>30,"Mouse drag rotates only the hero preview");VisualProbe.Capture("CharacterSelect_Rotated");game.Select(1);began=Time.time;stage=3;}
 else if(stage==3&&Time.time-began>.45f){Check(Texts().Count(t=>t.text=="SELECTED")==1&&game.selected==1,"Changing hero keeps a single selection");VisualProbe.Capture("SasukeSelect_Redesign");game.Select(2);began=Time.time;stage=4;}
 else if(stage==4&&Time.time-began>.45f){VisualProbe.Capture("RezeSelect_Redesign");game.Select(0);var start=UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).First(b=>b.name=="START GAME    →");start.onClick.Invoke();Check(game.IsPlaying&&game.player,"START GAME enters the current level");game.testing=true;game.SendMessage("OnApplicationFocus",true);Keys();UpdateGame();Check(game.PointerCaptured,"Gameplay requests mouse lock");if(Mouse.current==null)InputSystem.AddDevice<Mouse>();InputState.Change(Mouse.current,new MouseState());typeof(DungeonGame).GetField("skipLookFrame",Private).SetValue(game,false);float yaw=Yaw;InputState.Change(Mouse.current.delta,new Vector2(80,-10));Debug.Log("LOOK_DIAGNOSTIC delta="+Mouse.current.delta.ReadValue()+" captured="+game.PointerCaptured+" skip="+typeof(DungeonGame).GetField("skipLookFrame",Private).GetValue(game)+" before="+yaw);UpdateGame();Debug.Log("LOOK_DIAGNOSTIC after="+Yaw+" delta="+Mouse.current.delta.ReadValue()+" captured="+game.PointerCaptured);Check(Mathf.Abs(Yaw-yaw)>8,"Mouse rotates camera without right button");yaw=Yaw;Keys(Key.LeftAlt);UpdateGame();Check(!game.PointerCaptured&&Cursor.visible,"Holding Alt shows the cursor");Check(Mathf.Abs(Yaw-yaw)<.01f,"Alt prevents mouse-look");Keys();UpdateGame();Check(game.PointerCaptured&&!Cursor.visible,"Releasing Alt captures the cursor again");Check(Mathf.Abs(Yaw-yaw)<.01f,"Cursor recapture suppresses mouse warp");InputState.Change(Mouse.current.delta,Vector2.zero);game.Show(DungeonGame.Screen.Pause);Check(!game.PointerCaptured&&Cursor.visible,"Pause releases the cursor");game.TogglePause();game.SendMessage("OnApplicationFocus",false);Check(!game.PointerCaptured,"Focus loss releases cursor");game.SendMessage("OnApplicationFocus",true);UpdateGame();Check(game.PointerCaptured,"Focus return restores capture during gameplay");began=Time.time;stage=5;}
 else if(stage==5&&Time.time-began>.2f){y0=game.player.transform.position.y;startPosition=game.player.transform.position;game.movementProvider=()=>Vector2.up;Check(game.Jump(),"Grounded player can jump");Check(!game.Jump(),"No immediate double jump");peak=y0;began=Time.time;stage=6;}
 else if(stage==6){peak=Mathf.Max(peak,game.player.transform.position.y);float t=Time.time-began;if(t>.2f&&!doubleChecked){doubleChecked=true;Check(!game.Jump(),"No second jump while airborne");}if(t>.34f&&!jumpCaptured){jumpCaptured=true;VisualProbe.Capture("Jump_Airborne");}if(t>1.05f){Check(peak-y0>1.2f&&peak-y0<1.7f,"Jump apex matches configured height");Check(!game.IsAirborne&&Mathf.Abs(game.player.transform.position.y-y0)<.1f,"Player lands without falling through ground");Check(Vector3.Distance(startPosition,game.player.transform.position)>2,"Player can move during jump");game.movementProvider=()=>Vector2.zero;Check(game.Jump(),"Player can jump again after landing");began=Time.time;stage=7;}}
 else if(stage==7&&Time.time-began>1.05f){Check(!game.IsAirborne,"Second jump lands");game.OpenSelect();Check(!game.PointerCaptured&&Cursor.visible,"Roster uses normal cursor");VisualProbe.Capture("CharacterSelect_Final");Finish();}
 if(frame%300==0)Debug.Log("INTERACTION_TIME stage="+stage+" frame="+frame+" time="+Time.time+" dt="+Time.deltaTime+" scale="+Time.timeScale+" capture="+Time.captureDeltaTime);if(frame>3600)throw new Exception("Interaction test timed out at stage "+stage);
 }catch(Exception error){Debug.LogException(error);Finish(false);}}
 static void Finish(bool success=true){CampaignProgress.EndTest();SessionState.SetBool("AD.InteractionTest",false);EditorApplication.update-=Tick;Keys();if(Mouse.current!=null)InputState.Change(Mouse.current.delta,Vector2.zero);bool pass=success&&!errors;File.WriteAllText("Documentation/JumpCursorSelectReport.txt","Passed="+pass+"\nJumpHeight="+(peak-y0)+"\n"+string.Join("\n",checks));Debug.Log("INTERACTION_VERIFY_"+(pass?"PASS":"FAIL"));EditorApplication.Exit(pass?0:1);}
}
}









