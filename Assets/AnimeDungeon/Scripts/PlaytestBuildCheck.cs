#if HUYENVUC_PLAYTEST
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace AnimeDungeon {
// Explicit opt-in verifier for the separately compiled manual playtest build.
// It exercises the real playtest save, never CampaignProgress.BeginTest.
public sealed class PlaytestBuildCheck:MonoBehaviour {
 [Serializable]class Report {
  public bool passed,restart,protectedPlayer;
  public string utc,version,product,graphics,progressPath,method;
  public int checks,scenes;
  public string[] results,errors;
 }
 [Serializable]class ExpectedState {public int weapon,armor,hero,slot,skill;public string utc;}
 readonly List<string> results=new(),errors=new();
 IEnumerator scenario;DungeonGame game;float started;int scenes;bool finished,restart;
 string Output=>PlaytestProfile.CheckOutput;
 string ExpectedPath=>Path.Combine(Output,"ExpectedState.json");
 static bool booted;

 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
 static void Boot(){
  if(!PlaytestProfile.Checking||booted)return;booted=true;
  var runner=new GameObject("Explicit playtest build verification");
  DontDestroyOnLoad(runner);runner.AddComponent<PlaytestBuildCheck>();
 }
 void Awake(){
  started=Time.realtimeSinceStartup;
  restart=Environment.GetCommandLineArgs().Contains("-playtest-check-restart");
  Application.logMessageReceived+=Log;
 }
 void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors.Add(message);}
 void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);results.Add(label);}
 void Update(){
  if(finished)return;
  if(Time.realtimeSinceStartup-started>240){errors.Add("Playtest build verification timeout");Finish();return;}
  try{
   if(scenario==null)scenario=Scenario();
   if(!scenario.MoveNext())Finish();
  }catch(Exception error){errors.Add(error.ToString());Finish();}
 }
 static bool BadgeVisible()=>FindObjectsByType<Text>(FindObjectsSortMode.None).Any(t=>t.gameObject.activeInHierarchy&&t.text.Contains("BẢN KIỂM TRA"));
 IEnumerator Scenario(){
  yield return null;yield return null;
  Check(PlaytestProfile.Active,"Dedicated playtest build is active");
  Check(Application.productName=="HuyenVuc_Test","Native player preferences use a separate product identity");
  Check(!CampaignProgress.TestMode,"Real persistent playtest profile is used instead of in-memory TestMode");
  Check(Path.GetFullPath(PlaytestProfile.ProgressPath)==Path.GetFullPath(Path.Combine(Output,"Progress.json")),"Verification progress is contained in explicit output fixture");
  Check(File.Exists(PlaytestProfile.ProgressPath),"Seeded playtest snapshot exists on disk");
  Check(Enumerable.Range(0,CampaignProgress.Scenes.Length).All(CampaignProgress.IsUnlocked),"All seven chapters are unlocked before gameplay");
  Check(CombatInventory.Coins>=100000&&CombatInventory.Essences>=10000&&CombatInventory.Flasks>=99,"Playtest starts with money, essence and healing flasks");
  var catalog=HeroSkillCatalog.Current;
  Check(catalog&&catalog.heroes.Length==3,"All three hero skill sets are present");
  Check(catalog.heroes.SelectMany(h=>h.skills).All(SkillLoadout.Unlocked),"Every catalog skill is unlocked");
  game=FindFirstObjectByType<DungeonGame>();
  Check(game&&game.screen==DungeonGame.Screen.Menu,"Playtest opens at the normal main menu");
  Check(BadgeVisible(),"Visible playtest badge distinguishes this build");
  Check(string.IsNullOrEmpty(ProfileStore.ProgressError),"Seeded playtest profile has no persistence error");
  if(restart){
   Check(File.Exists(ExpectedPath),"First-process purchase fixture is present");
   var expected=JsonUtility.FromJson<ExpectedState>(File.ReadAllText(ExpectedPath));
   Check(expected!=null&&expected.weapon>=1&&expected.armor==3,"First-process fixture is valid");
   Check(CombatInventory.Weapon==expected.weapon&&CombatInventory.Armor==expected.armor,"Purchased weapon and armor marker survive process restart");
   Check(SkillLoadout.At(expected.hero,expected.slot).id==expected.skill,"Equipped skill survives process restart");
   Check(CampaignProgress.ResumeChapter==0&&CampaignProgress.CheckpointWave==1,"Tidy chapter-one checkpoint survives process restart");
   yield break;
  }

  int weapon=CombatInventory.Weapon,coins=CombatInventory.Coins,price=100+weapon*70;
  Check(CombatInventory.Buy("Weapon"),"Weapon can be purchased using actual playtest currency");
  Check(CombatInventory.Weapon==weapon+1&&CombatInventory.Coins==coins-price,"Purchase increments equipment and deducts the declared price");
  const int hero=2,slot=0;var skill=catalog.ForHero(hero).skills.Last();
  Check(SkillLoadout.Equip(hero,slot,skill.id)&&SkillLoadout.At(hero,slot).id==skill.id,"Progression skill can be equipped with the real loadout API");
  ProfileStore.SetInt("AD.Inventory.Armor",3);
  Check(ProfileStore.Save(),"Equipment marker is committed to playtest snapshot");

  for(int chapter=0;chapter<CampaignProgress.Scenes.Length;chapter++){
   game.OpenChapters();game.ChooseChapter(chapter);game.Select(chapter%3);game.Begin();
   float deadline=Time.realtimeSinceStartup+35;
   while(Time.realtimeSinceStartup<deadline){
    yield return null;
    var loaded=FindFirstObjectByType<DungeonGame>();
    if(loaded&&loaded.LevelIndex==chapter&&loaded.IsPlaying){game=loaded;break;}
   }
   Check(game&&game.LevelIndex==chapter&&game.IsPlaying,"Chapter "+(chapter+1)+" loads through normal selection and Begin");
   game.testing=true;game.movementProvider=()=>Vector2.zero;
   yield return null;yield return null;
   Check(game.player&&game.motion&&game.view,"Chapter "+(chapter+1)+" has player, rig and camera");
   Check(BadgeVisible(),"Chapter "+(chapter+1)+" retains visible playtest badge");
   Check(!CampaignProgress.TestMode&&string.IsNullOrEmpty(ProfileStore.ProgressError),"Chapter "+(chapter+1)+" keeps real isolated save healthy");
   scenes++;
  }
  CampaignProgress.RecordCheckpoint(0,0,1);
  Check(ProfileStore.Save(),"Final checkpoint and equipment are durably saved");
  var expectedState=new ExpectedState{weapon=CombatInventory.Weapon,armor=CombatInventory.Armor,hero=hero,slot=slot,skill=skill.id,utc=DateTime.UtcNow.ToString("O")};
  File.WriteAllText(ExpectedPath,JsonUtility.ToJson(expectedState,true));
 }
 void Finish(){
  if(finished)return;finished=true;
  bool passed=errors.Count==0&&(restart||scenes==CampaignProgress.Scenes.Length);
  var report=new Report{passed=passed,restart=restart,protectedPlayer=!restart,utc=DateTime.UtcNow.ToString("O"),version=Application.version,product=Application.productName,graphics=SystemInfo.graphicsDeviceName,progressPath=PlaytestProfile.ProgressPath,method=restart?"Separate process reads the actual playtest file; checks purchase/loadout persistence and automatic resource top-up":"Normal menu/chapter selection, real purchases and file-backed playtest save; protected HP after scene entry and no movement; not combat balance, full traversal or performance testing",checks=results.Count,scenes=scenes,results=results.ToArray(),errors=errors.ToArray()};
  try{Directory.CreateDirectory(Output);File.WriteAllText(Path.Combine(Output,restart?"RestartReport.json":"PlaytestReport.json"),JsonUtility.ToJson(report,true));}
  catch(Exception error){Debug.LogError("Cannot write playtest verification report: "+error.Message);passed=false;}
  Application.logMessageReceived-=Log;
  Debug.Log("PLAYTEST_BUILD_"+(passed?"PASS":"FAIL")+(restart?"_RESTART":""));
  Application.Quit(passed?0:1);
 }
}
}
#endif
