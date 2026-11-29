using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;
namespace AnimeDungeon {
[InitializeOnLoad]public static class MenuRealmReview {
 const string Flag="AD.MenuRealmReview";
 static DungeonGame game;static int frame,last=-1,step,stepFrame,originalUnlocked,realmInstance,oldMip;
 static float since;static double started;static bool errors,finishing;
 static Transform[] idleBones;static Quaternion[] idleBefore;static float idlePoseChange;
 static readonly List<string> notes=new();
 static readonly List<string> runtimeErrors=new();
 static MenuRealmReview(){if(SessionState.GetBool(Flag,false)){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;started=EditorApplication.timeSinceStartup;}}
 public static void Run(){oldMip=QualitySettings.globalTextureMipmapLimit;SessionState.SetInt("AD.ReviewOriginalMip",oldMip);QualitySettings.globalTextureMipmapLimit=1;EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);SessionState.SetBool(Flag,true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;started=EditorApplication.timeSinceStartup;EditorApplication.isPlaying=true;}
 static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception){errors=true;runtimeErrors.Add(message);}}
 static void Check(bool passed,string note){if(!passed)throw new Exception(note);notes.Add(note);Debug.Log("REALM_PASS "+note);}
 static Button B(string id)=>Object.FindObjectsByType<Button>(FindObjectsSortMode.None).First(b=>b.gameObject.activeInHierarchy&&b.name==id);
 static Camera RealmCamera()=>Object.FindObjectsByType<Camera>(FindObjectsInactive.Include,FindObjectsSortMode.None).FirstOrDefault(c=>c.name=="Menu cinematic camera");
 static GameObject Realm()=>Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).First(t=>t.name=="Main Menu • Floating Realm").gameObject;
 static void Next(){step++;stepFrame=frame;since=Time.unscaledTime;}
 static bool Ready=>frame-stepFrame>25&&Time.unscaledTime-since>.85f;
 static void Tick(){if(finishing)return;if(EditorApplication.timeSinceStartup-started>300){Finish(false,"Review timed out at step "+step);return;}if(!EditorApplication.isPlaying||last==Time.frameCount)return;last=Time.frameCount;frame++;Time.captureDeltaTime=1f/60;try{
 if(step==0&&frame>30){game=Object.FindFirstObjectByType<DungeonGame>();originalUnlocked=CampaignProgress.Unlocked;CampaignProgress.BeginTest();game.Show(DungeonGame.Screen.Menu);Next();}
 if(step==2&&idleBones!=null)for(int i=0;i<idleBones.Length;i++)if(idleBones[i])idlePoseChange=Mathf.Max(idlePoseChange,Quaternion.Angle(idleBefore[i],idleBones[i].rotation));
 if(step>0&&Ready){
 if(step==1){
 var camera=RealmCamera();Check(camera&&camera.enabled&&camera.gameObject.activeInHierarchy&&!game.view.enabled,"Menu uses isolated fantasy camera");realmInstance=Realm().GetInstanceID();
 var actors=Realm().GetComponentsInChildren<Transform>().Where(t=>t.name.StartsWith("Menu Idle / ")).ToArray();Check(actors.Length==3,"All three real hero models are present");
 foreach(var actor in actors){Check(actor.GetComponentsInChildren<SkinnedMeshRenderer>().Length>0,"Skinned model "+actor.name);foreach(var renderer in actor.GetComponentsInChildren<Renderer>())foreach(var material in renderer.sharedMaterials)Check(material&&material.shader&&material.shader.isSupported,"Supported material "+actor.name+" / "+(material?material.name:"missing"));}
 Capture("Realm_MainMenu_1080",1920,1080);Capture("Realm_MainMenu_1440",2560,1440);
 camera.aspect=16f/9;
 foreach(var actor in actors){var skins=actor.GetComponentsInChildren<SkinnedMeshRenderer>();var bounds=skins[0].bounds;foreach(var skin in skins)bounds.Encapsulate(skin.bounds);var foot=camera.WorldToViewportPoint(new Vector3(bounds.center.x,bounds.min.y,bounds.center.z));var head=camera.WorldToViewportPoint(new Vector3(bounds.center.x,bounds.max.y,bounds.center.z));notes.Add("VIEWPORT 16:9 "+actor.name+" foot="+foot+" head="+head);Check(foot.z>0&&foot.x>.44f&&foot.x<.98f&&foot.y>.19f&&head.y<.94f,"Hero fits right-side composition "+actor.name);}
 camera.ResetAspect();
 idleBones=actors.SelectMany(a=>a.GetComponentsInChildren<SkinnedMeshRenderer>().OrderByDescending(s=>s.bones.Length).First().bones).Where(t=>t).Distinct().ToArray();idleBefore=idleBones.Select(t=>t.rotation).ToArray();idlePoseChange=0;
 Check(!B("Menu.Continue").interactable,"Continue remains disabled for fresh progress");Check(B("Menu.Start")&&B("Menu.Characters")&&B("Menu.Settings")&&B("Menu.Quit"),"Original menu actions retained");Next();}
 else if(step==2){Check(idlePoseChange>.01f,"Menu Idle animation changes the real rig pose (peak "+idlePoseChange+" degrees)");Check(Realm().GetComponentsInChildren<ParticleSystem>().Any(p=>p.isPlaying&&p.particleCount>0),"Menu particles are active");B("Menu.Characters").onClick.Invoke();Next();}
 else if(step==3){Check(game.screen==DungeonGame.Screen.Select&&game.preview,"Character select opens");Check(!Realm().activeInHierarchy&&!RealmCamera().enabled&&game.view.enabled,"Menu stage stops and original camera restores");game.Select(0);Next();}
 else if(step==4){Capture("Realm_Naruto_Select",1920,1080);game.Select(1);Next();}
 else if(step==5){Capture("Realm_Sasuke_Select",1920,1080);game.Select(2);Next();}
 else if(step==6){Capture("Realm_Reze_Select",1920,1080);B("START GAME    →").onClick.Invoke();Next();}
 else if(step==7){Check(game.IsPlaying&&game.player&&game.selected==2,"Chosen Reze enters the existing chapter");Check(game.view.enabled&&!Realm().activeInHierarchy,"Gameplay renders through original follow camera");Capture("Realm_Gameplay_Camera",1920,1080);game.ReturnToMainMenu();Next();}
 else if(step==8){Check(game.screen==DungeonGame.Screen.Menu&&Realm().activeInHierarchy&&RealmCamera().enabled&&!game.view.enabled,"Return from gameplay restores fantasy background");Check(Realm().GetInstanceID()==realmInstance,"Menu stage is reused without duplicate actors");B("Menu.Settings").onClick.Invoke();Next();}
 else if(step==9){Check(game.screen==DungeonGame.Screen.Settings&&!Realm().activeInHierarchy&&game.view.enabled,"Settings retains existing presentation");B("Settings.Back").onClick.Invoke();Next();}
 else if(step==10){Check(game.screen==DungeonGame.Screen.Menu&&Realm().activeInHierarchy,"Settings back restores fantasy menu");ExecuteEvents.Execute(B("Menu.Start").gameObject,new BaseEventData(EventSystem.current),ExecuteEvents.submitHandler);Next();}
 else if(step==11){Check(game.screen==DungeonGame.Screen.Chapters,"Keyboard submit opens campaign");Check(B("Chapter 1").interactable&&!B("Chapter 2").interactable&&!B("Chapter 3").interactable,"Campaign unlock data is preserved");Capture("HuyenVuc_Campaign_1080",1920,1080);Capture("HuyenVuc_Campaign_1440",2560,1440);B("Campaign.Back").onClick.Invoke();Next();}
 else if(step==12){Check(game.screen==DungeonGame.Screen.Menu&&Realm().activeInHierarchy,"Campaign back restores fantasy menu");Capture("Realm_Menu_Return",1920,1080);Finish(true);}
 }
 }catch(Exception ex){Debug.LogException(ex);Finish(false,ex.Message);}}

 // Capture the actual active 3D camera, then the overlay UI without applying 3D grading to text.
 public static void CaptureGame(DungeonGame source,string name,int width=1920,int height=1080){var previous=game;game=source;try{Capture(name,width,height);}finally{game=previous;}}
 static void Capture(string name,int width,int height){
 Directory.CreateDirectory("Documentation/Screenshots");var world=game.screen==DungeonGame.Screen.Menu?RealmCamera():game.view;
 var ui=Object.FindFirstObjectByType<DungeonUI>();var canvas=ui.GetComponent<Canvas>();var scaler=canvas.GetComponent<CanvasScaler>();
 var oldMode=canvas.renderMode;var oldUIWorld=canvas.worldCamera;float oldDistance=canvas.planeDistance,oldScale=canvas.scaleFactor;bool scalerEnabled=scaler.enabled;
 var safe=canvas.transform.Find("Safe UI content") as RectTransform;var safeScale=safe?safe.localScale:Vector3.one;var safePosition=safe?safe.anchoredPosition:Vector2.zero;var safeSize=safe?safe.sizeDelta:Vector2.zero;
 var previous=world.targetTexture;var active=RenderTexture.active;var sceneRT=new RenderTexture(width,height,24);var finalRT=new RenderTexture(width,height,24);Camera uiCamera=null;GameObject backdrop=null;Texture2D image=null;
 try{
 world.targetTexture=sceneRT;
 if(game.screen==DungeonGame.Screen.Menu){var presenter=game.GetComponent<MenuPresentation>();var stage=typeof(MenuPresentation).GetField("realm",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(presenter);stage.GetType().GetMethod("Animate").Invoke(stage,new object[]{0f});}
 world.Render();
 uiCamera=new GameObject("Review overlay capture").AddComponent<Camera>();uiCamera.transform.position=new Vector3(-3000,2000,-3000);uiCamera.cullingMask=1<<5;uiCamera.clearFlags=CameraClearFlags.SolidColor;uiCamera.backgroundColor=Color.black;uiCamera.nearClipPlane=.1f;uiCamera.farClipPlane=3;uiCamera.targetTexture=finalRT;uiCamera.enabled=false;uiCamera.GetUniversalAdditionalCameraData().renderPostProcessing=false;uiCamera.GetUniversalAdditionalCameraData().volumeLayerMask=0;
 scaler.enabled=false;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=uiCamera;canvas.planeDistance=.6f;canvas.scaleFactor=width/1280f;
 backdrop=new GameObject("Review world composite",typeof(RectTransform),typeof(RawImage));backdrop.layer=5;var rect=backdrop.GetComponent<RectTransform>();rect.SetParent(canvas.transform,false);rect.SetAsFirstSibling();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;var raw=backdrop.GetComponent<RawImage>();raw.texture=sceneRT;raw.raycastTarget=false;
 Canvas.ForceUpdateCanvases();if(safe){safe.anchoredPosition=Vector2.zero;safe.sizeDelta=new Vector2(1280,720);safe.localScale=Vector3.one*Mathf.Min(1,height/(width/1280f)/720);}Canvas.ForceUpdateCanvases();uiCamera.Render();
 RenderTexture.active=finalRT;image=new Texture2D(width,height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes("Documentation/Screenshots/"+name+".png",image.EncodeToPNG());
 foreach(var text in canvas.GetComponentsInChildren<Text>().Where(t=>t.gameObject.activeInHierarchy&&!string.IsNullOrWhiteSpace(t.text)))if(text.preferredHeight>text.rectTransform.rect.height+2)notes.Add("TEXT_OVERFLOW "+name+" / "+text.text.Replace('\n',' ') +" needs="+text.preferredHeight+" available="+text.rectTransform.rect.height);
 notes.Add("CAPTURE "+name+" "+width+"x"+height);Debug.Log("REALM_CAPTURE "+name);
 }finally{
 if(backdrop)Object.DestroyImmediate(backdrop);canvas.renderMode=oldMode;canvas.worldCamera=oldUIWorld;canvas.planeDistance=oldDistance;canvas.scaleFactor=oldScale;scaler.enabled=scalerEnabled;if(safe){safe.localScale=safeScale;safe.anchoredPosition=safePosition;safe.sizeDelta=safeSize;}world.targetTexture=previous;RenderTexture.active=active;if(uiCamera)Object.DestroyImmediate(uiCamera.gameObject);if(image)Object.DestroyImmediate(image);Object.DestroyImmediate(sceneRT);Object.DestroyImmediate(finalRT);Canvas.ForceUpdateCanvases();
 }
 }
 static void Finish(bool passed,string reason=""){
 if(finishing)return;finishing=true;SessionState.SetBool(Flag,false);EditorApplication.update-=Tick;
 CampaignProgress.EndTest();bool saveUnchanged=CampaignProgress.Unlocked==originalUnlocked;
 bool result=passed&&!errors&&saveUnchanged;QualitySettings.globalTextureMipmapLimit=SessionState.GetInt("AD.ReviewOriginalMip",0);
 File.WriteAllText("Documentation/MenuRealmReviewReport.txt","Passed="+result+"\nSaveUnchanged="+saveUnchanged+"\nGraphics="+SystemInfo.graphicsDeviceType+" / "+SystemInfo.graphicsDeviceName+"\nReason="+reason+"\n"+string.Join("\n",notes)+"\nRUNTIME ERRORS\n"+string.Join("\n",runtimeErrors));Debug.Log("MENU_REALM_REVIEW_"+(result?"PASS":"FAIL"));EditorTaskBridge.Finish(result);
 }
}
}
