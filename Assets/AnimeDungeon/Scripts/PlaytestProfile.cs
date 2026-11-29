using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AnimeDungeon {
// Enabled only in the dedicated tester build, never by the retail executable.
public sealed class PlaytestProfile:MonoBehaviour {
 public static bool Active {
  get {
   #if HUYENVUC_PLAYTEST
   return true;
   #else
   return false;
   #endif
  }
 }
 public static bool Checking=>Active&&Environment.GetCommandLineArgs().Contains("-huyenvuc-playtest-check");
 public static string CheckOutput {get{var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-playtest-check-output");return i>=0&&i+1<args.Length?Path.GetFullPath(args[i+1]):Path.Combine(Path.GetDirectoryName(Application.dataPath),"PlaytestCheck");}}
 public static string ProgressPath=>Checking?Path.Combine(CheckOutput,"Progress.json"):Path.Combine(Application.persistentDataPath,"HuyenVucProgress.Playtest.json");
 static bool booted;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Boot(){
  if(!Active||booted||Environment.GetCommandLineArgs().Contains("-huyenvuc-smoke"))return;
  booted=true;Prepare();var go=new GameObject("Manual playtest profile");DontDestroyOnLoad(go);go.AddComponent<PlaytestProfile>();
 }
 static void Prepare(){
  ProfileStore.Transaction(()=>{
   ProfileStore.SetInt("AnimeDungeonRPG.UnlockedChapter.v1",CampaignProgress.Scenes.Length-1);
   ProfileStore.SetInt("AD.Expansion.Migrated.v1",1);
   if(!ProfileStore.HasKey("AnimeDungeonRPG.ResumeChapter.v1")){ProfileStore.SetInt("AnimeDungeonRPG.ResumeChapter.v1",0);ProfileStore.SetInt("AnimeDungeonRPG.ResumeHero.v1",0);ProfileStore.SetInt("AnimeDungeonRPG.CheckpointWave.v1",1);}
   RefillValues();
  });
 }
 static void RefillValues(){ProfileStore.SetInt("AD.Inventory.Coins",Mathf.Max(100000,CombatInventory.Coins));ProfileStore.SetInt("AD.Inventory.Essence",Mathf.Max(10000,CombatInventory.Essences));ProfileStore.SetInt("AD.Inventory.Flasks",Mathf.Max(99,CombatInventory.Flasks));}
 public static void Refill(){if(!Active)return;if(ProfileStore.Transaction(RefillValues))FindFirstObjectByType<DungeonGame>()?.Notify("Đã nạp tiền, tinh chất và bình hồi phục cho bản kiểm tra.");}
 void Update(){if(Keyboard.current!=null&&Keyboard.current.f8Key.wasPressedThisFrame)Refill();}
}
}
