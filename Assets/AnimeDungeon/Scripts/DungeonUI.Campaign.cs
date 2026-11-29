using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace AnimeDungeon {
public partial class DungeonUI {
 void Chapters(){
  Art("MenuScrim",0,0,1280,720,Color.white);
  PremiumButton("←  Quay lại","Campaign.Back",48,29,171,42,()=>{MenuAudio.Play("Back");game.ReturnToMainMenu();});
  Label("H À N H   T R Ì N H",247,40,600,27,13,gold,true);Label("DẤU VẾT KHE NỨT",48,96,1040,58,38,white,true);Label(GameIdentity.CampaignTagline,50,158,1000,34,17,new Color(.72f,.8f,.89f));
  int count=CampaignProgress.Scenes.Length;int completed=Enumerable.Range(0,count).Count(CampaignProgress.IsCompleted);var total=Label(completed+" / "+count,1051,100,178,44,30,gold,true);total.alignment=TextAnchor.UpperRight;
  var viewport=Box("Chapter viewport",48,211,1184,440,new Color(.025f,.04f,.07f,.2f));viewport.raycastTarget=true;viewport.gameObject.AddComponent<RectMask2D>();
  var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.viewport=viewport.rectTransform;scroll.horizontal=true;scroll.vertical=false;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=38;
  var content=Rect("Chapters",0,0,count*402-24,440,viewport.transform);scroll.content=content;
  for(int i=0;i<count;i++){
   int chapter=i;float x=48+i*402;const float width=378;bool unlocked=CampaignProgress.IsUnlocked(i),finished=CampaignProgress.IsCompleted(i);int waves=CampaignProgress.ClearedWaves(i);
   var card=Glass("ChapterCard"+i,x-48,0,width,440,new Color(.025f,.045f,.075f,.96f),content);
   card.raycastTarget=true;
   FantasyFrame(card.transform,width,440,unlocked?new Color(1f,1f,1f,.98f):new Color(.56f,.62f,.74f,.88f),2.5f,6f);
   var rim=Art("Border",0,0,width,440,unlocked?new Color(.91f,.77f,.47f,.20f):new Color(.4f,.49f,.64f,.12f),card.transform);UIArt.Round(rim,true);
   var mask=Glass("Map image mask",15,15,348,156,Color.white,card.transform);var clip=mask.gameObject.AddComponent<Mask>();clip.showMaskGraphic=false;
   var image=Rect("Map preview",0,0,348,156,mask.transform).gameObject.AddComponent<RawImage>();image.raycastTarget=false;image.texture=Resources.Load<Texture2D>("ChapterPreviews/Chapter"+i);image.uvRect=new Rect(0,.075f,1,.85f);image.color=unlocked?Color.white:new Color(.23f,.27f,.34f);
   Glass("Chapter number",20,20,113,27,new Color(.02f,.04f,.075f,.82f),card.transform);Label("CHƯƠNG 0"+(i+1),30,24,100,22,12,gold,true,card.transform);
   string bestRank=CampaignProgress.BestRankLabel(i);float bestTime=CampaignProgress.BestTime(i);
   if(!string.IsNullOrEmpty(bestRank)){
    var rPill=Glass("Best rank pill",256,20,102,27,new Color(.04f,.06f,.13f,.88f),card.transform);
    string rTxt=bestTime>.5f?("HẠNG "+bestRank+" · "+System.TimeSpan.FromSeconds(bestTime).ToString(@"m\:ss")):("HẠNG "+bestRank);
    var rl=Label(rTxt,6,4,90,20,10,bestRank=="S"?gold:AnimeUITheme.Cyan,true,rPill.transform);rl.alignment=TextAnchor.MiddleCenter;
   }
   if(!unlocked){Glass("Lock backdrop",155,57,66,66,new Color(.025f,.045f,.075f,.80f),card.transform);Art("Lock",170,72,36,36,new Color(.79f,.82f,.87f),card.transform);}
   else{Glass("Chapter status",222,133,132,27,new Color(.015f,.04f,.065f,.85f),card.transform);Label(finished?"✓  HOÀN THÀNH":"SẴN SÀNG",232,138,118,20,11,finished?new Color(.48f,.89f,.71f):gold,true,card.transform);}
   Label(CampaignProgress.LocationsVI[i],20,187,338,24,12,new Color(.60f,.72f,.86f),true,card.transform);Label(ChapterNamesVI[i],18,214,344,40,25,unlocked?white:new Color(.57f,.62f,.70f),true,card.transform);
   RuleInCard(card.transform,20,263,338);Label("THỦ LĨNH  /  "+GameIdentity.BossDisplayName(i),20,276,338,29,14,new Color(.78f,.83f,.91f),true,card.transform);
   Label(i<3?"CHIẾN ĐẤU · RƯƠNG TIẾP TẾ":"KHÁM PHÁ · MỤC TIÊU · KHO BÁU",20,307,342,24,12,new Color(.75f,.69f,.55f),true,card.transform);
   Label(!unlocked?"Hoàn thành Chương 0"+i+" để mở khóa":finished?"Đã hoàn thành toàn bộ chương":i>=3?"Sẵn sàng khám phá":waves+" / 3 chặng đã hoàn thành",20,341,342,24,13,finished?new Color(.48f,.89f,.71f):muted,false,card.transform);
   for(int segment=0;segment<3;segment++)Glass("Progress segment",20+segment*115,371,108,3,segment<waves?new Color(.51f,.83f,.69f):new Color(.16f,.22f,.31f),card.transform);
   var enter=PremiumButton(!unlocked?"Chưa mở khóa":finished?"Chơi lại     →":"Vào màn chơi     →","Chapter "+(i+1),20,391,338,35,()=>game.ChooseChapter(chapter),unlocked,card.transform);enter.interactable=unlocked;
   var hover=card.gameObject.AddComponent<UIHoverFeedback>();hover.control=enter;hover.outline=rim;hover.lift=4;
  }
  PremiumButton("←","Campaign.Previous",48,663,70,38,()=>scroll.horizontalNormalizedPosition=Mathf.Clamp01(scroll.horizontalNormalizedPosition-.22f));
  PremiumButton("→","Campaign.Next",1162,663,70,38,()=>scroll.horizontalNormalizedPosition=Mathf.Clamp01(scroll.horizontalNormalizedPosition+.22f));
  Label("Kéo ngang hoặc cuộn chuột để xem bảy chương",145,672,900,25,13,muted);
  Canvas.ForceUpdateCanvases();scroll.horizontalNormalizedPosition=Mathf.Clamp01((CampaignProgress.ResumeChapter-1f)/Mathf.Max(1,count-3));
 }
 void RuleInCard(Transform parent,float x,float y,float width){Box("Card divider",x,y,width,1,new Color(.62f,.72f,.85f,.16f),parent);}
 void Loading(){Box("Loading backdrop",0,0,1280,720,ink);Art("SoftGlow",350,85,580,490,new Color(.16f,.38f,.8f,.20f));var emblem=Art("Emblem",609,225,62,62,gold);emblem.gameObject.AddComponent<UIRotate>().speed=12;var title=Label("ĐANG BĂNG QUA KHE NỨT",280,325,720,50,29,white,true);title.alignment=TextAnchor.MiddleCenter;var chapter=Label(ChapterNamesVI[CampaignProgress.Destination],280,386,720,40,21,gold,true);chapter.alignment=TextAnchor.MiddleCenter;Glass("Loading track",400,466,480,5,new Color(.14f,.19f,.28f));loadingFill=Glass("Loading progress",400,466,0,5,gold);loadingValue=Label("0%",400,485,480,30,15,muted);loadingValue.alignment=TextAnchor.MiddleCenter;var hint=Label("Mẹo chiến đấu: Bấm Shift sát lúc đòn chạm để Né Hoàn Hảo & Phản Kích Chí Mạng!",240,608,800,35,15,muted);hint.alignment=TextAnchor.MiddleCenter;}
 void CampaignVictory()=>ResultScreen(true);
}
}
