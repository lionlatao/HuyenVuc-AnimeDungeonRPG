using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace AnimeDungeon {
public static class SaveReview {
 [Serializable]class Report {public bool passed;public string utc,unity,scope;public int checks;public string[] results,errors,sourceHashes;}
 static readonly List<string> notes=new(),errors=new();
 static string root;
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);notes.Add(label);}
 static string Fixture(string name){var dir=Path.Combine(root,name);Directory.CreateDirectory(dir);return Path.Combine(dir,"Progress.json");}
 static ProgressRepository Repository(string path,Dictionary<string,int> legacy=null)=>new ProgressRepository(path,k=>legacy!=null&&legacy.ContainsKey(k),k=>legacy[k]);
 static string Digest(string text){using(var hash=SHA256.Create())return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-","");}
 static void WriteData(string path,params ProgressRepository.Entry[] entries){var payload=JsonUtility.ToJson(new ProgressRepository.Data{revision=1,entries=entries});File.WriteAllText(path,JsonUtility.ToJson(new ProgressRepository.Envelope{payload=payload,sha256=Digest(payload)}));}

 [MenuItem("Anime Dungeon/Tests/Save file regression")]
 public static void Run(){
  notes.Clear();errors.Clear();root=Path.GetFullPath("Documentation/Quota02/Fixtures/"+DateTime.UtcNow.ToString("yyyyMMddHHmmssfff"));Directory.CreateDirectory(root);
  try{
   var legacy=new Dictionary<string,int>{{"AnimeDungeonRPG.UnlockedChapter.v1",2},{"AnimeDungeonRPG.CompletedMask.v1",7},{"AnimeDungeonRPG.ResumeChapter.v1",2},{"AnimeDungeonRPG.ResumeHero.v1",1},{"AnimeDungeonRPG.CheckpointWave.v1",3},{"AD.Inventory.Coins",250},{"AD.Inventory.Armor",2},{"AD.SkillSlot.0.0",4},{"AD.Expansion.v1.3.Chest",1}};
   var legacyBefore=string.Join(";",legacy.OrderBy(p=>p.Key).Select(p=>p.Key+"="+p.Value));
   string migration=Fixture("migration");var repo=Repository(migration,legacy);
   using(ProfileStore.ReviewProfile(repo)){
    Check(CampaignProgress.Unlocked==2&&CampaignProgress.ResumeHero==1&&CampaignProgress.CheckpointWave==3,"Legacy three-chapter save imports checkpoint and hero");
    Check(CombatInventory.Coins==250&&CombatInventory.Armor==2&&ProfileStore.GetInt("AD.SkillSlot.0.0")==4&&ExpansionSave.Read(3,"Chest")==1,"Legacy inventory, loadout and chest are preserved");
    CampaignProgress.MigrateExpansion();Check(CampaignProgress.Unlocked==3&&CampaignProgress.ResumeChapter==3&&CampaignProgress.CheckpointWave==1,"Expansion migration opens chapter four in one snapshot");
    Check(File.Exists(migration)&&repo.LoadSource=="primary","Legacy import persists versioned snapshot");
    ProfileStore.ReloadReviewProfile(Repository(migration));
    Check(CampaignProgress.Unlocked==3&&CombatInventory.Coins==250&&ExpansionSave.Read(3,"Chest")==1,"Reload reads snapshot without legacy source");
   }
   Check(legacyBefore==string.Join(";",legacy.OrderBy(p=>p.Key).Select(p=>p.Key+"="+p.Value)),"Migration leaves legacy source unchanged");

   string all=Fixture("seven-chapters");repo=Repository(all);
   using(ProfileStore.ReviewProfile(repo)){
    for(int c=0;c<CampaignProgress.Scenes.Length;c++){
     CampaignProgress.RecordCheckpoint(c,c%3,3);CampaignProgress.RecordWave(c,2);ExpansionSave.Write(c,"Objectives",3);
     Check(ProfileStore.Save(),"Chapter "+(c+1)+" snapshot saves");
     ProfileStore.ReloadReviewProfile(Repository(all));
     Check(CampaignProgress.ResumeChapter==c&&CampaignProgress.ResumeHero==c%3&&CampaignProgress.CheckpointWave==3&&ExpansionSave.Read(c,"Objectives")==3,"Chapter "+(c+1)+" survives repository restart");
     CampaignProgress.Complete(c);
    }
    ProfileStore.ReloadReviewProfile(Repository(all));Check(CampaignProgress.IsCompleted(6)&&CampaignProgress.Unlocked==6,"Final completion survives reload");
    CombatRelics.ToggleEquip(1);CombatRelics.ToggleEquip(5);
    CombatInventory.Award(0,20);Check(CombatInventory.AwakenEssence(),"Essence awakening transaction commits");
    CampaignProgress.RecordRunRecord(0,4,120f);Check(CampaignProgress.ClaimFirstClear(0),"First clear claim commits");
    ExpansionSave.Write(0,"WaveChest",1);Check(ProfileStore.Save(),"Unified v0.9 progression snapshot saves");
    ProfileStore.ReloadReviewProfile(Repository(all));
    Check(CombatRelics.Slot(0)==1&&CombatRelics.Slot(1)==5&&CombatInventory.EssenceAwakening==1&&CampaignProgress.BestRankIndex(0)==4&&!CampaignProgress.ClaimFirstClear(0)&&ExpansionSave.Read(0,"WaveChest")==1,"Relics, essence awakening, wave chest, rank and first-clear survive reload");
   }

   string chest=Fixture("chest");repo=Repository(chest);
   using(ProfileStore.ReviewProfile(repo)){
    CombatInventory.Award(100,1);
    Check(ExpansionSave.ClaimChest(3,120,3),"Chest transaction commits");
    Check(!ExpansionSave.ClaimChest(3,120,3),"Chest cannot be awarded twice in one session");
    ProfileStore.ReloadReviewProfile(Repository(chest));
    Check(ExpansionSave.Read(3,"Chest")==1&&CombatInventory.Coins==220&&CombatInventory.Essences==4&&!ExpansionSave.ClaimChest(3,120,3),"Chest and exact reward survive restart together");
   }
   repo=Repository(chest);repo.Get("AD.Inventory.Coins");string goodBackup=File.ReadAllText(chest+".bak");File.WriteAllText(chest,"truncated {");
   repo=Repository(chest);Check(repo.Get("AD.Inventory.Coins")==100&&repo.LoadSource=="backup","Corrupt primary restores previous complete snapshot");
   Check(repo.Get("AD.Expansion.v1.3.Chest")==0,"Backup does not mix claim flag with newer reward");
   Check(repo.Save()&&File.ReadAllText(chest+".bak")==goodBackup,"Repair preserves the good backup instead of backing up corrupt data");
   Check(Repository(chest).Get("AD.Inventory.Coins")==100,"Repaired primary survives another restart");

   string locked=Fixture("failed-write");repo=Repository(locked);
   using(ProfileStore.ReviewProfile(repo)){
    CombatInventory.Award(80,2);string original=File.ReadAllText(locked);
    using(var handle=new FileStream(locked,FileMode.Open,FileAccess.Read,FileShare.Read)){
     Check(!ExpansionSave.ClaimChest(4,130,3),"Locked destination rejects chest commit");
     Check(ExpansionSave.Read(4,"Chest")==0&&CombatInventory.Coins==80&&CombatInventory.Essences==2,"Failed commit rolls back both claim and reward");
     Check(!string.IsNullOrEmpty(ProfileStore.ProgressError),"Write failure is observable by the UI");
    }
    Check(File.ReadAllText(locked)==original,"Failed replace leaves previous primary byte-for-byte unchanged");
    ProfileStore.ReloadReviewProfile(Repository(locked));
    Check(CombatInventory.Coins==80&&ExpansionSave.Read(4,"Chest")==0,"Restart ignores uncommitted temporary file");
    Check(ExpansionSave.ClaimChest(4,130,3)&&CombatInventory.Coins==210,"Retry after unlocking commits exactly once");
    ProfileStore.SetInt("AnimeDungeonRPG.UnlockedChapter.v1",6);Check(ProfileStore.Save(),"Failed-purchase fixture unlocks loadout before locking save");
    int priorWeapon=CombatInventory.Weapon,priorSkill=SkillLoadout.At(0,0).id;bool priorEquipped=CombatInventory.WeaponEquipped;
    using(var handle=new FileStream(locked,FileMode.Open,FileAccess.Read,FileShare.Read)){
     Check(!CombatInventory.Buy("Weapon")&&CombatInventory.Coins==210&&CombatInventory.Weapon==priorWeapon,"Failed shop commit cannot consume currency or grant equipment");
     Check(!CombatInventory.ToggleEquipment(true)&&CombatInventory.WeaponEquipped==priorEquipped,"Failed equipment commit rolls back worn state");
     Check(!SkillLoadout.Equip(0,0,1)&&SkillLoadout.At(0,0).id==priorSkill,"Failed loadout commit cannot claim a successful skill swap");
    }
   }

   string future=Fixture("future-schema");repo=Repository(future);repo.Set("AD.Inventory.Coins",9);Check(repo.Save(),"Future-schema fixture starts valid");repo.Set("AD.Inventory.Coins",10);Check(repo.Save(),"Future-schema fixture has older backup");
   var envelope=JsonUtility.FromJson<ProgressRepository.Envelope>(File.ReadAllText(future));envelope.schemaVersion=ProgressRepository.SchemaVersion+1;File.WriteAllText(future,JsonUtility.ToJson(envelope));string futureBytes=File.ReadAllText(future);
   repo=Repository(future);repo.Set("AD.Inventory.Coins",0);Check(!repo.Save()&&File.ReadAllText(future)==futureBytes&&repo.LoadSource=="blocked","Future schema blocks downgrade even with readable old backup");
   string corrupt=Fixture("both-corrupt");File.WriteAllText(corrupt,"bad");File.WriteAllText(corrupt+".bak","also bad");repo=Repository(corrupt,legacy);
   Check(repo.Get("AD.Inventory.Coins")==0&&!repo.Save()&&File.ReadAllText(corrupt)=="bad","Two corrupt copies are preserved; stale legacy is not silently reimported");
   string checksum=Fixture("checksum");repo=Repository(checksum);repo.Set("AD.Inventory.Coins",17);Check(repo.Save(),"Checksum fixture saves");envelope=JsonUtility.FromJson<ProgressRepository.Envelope>(File.ReadAllText(checksum));envelope.payload=envelope.payload.Replace("17","18");File.WriteAllText(checksum,JsonUtility.ToJson(envelope));repo=Repository(checksum);
   Check(!repo.Save()&&repo.LoadSource=="blocked","Payload tampering fails checksum validation");
   string duplicate=Fixture("duplicate-keys");WriteData(duplicate,new ProgressRepository.Entry{key="AD.Inventory.Coins",value=1},new ProgressRepository.Entry{key="AD.Inventory.Coins",value=2});Check(!Repository(duplicate).Save(),"Duplicate progress keys are rejected");
   string invalid=Fixture("invalid-values");WriteData(invalid,new ProgressRepository.Entry{key="AnimeDungeonRPG.ResumeHero.v1",value=99});Check(!Repository(invalid).Save(),"Out-of-range snapshot is rejected");
   var badLegacy=new Dictionary<string,int>{{"AD.Inventory.Coins",-30},{"AnimeDungeonRPG.UnlockedChapter.v1",900},{"AnimeDungeonRPG.CompletedMask.v1",-1}};repo=Repository(Fixture("legacy-validation"),badLegacy);
   Check(repo.Get("AD.Inventory.Coins")==0&&repo.Get("AnimeDungeonRPG.UnlockedChapter.v1")==6&&repo.Get("AnimeDungeonRPG.CompletedMask.v1")==0,"Legacy invalid values are normalized without granting completion");
   SeedRestart();
  }catch(Exception e){errors.Add(e.ToString());}
  Finish("SaveReport.json","Filesystem snapshot, migration, corruption, backup, transaction and repository restart tests");
 }
 static string RestartPath=>Path.GetFullPath("Documentation/Quota02/RestartFixture/Progress.json");
 static void SeedRestart(){
  // The directory is unique per review, so rerunning never overwrites a fixture.
  string path=Fixture("process-restart");File.WriteAllText("Documentation/Quota02/RestartPath.txt",path);
  using(ProfileStore.ReviewProfile(Repository(path))){for(int c=0;c<6;c++)CampaignProgress.Complete(c);CampaignProgress.RecordCheckpoint(6,2,3);ExpansionSave.Write(6,"Objectives",3);CombatInventory.Award(500,4);Check(ExpansionSave.ClaimChest(6,150,3),"Seed process-restart fixture commits chest");Check(SkillLoadout.Equip(2,0,6),"Seed process-restart fixture commits loadout");}
 }
 public static void VerifyRestart(){
  notes.Clear();errors.Clear();
  try{
   string path=File.ReadAllText("Documentation/Quota02/RestartPath.txt").Trim();
   if(!Path.GetFullPath(path).StartsWith(Path.GetFullPath("Documentation/Quota02/Fixtures")+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Restart fixture must be in workspace");
   using(ProfileStore.ReviewProfile(Repository(path))){
    Check(CampaignProgress.ResumeChapter==6&&CampaignProgress.ResumeHero==2&&CampaignProgress.CheckpointWave==3,"New Unity process restores chapter seven, Reze and boss checkpoint");
    Check(ExpansionSave.Read(6,"Objectives")==3&&ExpansionSave.Read(6,"Chest")==1,"New process restores objectives and chest");
    Check(CombatInventory.Coins==650&&CombatInventory.Essences==7&&!ExpansionSave.ClaimChest(6,150,3),"New process retains exact reward and rejects duplicate claim");
    Check(SkillLoadout.At(2,0).id==6,"New process restores equipped skill");
   }
  }catch(Exception e){errors.Add(e.ToString());}
  Finish("RestartReport.json","Separate Unity process reads fixture from previous process; actual user profile untouched");
 }
 static void Finish(string file,string scope){
  var report=new Report{passed=errors.Count==0,utc=DateTime.UtcNow.ToString("O"),unity=Application.unityVersion,scope=scope,checks=notes.Count,results=notes.ToArray(),errors=errors.ToArray(),sourceHashes=Directory.GetFiles("Assets/AnimeDungeon/Scripts","*.cs").OrderBy(p=>p).Select(p=>p+" "+Digest(File.ReadAllText(p))).ToArray()};
  Directory.CreateDirectory("Documentation/Quota02");File.WriteAllText("Documentation/Quota02/"+file,JsonUtility.ToJson(report,true));Debug.Log("SAVE_REVIEW_"+(report.passed?"PASS":"FAIL")+" "+file+" checks="+notes.Count);
  if(Application.isBatchMode)EditorApplication.Exit(report.passed?0:1);else if(!report.passed)Debug.LogError(string.Join("\n",errors));
 }
}
}
