using UnityEngine;
using UnityEngine.UI;
namespace AnimeDungeon {
public partial class DungeonGame {
 public void OpenSkills(){if(!CombatSession)return;if(screen==Screen.Play||screen==Screen.Pause)PrepReturn=screen;Show(Screen.Skills);}
 public void OpenInventory(){if(!CombatSession)return;if(screen==Screen.Play||screen==Screen.Pause)PrepReturn=screen;Show(Screen.Inventory);}
 public void OpenShop(){if(!CombatSession)return;if(screen==Screen.Play||screen==Screen.Pause)PrepReturn=screen;Show(Screen.Shop);}
 public bool EquipSkill(int slot,int id){foreach(float remaining in cooldown)if(remaining>.01f){Notify("Đợi các kỹ năng hồi xong để đổi trang bị.");return false;}bool success=SkillLoadout.Equip(selected,slot,id);if(success){for(int i=0;i<4;i++)cooldownMax[i]=Skill(i).cooldown;Show(Screen.Skills);}return success;}
 public void GrantInvulnerability(float seconds){invulnerable=Mathf.Max(invulnerable,Time.time+seconds);}
}
public partial class DungeonUI {
 int chosenSkill;Text buffState;
 static readonly string[] HeroRolesVI={"ĐẤU SĨ CHAKRA · BỀN BỈ","KIẾM KHÁCH LÔI HỎA · CHÍ MẠNG","SÁT THỦ BỘC PHÁ · DIỆN RỘNG"};
 static readonly string[] HeroWeaponsVI={"Kunai Phong Chakra","Thảo Thế Kiếm Kusanagi","Chốt Kích Nổ Quân Dụng"};
 static readonly string[] HeroPassivesVI={
  "Mạch Chakra Cửu Vĩ: Tự hồi 1.2 HP/s & 9.5 MP/s; Rasengan nổ xoáy lan, Phân Thân tốc chiến.",
  "Sharingan Tinh Anh: 24% chí mạng (×1.6 ST), +8% tốc chạy; Ảnh Bộ hồi HP/MP và giật sét.",
  "Trái Tim Quỷ Bom: Đòn đánh thứ 3 phát nổ diện rộng; Huyết Hồi và Quỷ Bom nổ xung kích."
 };

 void CombatMenuBase(string title,string subtitle=""){
  var accent=Accent(game.selected);
  Box("Combat menu shade",0,0,1280,720,new Color(.012f,.02f,.04f,.94f));
  Box("Header accent",44,24,4,52,accent);
  var tLbl=Label(title,58,20,398,34,24,gold,true);
  tLbl.resizeTextForBestFit=true;tLbl.resizeTextMinSize=18;tLbl.resizeTextMaxSize=24;
  if(!string.IsNullOrEmpty(subtitle)){
   var sLbl=Label(subtitle,58,54,398,22,12,muted);
   sLbl.resizeTextForBestFit=true;sLbl.resizeTextMinSize=10;sLbl.resizeTextMaxSize=12;
  }

  PremiumButton("Kỹ năng","Tab.Skills",466,27,94,42,()=>game.OpenSkills(),game.screen==DungeonGame.Screen.Skills);
  PremiumButton("Hành trang","Tab.Inventory",566,27,108,42,()=>game.OpenInventory(),game.screen==DungeonGame.Screen.Inventory);
  PremiumButton("Cửa hàng","Tab.Shop",680,27,96,42,()=>game.OpenShop(),game.screen==DungeonGame.Screen.Shop);

  var goldPill=Glass("Gold currency pill",786,27,138,42,new Color(.055f,.075f,.13f,.95f));
  Art("Border",0,0,138,42,new Color(1f,.82f,.32f,.42f),goldPill.transform);
  FantasyIcon("icon_gold",7,8,26,26,goldPill.transform);
  var goldTxt=Label(CombatInventory.Coins+" G",38,8,92,26,14,gold,true,goldPill.transform);goldTxt.alignment=TextAnchor.MiddleLeft;

  var essPill=Glass("Essence currency pill",932,27,136,42,new Color(.055f,.075f,.13f,.95f));
  Art("Border",0,0,136,42,new Color(.15f,.82f,.98f,.42f),essPill.transform);
  var essDisc=Box("Essence icon",10,10,22,22,AnimeUITheme.Cyan,essPill.transform);essDisc.sprite=UIArt.Disc;
  var essSym=Label("✦",0,0,22,22,12,new Color(.02f,.10f,.16f),true,essDisc.transform);essSym.alignment=TextAnchor.MiddleCenter;
  var essTxt=Label(CombatInventory.Essences+" ✦",38,8,90,26,14,AnimeUITheme.Cyan,true,essPill.transform);essTxt.alignment=TextAnchor.MiddleLeft;

  PremiumButton("←  Quay lại","CombatMenu.Back",1078,27,158,42,()=>game.ClosePrep());
  Rule(44,88,1192,new Color(.55f,.65f,.95f,.16f));
 }

