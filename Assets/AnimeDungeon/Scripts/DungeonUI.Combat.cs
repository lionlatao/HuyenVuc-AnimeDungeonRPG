using UnityEngine;
using UnityEngine.UI;
namespace AnimeDungeon {
public partial class DungeonUI {
 bool missionCollapsed;
 Image hpTrail,vitalPulse;Text missionDetail,bossHealth,bossBadgeText;
 float displayedHP,delayedHP,displayedMP,previousHP,hpDelay,healthPulse;bool healingPulse;
 CanvasGroup waveBannerGroup,controlsPlateGroup,skillHintGroup,noticeGroup;RectTransform waveBannerRect,noticeRect;Text waveBannerTitle,waveBannerDetail,liveCurrencyText;
 float waveBannerAge=10;int bannerWave=-1,bannerChapter=-1;GameObject bannerPlayer;
 DungeonGame.Foe displayedBoss;float displayedBossHP,bossTrailHP,displayedBossBreak;Image bossTrail,bossBreakFill,bossBadgeBox;
 Button interactButton,flaskButton,blessingHudButton;Image flaskCdFill,flaskBorder,blessingHudBorder;Text flaskCountText,flaskTimerText,blessingHudText;
 readonly int[] squadCardHero=new int[2];readonly Button[] squadButtons=new Button[2];readonly Image[] squadMpFills=new Image[2],squadBorders=new Image[2];readonly Text[] squadStates=new Text[2];

 CanvasGroup comboGroup;RectTransform comboRect;Text comboNumberText,comboRankText,comboTitleText;Image comboMeterFill;
 float comboPunch=1f,lastComboCount,comboTimer;

 static Color CombatEdge(Color accent,float opacity){var c=Color.Lerp(accent,new Color(.61f,.69f,.82f),.65f);c.a=opacity;return c;}
 static void PinCombat(RectTransform rect,Vector2 anchor,Vector2 pivot,Vector2 position){rect.anchorMin=rect.anchorMax=anchor;rect.pivot=pivot;rect.anchoredPosition=position;}

 bool CanInteractAny=>(game.Expansion&&game.Expansion.CanInteractNow)||(game.layout&&game.layout.CanInteractSupply(game));
 void TriggerInteractAny(){if(game.Expansion&&game.Expansion.CanInteractNow)game.Expansion.TryInteract();else if(game.layout)game.layout.TryOpenSupply(game);}

 void HUD(){
  var accent=Accent(game.selected);
  BuildNoticeAndFlash(accent);
  BuildMissionHUD(accent);BuildPlayerHUD(accent);BuildSquadHUD();SkillHotbar();BuildQuickFlaskHUD();BuildBlessingPromptHUD();BuildBossHUD();BuildComboHUD(accent);BuildWaveBanner(accent);BuildWorldHints();PlatformControls();
  interactButton=HudPillButton(TouchPresentation.Enabled?"TƯƠNG TÁC":"G · TƯƠNG TÁC","G · TƯƠNG TÁC",0,0,216,40,TriggerInteractAny);
  PinCombat(interactButton.GetComponent<RectTransform>(),new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,82));
  interactButton.GetComponent<Image>().color=new Color(.06f,.08f,.16f,.95f);
  interactButton.gameObject.SetActive(CanInteractAny);

  var controlsPlate=Glass("Movement controls plate",0,0,546,28,new Color(.03f,.045f,.085f,.76f));
  PinCombat(controlsPlate.rectTransform,Vector2.zero,Vector2.zero,new Vector2(24,20));
  Art("Border",0,0,546,28,new Color(.42f,.48f,.78f,.24f),controlsPlate.transform);
  controlsPlateGroup=controlsPlate.gameObject.AddComponent<CanvasGroup>();controlsPlateGroup.blocksRaycasts=false;
  controlsPlate.gameObject.SetActive(!TouchPresentation.Enabled);
  var ctrlTxt=Label("WASD Di chuyển  ·  Shift Né hoàn hảo  ·  J / Chuột Đánh  ·  1·2·3 Hợp Kích  ·  Tab Khóa",12,4,522,20,11,muted,false,controlsPlate.transform);
  ctrlTxt.alignment=TextAnchor.MiddleLeft;

  var hintPlate=Rect("Skill hover hint",0,-25,352,20,hotbarRect);
  skillHintGroup=hintPlate.gameObject.AddComponent<CanvasGroup>();skillHintGroup.blocksRaycasts=false;
  var hint=Label("Giữ Alt · Rê chuột xem chi tiết chiêu",0,0,348,20,11,muted,false,hintPlate);hint.alignment=TextAnchor.MiddleRight;
  var hintSh=hint.gameObject.AddComponent<Outline>();hintSh.effectColor=new Color(0,0,0,.85f);hintSh.effectDistance=new Vector2(1,-1);
  hintPlate.gameObject.SetActive(!TouchPresentation.Enabled);

  combo=Label("",0,-44,352,24,16,Color.Lerp(accent,white,.35f),true,hotbarRect);combo.alignment=TextAnchor.UpperRight;combo.gameObject.SetActive(false);
  HudPillButton("II","II",-24,-18,36,34,()=>game.TogglePause());
 }

