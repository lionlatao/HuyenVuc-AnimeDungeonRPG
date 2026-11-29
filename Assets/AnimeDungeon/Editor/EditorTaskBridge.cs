using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace AnimeDungeon {
// Local, explicit jobs let the existing Editor run project tools without a second Editor.
[InitializeOnLoad]public static class EditorTaskBridge {
 const string Request="Temp/AnimeDungeonJob.txt",Result="Documentation/EditorJobStatus.json";
 [Serializable]class SavedScene {public string path;public bool loaded,active;}
 [Serializable]class Snapshot {public SavedScene[] scenes;}
 [Serializable]class Status {public string job,state,scene,details;public bool playing,dirty;}
 static EditorTaskBridge(){EditorApplication.update+=Tick;}
 static void StatusFile(string job,string state,string details=""){Directory.CreateDirectory("Documentation");File.WriteAllText(Result,JsonUtility.ToJson(new Status{job=job,state=state,details=details,playing=EditorApplication.isPlaying,scene=SceneManager.GetActiveScene().path,dirty=Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty)},true));}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
 if(SessionState.GetBool("AD.RestoreEditor",false)&&!EditorApplication.isPlayingOrWillChangePlaymode){SessionState.SetBool("AD.RestoreEditor",false);var saved=JsonUtility.FromJson<Snapshot>(SessionState.GetString("AD.EditorSceneSnapshot","{}"));if(saved?.scenes?.Length>0)EditorSceneManager.RestoreSceneManagerSetup(saved.scenes.Select(s=>new SceneSetup{path=s.path,isLoaded=s.loaded,isActive=s.active}).ToArray());StatusFile(SessionState.GetString("AD.EditorJob",""),"finished",SessionState.GetString("AD.EditorJobResult",""));SessionState.SetBool("AD.InteractiveJob",false);}
 if(!File.Exists(Request))return;string job=File.ReadAllText(Request).Trim();File.Delete(Request);if(job=="status"){StatusFile(job,"ready");return;}
 if(EditorApplication.isPlayingOrWillChangePlaymode){StatusFile(job,"busy","Stop Play Mode before running a review job.");return;}
 if(Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty)){StatusFile(job,"unsaved-scene","Save your modified scene before a review job can switch scenes.");return;}
 var setup=EditorSceneManager.GetSceneManagerSetup();SessionState.SetString("AD.EditorSceneSnapshot",JsonUtility.ToJson(new Snapshot{scenes=setup.Select(s=>new SavedScene{path=s.path,loaded=s.isLoaded,active=s.isActive}).ToArray()}));SessionState.SetBool("AD.InteractiveJob",true);SessionState.SetString("AD.EditorJob",job);StatusFile(job,"running");
 string method=job=="expansion-build"?"ExpansionBuilder.Run":job=="expansion-review"?"ExpansionReview.Run":job=="expansion-render"?"ExpansionVisual.Run":job=="release-build"?"BuildRelease.Build":job=="maps"?"CampaignVisual.Run":job=="ui-assets"?"MenuAssetBaker.Build":job=="ui-verify"?"MenuVerify.Run":job=="ui-render"?"MenuVisual.Run":null;
 if(method==null){StatusFile(job,"invalid-job");SessionState.SetBool("AD.InteractiveJob",false);return;}
 try{int dot=method.LastIndexOf('.');var type=typeof(EditorTaskBridge).Assembly.GetType("AnimeDungeon."+method.Substring(0,dot));var action=type?.GetMethod(method.Substring(dot+1),BindingFlags.Public|BindingFlags.Static);if(action==null)throw new Exception("Project tool not compiled: "+method);action.Invoke(null,null);if(!EditorApplication.isPlayingOrWillChangePlaymode){SessionState.SetBool("AD.InteractiveJob",false);StatusFile(job,"finished");}}
 catch(Exception error){Debug.LogException(error);StatusFile(job,"failed",error.GetBaseException().Message);SessionState.SetBool("AD.InteractiveJob",false);}
 }
 public static void Finish(bool passed){if(!SessionState.GetBool("AD.InteractiveJob",false)){EditorApplication.Exit(passed?0:1);return;}SessionState.SetString("AD.EditorJobResult",passed?"PASS":"FAIL");SessionState.SetBool("AD.RestoreEditor",true);EditorApplication.isPlaying=false;}
}
}
