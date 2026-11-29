using UnityEngine;
using UnityEngine.UI;
namespace AnimeDungeon {
public partial class DungeonUI {
 int layoutWidth,layoutHeight;Rect lastSafe;Vector2 lastWhole;DungeonGame.Screen layoutScreen;
 void UpdateSafeLayout(bool force=false){if(force)Canvas.ForceUpdateCanvases();var safe=Screen.safeArea;if(safe.width<1||safe.height<1)safe=new Rect(0,0,Screen.width,Screen.height);
  var whole=canvas.GetComponent<RectTransform>().rect;if(whole.width<1||whole.height<1)whole=new Rect(0,0,1280,720);
  if(!force&&layoutWidth==Screen.width&&layoutHeight==Screen.height&&lastSafe==safe&&lastWhole==whole.size&&layoutScreen==game.screen)return;
  layoutWidth=Screen.width;layoutHeight=Screen.height;lastSafe=safe;lastWhole=whole.size;layoutScreen=game.screen;
  Vector2 units=new Vector2(whole.width/Mathf.Max(1,Screen.width),whole.height/Mathf.Max(1,Screen.height));var available=Vector2.Scale(safe.size,units);bool battle=game.screen==DungeonGame.Screen.Play||game.screen==DungeonGame.Screen.Finisher;
  float w=1280,h=720,scale=Mathf.Min(available.x/w,available.y/h);
  if(battle){scale=Mathf.Min(1f,Mathf.Min(available.x/1280f,available.y/720f));scale=Mathf.Max(.1f,scale);w=available.x/scale;h=available.y/scale;}
  root.anchorMin=root.anchorMax=root.pivot=Vector2.one*.5f;root.sizeDelta=new Vector2(w,h);root.anchoredPosition=Vector2.Scale(safe.center-new Vector2(Screen.width*.5f,Screen.height*.5f),units);root.localScale=Vector3.one*scale;
 }
 void PlatformControls(){
  if(TouchPresentation.Enabled){
   var look=Box("Swipe camera area",0,0,1280,720,Color.clear);look.raycastTarget=true;Stretch(look.rectTransform);look.transform.SetAsFirstSibling();look.gameObject.AddComponent<TouchLookRegion>().game=game;
   var pad=Box("Movement joystick",0,0,176,176,new Color(.035f,.05f,.09f,.45f));pad.sprite=UIArt.Disc;pad.raycastTarget=true;PinCombat(pad.rectTransform,Vector2.zero,Vector2.one*.5f,new Vector2(141,139));
   var knob=Box("Joystick thumb",0,0,69,69,new Color(.86f,.74f,.45f,.65f),pad.transform);knob.sprite=UIArt.Disc;knob.rectTransform.anchorMin=knob.rectTransform.anchorMax=knob.rectTransform.pivot=Vector2.one*.5f;knob.rectTransform.anchoredPosition=Vector2.zero;
   var stick=pad.gameObject.AddComponent<VirtualJoystick>();stick.game=game;stick.knob=knob.rectTransform;
   var attack=TouchButton("ĐÁNH",new Vector2(-140,110),92,()=>{});attack.onClick.RemoveAllListeners();var repeat=attack.gameObject.AddComponent<HoldAttackButton>();repeat.game=game;repeat.graphic=attack.image;
   TouchButton("NHẢY",new Vector2(-37,147),58,()=>game.Jump());TouchButton("NÉ",new Vector2(-88,28),56,()=>game.Dodge());TouchButton("KHÓA",new Vector2(-28,69),49,()=>game.ToggleTargetLock());
  }
  HudPillButton(TouchPresentation.Enabled?"TÚI":"TÚI · I","TÚI · I",-68,-18,TouchPresentation.Enabled?72:88,34,()=>game.OpenInventory());
  HudPillButton(TouchPresentation.Enabled?"CHIÊU":"CHIÊU · K","CHIÊU · K",TouchPresentation.Enabled?-148:-164,-18,TouchPresentation.Enabled?78:100,34,()=>game.OpenSkills());
  if(!TouchPresentation.Enabled)HudPillButton("? · H","HUD.Help",-272,-18,56,34,()=>game.OpenHelp());
 }
 Button HudPillButton(string label,string name,float rx,float ry,float w,float h,System.Action click){
  var pill=Glass(name,0,0,w,h,new Color(.035f,.05f,.095f,.90f));pill.raycastTarget=true;
  PinCombat(pill.rectTransform,Vector2.one,Vector2.one,new Vector2(rx,ry));
  Art("Border",0,0,w,h,new Color(.48f,.44f,.88f,.36f),pill.transform);
  var t=Label(label,4,5,w-8,24,12,white,true,pill.transform);t.alignment=TextAnchor.MiddleCenter;
  var b=pill.gameObject.AddComponent<Button>();b.targetGraphic=pill;
  var nav=b.navigation;nav.mode=Navigation.Mode.None;b.navigation=nav;
  b.onClick.AddListener(()=>click());
  return b;
 }
 Button TouchButton(string title,Vector2 position,float size,UnityEngine.Events.UnityAction action){var image=Box(title,0,0,size,size,new Color(.2f,.14f,.08f,.88f));image.sprite=UIArt.Disc;image.raycastTarget=true;PinCombat(image.rectTransform,new Vector2(1,0),Vector2.one*.5f,position);var b=image.gameObject.AddComponent<Button>();b.targetGraphic=image;b.onClick.AddListener(action);var ornament=Ornament("Touch gold rim",0,0,size,size,CombatOrnament.Shape.Medallion,game.HeroColor,image.transform);ornament.color=new Color(1,1,1,.6f);var text=Label(title,2,(size-24)/2,size-4,24,13,white,true,image.transform);text.alignment=TextAnchor.MiddleCenter;return b;}
 void Stretch(RectTransform rect){rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;}
}
}
