using UnityEngine;
namespace AnimeDungeon {
public static class CampaignProgress {
 public static readonly string[] Scenes={"Assets/AnimeDungeon/Scenes/MainMenu.unity","Assets/AnimeDungeon/Scenes/DowntownCity.unity","Assets/AnimeDungeon/Scenes/AstralStation.unity","Assets/AnimeDungeon/Scenes/MountainPass.unity","Assets/AnimeDungeon/Scenes/MedievalCitadel.unity","Assets/AnimeDungeon/Scenes/WinterVillage.unity","Assets/AnimeDungeon/Scenes/SealedDungeon.unity"};
 public static readonly string[] Titles={"THE FALLEN VILLAGE","CITY OF ECHOES","ASTRAL REACTOR","RIFT MOUNTAIN","OCCUPIED CITADEL","WINTER LIGHTS","SEALED DEPTHS"};
 public static readonly string[] Locations={"MEDIEVAL VILLAGE","DOWNTOWN CITY","ASTRAL STATION","MOUNTAIN PASS","MEDIEVAL CITADEL","WINTER VILLAGE","ANCIENT DUNGEON"};
 public static readonly string[] LocationsVI={"LÀNG CỔ PHONG ẤN","ĐÔ THỊ HOANG TÀN","TRẠM HƯ KHÔNG","SƠN LỘ KHE NỨT","THÀNH TRÌ CỔ ĐẠI","THUNG LŨNG BĂNG GIÁ","ĐỊA NGỤC CỔ ẤN"};
 public static readonly string[] Descriptions={"Giải vây ngôi làng và hạ Xích Nha tại cổng thành.","Băng qua phố hoang, truy tìm Dạ Chu giữa mạng tơ độc.","Đột nhập trạm không gian và ngăn Hư Lôi xé toạc thực tại.","Phá hai phong ấn trên sơn lộ để lên đỉnh núi.","Thu hai ấn lệnh để mở cổng quảng trường.","Thắp ba đèn phong ấn để cứu ngôi làng tuyết.","Tìm hai mảnh ấn và đóng nguồn khe nứt trong lòng đất."};
 const string SaveKey="AnimeDungeonRPG.UnlockedChapter.v1";
 const string ResumeKey="AnimeDungeonRPG.ResumeChapter.v1",HeroKey="AnimeDungeonRPG.ResumeHero.v1",CompleteKey="AnimeDungeonRPG.CompletedMask.v1";
 const string CheckpointKey="AnimeDungeonRPG.CheckpointWave.v1",RewardMaskKey="AnimeDungeonRPG.FirstRewardMask.v1";
 public static bool TestMode{get;private set;} public static bool AutoStart,Loading,ResumeRequested;public static int Destination,Hero;
 static int testUnlocked,testMask,testRewardMask,testResume,testHero,testCheckpoint=1;static bool testSave;
 static readonly int[] testWaves=new int[Scenes.Length];
 static readonly int[] testRanks=new int[Scenes.Length];
 static readonly float[] testTimes=new float[Scenes.Length];
 public static int Unlocked=>TestMode?testUnlocked:Mathf.Clamp(ProfileStore.GetInt(SaveKey,0),0,Scenes.Length-1);
 public static void MigrateExpansion(){if(TestMode||ProfileStore.GetInt("AD.Expansion.Migrated.v1",0)!=0)return;if((ProfileStore.GetInt(CompleteKey,0)&4)!=0&&ProfileStore.GetInt(SaveKey,0)<=2){ProfileStore.SetInt(SaveKey,3);ProfileStore.SetInt(ResumeKey,3);ProfileStore.SetInt(CheckpointKey,1);}ProfileStore.SetInt("AD.Expansion.Migrated.v1",1);ProfileStore.Save();}
 public static bool IsUnlocked(int chapter)=>chapter>=0&&chapter<Scenes.Length&&chapter<=Unlocked;
 public static bool HasSave=>TestMode?testSave:ProfileStore.HasKey(ResumeKey)||Unlocked>0;
 public static int ResumeChapter=>Mathf.Clamp(TestMode?testResume:ProfileStore.GetInt(ResumeKey,Unlocked),0,Unlocked);
 public static int ResumeHero=>Mathf.Clamp(TestMode?testHero:ProfileStore.GetInt(HeroKey,0),0,2);
 public static int CheckpointWave=>Mathf.Clamp(TestMode?testCheckpoint:ProfileStore.GetInt(CheckpointKey,1),1,3);
 public static void RecordCheckpoint(int chapter,int hero,int wave){if(!IsUnlocked(chapter))return;wave=Mathf.Clamp(wave,1,3);if(TestMode){testSave=true;testResume=chapter;testHero=hero;testCheckpoint=wave;return;}ProfileStore.SetInt(ResumeKey,chapter);ProfileStore.SetInt(HeroKey,hero);ProfileStore.SetInt(CheckpointKey,wave);ProfileStore.Save();}
 public static bool IsCompleted(int chapter)=>(!PlaytestProfile.Active&&chapter<Unlocked)||((TestMode?testMask:ProfileStore.GetInt(CompleteKey,0))&(1<<chapter))!=0;
 public static int ClearedWaves(int chapter)=>IsCompleted(chapter)?3:Mathf.Clamp(TestMode?testWaves[chapter]:ProfileStore.GetInt("AnimeDungeonRPG.Waves."+chapter,0),0,3);
 public static void RecordStart(int chapter,int hero)=>RecordCheckpoint(chapter,hero,1);
 public static void RecordWave(int chapter,int wave){int reached=Mathf.Max(ClearedWaves(chapter),Mathf.Clamp(wave,0,3));if(TestMode){testWaves[chapter]=reached;return;}ProfileStore.SetInt("AnimeDungeonRPG.Waves."+chapter,reached);ProfileStore.Save();}
 public static void Complete(int chapter){int next=Mathf.Clamp(chapter+1,0,Scenes.Length-1);if(TestMode){testUnlocked=Mathf.Max(testUnlocked,next);testMask|=1<<chapter;testResume=next;testCheckpoint=1;testSave=true;testWaves[chapter]=3;return;}ProfileStore.SetInt(CompleteKey,ProfileStore.GetInt(CompleteKey,0)|(1<<chapter));ProfileStore.SetInt(ResumeKey,next);ProfileStore.SetInt(CheckpointKey,1);if(next>Unlocked)ProfileStore.SetInt(SaveKey,next);ProfileStore.Save();}

