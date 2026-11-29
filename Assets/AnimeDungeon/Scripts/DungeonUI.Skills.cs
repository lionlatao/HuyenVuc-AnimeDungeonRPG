using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace AnimeDungeon {
public partial class DungeonUI {
 readonly Button[] skillButtons=new Button[4];
 readonly Text[] mpCosts=new Text[4];
 readonly Image[] skillIcons=new Image[4];
 readonly SkillTileMotion[] skillMotion=new SkillTileMotion[4];
 readonly float[] lastSkillCooldown=new float[4];
 GameObject skillTooltip;RectTransform hotbarRect,tooltipRect;CanvasGroup tooltipGroup;
 Image tooltipIcon,tooltipDivider;Text tooltipTitle,tooltipBody,tooltipStats,tooltipState;
 int tooltipIndex=-1;Vector2 tooltipPosition;

 void SkillHotbar(){
 var accent=Accent(game.selected);
 hotbarRect=Glass("Skill hotbar",0,0,352,TouchPresentation.Enabled?304:98,new Color(.025f,.035f,.065f,TouchPresentation.Enabled?0:.92f)).rectTransform;
 PinCombat(hotbarRect,new Vector2(1,0),new Vector2(1,0),new Vector2(-24,20));
 if(!TouchPresentation.Enabled)FantasyFrame(hotbarRect,352,98,new Color(1f,1f,1f,.96f),3.2f,5f);
 for(int i=0;i<4;i++){
 int index=i;var skill=game.Skill(i);float x=TouchPresentation.Enabled?new[]{63,73,168,268}[i]:12+i*84;float tileY=TouchPresentation.Enabled?new[]{190,88,20,35}[i]:9;
 var tile=Glass("Skill "+skill.key,x,tileY,TouchPresentation.Enabled?70:76,TouchPresentation.Enabled?70:80,new Color(.035f,.045f,.085f,TouchPresentation.Enabled?.78f:.92f),hotbarRect);tile.raycastTarget=true;if(TouchPresentation.Enabled){tile.sprite=UIArt.Disc;tile.type=Image.Type.Simple;}
 var glow=Art("SoftGlow",-7,-9,90,95,new Color(accent.r,accent.g,accent.b,0),tile.transform);
 float icX=TouchPresentation.Enabled?12:16,icY=TouchPresentation.Enabled?6:8,icS=TouchPresentation.Enabled?46:44;
 Box("Slot backing "+skill.key,icX,icY,icS,icS,new Color(.025f,.035f,.065f,.96f),tile.transform);
 var icon=Box("Icon "+skill.key,icX,icY,icS,icS,Color.white,tile.transform);icon.sprite=skill.icon;icon.preserveAspect=true;skillIcons[i]=icon;
 skillFills[i]=Box("Cooldown "+skill.key,icX,icY,icS,icS,new Color(.012f,.018f,.035f,.84f),tile.transform);
 skillFills[i].type=Image.Type.Filled;skillFills[i].fillMethod=Image.FillMethod.Radial360;skillFills[i].fillOrigin=(int)Image.Origin360.Top;skillFills[i].fillClockwise=false;
 Color baseFrame=skill.ultimate?new Color(1f,.93f,.70f,1f):Color.white;
 var edge=TouchPresentation.Enabled?SkillFrameOverlay(3,-3,64,64,tile.transform,baseFrame):SkillFrameOverlay(8,0,60,60,tile.transform,baseFrame);
 timers[i]=Label("",7,16,62,28,18,white,true,tile.transform);timers[i].alignment=TextAnchor.MiddleCenter;timers[i].color=Color.white;
 var key=Glass("Key "+skill.key,6,60,22,17,new Color(.09f,.12f,.20f,.96f),tile.transform);
 var keyText=Label("QERF"[i].ToString(),0,-1,22,19,11,skill.ultimate?gold:accent,true,key.transform);keyText.alignment=TextAnchor.MiddleCenter;
 mpCosts[i]=Label(skill.mp.ToString("0")+" MP",29,60,42,18,10,new Color(.76f,.83f,.93f),true,tile.transform);mpCosts[i].alignment=TextAnchor.MiddleRight;if(TouchPresentation.Enabled){key.gameObject.SetActive(false);mpCosts[i].rectTransform.anchoredPosition=new Vector2(9,-55);mpCosts[i].rectTransform.sizeDelta=new Vector2(52,18);mpCosts[i].alignment=TextAnchor.MiddleCenter;}
 var button=tile.gameObject.AddComponent<Button>();button.targetGraphic=tile;
 var colors=button.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(.85f,.91f,1);colors.pressedColor=new Color(.65f,.72f,.84f);colors.disabledColor=new Color(.82f,.85f,.91f);colors.fadeDuration=.10f;button.colors=colors;
 var touch=TouchPresentation.Enabled?tile.gameObject.AddComponent<TouchSkillHold>():null;if(touch){touch.ui=this;touch.slot=i;}button.onClick.AddListener(()=>{if(!touch||!touch.SuppressClick)game.UseSkill(index);});skillButtons[i]=button;
 var navigation=button.navigation;navigation.mode=Navigation.Mode.None;button.navigation=navigation;
 var motion=tile.gameObject.AddComponent<SkillTileMotion>();motion.border=edge;motion.glow=glow;motion.accent=accent;motion.baseFrameTint=baseFrame;skillMotion[i]=motion;
 lastSkillCooldown[i]=game.cooldown[i];
 if(!TouchPresentation.Enabled){var tip=icon.gameObject.AddComponent<SkillTooltipTrigger>();tip.ui=this;tip.index=i;icon.raycastTarget=true;}
 }
 BuildSkillTooltip(accent);
 }

 void BuildSkillTooltip(Color accent){
 skillTooltip=Glass("Skill tooltip",0,0,308,164,new Color(.03f,.04f,.075f,.96f)).gameObject;
 tooltipRect=skillTooltip.GetComponent<RectTransform>();tooltipGroup=skillTooltip.AddComponent<CanvasGroup>();tooltipGroup.blocksRaycasts=false;tooltipGroup.interactable=false;
 FantasyFrame(tooltipRect,308,164,new Color(1f,1f,1f,.98f),3.0f,5f);
 var iconFrame=Glass("Tooltip icon frame",12,10,42,42,new Color(.04f,.05f,.10f,.95f),tooltipRect);
 tooltipIcon=Box("Tooltip icon",6,6,30,30,Color.white,iconFrame.transform);tooltipIcon.preserveAspect=true;
 SkillFrameOverlay(0,0,42,42,iconFrame.transform);
 tooltipTitle=Label("",63,12,231,28,17,white,true,tooltipRect);tooltipTitle.alignment=TextAnchor.MiddleLeft;
 tooltipState=Label("",64,40,230,19,11,new Color(.62f,.71f,.85f),false,tooltipRect);
 tooltipBody=Label("",14,66,280,54,12,new Color(.79f,.84f,.92f),false,tooltipRect);tooltipBody.lineSpacing=1.12f;
 tooltipDivider=Box("Tooltip divider",14,128,280,1,new Color(.65f,.73f,.88f,.13f),tooltipRect);
 tooltipStats=Label("",14,139,280,19,11,new Color(.76f,.82f,.92f),true,tooltipRect);
 skillTooltip.SetActive(false);tooltipIndex=-1;
 }

 public void ShowSkillTooltip(int index){
 if(!skillTooltip||game.screen!=DungeonGame.Screen.Play||index<0||index>=4)return;
 tooltipIndex=index;var skill=game.Skill(index);tooltipIcon.sprite=skill.icon;
 tooltipTitle.text=skill.title;tooltipBody.text=skill.description;
 float bodyHeight=Mathf.Clamp(tooltipBody.preferredHeight,48,112);tooltipBody.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,bodyHeight);tooltipDivider.rectTransform.anchoredPosition=new Vector2(14,-(74+bodyHeight));tooltipStats.rectTransform.anchoredPosition=new Vector2(14,-(84+bodyHeight));tooltipRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,bodyHeight+110);
 tooltipGroup.alpha=0;skillTooltip.SetActive(true);skillTooltip.transform.SetAsLastSibling();
 PositionSkillTooltip(index);UpdateTooltipValues();
 }

 void PositionSkillTooltip(int index){
 var corners=new Vector3[4];skillIcons[index].rectTransform.GetWorldCorners(corners);
 Vector2 iconTop=root.InverseTransformPoint(corners[1]);
 Vector2 barTop=root.InverseTransformPoint(hotbarRect.TransformPoint(new Vector3(0,hotbarRect.rect.yMax,0)));
 float width=tooltipRect.rect.width,height=tooltipRect.rect.height;
 // Dock in the right margin above the hotbar, clear of the central character view.
 float x=iconTop.x+skillIcons[index].rectTransform.rect.width-width;
 x=Mathf.Clamp(x,Mathf.Max(root.rect.xMin+16,root.rect.xMax-width-24),root.rect.xMax-width-16);
 float y=Mathf.Clamp(barTop.y+height+12,root.rect.yMin+height+16,root.rect.yMax-16);
 tooltipPosition=new Vector2(x-root.rect.xMin,y-root.rect.yMax);tooltipRect.anchoredPosition=tooltipPosition+Vector2.down*4;
 }

 void UpdateTooltipValues(){
 if(tooltipIndex<0||!skillTooltip||!skillTooltip.activeSelf)return;
 var skill=game.Skill(tooltipIndex);float remaining=game.cooldown[tooltipIndex],mpCost=game.EffectiveSkillMp(tooltipIndex);
 tooltipState.text=(TouchPresentation.Enabled?"Ô "+(tooltipIndex+1):"QERF"[tooltipIndex].ToString())+"  /  "+(remaining>.05f?"Còn "+remaining.ToString("0.0")+"s hồi chiêu":game.energy<mpCost?"Chưa đủ MP":"Sẵn sàng");
 tooltipState.color=remaining>.05f?AnimeUITheme.Muted:game.energy<mpCost?new Color(.80f,.16f,.34f):AnimeUITheme.Primary;
 float scaledDmg=(skill.mechanic==SkillMechanic.Amaterasu?skill.damage/5:skill.damage)*game.CombatPower;
 string dmgPart=skill.damage>0?scaledDmg.ToString("0")+(skill.hits>1&&skill.mechanic!=SkillMechanic.ShadowClones?" × "+skill.hits:"")+" ST":"";
 string healPart=skill.heal>0?"+"+skill.heal.ToString("0")+" HP":"";
 string damage=dmgPart.Length>0&&healPart.Length>0?(dmgPart+" / "+healPart):dmgPart.Length>0?dmgPart:healPart.Length>0?("0 ST / "+healPart):"0 ST";
 tooltipStats.text=mpCost.ToString("0")+" MP   •   "+game.cooldownMax[tooltipIndex].ToString("0.#")+"s hồi   •   "+damage;
 tooltipGroup.alpha=Mathf.MoveTowards(tooltipGroup.alpha,1,Time.unscaledDeltaTime*12);
 tooltipRect.anchoredPosition=tooltipPosition+Vector2.down*(4*(1-tooltipGroup.alpha));
 }

 public void HideSkillTooltip(int index){if(skillTooltip&&tooltipIndex==index){skillTooltip.SetActive(false);tooltipIndex=-1;}}
 void UpdateSkillHotbar(){
 for(int i=0;i<4;i++)if(timers[i]){
 float cd=Mathf.Max(0,game.cooldown[i]),maximum=game.cooldownMax[i],mpReq=game.EffectiveSkillMp(i);bool enough=game.energy>=mpReq;
 if(lastSkillCooldown[i]<=.05f&&cd>.05f)skillMotion[i].Activated();
 else if(lastSkillCooldown[i]>.05f&&cd<=.05f)skillMotion[i].Recovered();
 lastSkillCooldown[i]=cd;
 timers[i].text=cd>.05f?(cd>=10?Mathf.CeilToInt(cd).ToString():cd.ToString("0.0")):"";
 skillFills[i].fillAmount=maximum>0?Mathf.Clamp01(cd/maximum):0;
 mpCosts[i].text=mpReq.ToString("0")+" MP";
 mpCosts[i].color=enough?AnimeUITheme.Muted:new Color(.80f,.16f,.34f);
 skillIcons[i].color=enough?Color.white:new Color(.58f,.63f,.71f);
 skillButtons[i].interactable=cd<=.001f&&enough&&game.IsPlaying&&!(game.SkillRuntime&&game.SkillRuntime.Busy&&!game.SkillRuntime.ActionIsBasic&&!game.SkillRuntime.CanCancel);
 }
 if(!game.IsPlaying&&tooltipIndex>=0)HideSkillTooltip(tooltipIndex);
 if(tooltipIndex>=0){PositionSkillTooltip(tooltipIndex);UpdateTooltipValues();}
 }
}

