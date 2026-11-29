using UnityEngine;
namespace AnimeDungeon {
public partial class DungeonGame {
 public Screen SettingsReturn{get;private set;}=Screen.Menu;
 public Screen HelpReturn{get;private set;}=Screen.Menu;
 public Screen PrepReturn{get;private set;}=Screen.Pause;
 public bool CombatSession=>player&&(screen==Screen.Play||screen==Screen.Finisher||screen==Screen.Blessings||screen==Screen.Pause||((screen==Screen.Skills||screen==Screen.Inventory||screen==Screen.Shop)&&(PrepReturn==Screen.Pause||PrepReturn==Screen.Play))||screen==Screen.Settings&&SettingsReturn==Screen.Pause||screen==Screen.Help&&HelpReturn==Screen.Pause);
 public bool SimulationPaused=>screen==Screen.Pause||screen==Screen.Blessings||screen==Screen.Skills||screen==Screen.Inventory||screen==Screen.Shop||screen==Screen.Settings&&SettingsReturn==Screen.Pause||screen==Screen.Help&&HelpReturn==Screen.Pause;
 public float RunSeconds{get;private set;}
 public int RunDefeated{get;private set;}
 public int RunMaxCombo{get;private set;}
 public float RunDamageTaken{get;private set;}
 public int RunGoldEarned{get;private set;}
 public int RunEssenceEarned{get;private set;}
 public bool RunFirstClear{get;private set;}
 public string RunRank{get;private set;}="A";
 public float FlaskCooldown{get;private set;}
 public float PerfectCounterUntil{get;private set;}
 public float GuidanceUntil{get;private set;}
 public void TriggerPerfectDodgeWindow(float duration)=>PerfectCounterUntil=Time.time+duration;
 int activeCheckpoint=1;bool resumeNext;public bool ResumingRun{get;private set;}
 public int Checkpoint=>activeCheckpoint;
 public void OpenSettings(){SettingsReturn=CombatSession?Screen.Pause:Screen.Menu;Show(Screen.Settings);}
 public void CloseSettings(){ApplyPreferences();GamePreferences.Save();Show(SettingsReturn);}
 public void OpenHelp(){HelpReturn=CombatSession?Screen.Pause:Screen.Menu;Show(Screen.Help);}
 public void CloseHelp()=>Show(HelpReturn);
 public void OpenPrepFromResult(Screen target){PrepReturn=screen;Show(target);}
 public void ClosePrep(){
  if(player&&(PrepReturn==Screen.Play||PrepReturn==Screen.Pause)){Show(PrepReturn);return;}
  if(PrepReturn==Screen.Win||PrepReturn==Screen.Lost||PrepReturn==Screen.Select||PrepReturn==Screen.Menu){Show(PrepReturn);return;}
  Show(player?Screen.Pause:Screen.Menu);
 }
 public void RetryCheckpoint(){if(screen!=Screen.Lost&&screen!=Screen.Pause)return;resumeNext=true;Begin();}
 public void RecordLoot(int gold,int essence){RunGoldEarned+=gold;RunEssenceEarned+=essence;}
 public void RecordComboPeak(int current){if(current>RunMaxCombo)RunMaxCombo=current;}
 public void RecordDamageTaken(float dmg){RunDamageTaken+=Mathf.Max(0,dmg);}
 public void TickFlaskTimer(float dt){if(FlaskCooldown>0)FlaskCooldown=Mathf.Max(0,FlaskCooldown-dt);}
 public bool QuickDrinkFlask(){
  if(!IsPlaying||!player||FlaskCooldown>.01f)return false;
  if(hp>=maxHp-.5f){Notify("Sinh lực đang đầy.");return false;}
  if(CombatInventory.Flasks<=0){Notify("Đã hết Bình hồi phục! Có thể mua thêm tại Cửa hàng.");return false;}
  if(!CombatInventory.Drink(this))return false;
  FlaskCooldown=3f;
  int healAmt=50+CombatRelics.BonusFlaskHeal;
  Notify("Sử dụng Bình hồi phục (+"+healAmt+" HP) · Còn "+CombatInventory.Flasks+" bình");
  return true;
 }
 public void FinalizeVictoryRewards(){
  int rankIndex=RunSeconds<165f&&RunDamageTaken<75f||RunMaxCombo>=22&&RunDamageTaken<110f?4:RunSeconds<250f&&RunDamageTaken<145f?3:RunSeconds<360f?2:1;
  RunRank=rankIndex==4?"S":rankIndex==3?"A":rankIndex==2?"B":"C";
  int bonusGold=rankIndex==4?140:rankIndex==3?100:rankIndex==2?70:45;
  int bonusEssence=rankIndex==4?4:rankIndex==3?3:rankIndex==2?2:1;
  RunFirstClear=CampaignProgress.ClaimFirstClear(LevelIndex);
  if(RunFirstClear){bonusGold+=85+LevelIndex*15;bonusEssence+=3;}
  CombatInventory.Award(bonusGold,bonusEssence);
  RunGoldEarned+=bonusGold;RunEssenceEarned+=bonusEssence;
  CampaignProgress.RecordRunRecord(LevelIndex,rankIndex,RunSeconds);
 }
 int BeginSession(){
  ResumingRun=resumeNext;int start=resumeNext?CampaignProgress.CheckpointWave:1;resumeNext=false;activeCheckpoint=start;
  RunSeconds=0;RunDefeated=0;RunMaxCombo=0;RunDamageTaken=0;RunGoldEarned=0;RunEssenceEarned=0;RunFirstClear=false;RunRank="A";
  FlaskCooldown=0;PerfectCounterUntil=0;PrepReturn=Screen.Pause;
  GuidanceUntil=Time.unscaledTime+9;return start;
 }
 Vector3 CheckpointPosition(int phase){if(layout&&layout.expansion)return phase>=3?layout.expansion.bossCheckpoint.position:spawn.position;if(phase<=1||!layout)return spawn.position;return phase==2?new Vector3(0,spawn.position.y,layout.secondWave.z-8):new Vector3(0,spawn.position.y,layout.bossGate+1);}
 void SaveCheckpoint(int phase){activeCheckpoint=Mathf.Clamp(phase,1,3);CampaignProgress.RecordCheckpoint(LevelIndex,selected,activeCheckpoint);}
}
}
