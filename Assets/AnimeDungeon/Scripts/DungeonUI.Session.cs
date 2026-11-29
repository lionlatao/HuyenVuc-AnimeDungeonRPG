using UnityEngine;
using UnityEngine.UI;
namespace AnimeDungeon {
public partial class DungeonUI {
 void PauseMenu(){
  HUD();
  var hideNames=new System.Collections.Generic.HashSet<string>{"Movement controls plate","Control hint plate","Skill hover hint","Quick flask tile","Blessing alert button","Squad tag card 0","Squad tag card 1","Notice banner","HUD.Help","TÚI · I","TÚI","CHIÊU · K","CHIÊU","II","G · TƯƠNG TÁC","TƯƠNG TÁC"};
  foreach(Transform child in root)if(child.gameObject.activeSelf&&hideNames.Contains(child.name))child.gameObject.SetActive(false);
  if(hotbarRect){foreach(Transform hc in hotbarRect)if(hc.name=="Skill hover hint")hc.gameObject.SetActive(false);}
  Box("Pause shade",0,0,1280,720,new Color(.012f,.02f,.045f,.86f));
  var panel=Glass("Pause panel",402,98,476,534,new Color(.035f,.05f,.095f,.98f));
  FantasyFrame(panel.transform,476,534,new Color(1f,1f,1f,.99f),2.35f,8f);
  Label("TẠM DỪNG CHIẾN ĐẤU",438,128,404,42,28,white,true);
  Label("Chương 0"+(game.LevelIndex+1)+" · "+ChapterNamesVI[Mathf.Clamp(game.LevelIndex,0,ChapterNamesVI.Length-1)]+"  •  Điểm nghỉ "+game.Checkpoint+" / 3",438,176,404,24,13,gold,true);
  Rule(438,210,404,new Color(.52f,.58f,.88f,.20f));
  var cont=PremiumButton("Tiếp tục chiến đấu     →","CONTINUE",438,228,404,48,()=>game.TogglePause(),true);
  defaultFocus=cont.gameObject;
  PremiumButton("Trở lại điểm nghỉ gần nhất","Pause.Checkpoint",438,288,404,42,()=>game.RetryCheckpoint());
  PremiumButton("Cài đặt hệ thống","Pause.Settings",438,338,404,42,()=>game.OpenSettings());
  PremiumButton("Sổ tay điều khiển","Pause.Help",438,388,404,42,()=>game.OpenHelp());
  PremiumButton("Về trang chủ","Pause.Menu",438,438,404,42,()=>game.ReturnToMainMenu());
  Rule(438,494,404,new Color(.52f,.58f,.88f,.18f));
  Label("Tiến trình đợt và mục tiêu được tự lưu · Trở lại điểm nghỉ hồi đầy HP & MP.",438,506,404,36,12,muted);
  PremiumButton("Kỹ năng","Pause.Skills",438,554,128,40,()=>game.OpenSkills());
  PremiumButton("Hành trang","Pause.Inventory",575,554,130,40,()=>game.OpenInventory());
  PremiumButton("Cửa hàng","Pause.Shop",714,554,128,40,()=>game.OpenShop());
 }
 void Help(){
  Art("MenuScrim",0,0,1280,720,new Color(1,1,1,.95f));
  var panel=Glass("Help panel",180,48,920,624,new Color(.035f,.05f,.095f,.97f));
  FantasyFrame(panel.transform,920,624,new Color(1f,1f,1f,.98f),2.15f,8f);
  Label("SỔ TAY LÀM CHỦ HUYỀN VỰC",224,72,832,42,30,white,true);
  Label("Quan sát vòng cảnh báo đỏ/vàng, né đúng nhịp để kích hoạt Phản Kích và đổi tướng Hợp Kích phá giáp Thủ Lĩnh.",224,116,832,26,14,muted);
  Rule(224,152,832,new Color(.55f,.65f,.95f,.18f));
  string[] keys={"W A S D / CẦN TRÁI","1  ·  2  ·  3","SHIFT ĐÚNG NHỊP","J / CHUỘT TRÁI","Q  E  R  F","C  ·  PHÍM B","G / TƯƠNG TÁC","CHUỘT / TAB","I · K · ESC"};
  string[] actions={"Di chuyển linh hoạt (giữ Shift để chạy bứt tốc)","Đổi tức thì Naruto · Sasuke · Reze tung Đòn Hợp Kích Xuất Trận","Né nhanh · Bấm sát lúc đòn chạm để Né Hoàn Hảo (+MP & Phản Kích)","Combo 3 đòn cận chiến · Phá Tinh Thể Hỗn Mang & Giáp Thủ Lĩnh","Bốn nhẫn thuật / tuyệt kỹ riêng của từng anh hùng (MP hồi độc lập)","Uống nhanh Bình máu (C) · Chọn thẻ Chúc Phúc Dị Biến (B)","Mở rương tiếp tế, phá phong ấn hoặc thắp đèn cổ","Xoay góc nhìn chiến đấu · Khóa mục tiêu chiến thuật (Tab)","Mở Hành trang & Ấn Văn (I) · Kỹ năng (K) · Tạm dừng (Esc)"};
  for(int i=0;i<keys.Length;i++){float y=168+i*37;var kb=Glass("Key backdrop",224,y,208,30,new Color(.08f,.11f,.20f,.94f));Art("Border",0,0,208,30,new Color(1f,.82f,.32f,.28f),kb.transform);var kl=Label(keys[i],8,4,192,22,11,gold,true,kb.transform);kl.alignment=TextAnchor.MiddleCenter;Label(actions[i],448,y+3,608,26,14,white);}
  Label("Hỗ trợ đầy đủ Bàn phím + Chuột, Tay cầm (Xbox / DualSense) và Màn hình cảm ứng.",224,514,832,26,13,AnimeUITheme.Cyan,true);
  var ok=PremiumButton("Đã hiểu  ·  Quay lại","Help.Back",380,556,520,48,()=>game.CloseHelp(),true);
  defaultFocus=ok.gameObject;
 }
 void ResultScreen(bool victory){
  Box("Result shade",0,0,1280,720,new Color(.015f,.025f,.045f,.90f));
  var rPanel=Glass("Result panel",290,128,700,504,new Color(.035f,.05f,.085f,.98f));
  FantasyFrame(rPanel.transform,700,504,victory?new Color(1f,1f,1f,.99f):new Color(.96f,.92f,.94f,.99f),2.25f,8f);
  FantasyIcon(victory?"banner_victory":"banner_defeat",456,22,368,184);

  var badge=Glass("Result badge",318,146,136,48,victory?new Color(.07f,.20f,.17f,.95f):new Color(.22f,.08f,.13f,.95f));
  Art("Border",0,0,136,48,victory?new Color(1f,.82f,.32f,.45f):new Color(.92f,.32f,.42f,.45f),badge.transform);
  var chTag=Label("CHƯƠNG 0"+(game.LevelIndex+1),8,5,120,18,10,muted,true,badge.transform);chTag.alignment=TextAnchor.MiddleCenter;
  var stTag=Label(victory?"HOÀN THÀNH":"CÒN DANG DỞ",8,23,120,20,12,victory?gold:new Color(1f,.58f,.62f),true,badge.transform);stTag.alignment=TextAnchor.MiddleCenter;

  if(victory){
   string rk=string.IsNullOrEmpty(game.RunRank)?"A":game.RunRank;
   Color rkCol=rk=="S"?new Color(1f,.84f,.26f):rk=="A"?new Color(.68f,.42f,1f):rk=="B"?AnimeUITheme.Cyan:muted;
   var rankBox=Glass("Victory rank badge",826,146,136,48,new Color(.06f,.08f,.15f,.96f));
   Art("Border",0,0,136,48,new Color(rkCol.r,rkCol.g,rkCol.b,.65f),rankBox.transform);
   var rHead=Label("HẠNG TRẬN",8,4,120,18,10,muted,true,rankBox.transform);rHead.alignment=TextAnchor.MiddleCenter;
   var rVal=Label(rk=="S"?"S · CỰC PHẨM":rk,8,21,120,24,16,rkCol,true,rankBox.transform);rVal.alignment=TextAnchor.MiddleCenter;
  }
  var subTitle=Label(victory?(game.HasNextChapter?"MỘT MIỀN ĐẤT HỒI SINH":"BÌNH MINH TRỞ LẠI"):"Ý CHÍ CHƯA TẮT",328,208,624,36,24,white,true);
  subTitle.alignment=TextAnchor.MiddleCenter;
  var summary=Label(victory?GameIdentity.Victory(game.LevelIndex):"Lùi một bước, trở lại mạnh hơn. Điểm nghỉ của bạn vẫn được giữ lại.",328,244,624,48,14,muted);
  summary.alignment=TextAnchor.UpperCenter;
  Rule(328,298,624,new Color(.5f,.61f,.75f,.22f));
  int cols=victory?4:3;float cardW=victory?147f:198f,gap=victory?12f:15f;
  for(int i=0;i<cols;i++){
   var sc=Glass("Result stat card",328+i*(cardW+gap),310,cardW,86,new Color(.065f,.085f,.15f,.95f));
   FantasyFrame(sc.transform,cardW,86,new Color(.92f,.95f,1f,.94f),3.6f,4f);
  }
  if(victory){
   Label("NHÂN VẬT",340,320,125,20,11,gold,true);Label(game.names[game.selected],340,346,125,30,19,white,true);
   FantasyIcon("icon_atk",338+(cardW+gap),320,16,16);Label("HẠ ĐỊCH · COMBO",358+(cardW+gap),320,114,20,10,gold,true);Label(game.RunDefeated+" hạ · "+game.RunMaxCombo+" hit",340+(cardW+gap),346,130,30,16,white,true);
   Label("THỜI GIAN",340+2*(cardW+gap),320,125,20,11,gold,true);Label(System.TimeSpan.FromSeconds(game.RunSeconds).ToString(@"mm\:ss"),340+2*(cardW+gap),346,125,30,19,white,true);
   FantasyIcon("icon_gold",338+3*(cardW+gap),320,16,16);Label("CHIẾN LỢI PHẨM",358+3*(cardW+gap),320,114,20,10,AnimeUITheme.Cyan,true);Label("+"+game.RunGoldEarned+"G · +"+game.RunEssenceEarned+"✦",340+3*(cardW+gap),346,130,30,16,gold,true);
  }else{
   Label("NHÂN VẬT",342,320,170,22,11,gold,true);Label(game.names[game.selected],342,348,170,30,20,white,true);
   FantasyIcon("icon_atk",340+(cardW+gap),322,17,17);Label("ĐÃ HẠ",362+(cardW+gap),320,150,22,11,gold,true);Label(game.RunDefeated+" mục tiêu",342+(cardW+gap),348,170,30,20,white,true);
   Label("THỜI GIAN",342+2*(cardW+gap),320,170,22,11,gold,true);Label(System.TimeSpan.FromSeconds(game.RunSeconds).ToString(@"mm\:ss"),342+2*(cardW+gap),348,170,30,20,white,true);
  }
  if(victory){PremiumButton(game.HasNextChapter?"Sang chương tiếp     →":"Chơi lại chương cuối",game.HasNextChapter?"NEXT CHAPTER  →":"PLAY AGAIN",328,414,624,49,()=>{if(game.HasNextChapter)game.NextChapter();else game.Begin();},true);}
  else PremiumButton("Trở lại điểm nghỉ     →","TRY AGAIN",328,414,624,49,()=>game.RetryCheckpoint(),true);
  PremiumButton(victory?"Chơi lại chương này":"Chọn nhân vật",victory?"REPLAY THIS CHAPTER":"HERO ROSTER",328,476,304,43,()=>{if(victory)game.Begin();else game.OpenSelect();});
  PremiumButton("Về trang chủ","Result.Menu",648,476,304,43,()=>game.ReturnToMainMenu());
  string foot=victory?(game.RunFirstClear?"★ Thưởng vượt ải lần đầu đã cộng vào Hành trang! Tiến trình đã lưu.":"Tiến trình và kỷ lục chiến đấu đã được lưu."):"Bắt đầu lại đợt hiện tại với đầy đủ HP và MP.";
  var footLbl=Label(foot,328,536,624,28,13,victory&&game.RunFirstClear?gold:muted);
  footLbl.alignment=TextAnchor.MiddleCenter;
 }
}
}