 void BuildNoticeAndFlash(Color accent){
  flash=Art("Border",0,0,1280,720,new Color(1f,.18f,.26f,0));
  Stretch(flash.rectTransform);flash.pixelsPerUnitMultiplier=.45f;flash.raycastTarget=false;

  var banner=Glass("Notice banner",0,0,476,34,new Color(.03f,.045f,.09f,.92f));
  noticeRect=banner.rectTransform;
  PinCombat(noticeRect,new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,126));
  Art("Border",0,0,476,34,new Color(1f,.82f,.32f,.42f),banner.transform);
  Box("Notice left bar",0,6,3,22,gold,banner.transform);
  Box("Notice right bar",473,6,3,22,accent,banner.transform);
  noticeGroup=banner.gameObject.AddComponent<CanvasGroup>();noticeGroup.alpha=0;noticeGroup.blocksRaycasts=noticeGroup.interactable=false;
  notice=Label("",14,5,448,24,12,white,true,banner.transform);
  notice.alignment=TextAnchor.MiddleCenter;notice.resizeTextForBestFit=true;notice.resizeTextMinSize=10;notice.resizeTextMaxSize=13;
 }

 void BuildSquadHUD(){
  int slot=0;
  for(int h=0;h<game.names.Length&&slot<2;h++){
   if(h==game.selected||!game.HasRig(h))continue;
   int heroIdx=h,cardSlot=slot;
   squadCardHero[cardSlot]=heroIdx;
   Color hAccent=Accent(heroIdx);
   var card=Glass("Squad tag card "+cardSlot,0,0,176,50,new Color(.032f,.045f,.085f,.92f));
   card.raycastTarget=true;
   PinCombat(card.rectTransform,new Vector2(1,1),new Vector2(1,1),new Vector2(-24,-62-cardSlot*56));
   squadBorders[cardSlot]=Art("Border",0,0,176,50,CombatEdge(hAccent,.40f),card.transform);
   Box("Companion accent",0,8,3,34,hAccent,card.transform);
   var pRing=Box("Companion ring",8,7,36,36,new Color(hAccent.r,hAccent.g,hAccent.b,.55f),card.transform);pRing.sprite=UIArt.Disc;
   var pMask=Box("Companion avatar mask",10,9,32,32,Color.white,card.transform);pMask.sprite=UIArt.Disc;
   var m=pMask.gameObject.AddComponent<Mask>();m.showMaskGraphic=false;
   Portrait(heroIdx,-1,-1,34,pMask.transform);
   var keyPill=Glass("Swap key badge",144,6,24,18,new Color(.09f,.12f,.22f,.95f),card.transform);
   var kt=Label((heroIdx+1).ToString(),0,0,24,18,10,hAccent,true,keyPill.transform);kt.alignment=TextAnchor.MiddleCenter;
   Label(game.names[heroIdx].ToUpperInvariant(),52,5,88,18,12,white,true,card.transform);
   squadStates[cardSlot]=Label("SẴN SÀNG",52,22,116,16,10,muted,true,card.transform);
   Box("Squad MP track",52,40,114,4,new Color(.09f,.12f,.20f,.95f),card.transform);
   squadMpFills[cardSlot]=Box("Squad MP fill",52,40,114*Mathf.Clamp01(game.SquadEnergy(heroIdx)/100f),4,hAccent,card.transform);
   var btn=card.gameObject.AddComponent<Button>();btn.targetGraphic=card;
   var nav=btn.navigation;nav.mode=Navigation.Mode.None;btn.navigation=nav;
   btn.onClick.AddListener(()=>game.SwapHero(heroIdx));
   squadButtons[cardSlot]=btn;
   slot++;
  }
 }

 void BuildBlessingPromptHUD(){
  float topY=TouchPresentation.Enabled?-234:(missionCollapsed?-224:-262);
  var plate=Glass("Blessing alert button",0,0,284,36,new Color(.055f,.045f,.13f,.95f));
  plate.raycastTarget=true;
  PinCombat(plate.rectTransform,new Vector2(0,1),new Vector2(0,1),new Vector2(24,topY));
  blessingHudBorder=Art("Border",0,0,284,36,new Color(1f,.82f,.28f,.75f),plate.transform);
  Box("Blessing gold edge",0,6,3,24,gold,plate.transform);
  blessingHudText=Label("✦ CHỌN CHÚC PHÚC [B]",12,6,262,24,12,gold,true,plate.transform);
  blessingHudButton=plate.gameObject.AddComponent<Button>();blessingHudButton.targetGraphic=plate;
  var nav=blessingHudButton.navigation;nav.mode=Navigation.Mode.None;blessingHudButton.navigation=nav;
  blessingHudButton.onClick.AddListener(()=>game.OpenBlessings());
  plate.gameObject.SetActive(false);
 }

 void BuildQuickFlaskHUD(){
  var skills=game.SkillSet.skills;
  Sprite flaskSp=UIArt.Fantasy("icon_hp")??skills[Mathf.Min(3,skills.Length-1)].icon;
  if(TouchPresentation.Enabled){
   var mTile=Glass("Quick flask tile",0,0,64,64,new Color(.045f,.055f,.095f,.92f));
   mTile.raycastTarget=true;
   PinCombat(mTile.rectTransform,new Vector2(1,0),new Vector2(1,0),new Vector2(-24,334));
   var icM=Box("Flask HUD icon",11,9,42,42,Color.white,mTile.transform);icM.sprite=flaskSp;icM.preserveAspect=true;
   flaskCdFill=Box("Flask cooldown",11,9,42,42,new Color(.015f,.02f,.035f,.82f),mTile.transform);
   flaskCdFill.type=Image.Type.Filled;flaskCdFill.fillMethod=Image.FillMethod.Radial360;flaskCdFill.fillOrigin=(int)Image.Origin360.Top;flaskCdFill.fillClockwise=false;
   flaskBorder=SkillFrameOverlay(2,0,60,60,mTile.transform);
   flaskTimerText=Label("",5,16,54,24,14,white,true,mTile.transform);flaskTimerText.alignment=TextAnchor.MiddleCenter;
   flaskCountText=Label("×"+CombatInventory.Flasks,5,44,54,18,11,gold,true,mTile.transform);flaskCountText.alignment=TextAnchor.MiddleCenter;
   flaskButton=mTile.gameObject.AddComponent<Button>();flaskButton.targetGraphic=mTile;
   var navM=flaskButton.navigation;navM.mode=Navigation.Mode.None;flaskButton.navigation=navM;
   flaskButton.onClick.AddListener(()=>game.QuickDrinkFlask());
   return;
  }
  var dock=Glass("Quick flask tile",0,0,92,98,new Color(.025f,.035f,.065f,.92f));
  PinCombat(dock.rectTransform,new Vector2(1,0),new Vector2(1,0),new Vector2(-384,20));
  FantasyFrame(dock.transform,92,98,new Color(1f,1f,1f,.96f),3.3f,5f);
  var inner=Glass("Flask slot inner",8,9,76,80,new Color(.035f,.045f,.085f,.92f),dock.transform);inner.raycastTarget=true;
  Box("Flask backing",16,8,44,44,new Color(.025f,.035f,.065f,.96f),inner.transform);
  var ic=Box("Flask HUD icon",16,8,44,44,Color.white,inner.transform);
  ic.sprite=flaskSp;ic.preserveAspect=true;
  flaskCdFill=Box("Flask cooldown",16,8,44,44,new Color(.015f,.02f,.035f,.84f),inner.transform);
  flaskCdFill.type=Image.Type.Filled;flaskCdFill.fillMethod=Image.FillMethod.Radial360;flaskCdFill.fillOrigin=(int)Image.Origin360.Top;flaskCdFill.fillClockwise=false;
  flaskBorder=SkillFrameOverlay(8,0,60,60,inner.transform);
  flaskTimerText=Label("",7,16,62,28,17,white,true,inner.transform);flaskTimerText.alignment=TextAnchor.MiddleCenter;
  var keyBadge=Glass("Flask key badge",6,60,22,17,new Color(.09f,.12f,.20f,.96f),inner.transform);
  var kt=Label("C",0,-1,22,19,11,AnimeUITheme.Pink,true,keyBadge.transform);kt.alignment=TextAnchor.MiddleCenter;
  flaskCountText=Label("×"+CombatInventory.Flasks,30,60,40,18,11,gold,true,inner.transform);
  flaskCountText.alignment=TextAnchor.MiddleRight;
  flaskButton=inner.gameObject.AddComponent<Button>();flaskButton.targetGraphic=inner;
  var nav=flaskButton.navigation;nav.mode=Navigation.Mode.None;flaskButton.navigation=nav;
  flaskButton.onClick.AddListener(()=>game.QuickDrinkFlask());
 }

 CombatOrnament Ornament(string name,float x,float y,float w,float h,CombatOrnament.Shape shape,Color accent,Transform parent){
  var graphic=Rect(name,x,y,w,h,parent).gameObject.AddComponent<CombatOrnament>();graphic.shape=shape;graphic.accent=accent;graphic.raycastTarget=false;return graphic;
 }
 void BuildPlayerHUD(Color accent){
  var panel=Rect("Player health",0,0,416,124);if(TouchPresentation.Enabled&&!TouchPresentation.Tablet)panel.localScale=Vector3.one*.84f;
  PinCombat(panel,new Vector2(0,1),new Vector2(0,1),new Vector2(24,-18));
  Glass("Vitals surface",0,0,416,122,new Color(.03f,.04f,.078f,.95f),panel);
  FantasyFrame(panel,416,122,new Color(1f,1f,1f,.98f),2.85f,6f);
  var ring=Box("Avatar accent",14,20,76,76,accent,panel);ring.sprite=UIArt.Disc;
  var portrait=Box("Avatar mask",17,23,70,70,Color.white,panel);portrait.sprite=UIArt.Disc;var mask=portrait.gameObject.AddComponent<Mask>();mask.showMaskGraphic=false;Portrait(game.selected,-2,-2,74,portrait.transform);
  Label(game.names[game.selected].ToUpperInvariant(),102,8,136,26,18,Color.white,true,panel);
  string[] shortRoles={"CHAKRA","LÔI HỎA","BỘC PHÁ"};
  var roleTag=Glass("Role micro tag",242,10,102,19,new Color(accent.r,accent.g,accent.b,.16f),panel);
  var rt=Label(shortRoles[game.selected],4,1,94,17,9,Color.Lerp(accent,white,.25f),true,roleTag.transform);rt.alignment=TextAnchor.MiddleCenter;
  var activeBadge=Glass("Active key badge",352,10,48,19,new Color(accent.r,accent.g,accent.b,.22f),panel);
  var akt=Label("["+(game.selected+1)+"]",0,0,48,19,10,accent,true,activeBadge.transform);akt.alignment=TextAnchor.MiddleCenter;

  FantasyIcon("icon_hp",102,34,22,22,panel);
  Glass("HP track",128,35,272,20,new Color(.08f,.10f,.15f,.95f),panel);
  hpTrail=Glass("HP loss trail",128,35,272,20,new Color(1f,.45f,.35f,.85f),panel);hpFill=Glass("HP",128,35,272,20,new Color(.12f,.92f,.58f),panel);
  hpText=Label("",132,33,264,23,12,Color.white,true,panel);hpText.alignment=TextAnchor.MiddleCenter;
  var hpOut=hpText.gameObject.AddComponent<Outline>();hpOut.effectColor=new Color(.02f,.03f,.06f,.88f);hpOut.effectDistance=new Vector2(1,-1);

  FantasyIcon("icon_mp",103,60,20,20,panel);
  Glass("MP track",128,61,272,17,new Color(.07f,.09f,.14f,.95f),panel);energyFill=Glass("MP",128,61,272,17,AnimeUITheme.Cyan,panel);
  energyText=Label("",132,59,264,21,11,Color.white,true,panel);energyText.alignment=TextAnchor.MiddleCenter;
  var mpOut=energyText.gameObject.AddComponent<Outline>();mpOut.effectColor=new Color(.02f,.03f,.06f,.92f);mpOut.effectDistance=new Vector2(1,-1);

  Box("Vitals status rule",104,85,296,1,new Color(.52f,.60f,.88f,.16f),panel);
  FantasyIcon("icon_gold",103,90,20,20,panel);
  liveCurrencyText=Label("",126,90,134,22,11,gold,true,panel);liveCurrencyText.alignment=TextAnchor.MiddleLeft;
  buffState=Label("",260,90,140,22,10,AnimeUITheme.Cyan,true,panel);
  buffState.alignment=TextAnchor.MiddleRight;buffState.resizeTextForBestFit=true;buffState.resizeTextMinSize=9;buffState.resizeTextMaxSize=11;

  vitalPulse=Art("Border",1,1,414,120,new Color(1,.35f,.45f,0),panel);
  displayedHP=delayedHP=previousHP=game.hp;displayedMP=game.energy;hpDelay=healthPulse=0;
 }
 void BuildMissionHUD(Color accent){
  int chapter=Mathf.Clamp(game.LevelIndex,0,ChapterNamesVI.Length-1);
  float cardH=missionCollapsed?66:104;
  var panel=Glass("Mission tracker",0,0,342,cardH,new Color(.025f,.035f,.068f,.90f));
  PinCombat(panel.rectTransform,new Vector2(0,1),new Vector2(0,1),new Vector2(24,TouchPresentation.Enabled?-148:-152));
  FantasyFrame(panel.transform,342,cardH,new Color(1f,1f,1f,.96f),3.15f,5f);
  FantasyIcon("icon_quest",12,11,26,26,panel.transform);
  Label("CHƯƠNG "+(chapter+1).ToString("00"),44,8,250,18,10,Color.Lerp(accent,gold,.45f),true,panel.transform);
  Label(ChapterNamesVI[chapter],44,missionCollapsed?22:26,252,26,missionCollapsed?16:18,white,true,panel.transform);
  objective=Label("",14,missionCollapsed?44:56,314,20,12,new Color(.88f,.92f,.98f),true,panel.transform);
  missionDetail=Label("",14,78,314,18,11,new Color(.64f,.74f,.86f),false,panel.transform);missionDetail.gameObject.SetActive(!missionCollapsed);
  var colPill=Glass("Mission collapse",302,8,28,24,new Color(.08f,.11f,.20f,.94f),panel.transform);colPill.raycastTarget=true;
  var colTxt=Label(missionCollapsed?"+":"−",0,0,28,24,15,white,true,colPill.transform);colTxt.alignment=TextAnchor.MiddleCenter;
  var colBtn=colPill.gameObject.AddComponent<Button>();colBtn.targetGraphic=colPill;
  var nav=colBtn.navigation;nav.mode=Navigation.Mode.None;colBtn.navigation=nav;
  colBtn.onClick.AddListener(()=>{missionCollapsed=!missionCollapsed;Rebuild();});
 }

 void BuildBossHUD(){
  bossPanel=Glass("Boss",0,0,548,88,new Color(.03f,.035f,.065f,.95f)).gameObject;
  PinCombat(bossPanel.GetComponent<RectTransform>(),new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-18));
  FantasyFrame(bossPanel.transform,548,88,new Color(1f,.96f,.92f,.98f),3.0f,6f);
  bossBadgeBox=Glass("Boss badge",16,11,72,24,new Color(.65f,.12f,.18f,.95f),bossPanel.transform);
  bossBadgeText=Label("BOSS",0,0,72,24,11,Color.white,true,bossBadgeBox.transform);bossBadgeText.alignment=TextAnchor.MiddleCenter;
  bossName=Label("",96,10,240,26,17,Color.white,true,bossPanel.transform);
  bossHealth=Label("",338,12,194,22,12,new Color(.85f,.9f,.98f),true,bossPanel.transform);bossHealth.alignment=TextAnchor.MiddleRight;
  Glass("Boss HP track",16,42,516,17,new Color(.12f,.07f,.09f,.95f),bossPanel.transform);
  bossTrail=Glass("Boss HP loss trail",16,42,516,17,new Color(1f,.65f,.25f,.85f),bossPanel.transform);
  bossFill=Glass("Boss HP",16,42,516,17,new Color(.92f,.2f,.28f),bossPanel.transform);
  Glass("Boss Break track",16,65,516,7,new Color(.10f,.12f,.20f,.95f),bossPanel.transform);
  bossBreakFill=Glass("Boss Break fill",16,65,0,7,new Color(1f,.80f,.26f),bossPanel.transform);
  bossWarning=Label("",0,92,548,24,13,new Color(1f,.68f,.45f),true,bossPanel.transform);bossWarning.alignment=TextAnchor.UpperCenter;
  displayedBoss=null;bossPanel.SetActive(false);
 }

 void BuildComboHUD(Color accent){
  var comboPanel=Glass("Combo style container",0,0,184,108,new Color(.03f,.04f,.085f,.88f)).rectTransform;
  PinCombat(comboPanel,new Vector2(1,.46f),new Vector2(1,.5f),new Vector2(-24,0));
  FantasyFrame(comboPanel,184,108,new Color(1f,1f,1f,.96f),3.3f,5f);
  comboGroup=comboPanel.gameObject.AddComponent<CanvasGroup>();comboGroup.alpha=0;comboGroup.blocksRaycasts=false;
  comboRect=comboPanel;
  comboNumberText=Label("0",8,4,98,48,38,Color.white,true,comboPanel);
  comboNumberText.alignment=TextAnchor.MiddleRight;
  var numOut=comboNumberText.gameObject.AddComponent<Outline>();numOut.effectColor=new Color(0,0,0,.85f);numOut.effectDistance=new Vector2(1.5f,-1.5f);
  var hitsLabel=Label("LIÊN KÍCH",110,18,68,22,11,AnimeUITheme.Cyan,true,comboPanel);
  hitsLabel.alignment=TextAnchor.MiddleLeft;
  comboRankText=Label("D",10,48,54,40,32,AnimeUITheme.Muted,true,comboPanel);
  comboRankText.alignment=TextAnchor.MiddleCenter;
  comboTitleText=Label("KHỞI ĐẦU",66,56,110,24,11,Color.white,true,comboPanel);
  comboTitleText.alignment=TextAnchor.MiddleLeft;
  Glass("Combo meter track",12,92,160,5,new Color(.12f,.15f,.22f,.88f),comboPanel);
  comboMeterFill=Glass("Combo meter fill",12,92,160,5,accent,comboPanel);
 }

 void BuildWaveBanner(Color accent){
  waveBannerRect=Glass("Wave announcement",0,0,368,58,new Color(.03f,.04f,.078f,.92f)).rectTransform;
  PinCombat(waveBannerRect,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-86));
  FantasyFrame(waveBannerRect,368,58,new Color(1f,1f,1f,.97f),3.4f,5f);
  waveBannerGroup=waveBannerRect.gameObject.AddComponent<CanvasGroup>();waveBannerGroup.alpha=0;waveBannerGroup.blocksRaycasts=waveBannerGroup.interactable=false;
  waveBannerTitle=Label("",12,7,344,26,19,white,true,waveBannerRect);waveBannerTitle.alignment=TextAnchor.UpperCenter;
  waveBannerDetail=Label("",12,34,344,19,12,Color.Lerp(accent,white,.45f),false,waveBannerRect);waveBannerDetail.alignment=TextAnchor.UpperCenter;
  waveBannerAge=10;
 }

 void UpdateCombatHUD(){
  if(interactButton)interactButton.gameObject.SetActive(game.IsPlaying&&CanInteractAny);
  if(flash)flash.color=new Color(1f,.18f,.26f,Mathf.Clamp01(game.hitFlash*1.4f));
  if(noticeGroup&&notice){
   float rem=game.noticeUntil-Time.time;
   if(game.IsPlaying&&!string.IsNullOrEmpty(game.notice)&&rem>0f){
    notice.text=game.notice;
    float a=Mathf.Clamp01(rem*3f);
    noticeGroup.alpha=Mathf.MoveTowards(noticeGroup.alpha,a,Time.unscaledDeltaTime*10f);
    if(noticeRect)noticeRect.anchoredPosition=new Vector2(0,126f-(1f-noticeGroup.alpha)*8f);
   }else{
    noticeGroup.alpha=Mathf.MoveTowards(noticeGroup.alpha,0f,Time.unscaledDeltaTime*8f);
   }
  }
  if(blessingHudButton){
   bool hasBoon=game.IsPlaying&&RiftBlessings.PendingCount>0;
   blessingHudButton.gameObject.SetActive(hasBoon);
   if(hasBoon){
    blessingHudText.text=TouchPresentation.Enabled?("✦ CHỌN CHÚC PHÚC (×"+RiftBlessings.PendingCount+")"):("✦ CHÚC PHÚC DỊ BIẾN [B] · ×"+RiftBlessings.PendingCount);
    if(blessingHudBorder)blessingHudBorder.color=new Color(1f,.84f,.28f,.55f+.35f*Mathf.Sin(Time.unscaledTime*7f));
   }
  }
  for(int i=0;i<2;i++)if(squadButtons[i]){
   int hIdx=squadCardHero[i];
   float smp=game.SquadEnergy(hIdx),scd=game.SwapCooldown;
   bool chain=game.CanChainAssist&&scd<=.01f;
   if(squadMpFills[i])squadMpFills[i].rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,114f*Mathf.Clamp01(smp/100f));
   if(squadStates[i]){
    squadStates[i].text=scd>.05f?("Hồi "+scd.ToString("0.0")+"s"):chain?"⚡ HỢP KÍCH!":smp>=99.5f?"★ ĐẦY MP":"SẴN SÀNG";
    squadStates[i].color=chain?AnimeUITheme.Cyan:scd>.05f?muted:smp>=99.5f?gold:new Color(.74f,.82f,.94f);
   }
   if(squadBorders[i]){
    squadBorders[i].color=chain?new Color(.28f,.96f,1f,.6f+.35f*Mathf.Sin(Time.unscaledTime*9f)):CombatEdge(Accent(hIdx),.38f);
   }
   squadButtons[i].interactable=game.IsPlaying&&scd<=.01f;
  }

  if(liveCurrencyText)liveCurrencyText.text=CombatInventory.Coins+"G  ·  ✦ "+CombatInventory.Essences;
  if(buffState){
   string status=game.Buffs?game.Buffs.Status:"";
   if(game.HasSwapSurge)status="HỢP KÍCH +28% ST";
   if(Time.time<game.PerfectCounterUntil)status="⚡ PHẢN KÍCH / HỢP KÍCH";
   if(status.Length==0&&RiftBlessings.TotalChosen>0)status="✦ Chúc Phúc ×"+RiftBlessings.TotalChosen;
   if(status.Length==0&&CombatRelics.EquippedCount>0)status="❖ Ấn Văn ×"+CombatRelics.EquippedCount;
   if(status.Length==0&&game.SkillRuntime&&game.SkillRuntime.Busy)status=game.SkillRuntime.Phase;
   buffState.text=status;
  }
  float dt=Time.unscaledDeltaTime,maximumHP=Mathf.Max(1,game.maxHp);
  float targetHintAlpha=(Time.unscaledTime<game.GuidanceUntil||game.AltHeld)?1f:(game.combo>0?.12f:.22f);
  if(controlsPlateGroup)controlsPlateGroup.alpha=Mathf.MoveTowards(controlsPlateGroup.alpha,targetHintAlpha,dt*2.5f);
  if(skillHintGroup)skillHintGroup.alpha=Mathf.MoveTowards(skillHintGroup.alpha,game.AltHeld?1f:targetHintAlpha*.85f,dt*2.5f);

  if(Mathf.Abs(game.hp-previousHP)>.01f){healingPulse=game.hp>previousHP;healthPulse=1;hpDelay=healingPulse?0:.4f;previousHP=game.hp;}
  healthPulse=Mathf.MoveTowards(healthPulse,0,dt*2.5f);hpDelay=Mathf.Max(0,hpDelay-dt);
  displayedHP=Mathf.Lerp(displayedHP,game.hp,1-Mathf.Exp(-18*dt));displayedMP=Mathf.Lerp(displayedMP,game.energy,1-Mathf.Exp(-18*dt));
  if(game.hp>delayedHP)delayedHP=game.hp;else if(hpDelay<=0)delayedHP=Mathf.MoveTowards(delayedHP,game.hp,dt*maximumHP*.65f);
  hpText.text="HP  "+Mathf.CeilToInt(game.hp)+" / "+game.maxHp.ToString("0");
  if(displayedMP>=99.5f){
   energyText.text="★ TUYỆT KỸ SẴN SÀNG • 100 MP";
   energyText.color=new Color(1f,.94f,.55f);
   energyFill.color=new Color(.38f,.25f,.88f);
  }else{
   energyText.text="MP  "+Mathf.FloorToInt(game.energy)+" / 100";
   energyText.color=Color.white;
   energyFill.color=new Color(.12f,.68f,.88f);
  }
  hpFill.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,272*Mathf.Clamp01(displayedHP/maximumHP));
  hpTrail.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,272*Mathf.Clamp01(delayedHP/maximumHP));
  energyFill.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,272*Mathf.Clamp01(displayedMP/100));

  var healthColor=game.hp/maximumHP<.25f?new Color(.95f,.22f,.13f):new Color(.12f,.92f,.58f);
  hpFill.color=Color.Lerp(healthColor,healingPulse?new Color(.76f,1,.76f):new Color(1,.47f,.40f),healthPulse*.36f);
  var pulse=healingPulse?new Color(.49f,1,.70f):new Color(1,.38f,.29f);
  pulse.a=game.hp/maximumHP<.25f?(0.4f+0.35f*Mathf.Sin(Time.unscaledTime*10f)):healthPulse*.7f;
  vitalPulse.color=pulse;

  if(flaskButton){
   int flasks=CombatInventory.Flasks;float fcd=game.FlaskCooldown;
   flaskCountText.text="×"+flasks;
   flaskCountText.color=flasks>0?gold:new Color(.85f,.32f,.38f);
   flaskCdFill.fillAmount=fcd>.01f?Mathf.Clamp01(fcd/3f):0f;
   flaskTimerText.text=fcd>.05f?fcd.ToString("0.0"):"";
   flaskButton.interactable=game.IsPlaying&&flasks>0&&fcd<=.01f&&game.hp<game.maxHp-.5f;
   if(flaskBorder){
    bool lowNeed=flasks>0&&game.hp/maximumHP<.42f;
    flaskBorder.color=lowNeed?Color.Lerp(Color.white,new Color(1f,.62f,.78f,1f),.45f+.45f*Mathf.Sin(Time.unscaledTime*8f)):Color.white;
   }
  }

  int alive=0;DungeonGame.Foe boss=null;foreach(var foe in game.foes)if(!foe.dead&&foe.go&&!foe.optional){alive++;if(foe.boss)boss=foe;}
  objective.text=game.wave>=3?"Trận thủ lĩnh  •  Còn "+alive+" mục tiêu":"Đợt "+game.wave+" / 2  •  Quái còn lại: "+alive;
  missionDetail.text=game.layout&&game.layout.CanInteractSupply(game)?"G · Mở rương tiếp tế chiến trường":game.wave>=3?"Đánh bại "+GameIdentity.BossDisplayName(game.LevelIndex):alive>0?"Đẩy lùi cuộc xâm lăng":game.wave==2?"Tiến đến khu vực thủ lĩnh":"Đi tiếp theo con đường chính";
  if(game.Expansion){objective.text=game.Expansion.ObjectiveText;missionDetail.text=game.Expansion.DetailText;}
  if(combo)combo.text="";

  if(comboGroup){
   if(game.combo>0){
    if(game.combo!=lastComboCount){
     if(game.combo>lastComboCount){comboPunch=1.35f;comboTimer=2.5f;}
     lastComboCount=game.combo;
    }
    comboGroup.alpha=Mathf.MoveTowards(comboGroup.alpha,1,dt*12f);
    comboPunch=Mathf.MoveTowards(comboPunch,1f,dt*5f);
    comboRect.localScale=Vector3.one*comboPunch;
    comboNumberText.text=game.combo.ToString();
    string rank,title;Color rankCol;
    if(game.combo>=100){rank="SSS";title="THẦN THÁNH!";rankCol=new Color(1f,.85f,.2f);}
    else if(game.combo>=75){rank="SS";title="VÔ SONG";rankCol=new Color(1f,.25f,.4f);}
    else if(game.combo>=50){rank="S";title="TUYỆT KỸ";rankCol=new Color(1f,.78f,.15f);}
    else if(game.combo>=30){rank="A";title="BÙNG NỔ";rankCol=new Color(.75f,.35f,1f);}
    else if(game.combo>=15){rank="B";title="MÃNH LIỆT";rankCol=new Color(.25f,.6f,1f);}
    else if(game.combo>=5){rank="C";title="CHUẨN XÁC";rankCol=new Color(.15f,.9f,.75f);}
    else{rank="D";title="KHỞI ĐẦU";rankCol=new Color(.7f,.75f,.85f);}
    comboRankText.text=rank;comboRankText.color=rankCol;
    comboTitleText.text=title;comboTitleText.color=Color.Lerp(rankCol,Color.white,.35f);
    comboTimer=Mathf.Max(0,comboTimer-dt);float rem=Mathf.Clamp01(comboTimer/2.5f);
    comboMeterFill.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,160*rem);
    comboMeterFill.color=rankCol;
   }else{
    lastComboCount=0;comboGroup.alpha=Mathf.MoveTowards(comboGroup.alpha,0,dt*6f);
   }
  }

  UpdateSkillHotbar();UpdateBossHUD(boss,dt);UpdateWaveBanner(dt);UpdateWorldHints();UpdateDamage();
 }

 void UpdateBossHUD(DungeonGame.Foe boss,float dt){
  bossPanel.SetActive(boss!=null);if(boss==null)return;
  float target=Mathf.Clamp01(boss.hp/Mathf.Max(1,boss.max));
  bool broken=Time.time<boss.brokenUntil;
  float targetBreak=broken?Mathf.Clamp01((boss.brokenUntil-Time.time)/3.8f):Mathf.Clamp01(boss.staggerMeter/Mathf.Max(1f,boss.staggerMax));
  if(displayedBoss!=boss){displayedBoss=boss;displayedBossHP=bossTrailHP=target;displayedBossBreak=targetBreak;}
  displayedBossHP=Mathf.Lerp(displayedBossHP,target,1-Mathf.Exp(-18*dt));bossTrailHP=Mathf.MoveTowards(bossTrailHP,target,dt*.18f);
  displayedBossBreak=Mathf.Lerp(displayedBossBreak,targetBreak,1-Mathf.Exp(-16*dt));
  bossName.text=GameIdentity.BossDisplayName(game.LevelIndex);
  if(bossBadgeText&&bossBadgeBox){
   bossBadgeText.text=broken?"CHOÁNG":boss.enraged?"PHA 2":"BOSS";
   bossBadgeBox.color=broken?new Color(.15f,.62f,.78f,.95f):boss.enraged?new Color(.82f,.12f,.32f,.95f):new Color(.65f,.12f,.18f,.95f);
  }
  int percent=Mathf.RoundToInt(displayedBossHP*100);
  string phase=broken?("[★ PHÁ GIÁP ×"+RiftBlessings.BrokenDamageMult.ToString("0.00")+"]"):boss.enraged?"[CUỒNG NỘ]":displayedBossHP>.66f?"[HP x3]":"[HP x2]";
  bossHealth.text=phase+"  "+Mathf.CeilToInt(boss.hp)+" ("+percent+"%)";
  bossFill.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,516*displayedBossHP);
  bossTrail.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,516*bossTrailHP);
  bossFill.color=boss.enraged?new Color(.96f,.16f,.38f):new Color(.92f,.2f,.28f);
  if(bossBreakFill){
   bossBreakFill.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,516*displayedBossBreak);
   bossBreakFill.color=broken?new Color(.32f,.96f,1f):new Color(1f,.80f,.26f);
  }
  bossWarning.text=broken?"★ PHÁ GIÁP · NHẤN [1·2·3] HỢP KÍCH HOẶC DỒN TUYỆT KỸ! ★":boss.attacking?BossActionVI(game.bossAction):"";
  bossWarning.color=broken?new Color(.35f,.96f,1f):new Color(1f,.68f,.45f);
 }

 static string BossActionVI(string action){
  if(string.IsNullOrEmpty(action))return "";
  if(action.Contains("VENOM"))return "⚠ PHUN ĐỘC  •  NÉ ĐÚNG NHỊP ĐỂ PHẢN KÍCH";
  if(action.Contains("RIFT LIGHTNING"))return "⚠ LÔI KHE NỨT  •  LƯỚT NGANG TRÁNH TIA SÉT";
  if(action.Contains("HELLFIRE"))return "⚠ HỎA NGỤC  •  TRÁNH KHỎI VÙNG LỬA";
  if(action.Contains("CHARGE"))return "⚠ LAO TỚI  •  SHIFT ĐÚNG NHỊP NÉ HOÀN HẢO";
  return action.Contains("FANG")?"⚠ CẮN XÉ  •  SHIFT ĐÚNG NHỊP NÉ HOÀN HẢO":"";
 }

 void UpdateWaveBanner(float dt){
  if(game.IsPlaying&&(bannerWave!=game.wave||bannerChapter!=game.LevelIndex||bannerPlayer!=game.player)){
   bannerWave=game.wave;bannerChapter=game.LevelIndex;bannerPlayer=game.player;waveBannerAge=0;
   waveBannerTitle.text=game.Expansion&&game.wave<3?"KHÁM PHÁ & PHONG ẤN":game.wave>=3?"THỦ LĨNH XUẤT HIỆN":"ĐỢT "+game.wave.ToString("00")+" / 02";
   waveBannerDetail.text=game.Expansion&&game.wave<3?game.Expansion.missionLabel:game.wave>=3?GameIdentity.BossDisplayName(game.LevelIndex):"Đẩy lùi cuộc xâm lăng";
  }
  if(!game.IsPlaying){waveBannerGroup.alpha=0;return;}
  waveBannerAge+=dt;float enter=Mathf.SmoothStep(0,1,waveBannerAge/.18f),exit=Mathf.SmoothStep(0,1,(waveBannerAge-1.25f)/.42f);
  waveBannerGroup.alpha=enter*(1-exit);waveBannerRect.anchoredPosition=new Vector2(0,-86)+Vector2.up*(10*(1-enter)+6*exit);
 }
}
}