public class SkillTooltipTrigger:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler {
 public DungeonUI ui;public int index;
 public void OnPointerEnter(PointerEventData e){if(ui)ui.ShowSkillTooltip(index);}
 public void OnPointerExit(PointerEventData e){if(ui)ui.HideSkillTooltip(index);}
 void OnDisable(){if(ui)ui.HideSkillTooltip(index);}
}

public class SkillTileMotion:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler {
 public Image border,glow;public Color accent,baseFrameTint=Color.white;float cast,ready,hover;bool pointed;
 public void Activated(){cast=1;ready=0;}
 public void Recovered(){ready=1;}
 public void OnPointerEnter(PointerEventData e){pointed=true;}
 public void OnPointerExit(PointerEventData e){pointed=false;}
 void Update(){float dt=Time.unscaledDeltaTime;cast=Mathf.MoveTowards(cast,0,dt*4);ready=Mathf.MoveTowards(ready,0,dt*2);hover=Mathf.MoveTowards(hover,pointed?1:0,dt*10);
 transform.localScale=Vector3.one*(1+.08f*cast+.14f*ready+.05f*hover);
 if(glow){var c=Color.Lerp(accent,Color.white,ready*.75f);c.a=Mathf.Clamp01(.65f*cast+.85f*ready+.25f*hover);glow.color=c;}
 if(border){var flash=Color.Lerp(accent,Color.white,.62f);var c=Color.Lerp(baseFrameTint,flash,Mathf.Clamp01(.25f*hover+.65f*Mathf.Max(cast,ready)));c.a=1f;border.color=c;}
 }
}
}