 void DrawSegments(Transform parent,float x,float y,float totalW,float h,int filled,int max,Color activeColor){
  float gap=4f,segW=(totalW-gap*(max-1))/max;
  for(int i=0;i<max;i++){
   bool on=i<filled;
   var seg=Box("Seg "+i,x+i*(segW+gap),y,segW,h,on?activeColor:new Color(.10f,.13f,.22f,.92f),parent);
   UIArt.Round(seg);
  }
 }

 void SkillBook(){
  CombatMenuBase("NHẪN THUẬT & KỸ NĂNG","Chọn kỹ năng mở khóa và gán vào bốn ô chiến đấu Q / E / R / F.");
  var skills=game.SkillSet.skills;chosenSkill=Mathf.Clamp(chosenSkill,0,skills.Length-1);
  for(int i=0;i<skills.Length;i++){
   int index=i;var skill=skills[i];bool open=SkillLoadout.Unlocked(skill);float x=46+(i%2)*597,y=110+(i/2)*112;
   var card=Glass("Skill book / "+skill.id,x,y,572,100,new Color(.055f,.07f,.115f,.96f));
   FantasyFrame(card.transform,572,100,i==chosenSkill?Color.white:new Color(.76f,.82f,.94f,.90f),3.05f,5f);
   var iconFrame=Glass("Skill icon frame",14,16,68,68,new Color(.04f,.06f,.11f,.96f),card.transform);
   var icon=Box("Skill icon",10,10,48,48,open?Color.white:new Color(.35f,.38f,.45f),iconFrame.transform);icon.sprite=skill.icon;icon.preserveAspect=true;
   SkillFrameOverlay(0,0,68,68,iconFrame.transform,skill.ultimate?new Color(1f,.93f,.70f):Color.white);
   string equipped="";for(int k=0;k<4;k++)if(game.Skill(k).id==skill.id)equipped=" · "+(TouchPresentation.Enabled?"Ô "+(k+1):"QERF"[k].ToString());
   Label(skill.title+equipped,94,10,462,26,18,open?white:muted,true,card.transform);
   var details=Label(open?skill.description:"Hoàn thành Chương "+skill.unlockChapter+" để mở khóa.",94,38,462,38,12,muted,false,card.transform);
   details.resizeTextForBestFit=true;details.resizeTextMinSize=11;details.resizeTextMaxSize=12;
   string statLine=skill.mp+" MP  ·  "+skill.cooldown.ToString("0.#")+"s hồi"+(skill.damage>0?"  ·  "+Mathf.RoundToInt(skill.damage*game.CombatPower)+" ST":"")+(skill.heal>0?"  ·  +"+skill.heal.ToString("0")+" HP":"");
   Label(statLine,94,76,462,18,11,open?gold:muted,true,card.transform);
   if(i==chosenSkill){card.color=Color.Lerp(AnimeUITheme.Surface,Accent(game.selected),.15f);Art("Border",0,0,572,100,new Color(.65f,.48f,1f,.72f),card.transform);}
   card.raycastTarget=true;var button=card.gameObject.AddComponent<Button>();button.targetGraphic=card;button.onClick.AddListener(()=>{chosenSkill=index;Rebuild();});
  }
  var selected=skills[chosenSkill];
  Label("ĐANG CHỌN: "+selected.title.ToUpperInvariant()+"  ("+selected.mp+" MP · "+selected.cooldown.ToString("0.#")+"s HỒI)",48,576,1160,28,17,gold,true);
  for(int i=0;i<4;i++){int slot=i;var b=PremiumButton((TouchPresentation.Enabled?"Ô "+(i+1):"QERF"[i].ToString())+" · "+game.Skill(i).title,"Equip.Skill."+i,48+i*298,616,282,54,()=>game.EquipSkill(slot,selected.id),true);b.interactable=SkillLoadout.Unlocked(selected);}
 }

