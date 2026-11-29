using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

namespace AnimeDungeon {
// Data regression only: no scene changes, forced gameplay victory or real-save writes.
public static class FoundationReview {
 [Serializable]class Report {
  public bool passed,playerPrefsUnchanged;
  public string utc,unity,scope;
  public int chapters,checks;
  public string[] results,errors,sourceHashes;
 }
 static readonly List<string> results=new(),errors=new();
 static void Check(bool value,string label){if(!value)throw new Exception(label);results.Add(label);}
 static IEnumerable<string> IntKeys(){
  foreach(string key in new[]{"AnimeDungeonRPG.UnlockedChapter.v1","AnimeDungeonRPG.ResumeChapter.v1","AnimeDungeonRPG.ResumeHero.v1","AnimeDungeonRPG.CompletedMask.v1","AnimeDungeonRPG.CheckpointWave.v1","AD.Expansion.Migrated.v1","AD.Touch.Enabled","AD.Mobile.Quality"})yield return key;
  foreach(string item in new[]{"Coins","Essence","Flasks","Weapon","Armor","WeaponEquipped","ArmorEquipped"})yield return "AD.Inventory."+item;
  for(int c=0;c<CampaignProgress.Scenes.Length;c++){
   yield return "AnimeDungeonRPG.Waves."+c;
   yield return "AD.Expansion.v1."+c+".Objectives";
   yield return "AD.Expansion.v1."+c+".Chest";
  }
  for(int h=0;h<3;h++)for(int s=0;s<4;s++)yield return "AD.SkillSlot."+h+"."+s;
 }
 static readonly string[] FloatKeys={"AD.Audio.Master","AD.Audio.Music","AD.Audio.Effects","AD.Input.Sensitivity","AD.Video.Fullscreen","AD.Video.Resolution","AD.Video.Quality"};
 static string PersistentSnapshot()=>string.Join("\n",IntKeys().Select(k=>k+":"+PlayerPrefs.HasKey(k)+":"+PlayerPrefs.GetInt(k,0)))+"\n"+string.Join("\n",FloatKeys.Select(k=>k+":"+PlayerPrefs.HasKey(k)+":"+PlayerPrefs.GetFloat(k,0).ToString("R",System.Globalization.CultureInfo.InvariantCulture)));

