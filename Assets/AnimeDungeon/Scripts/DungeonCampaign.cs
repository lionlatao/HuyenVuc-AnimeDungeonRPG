using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace AnimeDungeon {
public partial class DungeonGame {
 public StageLayout layout;
 public int LevelIndex=>layout?layout.chapter:0;
 public int PendingLevel{get;private set;}
 public float LoadingProgress{get;private set;}
 public string ChapterTitle=>layout?layout.title:CampaignProgress.Titles[0];
 public string BossName=>GameIdentity.BossDisplayName(LevelIndex);
 public string BossObjective=>GameIdentity.BossObjective(LevelIndex);
 public bool HasNextChapter=>LevelIndex<CampaignProgress.Scenes.Length-1;
 public float BossDamage=>layout&&layout.expansion?layout.expansion.bossDamage:24+LevelIndex*4;
 void StartCampaign(){CampaignProgress.MigrateExpansion();PendingLevel=LevelIndex;CampaignProgress.Loading=false;if(CampaignProgress.AutoStart&&CampaignProgress.Destination==LevelIndex){selected=Mathf.Clamp(CampaignProgress.Hero,0,heroes.Length-1);CampaignProgress.AutoStart=false;resumeNext=CampaignProgress.ResumeRequested;CampaignProgress.ResumeRequested=false;Begin();}else Show(Screen.Menu);}
 public void OpenChapters(){Cleanup();Show(Screen.Chapters);}
 public void ReturnToMainMenu(){if(CampaignProgress.Loading)return;if(LevelIndex==0){Cleanup();Show(Screen.Menu);return;}CampaignProgress.Hero=selected;CampaignProgress.Destination=0;CampaignProgress.AutoStart=false;CampaignProgress.Loading=true;Show(Screen.Loading);StartCoroutine(LoadChapter(0));}
 public void ChooseChapter(int chapter){if(!CampaignProgress.IsUnlocked(chapter))return;PendingLevel=chapter;OpenSelect();}
 public void ApplyPreferences(){
  GamePreferences.Apply();mouseSensitivity=GamePreferences.Sensitivity;
  if(sfxPool!=null)for(int i=0;i<sfxPool.Length;i++)if(sfxPool[i])sfxPool[i].volume=GamePreferences.Effects;
  if(audioSource)audioSource.volume=GamePreferences.Effects;
 }
 public void ContinueJourney(){if(!CampaignProgress.HasSave||CampaignProgress.Loading)return;PendingLevel=CampaignProgress.ResumeChapter;selected=CampaignProgress.ResumeHero;resumeNext=true;Begin();}
 public void ChooseHeroFromMenu(){if(CampaignProgress.Loading)return;PendingLevel=CampaignProgress.HasSave?CampaignProgress.ResumeChapter:0;OpenSelect();}
 public void NextChapter(){if(screen==Screen.Win&&HasNextChapter)Travel(LevelIndex+1);}
 void Travel(int chapter){if(CampaignProgress.Loading||!CampaignProgress.IsUnlocked(chapter))return;CampaignProgress.ResumeRequested=resumeNext;resumeNext=false;CampaignProgress.Hero=selected;CampaignProgress.Destination=chapter;CampaignProgress.AutoStart=true;CampaignProgress.Loading=true;Show(Screen.Loading);StartCoroutine(LoadChapter(chapter));}
 IEnumerator LoadChapter(int chapter){LoadingProgress=0;yield return new WaitForSecondsRealtime(.3f);var path=CampaignProgress.Scenes[chapter];if(!Application.CanStreamedLevelBeLoaded(path)){CampaignProgress.Loading=CampaignProgress.AutoStart=false;Show(Screen.Menu);Notify("Chapter scene missing from Build Settings");yield break;}var operation=SceneManager.LoadSceneAsync(path,LoadSceneMode.Single);while(!operation.isDone){LoadingProgress=Mathf.Clamp01(operation.progress/.9f);yield return null;}}
 void CompleteChapter(){FinalizeVictoryRewards();CampaignProgress.Complete(LevelIndex);Show(Screen.Win);Notify(GameIdentity.Victory(LevelIndex));}
 Vector3 WavePosition(int index){var origin=layout?(wave==1?layout.firstWave:layout.secondWave):new Vector3(0,.12f,18+(wave-1)*15);return origin+new Vector3(index%2==0?-4:4,0,index*2);}
 void AnimateFoe(Foe foe,string cerberusClip,string normalClip){foe.anim.Play(foe.anim.boss?cerberusClip:normalClip);}
 void ClampFoe(Foe foe){if(!layout)return;var p=foe.go.transform.position;var q=p;q.x=Mathf.Clamp(q.x,layout.limits.x,layout.limits.y);q.z=Mathf.Clamp(q.z,layout.limits.z,layout.limits.w);if(q!=p){foe.controller.enabled=false;foe.go.transform.position=q;foe.controller.enabled=true;}}
}
}