 void InventoryScreen(){
  var accent=Accent(game.selected);
  CombatMenuBase("HÀNH TRANG & ẤN VĂN","Quản lý thần binh, hộ giáp, dược phẩm và khắc Cổ Vật Ấn Văn.");
  // Left Column: Hero Dossier & Combat Power Overview
  var dossier=Glass("Hero dossier card",44,104,368,580,new Color(.045f,.06f,.11f,.96f));
  FantasyFrame(dossier.transform,368,580,new Color(1f,1f,1f,.98f),2.4f,7f);
  var pFrame=Glass("Portrait frame",18,18,74,74,new Color(accent.r,accent.g,accent.b,.18f),dossier.transform);
  Portrait(game.selected,9,9,56,pFrame.transform);
  SkillFrameOverlay(0,0,74,74,pFrame.transform);
  Label(game.names[game.selected].ToUpperInvariant(),104,16,246,30,22,white,true,dossier.transform);
  Label(HeroRolesVI[game.selected],104,46,246,22,11,gold,true,dossier.transform);
  int powerScore=Mathf.RoundToInt(game.HeroAttack(1)*game.CombatPower*12f+game.maxHp*2.5f+(1f-game.EffectiveDefenseMultiplier)*400f+game.HeroCritChance*300f);
  Label("LỰC CHIẾN: "+powerScore,104,68,246,24,14,AnimeUITheme.Cyan,true,dossier.transform);

  // HP & MP Live Bars
  FantasyIcon("icon_hp",18,104,18,18,dossier.transform);
  Label("SINH LỰC (HP)",40,104,132,20,11,muted,true,dossier.transform);
  var hpVal=Label(Mathf.CeilToInt(game.hp)+" / "+Mathf.RoundToInt(game.maxHp),170,104,180,20,12,white,true,dossier.transform);hpVal.alignment=TextAnchor.MiddleRight;
  Box("HP track",18,126,332,8,new Color(.09f,.12f,.20f,.95f),dossier.transform);
  Box("HP fill",18,126,332*Mathf.Clamp01(game.hp/Mathf.Max(1f,game.maxHp)),8,new Color(.20f,.86f,.52f),dossier.transform);

  FantasyIcon("icon_mp",18,142,18,18,dossier.transform);
  Label("NĂNG LƯỢNG (MP)",40,142,132,20,11,muted,true,dossier.transform);
  var mpVal=Label(Mathf.RoundToInt(game.energy)+" / 100",170,142,180,20,12,AnimeUITheme.Cyan,true,dossier.transform);mpVal.alignment=TextAnchor.MiddleRight;
  Box("MP track",18,164,332,6,new Color(.09f,.12f,.20f,.95f),dossier.transform);
  Box("MP fill",18,164,332*Mathf.Clamp01(game.energy/100f),6,AnimeUITheme.Cyan,dossier.transform);

  // Detailed Combat Stats
  Label("CHỈ SỐ CHIẾN ĐẤU THỰC TẾ",18,184,332,22,12,gold,true,dossier.transform);
  float atk1=game.HeroAttack(1)*game.CombatPower,atk3=game.HeroAttack(3)*game.CombatPower;
  int defPct=Mathf.RoundToInt((1f-game.EffectiveDefenseMultiplier)*100f);
  DossierStat(dossier.transform,"Sát thương chuỗi đòn",Mathf.RoundToInt(atk1)+" – "+Mathf.RoundToInt(atk3)+" ST (+"+Mathf.RoundToInt((game.CombatPower-1f)*100f)+"%)",Mathf.Clamp01(atk3/90f),210,accent,"icon_atk");
  DossierStat(dossier.transform,"Chống chịu sát thương",defPct+"% Giảm ST",Mathf.Clamp01(defPct/65f),256,AnimeUITheme.Cyan,"icon_shield");
  DossierStat(dossier.transform,"Tỷ lệ & Bội số chí mạng",Mathf.RoundToInt(game.HeroCritChance*100f)+"%  ·  ×"+game.HeroCritMultiplier.ToString("0.00"),Mathf.Clamp01(game.HeroCritChance/.35f),302,gold);
  DossierStat(dossier.transform,"Tốc chạy & Hồi năng lượng",(DungeonGame.WalkSpeed*game.SpeedMultiplier).ToString("0.0")+" m/s  ·  +"+game.HeroEnergyRegen.ToString("0.0")+"/s",Mathf.Clamp01(game.SpeedMultiplier/1.4f),348,new Color(.45f,.88f,.62f));

  // Hero Passive Card
  var passiveCard=Glass("Hero passive box",18,398,332,66,new Color(.065f,.085f,.15f,.94f),dossier.transform);
  Art("Border",0,0,332,66,new Color(accent.r,accent.g,accent.b,.32f),passiveCard.transform);
  Label("THIÊN PHÚ ĐẶC TRƯNG",12,6,308,18,11,gold,true,passiveCard.transform);
  var pText=Label(HeroPassivesVI[game.selected],12,24,308,38,11,white,false,passiveCard.transform);
  pText.resizeTextForBestFit=true;pText.resizeTextMinSize=10;pText.resizeTextMaxSize=11;

  // Quick Navigation Buttons inside Left Dossier
  PremiumButton("Cửa hàng & nâng cấp","Inventory.Shop",62,578,332,44,()=>game.OpenShop(),true);
  PremiumButton("Trang bị kỹ năng","Inventory.Skills",62,630,332,42,()=>game.OpenSkills());

  // Right Area: 2x2 Grid of Equipment & Consumable Cards
  // 1. Weapon Card
  var wCard=EquipmentCard("Vũ khí +"+CombatInventory.Weapon,HeroWeaponsVI[game.selected],
   CombatInventory.WeaponEquipped?"Tăng sát thương "+CombatInventory.WeaponBonusPercent(CombatInventory.Weapon)+"% · đang trang bị":"Chưa trang bị · Không cộng sát thương",
   CombatInventory.WeaponEquipped?"ĐÃ LẮP":"ĐÃ THÁO",CombatInventory.WeaponEquipped,
   UIArt.Fantasy("icon_atk")??game.SkillSet.skills[0].icon,CombatInventory.Weapon,CombatInventory.MaxWeaponLevel,gold,432,104);
  PremiumButton(CombatInventory.WeaponEquipped?"Bỏ trang bị vũ khí":"Trang bị vũ khí","Inventory.Weapon",452,324,356,46,()=>{CombatInventory.ToggleEquipment(true);Rebuild();});

  // 2. Armor Card
  var aCard=EquipmentCard("Giáp +"+CombatInventory.Armor,"Chiến Giáp Huyền Thiết",
   CombatInventory.ArmorEquipped?"Giảm sát thương nhận "+Mathf.RoundToInt((1-CombatInventory.Defense)*100)+"% · đang trang bị":"Chưa trang bị · Không cộng phòng thủ",
   CombatInventory.ArmorEquipped?"ĐÃ LẮP":"ĐÃ THÁO",CombatInventory.ArmorEquipped,
   UIArt.Fantasy("icon_shield")??game.SkillSet.skills[3].icon,CombatInventory.Armor,CombatInventory.MaxArmorLevel,AnimeUITheme.Cyan,840,104);
  PremiumButton(CombatInventory.ArmorEquipped?"Bỏ trang bị giáp":"Trang bị giáp","Inventory.Armor",860,324,356,46,()=>{CombatInventory.ToggleEquipment(false);Rebuild();});

  // 3. Healing Flask Card
  int flaskHeal=CombatInventory.FlaskHealAmount;
  var fCard=Glass("Flask card",432,402,396,282,new Color(.048f,.065f,.115f,.96f));
  FantasyFrame(fCard.transform,396,282,new Color(1f,1f,1f,.98f),2.5f,6f);
  var fIconBox=Glass("Flask icon frame",20,18,60,60,new Color(.05f,.06f,.11f,.95f),fCard.transform);
  var fIcon=Box("Flask icon",9,9,42,42,Color.white,fIconBox.transform);fIcon.sprite=UIArt.Fantasy("icon_hp")??game.SkillSet.skills[Mathf.Min(3,game.SkillSet.skills.Length-1)].icon;fIcon.preserveAspect=true;
  SkillFrameOverlay(0,0,60,60,fIconBox.transform);
  var stockBadge=Glass("Stock badge",252,20,124,26,new Color(.12f,.16f,.26f,.95f),fCard.transform);
  var stockTxt=Label("DỰ TRỮ: ×"+CombatInventory.Flasks,0,2,124,22,11,gold,true,stockBadge.transform);stockTxt.alignment=TextAnchor.MiddleCenter;
  Label("Bình hồi phục",90,18,160,30,22,white,true,fCard.transform);
  Label("Tinh Dược Hồi Phục Sinh Lực",90,48,286,22,12,gold,false,fCard.transform);
  Label("Hồi "+flaskHeal+" HP. Có thể sử dụng khi đang thiếu máu.",20,90,356,36,14,muted,false,fCard.transform);
  Label("Máu hiện tại: "+Mathf.CeilToInt(game.hp)+" / "+Mathf.RoundToInt(game.maxHp)+" HP  (Hồi +"+flaskHeal+" HP)",20,132,356,22,12,white,true,fCard.transform);
  Box("Flask HP preview track",20,158,356,10,new Color(.10f,.13f,.22f,.95f),fCard.transform);
  float curRatio=Mathf.Clamp01(game.hp/Mathf.Max(1f,game.maxHp)),healRatio=Mathf.Clamp01((game.hp+flaskHeal)/Mathf.Max(1f,game.maxHp));
  Box("Flask HP heal preview",20,158,356*healRatio,10,new Color(1f,.82f,.32f,.55f),fCard.transform);
  Box("Flask HP current",20,158,356*curRatio,10,new Color(.20f,.86f,.52f),fCard.transform);
  var drink=PremiumButton("Dùng bình hồi phục","Inventory.Drink",452,622,356,46,()=>{if(CombatInventory.Drink(game))Rebuild();},true);
  drink.interactable=CombatInventory.Flasks>0&&game.hp<game.maxHp;

  // 4. Ancient Relics ("Ấn Văn Cổ Đại") & Essence Awakening Card
  var eCard=Glass("Preparation card",840,402,396,282,new Color(.048f,.065f,.115f,.96f));
  FantasyFrame(eCard.transform,396,282,new Color(1f,1f,1f,.98f),2.5f,6f);
  Label("CỔ VẬT ẤN VĂN  ·  "+CombatRelics.EquippedCount+" / 2 Ô KHẮC",18,14,360,22,14,gold,true,eCard.transform);
  Label("Mở theo chương · Bấm để khắc tối đa 2 Ấn Văn ("+CombatRelics.ActiveSummary()+")",18,36,360,20,10,AnimeUITheme.Cyan,false,eCard.transform);
  int previewRelic=CombatRelics.Slot(0)>0?CombatRelics.Slot(0):1;
  for(int i=0;i<CombatRelics.Catalog.Length;i++){
   var rel=CombatRelics.Catalog[i];int rid=rel.id;
   bool unlocked=CombatRelics.IsUnlocked(rid),active=CombatRelics.HasEquipped(rid);
   float rx=18+(i%2)*183,ry=62+(i/2)*52;
   var rBox=Glass("Relic slot "+rid,rx,ry,177,46,active?Color.Lerp(new Color(.08f,.11f,.20f,.96f),rel.accent,.22f):new Color(.06f,.08f,.14f,.94f),eCard.transform);
   Art("Border",0,0,177,46,active?new Color(rel.accent.r,rel.accent.g,rel.accent.b,.88f):new Color(.35f,.42f,.68f,.26f),rBox.transform);
   Box("Relic bar",0,0,3,46,unlocked?rel.accent:new Color(.25f,.28f,.36f),rBox.transform);
   Label(rel.name,10,5,112,20,12,unlocked?white:muted,true,rBox.transform);
   var st=Label(active?"★ KÍCH HOẠT":unlocked?"SẴN SÀNG":"CHƯƠNG 0"+rel.unlockChapter,10,24,158,18,9,active?gold:unlocked?AnimeUITheme.Cyan:muted,true,rBox.transform);
   rBox.raycastTarget=true;
   var rb=rBox.gameObject.AddComponent<Button>();rb.targetGraphic=rBox;rb.interactable=unlocked;
   rb.onClick.AddListener(()=>{CombatRelics.ToggleEquip(rid);game.maxHp=120f+CombatRelics.BonusMaxHP;game.hp=Mathf.Min(game.hp,game.maxHp);Rebuild();});
   if(active)previewRelic=rid;
  }
  var pRel=CombatRelics.Catalog[Mathf.Clamp(previewRelic-1,0,CombatRelics.Catalog.Length-1)];
  var hintRel=Label(pRel.name+": "+pRel.summary,18,224,360,48,11,white,false,eCard.transform);
  hintRel.resizeTextForBestFit=true;hintRel.resizeTextMinSize=10;hintRel.resizeTextMaxSize=11;
 }

