using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
namespace AnimeDungeon {
public partial class DungeonUI {
 Image loadingFill;Text loadingValue;float menuClickAt;GameObject defaultFocus;
 public static readonly string[] ChapterNamesVI={"Ngôi Làng Sụp Đổ","Thành Phố Hoang Tàn","Trạm Không Gian","Sơn Lộ Khe Nứt","Cổ Thành Bị Chiếm","Làng Tuyết Tắt Lửa","Hầm Ngục Phong Ấn"};
 Image Art(string sprite,float x,float y,float w,float h,Color color,Transform parent=null){var image=Box(sprite,x,y,w,h,color,parent);if(sprite=="MenuScrim"){image.color=Color.clear;var backdrop=Rect("Anime menu backdrop",0,0,w,h,image.transform).gameObject.AddComponent<AnimeBackdrop>();Stretch(backdrop.rectTransform);backdrop.revealWorld=game.screen==DungeonGame.Screen.Menu;backdrop.raycastTarget=false;return image;}image.sprite=UIArt.Sprite(sprite);if(sprite=="Border"||sprite=="Rounded")image.type=Image.Type.Sliced;if(sprite=="Border"){image.pixelsPerUnitMultiplier=2;image.color=new Color(.53f,.48f,.94f,Mathf.Clamp(color.a,.12f,.45f));}return image;}
 Image Glass(string name,float x,float y,float w,float h,Color color,Transform parent=null){var panel=Box(name,x,y,w,h,AnimeUITheme.Panel(name,color),parent);UIArt.Round(panel);if(w>180&&h>48&&color.a>.2f){var shadow=panel.gameObject.AddComponent<Shadow>();shadow.effectColor=new Color(.01f,.015f,.04f,.45f);shadow.effectDistance=new Vector2(0,-4);}return panel;}
 Image FantasyFrame(Transform parent,float w,float h,Color? tint=null,float ppu=2.55f,float bleed=7f){
  var sp=UIArt.Fantasy("ui_panel_frame");
  var img=Box("FantasyFrame",0,0,w,h,tint??new Color(1f,1f,1f,.98f),parent);
  img.rectTransform.anchorMin=Vector2.zero;img.rectTransform.anchorMax=Vector2.one;
  img.rectTransform.pivot=new Vector2(.5f,.5f);
  img.rectTransform.offsetMin=new Vector2(-bleed,-bleed);img.rectTransform.offsetMax=new Vector2(bleed,bleed);
  if(sp){img.sprite=sp;img.type=Image.Type.Sliced;img.pixelsPerUnitMultiplier=ppu;}
  img.raycastTarget=false;
  return img;
 }
 Image FantasyIcon(string spriteName,float x,float y,float w,float h,Transform parent=null,Color? tint=null){
  var img=Box(spriteName,x,y,w,h,tint??Color.white,parent);
  var sp=UIArt.Fantasy(spriteName);
  if(sp){img.sprite=sp;img.preserveAspect=true;}
  img.raycastTarget=false;
  return img;
 }
 Image SkillFrameOverlay(float x,float y,float w,float h,Transform parent,Color? tint=null){
  var img=Box("SkillFrame",x,y,w,h,tint??Color.white,parent);
  var sp=UIArt.Fantasy("ui_skill_frame");
  if(sp){img.sprite=sp;img.type=Image.Type.Simple;img.preserveAspect=false;}
  img.raycastTarget=false;
  return img;
 }
 Button PremiumButton(string label,string id,float x,float y,float w,float h,Action click,bool primary=false,Transform parent=null){if(TouchPresentation.Enabled)h=Mathf.Max(48,h);var plate=Glass(id,x,y,w,h,primary?gold:new Color(.045f,.065f,.10f,.78f),parent);plate.raycastTarget=true;var button=plate.gameObject.AddComponent<Button>();button.targetGraphic=plate;var colors=button.colors;colors.normalColor=Color.white;colors.highlightedColor=primary?new Color(1,.94f,.78f):new Color(.76f,.86f,1);colors.pressedColor=new Color(.66f,.72f,.82f);colors.disabledColor=new Color(.35f,.39f,.46f,.48f);colors.fadeDuration=.12f;button.colors=colors;
 plate.color=primary?Color.white:AnimeUITheme.Surface;if(primary)plate.sprite=AnimeUITheme.ButtonSprite;
 var edge=Art("Border",0,0,w,h,new Color(.57f,.44f,.99f,primary?.12f:.42f),plate.transform);UIArt.Round(edge,true);if(primary)edge.enabled=false;
 bool compact=w<165;
 bool centered=compact||id.StartsWith("Inventory.")||id.StartsWith("Shop.")||id.StartsWith("Blessing.")||id.StartsWith("Tab.")||id=="CombatMenu.Back"||id=="Settings.Back"||id=="Settings.Reset"||id=="Settings.Shake"||id=="Settings.Numbers"||id=="Help.Back"||id=="Campaign.Back"||id=="Result.Menu"||id=="REPLAY THIS CHAPTER"||id=="HERO ROSTER"||id=="Menu.Characters"||id=="Menu.Settings"||id=="Menu.Help"||id=="Menu.Quit";
 float pad=compact?6f:centered?12f:22f;int fSize=compact?13:(h<=40?15:17);
 var text=Label(label,pad,(h-28)*.5f,Mathf.Max(24,w-pad*2),28,fSize,white,true,plate.transform);text.alignment=centered?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;if(primary)text.color=Color.white;
 var feedback=plate.gameObject.AddComponent<UIHoverFeedback>();feedback.control=button;feedback.outline=primary?null:edge;button.onClick.AddListener(()=>{if(Time.unscaledTime<menuClickAt||CampaignProgress.Loading)return;menuClickAt=Time.unscaledTime+.2f;MenuAudio.Play(primary?"Start":"Click");click();});if(!defaultFocus)defaultFocus=button.gameObject;return button;}
 void Menu(){
 Art("MenuScrim",0,0,1280,720,Color.white);
 var tag=Glass("Anime adventure badge",68,58,348,32,new Color(.08f,.10f,.20f,.92f));Art("Border",0,0,348,32,new Color(.57f,.44f,.99f,.42f),tag.transform);Box("Tag accent",0,6,3,20,gold,tag.transform);Label("ANIME ACTION RPG  ·  TAM ANH HỢP KÍCH",14,6,324,22,11,gold,true,tag.transform);
 var title=Label("HUYỀN VỰC",64,126,570,86,60,white,true);TitleShadow(title);
 Label(GameIdentity.Subtitle.ToUpperInvariant(),70,220,510,32,20,gold,true);
 Label(GameIdentity.MainTagline,70,268,420,60,17,muted);
 PremiumButton("Bắt đầu hành trình     →","Menu.Start",68,358,374,58,()=>game.OpenChapters(),true);
 var resume=PremiumButton("Tiếp tục hành trình","Menu.Continue",68,428,374,46,()=>game.ContinueJourney());resume.interactable=CampaignProgress.HasSave;
 if(CampaignProgress.HasSave)Label("CHƯƠNG "+(CampaignProgress.ResumeChapter+1).ToString("00")+"  ·  ĐIỂM NGHỈ "+CampaignProgress.CheckpointWave,76,482,364,22,11,AnimeUITheme.Cyan,true);
 PremiumButton("Nhân vật","Menu.Characters",68,524,181,44,()=>game.ChooseHeroFromMenu());
 PremiumButton("Cài đặt","Menu.Settings",261,524,181,44,()=>game.OpenSettings());
 PremiumButton("Hướng dẫn","Menu.Help",68,580,181,44,()=>game.OpenHelp());
 PremiumButton("Thoát game","Menu.Quit",261,580,181,44,()=>Application.Quit());
 Label("↑ ↓  Điều hướng   ·   Enter  Xác nhận   ·   H  Sổ tay chiến đấu",68,668,490,24,12,muted);
 int clearedCount=Enumerable.Range(0,CampaignProgress.Scenes.Length).Count(CampaignProgress.IsCompleted);
 int unlockedRelics=Enumerable.Range(1,CombatRelics.Catalog.Length).Count(CombatRelics.IsUnlocked);
 var landmark=Glass("Adventure caption",836,554,384,106,new Color(.045f,.06f,.115f,.94f));
 FantasyFrame(landmark.transform,384,106,new Color(1f,1f,1f,.97f),3.1f,6f);
 FantasyIcon("icon_quest",16,14,22,22,landmark.transform);
 Label("7 VÙNG ĐẤT · 3 ANH HÙNG · CHÚC PHÚC DỊ BIẾN",44,15,324,20,11,gold,true,landmark.transform);
 Label("Hành trình xuyên thế giới",20,40,348,30,20,white,true,landmark.transform);
 Label("Tiến độ: "+clearedCount+" / 7 chương   ·   Ấn Văn: "+unlockedRelics+" / 6",20,72,348,22,12,AnimeUITheme.Cyan,false,landmark.transform);
 var ver=Label("HUYỀN VỰC  ·  v"+Application.version,836,670,384,22,11,muted);ver.alignment=TextAnchor.MiddleRight;
 }
 void TitleShadow(Text text){var shadow=text.gameObject.AddComponent<Shadow>();shadow.effectColor=new Color(.52f,.28f,.95f,.45f);shadow.effectDistance=new Vector2(2,-3);}
 void Settings(){
  Art("MenuScrim",0,0,1280,720,Color.white);
  Box("Header accent",168,62,4,54,gold);
  Label("CÀI ĐẶT HỆ THỐNG",184,56,640,42,32,white,true);
  Label("Tinh chỉnh âm thanh, độ nhạy góc nhìn và chất lượng đồ họa theo thiết bị của bạn.",184,96,720,26,14,muted);
  Rule(168,136,944,new Color(.55f,.65f,.95f,.18f));

  var audioCard=Glass("Audio settings card",168,158,460,404,new Color(.045f,.06f,.115f,.96f));
  FantasyFrame(audioCard.transform,460,404,new Color(1f,1f,1f,.98f),2.4f);
  Label("ÂM THANH & HIỆU ỨNG",24,20,412,26,15,gold,true,audioCard.transform);
  Label("Điều chỉnh âm lượng tổng, nhạc nền và tiếng va chạm chiến đấu.",24,44,412,22,12,muted,false,audioCard.transform);

  var videoCard=Glass("Video settings card",652,158,460,404,new Color(.045f,.06f,.115f,.96f));
  FantasyFrame(videoCard.transform,460,404,new Color(.94f,.98f,1f,.98f),2.4f);
  Label("ĐIỀU KHIỂN & HÌNH ẢNH",24,20,412,26,15,AnimeUITheme.Cyan,true,videoCard.transform);
  Label("Độ nhạy xoay camera và cấu hình hiển thị màn hình.",24,44,412,22,12,muted,false,videoCard.transform);

  SettingSlider("Âm lượng tổng","Settings.Master",GamePreferences.Master,0,1,228,v=>{GamePreferences.Set("AD.Audio.Master",v);game.ApplyPreferences();},192);
  SettingSlider("Nhạc nền chiến dịch","Settings.Music",GamePreferences.Music,0,1,314,v=>{GamePreferences.Set("AD.Audio.Music",v);game.ApplyPreferences();},192);
  SettingSlider("Hiệu ứng kỹ năng","Settings.Effects",GamePreferences.Effects,0,1,400,v=>{GamePreferences.Set("AD.Audio.Effects",v);game.ApplyPreferences();},192);
  PremiumButton(GamePreferences.CameraShake?"Rung chấn: Bật":"Rung chấn: Tắt","Settings.Shake",192,496,200,42,()=>{GamePreferences.Set("AD.Gameplay.Shake",GamePreferences.CameraShake?0:1);Rebuild();});
  PremiumButton(GamePreferences.DamageNumbers?"Số sát thương: Bật":"Số sát thương: Tắt","Settings.Numbers",404,496,200,42,()=>{GamePreferences.Set("AD.Gameplay.DamageNumbers",GamePreferences.DamageNumbers?0:1);Rebuild();});
  SettingSlider("Độ nhạy chuột / góc nhìn","Settings.Sensitivity",GamePreferences.Sensitivity,.04f,.4f,244,v=>{GamePreferences.Set("AD.Input.Sensitivity",v);game.ApplyPreferences();},676);

  if(!TouchPresentation.Enabled){
   PremiumButton(GamePreferences.Fullscreen?"Chế độ hiển thị: Toàn màn hình":"Chế độ hiển thị: Cửa sổ","Settings.Display",676,342,412,46,()=>{GamePreferences.Set("AD.Video.Fullscreen",GamePreferences.Fullscreen?0:1);GamePreferences.ApplyVideo();game.Show(DungeonGame.Screen.Settings);});
   PremiumButton("Độ phân giải: "+GamePreferences.ResolutionName,"Settings.Resolution",676,400,412,46,()=>{GamePreferences.Set("AD.Video.Resolution",(GamePreferences.ResolutionIndex+1)%3);GamePreferences.ApplyVideo();game.Show(DungeonGame.Screen.Settings);});
   PremiumButton(GamePreferences.Quality==0?"Chất lượng đồ họa: Mượt (Ưu tiên FPS)":"Chất lượng đồ họa: Cao (Sắc nét)","Settings.Quality",676,458,412,46,()=>{GamePreferences.Set("AD.Video.Quality",(GamePreferences.Quality+1)%QualitySettings.names.Length);GamePreferences.ApplyVideo();game.Show(DungeonGame.Screen.Settings);});
  }else{
   Label("Giao diện tự động co giãn tối ưu theo tỷ lệ màn hình cảm ứng.",676,352,412,46,15,muted);
   PremiumButton("Chất lượng đồ họa: "+new[]{"Thấp","Trung bình","Cao"}[TouchPresentation.Quality],"Settings.MobileQuality",676,418,412,48,()=>{TouchPresentation.SetQuality((TouchPresentation.Quality+1)%3);Rebuild();});
  }
  PremiumButton("Khôi phục mặc định","Settings.Reset",168,588,284,52,()=>{
   GamePreferences.Set("AD.Audio.Master",.85f);GamePreferences.Set("AD.Audio.Music",.45f);GamePreferences.Set("AD.Audio.Effects",.80f);GamePreferences.Set("AD.Input.Sensitivity",.16f);GamePreferences.Set("AD.Gameplay.Shake",1f);GamePreferences.Set("AD.Gameplay.DamageNumbers",1f);
   game.ApplyPreferences();Rebuild();
  });
  var backBtn=PremiumButton("Lưu thiết lập & Quay lại","Settings.Back",472,588,640,52,()=>{MenuAudio.Play("Back");game.CloseSettings();},true);
  defaultFocus=backBtn.gameObject;
 }
 void SettingSlider(string title,string id,float value,float min,float max,float y,Action<float> onChange,float x){
  Label(title,x,y,296,26,15,white,true);
  var valPill=Glass(id+" pill",x+332,y+1,80,24,new Color(.08f,.11f,.20f,.95f));
  var valueText=Label("",0,1,80,22,13,gold,true,valPill.transform);valueText.alignment=TextAnchor.MiddleCenter;
  valueText.text=title.Contains("nhạy")?value.ToString("0.00"):Mathf.RoundToInt(value*100)+"%";
  var hitArea=Box(id,x,y+30,412,30,Color.clear);hitArea.raycastTarget=true;
  Glass("Slider track",0,11,412,8,new Color(.10f,.14f,.24f,.95f),hitArea.transform);
  var fillArea=Rect("Fill area",0,11,412,8,hitArea.transform);
  var fill=Glass("Slider fill",0,0,0,8,AnimeUITheme.Cyan,fillArea);
  fill.rectTransform.anchorMin=Vector2.zero;fill.rectTransform.anchorMax=Vector2.one;fill.rectTransform.offsetMin=fill.rectTransform.offsetMax=Vector2.zero;
  var handleArea=Rect("Handle slide area",10,5,392,20,hitArea.transform);
  var thumb=Box("Slider thumb",0,0,20,0,gold,handleArea);thumb.sprite=UIArt.Disc;thumb.raycastTarget=true;
  var core=Box("Thumb core",6,6,8,8,new Color(.06f,.08f,.16f),thumb.transform);core.sprite=UIArt.Disc;
  var slider=hitArea.gameObject.AddComponent<Slider>();
  slider.direction=Slider.Direction.LeftToRight;slider.minValue=min;slider.maxValue=max;
  slider.fillRect=fill.rectTransform;slider.handleRect=thumb.rectTransform;slider.targetGraphic=thumb;
  thumb.rectTransform.pivot=new Vector2(.5f,.5f);thumb.rectTransform.anchoredPosition=Vector2.zero;
  slider.SetValueWithoutNotify(Mathf.Abs(value-min)<.0001f?max:min);
  slider.SetValueWithoutNotify(value);
  slider.onValueChanged.AddListener(v=>{onChange(v);valueText.text=title.Contains("nhạy")?v.ToString("0.00"):Mathf.RoundToInt(v*100)+"%";});
 }
 void FinalizeScreen(){var preferredFocus=defaultFocus;defaultFocus=null;loadingFill=game.screen==DungeonGame.Screen.Loading?loadingFill:null;loadingValue=game.screen==DungeonGame.Screen.Loading?loadingValue:null;var group=canvas.GetComponent<CanvasGroup>()??canvas.gameObject.AddComponent<CanvasGroup>();var previous=canvas.GetComponent<UIReveal>();if(previous){previous.enabled=false;Destroy(previous);}if(game.screen==DungeonGame.Screen.Play||game.screen==DungeonGame.Screen.Finisher||game.screen==DungeonGame.Screen.Pause){group.alpha=1;group.interactable=group.blocksRaycasts=true;if(game.screen==DungeonGame.Screen.Play||game.screen==DungeonGame.Screen.Finisher)return;}else{group.alpha=0;group.interactable=group.blocksRaycasts=false;var fade=canvas.gameObject.AddComponent<UIReveal>();fade.group=group;}
 if(game.screen==DungeonGame.Screen.Blessings||game.screen==DungeonGame.Screen.Skills||game.screen==DungeonGame.Screen.Inventory||game.screen==DungeonGame.Screen.Shop||game.screen==DungeonGame.Screen.Menu||game.screen==DungeonGame.Screen.Chapters||game.screen==DungeonGame.Screen.Settings||game.screen==DungeonGame.Screen.Select||game.screen==DungeonGame.Screen.Help||game.screen==DungeonGame.Screen.Pause||game.screen==DungeonGame.Screen.Win||game.screen==DungeonGame.Screen.Lost){var first=preferredFocus?preferredFocus.GetComponent<Button>():root.GetComponentsInChildren<Button>().FirstOrDefault(b=>b.gameObject.activeInHierarchy&&b.interactable);if(first&&EventSystem.current)EventSystem.current.SetSelectedGameObject(first.gameObject);}
 if(game.screen==DungeonGame.Screen.Menu){var veil=Box("Menu opening fade",0,0,1280,720,Color.black);veil.raycastTarget=true;var reveal=veil.gameObject.AddComponent<SceneVeil>();reveal.image=veil;}
 }
 void UpdatePresentation(){if(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame&&(game.screen==DungeonGame.Screen.Chapters||game.screen==DungeonGame.Screen.Settings)){MenuAudio.Play("Back");if(game.screen==DungeonGame.Screen.Settings)game.CloseSettings();else game.ReturnToMainMenu();return;}if(loadingFill){loadingFill.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,480*game.LoadingProgress);if(loadingValue)loadingValue.text=Mathf.RoundToInt(game.LoadingProgress*100)+"%";}}
}
}
