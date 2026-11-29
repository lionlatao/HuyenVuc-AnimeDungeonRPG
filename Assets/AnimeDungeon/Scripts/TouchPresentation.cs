using UnityEngine;
using UnityEngine.Rendering.Universal;
namespace AnimeDungeon {
public static class TouchPresentation {
 static UniversalRenderPipelineAsset runtimePipeline,sourcePipeline;
 public static bool Enabled=>Application.isMobilePlatform||ProfileStore.GetInt("AD.Touch.Enabled",0)==1;
 public static bool Tablet=>Enabled&&(float)Screen.width/Mathf.Max(1,Screen.height)<1.6f;
 public static int Quality=>Mathf.Clamp(ProfileStore.GetInt("AD.Mobile.Quality",1),0,2);
 public static void SetQuality(int quality){ProfileStore.SetInt("AD.Mobile.Quality",Mathf.Clamp(quality,0,2));ProfileStore.Save();Configure();}
 public static float ParticleBudget=>Enabled?(Quality==0?.4f:Quality==1?.7f:1):1;
 public static float HealthDistance=>Enabled?(Quality==0?24:Quality==1?32:42):48;
 public static void Configure(){if(!Enabled)return;Screen.orientation=ScreenOrientation.AutoRotation;Screen.autorotateToPortrait=Screen.autorotateToPortraitUpsideDown=false;Screen.autorotateToLandscapeLeft=Screen.autorotateToLandscapeRight=true;Screen.sleepTimeout=SleepTimeout.NeverSleep;Application.targetFrameRate=Quality==0?30:60;QualitySettings.vSyncCount=0;QualitySettings.globalTextureMipmapLimit=Quality==0?2:Quality==1?1:0;
  if(!sourcePipeline){sourcePipeline=QualitySettings.renderPipeline as UniversalRenderPipelineAsset;if(!sourcePipeline)sourcePipeline=UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;}if(sourcePipeline){var previous=runtimePipeline;runtimePipeline=Object.Instantiate(sourcePipeline);runtimePipeline.name="Runtime mobile quality";runtimePipeline.renderScale=Quality==0?.65f:Quality==1?.82f:1;runtimePipeline.shadowDistance=Quality==0?12:Quality==1?24:40;runtimePipeline.shadowCascadeCount=1;QualitySettings.renderPipeline=runtimePipeline;if(previous)Object.Destroy(previous);}
  var game=Object.FindFirstObjectByType<DungeonGame>();if(game&&game.view)game.view.GetUniversalAdditionalCameraData().renderPostProcessing=Quality>0;
 }
}
public class MobileBudgetDriver:MonoBehaviour {
 DungeonGame game;float next;readonly System.Collections.Generic.Dictionary<int,bool> originalVisibility=new();
 void Start(){game=GetComponent<DungeonGame>();}
 void Update(){if(!TouchPresentation.Enabled||!game||!game.IsPlaying||Time.unscaledTime<next)return;next=Time.unscaledTime+1;
  foreach(var foe in game.foes){if(!foe.go||foe.dead)continue;float distance=Vector3.Distance(game.player.transform.position,foe.go.transform.position);foreach(var renderer in foe.go.GetComponentsInChildren<Renderer>()){if(foe.skin&&foe.skin.proceduralCreature&&renderer is SkinnedMeshRenderer)continue;int id=renderer.GetInstanceID();if(!originalVisibility.ContainsKey(id))originalVisibility[id]=renderer.enabled;renderer.enabled=originalVisibility[id]&&distance<(TouchPresentation.Quality==0?36:TouchPresentation.Quality==1?50:70);renderer.shadowCastingMode=TouchPresentation.Quality==0?UnityEngine.Rendering.ShadowCastingMode.Off:UnityEngine.Rendering.ShadowCastingMode.On;if(renderer is SkinnedMeshRenderer skin)skin.updateWhenOffscreen=false;}}
 }
}
}