 [MenuItem("Anime Dungeon/Tests/Foundation data regression")]
 public static void Run(){
  if(EditorApplication.isPlayingOrWillChangePlaymode||CampaignProgress.TestMode)throw new InvalidOperationException("Run foundation regression outside Play Mode and an existing test session.");
  results.Clear();errors.Clear();string before=PersistentSnapshot();bool unchanged=false;
  try{
   CampaignProgress.BeginTest();
   Check(!CampaignProgress.HasSave&&CampaignProgress.Unlocked==0,"Fresh test profile has no campaign progress");
   Check(CombatInventory.Coins==0&&CombatInventory.Weapon==0&&CombatInventory.Armor==0&&CombatInventory.Flasks==2,"Inventory starts at game defaults");
   Check(Mathf.Approximately(GamePreferences.Master,.8f)&&Mathf.Approximately(GamePreferences.Sensitivity,.16f),"Preferences use game defaults");
   Check(TouchPresentation.Quality==1&&TouchPresentation.Enabled==Application.isMobilePlatform,"Touch settings do not inherit desktop PlayerPrefs");
   for(int c=0;c<CampaignProgress.Scenes.Length;c++){
    Check(CampaignProgress.IsUnlocked(c),"Chapter "+(c+1)+" unlock chain");
    CampaignProgress.RecordCheckpoint(c,2,3);
    Check(CampaignProgress.ResumeChapter==c&&CampaignProgress.ResumeHero==2&&CampaignProgress.CheckpointWave==3,"Chapter "+(c+1)+" checkpoint read/write");
    CampaignProgress.RecordWave(c,2);
    ExpansionSave.Write(c,"Objectives",3);ExpansionSave.Write(c,"Chest",1);
    CampaignProgress.Complete(c);
    Check(CampaignProgress.IsCompleted(c),"Chapter "+(c+1)+" completion");
   }
   Check(CampaignProgress.Unlocked==CampaignProgress.Scenes.Length-1,"Final chapter stays within catalog");
   CombatInventory.Award(1000,7);
   Check(CombatInventory.Coins==1000&&CombatInventory.Essences==7,"Rewards are available inside the test profile");
   Check(CombatInventory.Buy("Weapon")&&CombatInventory.Coins==900&&CombatInventory.Weapon==1,"Weapon purchase exercises real transaction in sandbox");
   Check(CombatInventory.Buy("Armor")&&CombatInventory.Coins==800&&CombatInventory.Armor==1,"Armor purchase exercises real transaction in sandbox");
   Check(CombatInventory.Buy("Flask")&&CombatInventory.Coins==765&&CombatInventory.Flasks==3,"Flask purchase exercises real transaction in sandbox");
   CombatInventory.ToggleEquipment(true);CombatInventory.ToggleEquipment(false);
   Check(!CombatInventory.WeaponEquipped&&!CombatInventory.ArmorEquipped&&CombatInventory.Power==1&&CombatInventory.Defense==1,"Removing equipment updates effective stats only in sandbox");
   for(int h=0;h<HeroSkillCatalog.Current.heroes.Length;h++){
    var skills=HeroSkillCatalog.Current.ForHero(h).skills;
    int other=SkillLoadout.At(h,1).id,previous=SkillLoadout.At(h,0).id;
    Check(SkillLoadout.Equip(h,0,other)&&SkillLoadout.At(h,0).id==other&&SkillLoadout.At(h,1).id==previous,"Hero "+h+" loadout swaps duplicate slots");
    Check(SkillLoadout.Equip(h,0,skills[skills.Length-1].id),"Hero "+h+" progression skill can be equipped in sandbox");
   }
   GamePreferences.Set("AD.Audio.Master",.2f);GamePreferences.Set("AD.Input.Sensitivity",.3f);
   ProfileStore.SetInt("AD.Mobile.Quality",2);ProfileStore.SetInt("AD.Touch.Enabled",1);ProfileStore.Save();
   Check(Mathf.Approximately(GamePreferences.Master,.2f)&&TouchPresentation.Quality==2,"Test preference changes are readable");
   CampaignProgress.BeginTest();
   for(int c=0;c<CampaignProgress.Scenes.Length;c++){
    Check(CampaignProgress.ClearedWaves(c)==0&&!CampaignProgress.IsCompleted(c),"Reset clears chapter "+(c+1)+" wave/completion state");
    Check(ExpansionSave.Read(c,"Objectives")==0&&ExpansionSave.Read(c,"Chest")==0,"Reset clears chapter "+(c+1)+" objectives/chest");
   }
   Check(!CampaignProgress.HasSave&&CampaignProgress.CheckpointWave==1,"Repeated BeginTest clears checkpoint");
   Check(CombatInventory.Coins==0&&CombatInventory.Essences==0&&CombatInventory.Flasks==2&&CombatInventory.Weapon==0&&CombatInventory.Armor==0&&CombatInventory.WeaponEquipped&&CombatInventory.ArmorEquipped,"Repeated BeginTest clears inventory and equipment");
   Check(Mathf.Approximately(GamePreferences.Master,.8f)&&Mathf.Approximately(GamePreferences.Sensitivity,.16f)&&TouchPresentation.Quality==1&&TouchPresentation.Enabled==Application.isMobilePlatform,"Repeated BeginTest clears float and touch settings");
   for(int h=0;h<HeroSkillCatalog.Current.heroes.Length;h++)for(int s=0;s<4;s++)Check(SkillLoadout.At(h,s).id==s,"Reset restores hero "+h+" default skill slot "+s);
  }catch(Exception e){errors.Add(e.ToString());}
  finally{
   CampaignProgress.EndTest();unchanged=before==PersistentSnapshot();
   if(!unchanged)errors.Add("Persistent PlayerPrefs changed during foundation regression");
  }
  var report=new Report{passed=errors.Count==0,playerPrefsUnchanged=unchanged,utc=DateTime.UtcNow.ToString("O"),unity=Application.unityVersion,scope="Data/profile isolation and seven-chapter progression; no gameplay, graphics or performance validation",chapters=CampaignProgress.Scenes.Length,checks=results.Count,results=results.ToArray(),errors=errors.ToArray(),sourceHashes=Directory.GetFiles("Assets/AnimeDungeon/Scripts","*.cs").OrderBy(p=>p).Select(p=>p+" "+Hash(p)).ToArray()};
  Directory.CreateDirectory("Documentation/Quota01");File.WriteAllText("Documentation/Quota01/FoundationReport.json",JsonUtility.ToJson(report,true));
  Debug.Log("FOUNDATION_REVIEW_"+(report.passed?"PASS":"FAIL")+" checks="+results.Count);
  if(Application.isBatchMode)EditorApplication.Exit(report.passed?0:1);
  else if(!report.passed)Debug.LogError(string.Join("\n",errors));
 }
 static string Hash(string path){using(var hash=SHA256.Create())return BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(path))).Replace("-","");}
}
}
