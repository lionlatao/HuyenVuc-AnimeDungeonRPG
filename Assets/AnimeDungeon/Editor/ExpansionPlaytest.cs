using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace AnimeDungeon {
// Convenient demo entry points, with progression and rewards isolated from saves.
[InitializeOnLoad]public static class ExpansionPlaytest {
 const string Flag="AD.ExpansionPlaytest",Chapter="AD.ExpansionPlaytestChapter";
 static ExpansionPlaytest(){EditorApplication.playModeStateChanged+=Changed;}
 [MenuItem("Anime Dungeon/Expansion/Play Mountain (test save)")]static void Mountain()=>Play(3);
 [MenuItem("Anime Dungeon/Expansion/Play Citadel (test save)")]static void Citadel()=>Play(4);
 [MenuItem("Anime Dungeon/Expansion/Play Winter Village (test save)")]static void Winter()=>Play(5);
 [MenuItem("Anime Dungeon/Expansion/Play Dungeon (test save)")]static void Dungeon()=>Play(6);
 static void Play(int chapter){if(EditorApplication.isPlaying)return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;SessionState.SetBool(Flag,true);SessionState.SetInt(Chapter,chapter);EditorSceneManager.OpenScene(CampaignProgress.Scenes[chapter]);EditorApplication.isPlaying=true;}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Boot(){if(!SessionState.GetBool(Flag,false))return;CampaignProgress.BeginTest();for(int i=0;i<7;i++)CampaignProgress.Complete(i);CampaignProgress.Destination=SessionState.GetInt(Chapter,3);CampaignProgress.Hero=0;CampaignProgress.AutoStart=true;}
 static void Changed(PlayModeStateChange state){if(state==PlayModeStateChange.EnteredEditMode&&SessionState.GetBool(Flag,false)){CampaignProgress.EndTest();SessionState.SetBool(Flag,false);}}
}
}