 void DossierStat(Transform parent,string name,string val,float ratio,float y,Color barColor,string iconName=null){
  float lx=18f;
  if(!string.IsNullOrEmpty(iconName)){FantasyIcon(iconName,18,y+1,18,18,parent);lx=40f;}
  Label(name,lx,y,145,20,12,muted,false,parent);
  var v=Label(val,180,y,170,20,12,white,true,parent);v.alignment=TextAnchor.MiddleRight;
  Box(name+" track",18,y+24,332,5,new Color(.09f,.12f,.20f,.95f),parent);
  Box(name+" fill",18,y+24,332*Mathf.Clamp01(ratio),5,barColor,parent);
 }

 Image EquipmentCard(string title,string subtitle,string detail,string badge,bool active,Sprite iconSprite,int level,int maxLevel,Color barColor,float x,float y){
  var card=Glass(title,x,y,396,282,new Color(.048f,.065f,.115f,.96f));
  FantasyFrame(card.transform,396,282,new Color(1f,1f,1f,.98f),2.5f,6f);
  var iconBox=Glass("Icon frame",20,18,60,60,new Color(.05f,.06f,.11f,.95f),card.transform);
  var ic=Box("Equip icon",9,9,42,42,Color.white,iconBox.transform);ic.sprite=iconSprite;ic.preserveAspect=true;
  SkillFrameOverlay(0,0,60,60,iconBox.transform);
  var statusPill=Glass("Status pill",268,20,108,26,active?new Color(.08f,.26f,.20f,.95f):new Color(.12f,.15f,.24f,.95f),card.transform);
  var statusTxt=Label(badge,0,2,108,22,11,active?new Color(.28f,.95f,.62f):muted,true,statusPill.transform);statusTxt.alignment=TextAnchor.MiddleCenter;
  Label(title,90,18,174,30,22,white,true,card.transform);
  Label(subtitle,90,48,286,22,12,barColor,false,card.transform);
  Label(detail,20,90,356,36,14,muted,false,card.transform);
  Label("Cấp độ rèn: "+level+" / "+maxLevel,20,132,356,22,12,white,true,card.transform);
  DrawSegments(card.transform,20,158,356,10,level,maxLevel,barColor);
  return card;
 }