 // Rank: 4=S, 3=A, 2=B, 1=C, 0=Unranked
 public static int BestRankIndex(int chapter){if(chapter<0||chapter>=Scenes.Length)return 0;return TestMode?testRanks[chapter]:ProfileStore.GetInt("AD.Record.Rank."+chapter,0);}
 public static string BestRankLabel(int chapter){int r=BestRankIndex(chapter);return r>=4?"S":r==3?"A":r==2?"B":r==1?"C":"";}
 public static float BestTime(int chapter){if(chapter<0||chapter>=Scenes.Length)return 0;return TestMode?testTimes[chapter]:ProfileStore.GetFloat("AD.Record.Time."+chapter,0);}
 public static void RecordRunRecord(int chapter,int rankIndex,float seconds){
  if(chapter<0||chapter>=Scenes.Length)return;
  int bestR=Mathf.Max(BestRankIndex(chapter),rankIndex);
  float curT=BestTime(chapter);
  float bestT=(curT<=.01f||seconds>.05f&&seconds<curT)?seconds:curT;
  if(TestMode){testRanks[chapter]=bestR;testTimes[chapter]=bestT;return;}
  ProfileStore.SetInt("AD.Record.Rank."+chapter,bestR);
  if(bestT>.01f)ProfileStore.SetFloat("AD.Record.Time."+chapter,bestT);
  ProfileStore.Save();
 }
 public static bool ClaimFirstClear(int chapter){
  if(chapter<0||chapter>=Scenes.Length)return false;
  int bit=1<<chapter;
  if(TestMode){if((testRewardMask&bit)!=0)return false;testRewardMask|=bit;return true;}
  int mask=ProfileStore.GetInt(RewardMaskKey,0);if((mask&bit)!=0)return false;
  ProfileStore.SetInt(RewardMaskKey,mask|bit);ProfileStore.Save();return true;
 }

 public static void BeginTest(){TestMode=true;ProfileStore.ResetTest();GamePreferences.ResetTest();testUnlocked=testMask=testRewardMask=testResume=testHero=0;testCheckpoint=1;testSave=false;System.Array.Clear(testWaves,0,testWaves.Length);System.Array.Clear(testRanks,0,testRanks.Length);System.Array.Clear(testTimes,0,testTimes.Length);ExpansionSave.ResetTest();AutoStart=Loading=ResumeRequested=false;Destination=Hero=0;}
 public static void EndTest(){TestMode=false;ProfileStore.ResetTest();ExpansionSave.ResetTest();GamePreferences.ResetTest();AutoStart=Loading=ResumeRequested=false;Destination=Hero=0;}
}
}
