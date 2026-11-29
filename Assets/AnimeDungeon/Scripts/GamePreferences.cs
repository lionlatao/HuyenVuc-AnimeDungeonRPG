using UnityEngine;
namespace AnimeDungeon {
public static class GamePreferences {
 static float Read(string key,float fallback)=>ProfileStore.GetFloat(key,fallback);
 public static float Master=>Read("AD.Audio.Master",.8f);
 public static float Music=>Read("AD.Audio.Music",.45f);
 public static float Effects=>Read("AD.Audio.Effects",.8f);
 public static float Sensitivity=>Read("AD.Input.Sensitivity",.16f);
 public static bool Fullscreen=>Read("AD.Video.Fullscreen",0)>.5f;
 public static bool CameraShake=>Read("AD.Gameplay.Shake",1)>.5f;
 public static bool DamageNumbers=>Read("AD.Gameplay.DamageNumbers",1)>.5f;
 public static int ResolutionIndex=>Mathf.Clamp(Mathf.RoundToInt(Read("AD.Video.Resolution",1)),0,2);
 public static int Quality=>Mathf.Clamp(Mathf.RoundToInt(Read("AD.Video.Quality",1)),0,QualitySettings.names.Length-1);
 public static string ResolutionName=>new[]{"1600 × 900","1920 × 1080","2560 × 1440"}[ResolutionIndex];
 public static void ApplyVideo(){if(Application.isBatchMode||CampaignProgress.TestMode)return;if(TouchPresentation.Enabled){TouchPresentation.Configure();return;}
 #if !UNITY_EDITOR
 QualitySettings.SetQualityLevel(Quality,true);QualitySettings.globalTextureMipmapLimit=Quality==0?1:0;QualitySettings.vSyncCount=1;Application.targetFrameRate=60;
 int width=new[]{1600,1920,2560}[ResolutionIndex],height=new[]{900,1080,1440}[ResolutionIndex];Screen.SetResolution(width,height,Fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
 #endif
 }
 public static void Set(string key,float value){ProfileStore.SetFloat(key,value);Apply();}
 public static void Apply(){AudioListener.volume=Master;}
 public static void Save()=>ProfileStore.Save();
 public static void ResetTest(){ProfileStore.ResetTestPreferences();Apply();}
}
}
