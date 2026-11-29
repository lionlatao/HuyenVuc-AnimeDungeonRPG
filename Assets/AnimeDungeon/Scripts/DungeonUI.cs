using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
namespace AnimeDungeon {
public partial class DungeonUI:MonoBehaviour {
 public DungeonGame game;public Camera UICamera{get;private set;}Canvas canvas;RectTransform root;Font font;Text hpText,energyText,objective,bossName,notice,combo,bossWarning;Image hpFill,energyFill,bossFill,flash;RawImage heroPreview;Texture2D stageGradient;Text[] timers=new Text[4];Image[] skillFills=new Image[4];GameObject bossPanel;readonly List<GameObject> damageLabels=new();
 Color ink=AnimeUITheme.Ink,white=AnimeUITheme.White,muted=AnimeUITheme.Muted,gold=AnimeUITheme.Primary;public static readonly string[] Roles={"AERO / SHINOBI","ELECTRO / DUELIST","HAVOC / STRIKER"};public static readonly string[] SkillNames={"Chakra Bolt","Spiral Burst","Liberation","Second Wind"};
 public void Initialize(){font=GameTypography.Body;var go=GetComponent<Canvas>()?gameObject:new GameObject("Anime RPG Interface",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.worldCamera=null;canvas.gameObject.layer=5;canvas.sortingOrder=20;canvas.pixelPerfect=true;root=new GameObject("Safe UI content",typeof(RectTransform)).GetComponent<RectTransform>();root.gameObject.layer=5;root.SetParent(go.transform,false);missionCollapsed=TouchPresentation.Enabled;var scale=go.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1280,720);scale.matchWidthOrHeight=.5f;if(!FindFirstObjectByType<EventSystem>()){new GameObject("UI Event System",typeof(EventSystem),typeof(InputSystemUIInputModule));}}
 public void Rebuild(){if(!root)return;foreach(Transform child in root){child.gameObject.SetActive(false);Destroy(child.gameObject);}damageLabels.Clear();tooltipIndex=-1;saveStatus=null;skillTooltip=null;hpText=null;bossPanel=null;bossBreakFill=null;notice=null;noticeGroup=null;flash=null;liveCurrencyText=null;interactButton=null;flaskButton=null;blessingHudButton=null;controlsPlateGroup=null;skillHintGroup=null;System.Array.Clear(timers,0,4);
 switch(game.screen){case DungeonGame.Screen.Menu:Menu();break;case DungeonGame.Screen.Select:Select();break;case DungeonGame.Screen.Play:HUD();break;case DungeonGame.Screen.Finisher:FinisherHUD();break;case DungeonGame.Screen.Pause:PauseMenu();break;case DungeonGame.Screen.Win:CampaignVictory();break;case DungeonGame.Screen.Loading:Loading();break;case DungeonGame.Screen.Chapters:Chapters();break;case DungeonGame.Screen.Settings:Settings();break;case DungeonGame.Screen.Lost:ResultScreen(false);break;case DungeonGame.Screen.Help:Help();break;case DungeonGame.Screen.Skills:SkillBook();break;case DungeonGame.Screen.Inventory:InventoryScreen();break;case DungeonGame.Screen.Shop:ShopScreen();break;case DungeonGame.Screen.Blessings:BlessingDraftScreen();break;}BuildPlaytestBadge();UpdateSafeLayout(true);FinalizeScreen();}
 RectTransform Rect(string name,float x,float y,float w,float h,Transform parent=null){var go=new GameObject(name,typeof(RectTransform));go.layer=5;var rt=go.GetComponent<RectTransform>();rt.SetParent(parent?parent:root,false);rt.anchorMin=rt.anchorMax=new Vector2(0,1);rt.pivot=new Vector2(0,1);rt.anchoredPosition=new Vector2(x,-y);rt.sizeDelta=new Vector2(w,h);return rt;}
 Image Box(string name,float x,float y,float w,float h,Color color,Transform parent=null){var rt=Rect(name,x,y,w,h,parent);var im=rt.gameObject.AddComponent<Image>();im.color=color;im.raycastTarget=false;
 if(parent==null&&w==1280&&h==720){Stretch(rt);if(name.Contains("background")||name.Contains("backdrop")||name=="Combat menu shade"){im.color=Color.clear;var backdrop=Rect("Anime backdrop artwork",0,0,w,h,rt).gameObject.AddComponent<AnimeBackdrop>();Stretch(backdrop.rectTransform);backdrop.raycastTarget=false;}else if(name.Contains("shade"))im.color=new Color(.015f,.02f,.05f,.78f);else if(name=="Menu opening fade")im.color=new Color(.02f,.025f,.05f);}
 else if(name=="Character details"||name.StartsWith("Hero card")||name=="Modal")im.color=AnimeUITheme.Panel(name,color);
 return im;}
 Text Label(string text,float x,float y,float w,float h,int size,Color color,bool bold=false,Transform parent=null){var rt=Rect(text,x,y,w,h,parent);var t=rt.gameObject.AddComponent<Text>();t.font=GameTypography.Choose(size,bold);t.text=Localize(text);t.fontSize=Mathf.Max(TouchPresentation.Enabled?12:11,size);t.color=AnimeUITheme.Text(color,parent);t.fontStyle=FontStyle.Normal;t.raycastTarget=false;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;return t;}
 void Rule(float x,float y,float w,Color? c=null){Box("Divider",x,y,w,1,c??new Color(1,1,1,.12f));}
 Button Button(string label,float x,float y,float w,float h,System.Action action,bool primary=false){if(TouchPresentation.Enabled&&w>64)h=Mathf.Max(48,h);var im=Box(label,x,y,w,h,primary?Color.white:AnimeUITheme.Surface);UIArt.Round(im);if(primary)im.sprite=AnimeUITheme.ButtonSprite;im.raycastTarget=true;var b=im.gameObject.AddComponent<Button>();b.targetGraphic=im;var colors=b.colors;colors.highlightedColor=new Color(.89f,.94f,1);colors.pressedColor=new Color(.78f,.81f,1);b.colors=colors;b.onClick.AddListener(()=>action());bool centered=w<=160;float pad=w<=52?0f:centered?8f:20f;var text=Label(label,pad,(h-24)*.5f,Mathf.Max(20,w-pad*2),26,w<=52?15:16,white,true,im.transform);if(centered)text.alignment=TextAnchor.MiddleCenter;if(primary)text.color=Color.white;return b;}
 Color Accent(int index)=>HeroSkillCatalog.Current.ForHero(index).accent;
 void Portrait(int index,float x,float y,float size,Transform parent=null){var rt=Rect("Portrait "+game.names[index],x,y,size,size,parent);var image=rt.gameObject.AddComponent<RawImage>();image.color=Color.white;image.raycastTarget=false;if(game.portraits!=null&&index<game.portraits.Length)image.texture=game.portraits[index];}
 void Select(){
 var accent=Accent(game.selected);
 Box("Character Select background",0,0,1280,720,ink);
 var background=Rect("Blue violet stage",324,52,616,620).gameObject.AddComponent<RawImage>();background.texture=StageGradient();background.raycastTarget=false;
 heroPreview=Rect("Live 3D hero - drag to rotate",320,44,624,624).gameObject.AddComponent<RawImage>();heroPreview.texture=game.PreviewTexture;heroPreview.raycastTarget=true;heroPreview.gameObject.AddComponent<HeroPreviewDrag>().game=game;

 Box("Select header accent",28,24,3,24,gold);
 Label(GameIdentity.Title.ToUpperInvariant(),40,24,300,26,12,gold,true);
 Label("CHỌN ANH HÙNG",28,66,312,38,25,white,true);
 Label("Chọn người dẫn đầu · Trong trận bấm 1·2·3 để đổi cả 3 tướng!",28,106,296,42,12,muted);
 var topCenter=Label("C H A R A C T E R   S E L E C T",380,22,504,26,12,new Color(.62f,.72f,.88f),true);topCenter.alignment=TextAnchor.MiddleCenter;
 var destPill=Glass("Destination chapter pill",956,20,296,34,new Color(.05f,.07f,.13f,.92f));
 Art("Border",0,0,296,34,new Color(1f,.82f,.32f,.36f),destPill.transform);
 var destText=Label("CHƯƠNG "+(game.PendingLevel+1).ToString("00")+" · "+CampaignProgress.LocationsVI[game.PendingLevel],10,6,276,22,11,gold,true,destPill.transform);destText.alignment=TextAnchor.MiddleCenter;

 for(int i=0;i<game.names.Length;i++){
   int index=i;float y=172+i*112;bool chosen=i==game.selected;Color hAcc=Accent(i);
   var card=Glass("Hero card "+i,28,y,288,98,chosen?Color.Lerp(new Color(.055f,.075f,.135f,.96f),hAcc,.20f):new Color(.045f,.06f,.11f,.94f));
   FantasyFrame(card.transform,288,98,chosen?Color.white:new Color(.72f,.78f,.92f,.88f),3.15f,5f);
   if(chosen)Art("Border",0,0,288,98,new Color(hAcc.r,hAcc.g,hAcc.b,.55f),card.transform);
   var pRing=Box("Avatar ring",14,16,66,66,chosen?hAcc:new Color(hAcc.r,hAcc.g,hAcc.b,.45f),card.transform);pRing.sprite=UIArt.Disc;
   var pMask=Box("Avatar mask",17,19,60,60,Color.white,card.transform);pMask.sprite=UIArt.Disc;var m=pMask.gameObject.AddComponent<Mask>();m.showMaskGraphic=false;
   Portrait(i,-2,-2,64,pMask.transform);
   var keyCap=Glass("Slot keycap",248,12,26,20,new Color(.09f,.12f,.22f,.95f),card.transform);
   var kt=Label((i+1).ToString(),0,0,26,20,11,hAcc,true,keyCap.transform);kt.alignment=TextAnchor.MiddleCenter;
   Label(game.names[i],90,14,154,28,21,chosen?white:new Color(.74f,.80f,.90f),true,card.transform);
   Label(HeroRolesVI[i],90,44,184,18,10,chosen?hAcc:muted,true,card.transform);
   Label(!game.HasRig(i)?"PREVIEW ONLY":chosen?"★ TIÊN PHONG XUẤT TRẬN":"ĐỒNG ĐỘI HỢP KÍCH",90,66,184,20,11,chosen?gold:muted,true,card.transform);
   card.raycastTarget=true;var button=card.gameObject.AddComponent<Button>();button.targetGraphic=card;button.onClick.AddListener(()=>game.Select(index));if(chosen)defaultFocus=card.gameObject;
 }
 PremiumButton("←  TRANG CHỦ","←  MAIN MENU",28,632,288,48,()=>game.ReturnToMainMenu());
 var dragHint=Label("DRAG THE MODEL TO ROTATE",432,676,400,24,12,new Color(.54f,.64f,.80f));dragHint.alignment=TextAnchor.MiddleCenter;

 var details=Glass("Character details",956,72,296,536,new Color(.045f,.06f,.115f,.96f));
 FantasyFrame(details.transform,296,536,new Color(1f,1f,1f,.98f),2.45f,7f);
 var rolePill=Glass("Hero role pill",18,16,260,24,new Color(accent.r,accent.g,accent.b,.16f),details.transform);
 var roleTxt=Label(HeroRolesVI[game.selected],8,2,244,20,10,accent,true,rolePill.transform);roleTxt.alignment=TextAnchor.MiddleCenter;
 Label(game.names[game.selected].ToUpperInvariant(),18,46,260,36,28,white,true,details.transform);
 string[] descriptions={
   "A fearless shinobi driven by loyalty and an unbreakable will.",
   "A focused warrior with a quiet resolve and precise movements.",
   "A quiet drifter with a sharp instinct and a mysterious past."
 };
 var lore=Label(descriptions[game.selected],18,86,260,72,14,new Color(.74f,.80f,.90f),false,details.transform);
 lore.resizeTextForBestFit=true;lore.resizeTextMinSize=12;lore.resizeTextMaxSize=14;
 RuleInCard(details.transform,18,166,260);
 float[] heroHp={145,120,132},heroAtk={40,46,44},heroDef={34,26,30},heroSpd={5.8f,7.2f,6.5f};
 StatRow(details.transform,"HP",heroHp[game.selected],200,180,game.HasRig(game.selected),"icon_hp");
 StatRow(details.transform,"ATTACK",heroAtk[game.selected],50,222,game.HasRig(game.selected),"icon_atk");
 StatRow(details.transform,"DEFENSE",heroDef[game.selected],50,264,game.HasRig(game.selected),"icon_shield");
 StatRow(details.transform,"SPEED",heroSpd[game.selected],8,306,game.HasRig(game.selected),"icon_mp");
 RuleInCard(details.transform,18,354,260);
 Label("BỘ KỸ NĂNG RA TRẬN  ·  Q · E · R · F",18,366,260,20,11,gold,true,details.transform);
 for(int s=0;s<4;s++){
  var sk=SkillLoadout.At(game.selected,s);
  float sx=18+s*67;
  var sFrame=Glass("Preview skill "+s,sx,392,59,68,new Color(.05f,.07f,.13f,.92f),details.transform);
  var sIc=Box("Skill icon",10,7,39,39,Color.white,sFrame.transform);sIc.sprite=sk.icon;sIc.preserveAspect=true;
  SkillFrameOverlay(3,0,53,53,sFrame.transform,sk.ultimate?new Color(1f,.93f,.70f):Color.white);
  var sKey=Label("QERF"[s].ToString(),0,51,59,16,10,accent,true,sFrame.transform);sKey.alignment=TextAnchor.MiddleCenter;
 }
 var passiveShort=Label("Thiên phú: "+HeroWeaponsVI[game.selected],18,472,260,46,12,AnimeUITheme.Cyan,false,details.transform);
 passiveShort.text="Vũ khí: "+HeroWeaponsVI[game.selected]+"\nHợp Kích: Sẵn sàng đổi nhanh phím "+(game.selected+1);

 var start=PremiumButton("START GAME    →","START GAME    →",956,622,296,58,()=>game.Begin(),true);start.interactable=game.HasRig(game.selected);
 }
 void StatRow(Transform parent,string name,float value,float maximum,float y,bool available,string iconName=null){
 float lx=18f;
 if(!string.IsNullOrEmpty(iconName)){FantasyIcon(iconName,18,y+2,18,18,parent);lx=40f;}
 Label(name,lx,y,148,22,12,new Color(.68f,.74f,.86f),true,parent);
 var number=Label(available?value.ToString("0.#"):"—",190,y,88,22,15,white,true,parent);number.alignment=TextAnchor.MiddleRight;
 Box(name+" track",18,y+25,260,5,new Color(.10f,.14f,.24f,.95f),parent);
 if(available&&value>0)Box(name+" value",18,y+25,260*Mathf.Clamp01(value/maximum),5,Accent(game.selected),parent);
 }
 Texture2D StageGradient(){
 if(stageGradient)return stageGradient;
 stageGradient=new Texture2D(96,96,TextureFormat.RGBA32,false);stageGradient.wrapMode=TextureWrapMode.Clamp;
 for(int y=0;y<96;y++)for(int x=0;x<96;x++){
   Vector2 p=new Vector2(x/95f,y/95f);
   float center=Mathf.Exp(-((p-new Vector2(.5f,.48f)).sqrMagnitude)*6.5f);
   float floorGlow=Mathf.Exp(-((p-new Vector2(.5f,.18f)).sqrMagnitude)*9f);
   Color c=new Color(.03f,.04f,.085f,.75f)+new Color(.10f,.06f,.24f,.18f)*center+new Color(.06f,.18f,.28f,.22f)*floorGlow;
   stageGradient.SetPixel(x,y,c);
 }
 stageGradient.Apply();return stageGradient;
 }
 void Modal(string heading,string detail,string action,System.Action click){Box("Modal shade",0,0,1280,720,new Color(.015f,.025f,.045f,.84f));Box("Modal",340,185,600,365,new Color(.05f,.07f,.10f,.98f));Box("Modal rule",376,223,45,3,gold);Label(heading,376,255,535,70,34,white,true);Label(detail,378,329,515,66,17,muted);Button(action,378,429,240,54,click,true);Button("HERO ROSTER",638,429,264,54,()=>game.OpenSelect());}
 void Update(){if(!game||!canvas)return;UpdateSafeLayout();UpdateSaveStatus();UpdatePresentation();UpdateCinematicHUD();if(heroPreview&&game.screen==DungeonGame.Screen.Select)heroPreview.color=new Color(1,1,1,game.PreviewBlend);if(hpText)UpdateCombatHUD();}

