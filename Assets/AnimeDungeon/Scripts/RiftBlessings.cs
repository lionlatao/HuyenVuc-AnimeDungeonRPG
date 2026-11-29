using System.Collections.Generic;
using UnityEngine;

namespace AnimeDungeon {
public struct BlessingDef {
 public int id;
 public string title;
 public string rarity;
 public string description;
 public Color color;
}

// In-run Roguelite Rift Blessings ("Chúc Phúc Dị Biến Khe Nứt") earned by clearing waves & seals.
public static class RiftBlessings {
 public static readonly BlessingDef[] Pool={
  new(){id=0,title="Lôi Ảnh Phản Kích",rarity="SỬ THI",description="Né Hoàn Hảo giáng tia sét 48 ST vào kẻ địch gần nhất và hồi thêm +12 MP.",color=new Color(.35f,.92f,1f)},
  new(){id=1,title="Tam Anh Hợp Kích",rarity="HUYỀN THOẠI",description="Đổi nhân vật (1/2/3) tăng +28% ST trong 5s và cường hóa đòn xuất trận ×1.5.",color=new Color(1f,.82f,.28f)},
  new(){id=2,title="Huyết Tinh Hấp Thụ",rarity="HIẾM",description="Hạ gục kẻ địch hồi ngay +8 HP; mỗi đòn Chí mạng hồi +2 HP.",color=new Color(.25f,.95f,.62f)},
  new(){id=3,title="Bộc Phá Hư Không",rarity="SỬ THI",description="Đòn đánh thường thứ 3 tăng +40% sát thương diện rộng và đẩy lùi mạnh.",color=new Color(.96f,.36f,.58f)},
  new(){id=4,title="Ấn Chú Phá Giáp",rarity="HIẾM",description="Tăng +45% tốc độ tích Phá Giáp; Thủ Lĩnh bị Choáng chịu tới ×1.55 ST.",color=new Color(1f,.72f,.24f)},
  new(){id=5,title="Mạch Chakra Vô Tận",rarity="SỬ THI",description="Giảm 20% tiêu hao MP mọi kỹ năng và tăng +35% tốc độ hồi năng lượng.",color=new Color(.42f,.76f,1f)},
  new(){id=6,title="Thiên Hỏa Liên Kích",rarity="HIẾM",description="Tất cả kỹ năng Q / E / R / F gây thêm +22% sát thương nguyên tố.",color=new Color(1f,.48f,.22f)},
  new(){id=7,title="Giáp Kính Thời Không",rarity="HIẾM",description="Giảm 18% sát thương nhận vào và phát xung lực đẩy lùi quái khi trúng đòn.",color=new Color(.68f,.48f,1f)}
 };

 static readonly int[] stacks=new int[Pool.Length];
 static readonly int[] currentChoices={0,1,2};
 public static int PendingCount{get;private set;}
 public static int TotalChosen{get;private set;}

 public static void ResetRun(){
  System.Array.Clear(stacks,0,stacks.Length);
  PendingCount=0;
  TotalChosen=0;
  RollChoices();
 }

 public static int Stacks(int id)=>(id>=0&&id<stacks.Length)?stacks[id]:0;
 public static bool Has(int id)=>Stacks(id)>0;
 public static int ChoiceAt(int slot)=>currentChoices[Mathf.Clamp(slot,0,2)];

 public static void GrantCharge(DungeonGame game){
  if(!game||CampaignProgress.TestMode||StandaloneSmoke.Active||game.testing)return;
  PendingCount++;
  if(PendingCount==1)RollChoices();
  game.CombatSound("ChestOpen",.5f);
  game.Notify("✦ DỊ BIẾN KHE NỨT! Nhấn [B] để chọn 1 trong 3 Chúc Phúc Cường Hóa!");
 }

 public static void ForceOfferForSmoke(){
  PendingCount=1;
  RollChoices();
 }

 public static void RollChoices(){
  var bag=new List<int>{0,1,2,3,4,5,6,7};
  for(int i=0;i<3;i++){
   int pick=Random.Range(0,bag.Count);
   currentChoices[i]=bag[pick];
   bag.RemoveAt(pick);
  }
 }

 public static bool Choose(DungeonGame game,int slot){
  if(PendingCount<=0||slot<0||slot>2)return false;
  int id=currentChoices[slot];
  stacks[id]++;
  TotalChosen++;
  PendingCount--;
  if(PendingCount>0)RollChoices();
  if(game&&game.player){
   var def=Pool[id];
   PixelFX.SpawnFlipbook("level-up",game.player.transform.position+Vector3.up*.9f,def.color,2.1f,.6f);
   game.CombatSound("SealActivate",.6f);
   game.Notify("✦ Đã khắc Chúc Phúc: "+def.title+" (Bậc "+stacks[id]+")");
  }
  return true;
 }

 public static float SkillDamageMult=>1f+.22f*Stacks(6);
 public static float ComboFinisherMult=>1f+.40f*Stacks(3);
 public static float BreakGainMult=>1f+.45f*Stacks(4);
 public static float BrokenDamageMult=>Has(4)?(1.35f+.20f*Stacks(4)):1.35f;
 public static float MpCostMult=>Mathf.Pow(.80f,Stacks(5));
 public static float MpRegenMult=>1f+.35f*Stacks(5);
 public static float DefenseMult=>Mathf.Pow(.82f,Stacks(7));
}
}