 void ShopScreen(){
  CombatMenuBase("LÒ RÈN & THỨC TỈNH","Cường hóa thần binh, gia cố hộ giáp và khai mở mạch tinh hoa.");
  string[] products={"Flask","Weapon","Armor","EssenceAwakening"};
  string[] categories={"DƯỢC PHẨM CHIẾN TRƯỜNG","LÒ RÈN THẦN BINH","XƯỞNG GIA CỐ HỘ GIÁP","ĐÀI THỨC TỈNH TINH HOA"};
  int shopFlaskHeal=CombatInventory.FlaskHealAmount;
  string weaponTitle=CombatInventory.Weapon>=CombatInventory.MaxWeaponLevel?"Vũ khí tối đa · +"+CombatInventory.WeaponBonusPercent(CombatInventory.Weapon)+"% sát thương":"Rèn vũ khí · +"+CombatInventory.WeaponBonusPercent(CombatInventory.Weapon+1)+"% sát thương (cấp "+(CombatInventory.Weapon+1)+"/"+CombatInventory.MaxWeaponLevel+")";
  string armorTitle=CombatInventory.Armor>=CombatInventory.MaxArmorLevel?"Giáp tối đa · Giảm 35% sát thương":"Gia cố giáp · "+Mathf.RoundToInt((1-CombatInventory.ArmorMultiplier(CombatInventory.Armor))*100)+"% → "+Mathf.RoundToInt((1-CombatInventory.ArmorMultiplier(CombatInventory.Armor+1))*100)+"% giảm sát thương";
  string essenceTitle=CombatInventory.EssenceAwakening>=CombatInventory.MaxEssenceAwakening?"Tinh hoa tối đa · +"+(CombatInventory.MaxEssenceAwakening*4)+"% uy lực nhẫn thuật":"Thức tỉnh tinh hoa · +"+((CombatInventory.EssenceAwakening+1)*4)+"% uy lực nhẫn thuật (cấp "+(CombatInventory.EssenceAwakening+1)+"/"+CombatInventory.MaxEssenceAwakening+")";
  string[] titles={"Bình hồi phục · +"+shopFlaskHeal+" HP",weaponTitle,armorTitle,essenceTitle};
  string[] descs={
   "Tinh dược cấp tốc giúp hồi ngay "+shopFlaskHeal+" HP trong trận. Đang dự trữ: "+CombatInventory.Flasks+" bình.",
   "Mài sắc thần binh, cộng trực tiếp +5% sát thương đòn đánh và kỹ năng mỗi cấp rèn.",
   "Gia cố hộ giáp huyền thiết, giảm thêm 4% sát thương nhận từ quái và Thủ Lĩnh mỗi cấp.",
   "Khai mở mạch tinh hoa cổ đại, cộng thêm +4% tổng uy lực chiến đấu cho mọi anh hùng."
  };
  int[] levels={Mathf.Min(10,CombatInventory.Flasks),CombatInventory.Weapon,CombatInventory.Armor,CombatInventory.EssenceAwakening};
  int[] caps={10,CombatInventory.MaxWeaponLevel,CombatInventory.MaxArmorLevel,CombatInventory.MaxEssenceAwakening};
  Color[] themes={AnimeUITheme.Pink,gold,AnimeUITheme.Cyan,AnimeUITheme.Violet};
  var heroSkills=game.SkillSet.skills;
  Sprite[] icons={
   UIArt.Fantasy("icon_hp")??heroSkills[Mathf.Min(3,heroSkills.Length-1)].icon,
   UIArt.Fantasy("icon_atk")??heroSkills[0].icon,
   UIArt.Fantasy("icon_shield")??heroSkills[Mathf.Min(1,heroSkills.Length-1)].icon,
   heroSkills[Mathf.Min(2,heroSkills.Length-1)].icon
  };

  for(int i=0;i<4;i++){
   int n=i,price=CombatInventory.Price(products[i]);
   float x=44+(i%2)*606,y=108+(i/2)*294;
   Color theme=themes[i];
   var card=Glass("Shop item "+i,x,y,586,274,new Color(.048f,.065f,.115f,.96f));
   FantasyFrame(card.transform,586,274,new Color(1f,1f,1f,.98f),2.45f,6f);

   var iconFrame=Glass("Shop icon frame",20,20,64,64,new Color(.04f,.06f,.11f,.96f),card.transform);
   var ic=Box("Shop icon",10,10,44,44,Color.white,iconFrame.transform);ic.sprite=icons[i];ic.preserveAspect=true;
   SkillFrameOverlay(0,0,64,64,iconFrame.transform);

   var lvlPill=Glass("Shop level pill",20,94,64,22,new Color(.10f,.14f,.24f,.95f),card.transform);
   var lvlTxt=Label(i==0?"×"+CombatInventory.Flasks:levels[i]+"/"+caps[i],0,1,64,20,11,theme,true,lvlPill.transform);lvlTxt.alignment=TextAnchor.MiddleCenter;

   Label(categories[i],98,18,468,20,11,theme,true,card.transform);
   var tLabel=Label(titles[i],98,40,468,32,17,white,true,card.transform);
   tLabel.horizontalOverflow=HorizontalWrapMode.Overflow;
   tLabel.resizeTextForBestFit=true;tLabel.resizeTextMinSize=14;tLabel.resizeTextMaxSize=18;
   Label(descs[i],98,76,468,42,13,muted,false,card.transform);

   DrawSegments(card.transform,98,128,468,10,levels[i],caps[i],theme);
   string progressNote=i==0?"Dự trữ dược phẩm chiến dịch ("+CombatInventory.Flasks+" bình)":"Tiến độ rèn luyện: Cấp "+levels[i]+" / "+caps[i];
   Label(progressNote,98,146,468,20,11,muted,false,card.transform);

   var footer=Glass("Shop footer",18,188,550,68,new Color(.03f,.04f,.075f,.92f),card.transform);
   Art("Border",0,0,550,68,new Color(.35f,.42f,.68f,.24f),footer.transform);
   bool isEssence=products[i]=="EssenceAwakening";
   bool canAfford=price>=0&&(isEssence?CombatInventory.Essences>=price:CombatInventory.Coins>=price);
   string costText=price<0?"Đã đạt giới hạn":(isEssence?"Chi phí: "+price+" tinh chất":"Chi phí: "+price+" vàng");
   Label(costText,18,10,300,26,16,isEssence?AnimeUITheme.Cyan:gold,true,footer.transform);
   string statusNote=price<0?"Đã đạt cấp độ tối đa":canAfford?"Đủ nguyên liệu để nâng cấp":"Chưa đủ nguyên liệu yêu cầu";
   Label(statusNote,18,36,300,22,12,price<0?muted:canAfford?new Color(.32f,.92f,.62f):new Color(.92f,.35f,.42f),false,footer.transform);

   var buy=PremiumButton(price<0?"Đã tối đa":"Mua / Nâng cấp","Shop.Buy."+i,x+338,y+198,214,48,()=>{CombatInventory.Buy(products[n]);Rebuild();},true);
   buy.interactable=canAfford;
  }
 }