 void UpdateDamage(){if(!GamePreferences.DamageNumbers){for(int i=0;i<damageLabels.Count;i++)if(damageLabels[i])damageLabels[i].SetActive(false);return;}while(damageLabels.Count<game.numbers.Count){var t=Label("",0,0,190,48,24,white,true);t.alignment=TextAnchor.MiddleCenter;var outline=t.gameObject.AddComponent<Outline>();outline.effectColor=new Color(0,0,0,.88f);outline.effectDistance=new Vector2(1.5f,-1.5f);damageLabels.Add(t.gameObject);}for(int i=0;i<damageLabels.Count;i++){var go=damageLabels[i];if(i>=game.numbers.Count){go.SetActive(false);continue;}var n=game.numbers[i];float life=Mathf.Clamp01(1-(n.expires-Time.time));float bounce=Mathf.Sin(life*Mathf.PI)*.45f+life*.6f;var p=game.view.WorldToViewportPoint(n.pos+Vector3.up*bounce);go.SetActive(p.z>0);var t=go.GetComponent<Text>();bool heal=n.text.StartsWith("+");bool counter=n.text.Contains("⚡");bool crit=!heal&&(counter||(n.color.r>.9f&&n.color.g>.7f&&n.color.b<.5f));t.fontSize=counter?30:crit?28:22;t.text=crit&&!n.text.StartsWith("★")?("★ "+n.text):n.text;var c=heal?new Color(.25f,.98f,.64f):counter?new Color(.35f,.96f,1f):crit?new Color(1f,.88f,.25f):n.color;c.a=Mathf.Clamp01((n.expires-Time.time)*2.2f);t.color=c;float pop=life<.14f?Mathf.Lerp(counter?1.55f:1.4f,1f,life/.14f):1f;go.transform.localScale=Vector3.one*pop;var local=WorldUI(n.pos+Vector3.up*bounce);if(TouchPresentation.Enabled&&local.x>root.rect.xMax-390&&local.y<root.rect.yMin+330)local.y=root.rect.yMin+340+i*14;go.GetComponent<RectTransform>().anchoredPosition=local-new Vector2(root.rect.xMin,root.rect.yMax);}} void OnDestroy(){if(UICamera)Destroy(UICamera.gameObject);if(canvas&&canvas.gameObject!=gameObject)Destroy(canvas.gameObject);if(stageGradient)Destroy(stageGradient);}
}
}
