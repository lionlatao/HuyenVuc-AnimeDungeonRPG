using UnityEngine;
using UnityEngine.UI;
namespace AnimeDungeon {
public partial class DungeonUI {
 const int FoeBarCapacity=16;
 readonly System.Collections.Generic.List<Rect> placedFoeBars=new();
 readonly RectTransform[] foeBars=new RectTransform[FoeBarCapacity];readonly Image[] foeHP=new Image[FoeBarCapacity],foeTrails=new Image[FoeBarCapacity];readonly Text[] foeNames=new Text[FoeBarCapacity],foeValues=new Text[FoeBarCapacity];readonly DungeonGame.Foe[] foeSlots=new DungeonGame.Foe[FoeBarCapacity];readonly float[] foeDisplayed=new float[FoeBarCapacity];
 RectTransform routeHint;Text routeLabel;RectTransform lockFrame;Image lockReticleImage;
 void BuildWorldHints(){
  for(int i=0;i<FoeBarCapacity;i++){var panel=Glass("Enemy health "+i,0,0,150,44,new Color(.03f,.04f,.08f,.92f));Art("Border",0,0,150,44,new Color(.5f,.45f,.85f,.32f),panel.transform);foeBars[i]=panel.rectTransform;foeNames[i]=Label("",6,2,138,18,11,white,true,panel.transform);foeNames[i].alignment=TextAnchor.MiddleCenter;Glass("Enemy HP track",8,22,134,5,new Color(.10f,.12f,.20f,.95f),panel.transform);foeTrails[i]=Glass("Enemy HP delayed",8,22,134,5,new Color(1,.7f,.4f),panel.transform);foeHP[i]=Glass("Enemy HP",8,22,134,5,new Color(.95f,.3f,.29f),panel.transform);foeValues[i]=Label("",4,27,142,16,10,muted,false,panel.transform);foeValues[i].alignment=TextAnchor.MiddleCenter;panel.gameObject.SetActive(false);foeSlots[i]=null;}
  routeHint=Glass("Route guidance",0,0,276,54,new Color(.025f,.04f,.08f,.92f)).rectTransform;FantasyFrame(routeHint,276,54,new Color(1f,1f,1f,.96f),3.5f,4f);FantasyIcon("icon_quest",10,13,26,26,routeHint);routeLabel=Label("",42,8,222,38,12,white,true,routeHint);routeHint.gameObject.SetActive(false);
  lockFrame=Rect("Locked target bracket",0,0,86,86);
  lockFrame.pivot=new Vector2(.5f,.5f);
  lockReticleImage=FantasyIcon("ui_lockon_reticle",-43,-43,86,86,lockFrame);
  lockReticleImage.rectTransform.anchorMin=lockReticleImage.rectTransform.anchorMax=new Vector2(.5f,.5f);
  lockReticleImage.rectTransform.pivot=new Vector2(.5f,.5f);
  lockReticleImage.rectTransform.anchoredPosition=Vector2.zero;
  lockFrame.gameObject.SetActive(false);
 }
 static string LocalizeFoeName(string raw){
  if(string.IsNullOrEmpty(raw))return "Quái Khe Nứt";
  raw=raw.Replace("Tribal Rift Guard","Hộ Vệ Khe Nứt").Replace("Rift Slasher","Kẻ Xé Hư Không");
  return raw;
 }
 Vector2 WorldUI(Vector3 world){var screen=game.view.WorldToScreenPoint(world);RectTransformUtility.ScreenPointToLocalPointInRectangle(root,screen,canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,out var local);return local;}
 void UpdateWorldHints(){
  int slot=0;float dt=Time.unscaledDeltaTime;placedFoeBars.Clear();
  if(game.IsPlaying)foreach(var f in game.foes){
   if(slot>=FoeBarCapacity)break;
   if(f.dead||!f.go||f.boss)continue;
   float distance=Vector3.Distance(game.player.transform.position,f.go.transform.position);if(distance>TouchPresentation.HealthDistance)continue;
   var renderer=f.go.GetComponentInChildren<SkinnedMeshRenderer>();Bounds bounds=renderer?renderer.bounds:new Bounds(f.go.transform.position+Vector3.up,Vector3.one*2);if(!renderer){var mesh=f.go.GetComponentInChildren<MeshRenderer>();if(mesh)bounds=mesh.bounds;}
   Vector3 world=new Vector3(bounds.center.x,bounds.max.y+.36f,bounds.center.z);var viewport=game.view.WorldToViewportPoint(world);if(viewport.z<=0||viewport.x<0||viewport.x>1||viewport.y<0||viewport.y>1)continue;
   if(Physics.Linecast(game.view.transform.position,world,1<<0,QueryTriggerInteraction.Ignore))continue;
   var bar=foeBars[slot];var p=WorldUI(world);p.x=Mathf.Clamp(p.x,root.rect.xMin+84,root.rect.xMax-84);
   Rect chosen=default;bool found=false;
   float[] xOffsets={0f,-82f,82f};
   for(int row=0;row<4&&!found;row++){
    for(int xo=0;xo<xOffsets.Length&&!found;xo++){
     float cx=Mathf.Clamp(p.x+xOffsets[xo],root.rect.xMin+84,root.rect.xMax-84);
     var candidate=new Rect(cx-74,p.y-48-row*54,148,48);
     if(candidate.x<root.rect.xMin+412&&candidate.yMax>root.rect.yMax-265)candidate.y=root.rect.yMax-318-row*54;
     var padded=new Rect(candidate.x-6,candidate.y-4,candidate.width+12,candidate.height+8);
     if(candidate.yMin>=root.rect.yMin+90&&candidate.yMax<=root.rect.yMax-16&&!placedFoeBars.Exists(r=>r.Overlaps(padded))){
      chosen=candidate;placedFoeBars.Add(padded);found=true;
     }
    }
   }
   if(!found)continue;
   bar.gameObject.SetActive(true);bar.localPosition=new Vector3(chosen.x,chosen.yMax,0);
   float ratio=Mathf.Clamp01(f.hp/Mathf.Max(1,f.max));if(foeSlots[slot]!=f){foeSlots[slot]=f;foeDisplayed[slot]=ratio;}foeDisplayed[slot]=Mathf.MoveTowards(foeDisplayed[slot],ratio,dt*.6f);
   foeHP[slot].rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,134*ratio);foeTrails[slot].rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,134*foeDisplayed[slot]);
   foeHP[slot].color=f.rank==EnemyRank.Boss?new Color(1,.71f,.2f):f.rank==EnemyRank.MiniBoss?new Color(1,.43f,.1f):f.rank==EnemyRank.Elite?new Color(.7f,.32f,1):new Color(.94f,.25f,.25f);
   string name=LocalizeFoeName(f.skin?f.skin.displayName:game.LevelIndex==1?"Nhện Độc":"Huyết Khuyển");
   if(f.rank==EnemyRank.Elite&&!name.StartsWith("Tinh Anh"))name="Tinh Anh · "+name;
   if(f.rank==EnemyRank.MiniBoss)name=LocalizeFoeName(f.go.name);
   if(ratio>foeDisplayed[slot]+.005f)foeHP[slot].color=Color.Lerp(foeHP[slot].color,new Color(.4f,1,.6f),.5f);
   foeNames[slot].text="Lv."+f.level+"  "+name;foeNames[slot].resizeTextForBestFit=true;foeNames[slot].resizeTextMinSize=9;foeNames[slot].resizeTextMaxSize=11;foeValues[slot].text=Mathf.CeilToInt(f.hp)+" / "+Mathf.CeilToInt(f.max);slot++;
  }
  for(int i=slot;i<FoeBarCapacity;i++)if(foeBars[i])foeBars[i].gameObject.SetActive(false);
  bool empty=true;foreach(var f in game.foes)if(!f.dead&&f.go&&!f.optional){empty=false;break;}
  bool supplyNear=!game.Expansion&&game.layout&&game.layout.CanInteractSupply(game);
  bool bossShown=bossPanel&&bossPanel.activeSelf;
  bool bannerShown=waveBannerGroup&&waveBannerGroup.alpha>.18f;
  bool visible=game.IsPlaying&&game.player&&!bossShown&&!bannerShown&&(supplyNear||(game.Expansion?game.wave<3:empty&&game.wave==2));routeHint.gameObject.SetActive(visible);
  if(visible){
   Vector3 goal=supplyNear?game.layout.supplyChest.position:(game.Expansion?game.Expansion.GuidanceTarget:new Vector3(0,game.player.transform.position.y,(game.layout?game.layout.bossGate:38)+2));
   var viewport=game.view.WorldToViewportPoint(goal+Vector3.up*1.8f);var point=WorldUI(goal+Vector3.up*1.8f);
   if(viewport.z<0){Vector3 rel=game.view.transform.InverseTransformPoint(goal);point.x=root.rect.center.x+Mathf.Sign(rel.x)*150f;point.y=root.rect.yMax-36f;}
   point.x=Mathf.Clamp(point.x,root.rect.xMin+574,root.rect.xMax-474);point.y=Mathf.Clamp(point.y,root.rect.yMax-68,root.rect.yMax-18);
   routeHint.localPosition=new Vector3(point.x-134,point.y,0);string dirHint=viewport.z<0?" (Phía sau)":"";
   routeLabel.text=supplyNear?"Rương tiếp tế chiến trường\nG · Mở nhận vàng & hồi HP":(game.Expansion?(game.Expansion.GateOpen?"Tiến đến thủ lĩnh":"Mục tiêu tiếp theo"):"Tiến đến thủ lĩnh")+" · "+Mathf.CeilToInt(Vector3.Distance(goal,game.player.transform.position))+" m"+dirHint+"\n"+(game.Expansion&&!game.Expansion.GateOpen?"G · Tương tác khi ở gần":"Điểm nghỉ đã được lưu");
  }
  var locked=game.LockedTarget;bool show=game.IsPlaying&&locked!=null&&!locked.dead&&locked.go;lockFrame.gameObject.SetActive(show);
  if(show){
   var p=WorldUI(CombatHit.Center(locked));
   float baseScale=locked.boss?1.18f:1f;
   float pulse=baseScale*(1f+.065f*Mathf.Sin(Time.unscaledTime*7.5f));
   lockFrame.localScale=Vector3.one*pulse;
   lockFrame.localPosition=new Vector3(p.x,p.y,0);
   lockFrame.localEulerAngles=new Vector3(0,0,-Time.unscaledTime*38f);
   if(lockReticleImage)lockReticleImage.color=locked.boss?new Color(1f,.90f,.65f,.98f):new Color(.94f,.99f,1f,.96f);
  }
 }
}
}