 void BlessingDraftScreen(){
  Box("Combat menu shade",0,0,1280,720,new Color(.012f,.02f,.045f,.94f));
  Box("Header accent",56,28,4,52,gold);
  Label("CHÚC PHÚC DỊ BIẾN KHE NỨT",72,22,740,38,28,gold,true);
  Label("Chọn 1 trong 3 Dị Biến cổ đại để cường hóa cả đội trong chương này (Còn "+RiftBlessings.PendingCount+" lượt chọn).",72,58,760,24,13,muted);
  PremiumButton("Để sau  ·  Esc","Blessing.Later",1048,28,176,44,()=>game.Show(DungeonGame.Screen.Play));
  Rule(56,94,1168,new Color(.65f,.58f,.95f,.18f));

  for(int i=0;i<3;i++){
   int slot=i,id=RiftBlessings.ChoiceAt(i);
   var def=RiftBlessings.Pool[id];
   int curStack=RiftBlessings.Stacks(id);
   float cx=56+i*400,cy=122;
   var card=Glass("Blessing card "+i,cx,cy,368,452,new Color(.045f,.06f,.115f,.97f));
   FantasyFrame(card.transform,368,452,new Color(1f,1f,1f,.98f),2.4f,7f);
   Art("Border",0,0,368,452,new Color(def.color.r,def.color.g,def.color.b,.45f),card.transform);

   var rarBadge=Glass("Rarity pill",22,22,126,26,new Color(def.color.r,def.color.g,def.color.b,.18f),card.transform);
   var rt=Label("✦ "+def.rarity,0,2,126,22,11,def.color,true,rarBadge.transform);rt.alignment=TextAnchor.MiddleCenter;

   var stkBadge=Glass("Stack pill",242,22,104,26,new Color(.10f,.14f,.24f,.95f),card.transform);
   var st=Label("Bậc "+curStack+" → "+(curStack+1),0,2,104,22,11,white,true,stkBadge.transform);st.alignment=TextAnchor.MiddleCenter;

   var emblemRing=Glass("Arcane disc",140,74,88,88,new Color(def.color.r,def.color.g,def.color.b,.16f),card.transform);
   emblemRing.sprite=UIArt.Disc;
   var emblemCore=Art("Emblem",162,96,44,44,def.color,card.transform);

   var titleLbl=Label(def.title,22,184,324,36,22,white,true,card.transform);titleLbl.alignment=TextAnchor.MiddleCenter;
   RuleInCard(card.transform,34,230,300);
   var descLbl=Label(def.description,26,248,316,96,15,new Color(.82f,.87f,.95f),false,card.transform);
   descLbl.alignment=TextAnchor.UpperCenter;descLbl.lineSpacing=1.18f;

   Label("Cộng dồn không giới hạn trong chương",26,350,316,22,11,muted,false,card.transform).alignment=TextAnchor.MiddleCenter;
   PremiumButton("Khắc Ấn  ·  Phím "+(i+1),"Blessing.Pick."+i,cx+24,cy+384,320,48,()=>game.SelectBlessingCard(slot),true);
  }

  bool canReroll=CombatInventory.Coins>=25;
  var reroll=PremiumButton("Đổi 3 thẻ khác (25 Vàng · Hiện có "+CombatInventory.Coins+"G)","Blessing.Reroll",420,606,440,46,()=>{
   if(CombatInventory.Coins<25)return;
   if(ProfileStore.Transaction(()=>ProfileStore.SetInt("AD.Inventory.Coins",CombatInventory.Coins-25))){
    RiftBlessings.RollChoices();MenuAudio.Play("Click");Rebuild();
   }
  });
  reroll.interactable=canReroll;
 }
}
public class HoldDetail:MonoBehaviour,UnityEngine.EventSystems.IPointerDownHandler,UnityEngine.EventSystems.IPointerUpHandler {
 public Text detail;bool held;float time;
 public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e){held=true;time=0;}
 public void OnPointerUp(UnityEngine.EventSystems.PointerEventData e){held=false;if(detail)detail.color=new Color(.55f,.63f,.72f);}
 void Update(){if(held){time+=Time.unscaledDeltaTime;if(time>.4f&&detail)detail.color=Color.white;}}
}
}
