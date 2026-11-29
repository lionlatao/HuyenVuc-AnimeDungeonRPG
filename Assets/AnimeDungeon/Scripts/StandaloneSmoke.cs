using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
namespace AnimeDungeon {
// Opt-in QA entry point for the exported player; never runs on an ordinary launch.
public class StandaloneSmoke:MonoBehaviour {
 public static bool Active{get;private set;}
 [Serializable]class Report{public bool passed;public string graphics;public int scenes,captures;public string[] errors;}
 readonly List<string> errors=new();DungeonGame game;string output;int scenes,captures;float began;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Boot(){if(!Environment.GetCommandLineArgs().Contains("-huyenvuc-smoke"))return;Active=true;CampaignProgress.BeginTest();GamePreferences.Set("AD.Audio.Master",0);var go=new GameObject("Explicit standalone smoke run");DontDestroyOnLoad(go);go.AddComponent<StandaloneSmoke>();}
 void Awake(){output=Path.Combine(Path.GetDirectoryName(Application.dataPath),"Smoke");var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-smoke-output");if(index>=0&&index+1<args.Length)output=Path.GetFullPath(args[index+1]);Directory.CreateDirectory(output);Application.logMessageReceived+=Log;began=Time.realtimeSinceStartup;QualitySettings.globalTextureMipmapLimit=1;Application.targetFrameRate=60;}
 void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors.Add(message);}
 void Update(){if(Time.realtimeSinceStartup-began>300){errors.Add("Standalone smoke timeout");Finish();}}
 IEnumerator Photo(string name){
  yield return null;
  foreach(var c in FindObjectsByType<Camera>(FindObjectsSortMode.None))if(c.enabled&&c.targetTexture)c.Render();
  var world=FindObjectsByType<Camera>(FindObjectsSortMode.None).First(c=>c.enabled&&!c.targetTexture);var canvas=FindFirstObjectByType<DungeonUI>().GetComponent<Canvas>();var scaler=canvas.GetComponent<CanvasScaler>();
  var previous=world.targetTexture;var active=RenderTexture.active;var mode=canvas.renderMode;var oldCamera=canvas.worldCamera;float scale=canvas.scaleFactor,distance=canvas.planeDistance;bool oldScaler=scaler.enabled;
  var safe=canvas.transform.Find("Safe UI content") as RectTransform;var safeScale=safe.localScale;var safePosition=safe.anchoredPosition;var safeSize=safe.sizeDelta;
  var sceneRT=new RenderTexture(1280,720,24);var finalRT=new RenderTexture(1280,720,24);var overlay=new GameObject("Smoke overlay capture").AddComponent<Camera>();overlay.transform.position=new Vector3(-3000,2000,-3000);overlay.cullingMask=1<<5;overlay.clearFlags=CameraClearFlags.SolidColor;overlay.backgroundColor=Color.black;overlay.nearClipPlane=.1f;overlay.farClipPlane=3;overlay.targetTexture=finalRT;overlay.enabled=false;overlay.GetUniversalAdditionalCameraData().renderPostProcessing=false;overlay.GetUniversalAdditionalCameraData().volumeLayerMask=0;
  world.targetTexture=sceneRT;world.Render();scaler.enabled=false;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=overlay;canvas.planeDistance=.6f;canvas.scaleFactor=1;
  var backdrop=new GameObject("Smoke world composite",typeof(RectTransform),typeof(RawImage));backdrop.layer=5;var rect=backdrop.GetComponent<RectTransform>();rect.SetParent(canvas.transform,false);rect.SetAsFirstSibling();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;backdrop.GetComponent<RawImage>().texture=sceneRT;
  Canvas.ForceUpdateCanvases();safe.anchoredPosition=Vector2.zero;safe.localScale=Vector3.one;safe.sizeDelta=new Vector2(1280,720);Canvas.ForceUpdateCanvases();overlay.Render();RenderTexture.active=finalRT;var image=new Texture2D(1280,720,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();File.WriteAllBytes(Path.Combine(output,name+".png"),image.EncodeToPNG());captures++;
  backdrop.SetActive(false);Destroy(backdrop);canvas.renderMode=mode;canvas.worldCamera=oldCamera;canvas.planeDistance=distance;canvas.scaleFactor=scale;scaler.enabled=oldScaler;safe.localScale=safeScale;safe.anchoredPosition=safePosition;safe.sizeDelta=safeSize;world.targetTexture=previous;RenderTexture.active=active;Destroy(overlay.gameObject);Destroy(image);Destroy(sceneRT);Destroy(finalRT);
  yield return new WaitForSecondsRealtime(.15f);
 }
 IEnumerator Start(){
  yield return new WaitForSecondsRealtime(1.5f);game=FindFirstObjectByType<DungeonGame>();if(!game){errors.Add("No game bootstrap");Finish();yield break;}
  yield return Photo("Standalone_MainMenu");game.OpenSelect();game.Select(1);yield return new WaitForSecondsRealtime(.6f);yield return Photo("Standalone_Sasuke_Select");game.Begin();game.testing=true;game.movementProvider=()=>Vector2.up;yield return new WaitForSecondsRealtime(2.5f);game.UseSkill(0);yield return Photo("Standalone_Sasuke_Play");game.movementProvider=()=>Vector2.zero;game.Show(DungeonGame.Screen.Pause);yield return new WaitForSecondsRealtime(.3f);if(!UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject||UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name!="CONTINUE")errors.Add("Pause keyboard focus is not on Continue");yield return Photo("Standalone_Pause");game.OpenSettings();yield return new WaitForSecondsRealtime(.4f);yield return Photo("Standalone_Settings");game.CloseSettings();game.TogglePause();scenes=1;
  for(int chapter=1;chapter<CampaignProgress.Scenes.Length;chapter++){
   CampaignProgress.Complete(chapter-1);game.OpenChapters();game.ChooseChapter(chapter);game.Begin();float timeout=Time.realtimeSinceStartup+35;
   while(Time.realtimeSinceStartup<timeout){yield return null;var next=FindFirstObjectByType<DungeonGame>();if(next&&next.LevelIndex==chapter&&next.IsPlaying){game=next;break;}}
   if(!game||game.LevelIndex!=chapter||!game.IsPlaying){errors.Add("Failed to load chapter "+chapter);Finish();yield break;}game.testing=true;game.movementProvider=()=>Vector2.zero;yield return new WaitForSecondsRealtime(.5f);yield return Photo("Standalone_Chapter"+(chapter+1));scenes++;
  }
  // Presentation showcase in the exported player, using the same isolated profile.
  for(int hero=0;hero<game.heroes.Length;hero++){
   game.selected=hero;game.Begin();game.testing=true;game.movementProvider=()=>Vector2.zero;yield return new WaitForSecondsRealtime(.15f);
   var skill=game.SkillSet.skills[0];if(!game.SkillRuntime.StartSkill(skill)){errors.Add("Showcase cast failed for hero "+hero);continue;}
   yield return new WaitForSecondsRealtime(skill.windup*.55f);yield return Photo("Standalone_Combat_"+game.names[hero]);game.SkillRuntime.Interrupt(true);
  }
  // v0.9.0 showcase: Tri-Hero Quick-Swap, Roguelite Blessing Draft, and Ancient Relics Inventory.
  if(!game.SwapHero(0))errors.Add("Quick-Swap failed in standalone smoke");
  yield return new WaitForSecondsRealtime(.18f);yield return Photo("Standalone_QuickSwap");
  RiftBlessings.ForceOfferForSmoke();game.OpenBlessings();
  yield return new WaitForSecondsRealtime(.25f);yield return Photo("Standalone_BlessingDraft");
  game.SelectBlessingCard(0);
  game.OpenInventory();
  yield return new WaitForSecondsRealtime(.25f);yield return Photo("Standalone_InventoryRelics");
  game.Show(DungeonGame.Screen.Play);
  Finish();
 }
 bool finished;void Finish(){if(finished)return;finished=true;bool passed=errors.Count==0&&scenes==CampaignProgress.Scenes.Length&&captures==CampaignProgress.Scenes.Length+7+game.heroes.Length;File.WriteAllText(Path.Combine(output,"StandaloneSmokeReport.json"),JsonUtility.ToJson(new Report{passed=passed,graphics=SystemInfo.graphicsDeviceName,scenes=scenes,captures=captures,errors=errors.ToArray()},true));Application.logMessageReceived-=Log;CampaignProgress.EndTest();Debug.Log("STANDALONE_SMOKE_"+(passed?"PASS":"FAIL"));Application.Quit(passed?0:1);}
}
}
