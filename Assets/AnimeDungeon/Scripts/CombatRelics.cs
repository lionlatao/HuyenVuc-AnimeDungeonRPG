using UnityEngine;

namespace AnimeDungeon {
public struct RelicDef {
 public int id;
 public int unlockChapter;
 public string name;
 public string subtitle;
 public string summary;
 public Color accent;
}

// Permanent passive Relics ("Cổ Vật Ấn Văn") unlocked by clearing campaign chapters.
// Stored via existing ProfileStore keys so SaveSchema=1 remains 100% compatible.
public static class CombatRelics {
 public static readonly RelicDef[] Catalog={
  new(){id=1,unlockChapter=1,name="Ấn Hỏa Hồ",subtitle="Chương 01 · Xích Nha",summary="+25 HP tối đa và Bình hồi phục hồi thêm +15 HP.",accent=new Color(1f,.58f,.22f)},
  new(){id=2,unlockChapter=2,name="Ấn Độc Tơ",subtitle="Chương 02 · Dạ Chu",summary="+10% Tỷ lệ chí mạng và +0.20× Bội số chí mạng.",accent=new Color(.62f,.95f,.32f)},
  new(){id=3,unlockChapter=3,name="Ấn Tinh Vân",subtitle="Chương 03 · Hư Lôi",summary="+3.5 MP/giây hồi năng lượng và giảm 15% sát thương khi đổi tướng.",accent=new Color(.24f,.82f,1f)},
  new(){id=4,unlockChapter=4,name="Ấn Sơn Thần",subtitle="Chương 04 · Sơn Nha",summary="+40% tốc độ tích Thanh Phá Giáp lên Thủ Lĩnh & Tinh Anh.",accent=new Color(.96f,.78f,.32f)},
  new(){id=5,unlockChapter=5,name="Ấn Lôi Thành",subtitle="Chương 05 · Thành Vệ",summary="Giảm 15% thời gian hồi chiêu cho toàn bộ kỹ năng Q / E / R / F.",accent=new Color(.64f,.44f,1f)},
  new(){id=6,unlockChapter=6,name="Ấn Băng Tuyết",subtitle="Chương 06 · Băng Nha",summary="Mở rộng cửa sổ Né Hoàn Hảo +25% và tăng +25% ST Phản Kích.",accent=new Color(.48f,.92f,1f)}
 };

 const string Slot0Key="AD.Relics.Slot0",Slot1Key="AD.Relics.Slot1";

 public static bool IsUnlocked(int id){
  if(id<1||id>Catalog.Length)return false;
  int req=Catalog[id-1].unlockChapter;
  return CampaignProgress.IsCompleted(req-1);
 }

 public static int Slot(int slot)=>ProfileStore.GetInt(slot==0?Slot0Key:Slot1Key,0);

 public static bool HasEquipped(int id)=>!CampaignProgress.TestMode&&IsUnlocked(id)&&(Slot(0)==id||Slot(1)==id);

 public static void ToggleEquip(int id){
  if(!IsUnlocked(id))return;
  int s0=Slot(0),s1=Slot(1);
  if(s0==id){ProfileStore.Transaction(()=>ProfileStore.SetInt(Slot0Key,0));return;}
  if(s1==id){ProfileStore.Transaction(()=>ProfileStore.SetInt(Slot1Key,0));return;}
  if(s0==0||!IsUnlocked(s0)){ProfileStore.Transaction(()=>ProfileStore.SetInt(Slot0Key,id));return;}
  if(s1==0||!IsUnlocked(s1)){ProfileStore.Transaction(()=>ProfileStore.SetInt(Slot1Key,id));return;}
  ProfileStore.Transaction(()=>{ProfileStore.SetInt(Slot0Key,s1);ProfileStore.SetInt(Slot1Key,id);});
 }

 public static float BonusMaxHP=>HasEquipped(1)?25f:0f;
 public static int BonusFlaskHeal=>HasEquipped(1)?15:0;
 public static float BonusCritChance=>HasEquipped(2)?.10f:0f;
 public static float BonusCritMult=>HasEquipped(2)?.20f:0f;
 public static float BonusMpRegen=>HasEquipped(3)?3.5f:0f;
 public static float SwapShieldSeconds=>HasEquipped(3)?3.5f:0f;
 public static float BreakGainMultiplier=>HasEquipped(4)?1.40f:1f;
 public static float CooldownMultiplier=>HasEquipped(5)?.85f:1f;
 public static float PerfectWindowBonus=>HasEquipped(6)?.075f:0f;
 public static float CounterDamageBonus=>HasEquipped(6)?.25f:0f;

 public static int EquippedCount=>(HasEquipped(Slot(0))?1:0)+(Slot(1)!=Slot(0)&&HasEquipped(Slot(1))?1:0);

 public static string ActiveSummary(){
  int s0=Slot(0),s1=Slot(1);
  string a=HasEquipped(s0)?Catalog[s0-1].name:"";
  string b=s1!=s0&&HasEquipped(s1)?Catalog[s1-1].name:"";
  if(a.Length>0&&b.Length>0)return a+" · "+b;
  if(a.Length>0)return a;
  if(b.Length>0)return b;
  return "Chưa khắc Ấn Văn";
 }
}
}
