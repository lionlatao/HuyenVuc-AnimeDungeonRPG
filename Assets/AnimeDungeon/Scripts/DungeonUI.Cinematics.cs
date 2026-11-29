using UnityEngine;
using UnityEngine.UI;

namespace AnimeDungeon {
public partial class DungeonUI {
 HeroCutIn cutIn;Image cinematicFlash;Text finisherCaption;
 public void PlaySpecialOverlay(bool finalBlow=false,HeroSkill skill=null){
  if(!root)return;
  if(cutIn){cutIn.gameObject.SetActive(false);Destroy(cutIn.gameObject);}
  var layer=Rect("Hero special cut-in",0,0,1280,720);cutIn=layer.gameObject.AddComponent<HeroCutIn>();cutIn.Initialize(game,finalBlow,skill);
 }
 void FinisherHUD(){
  Box("Cinematic top matte",0,0,1280,54,new Color(.012f,.01f,.025f,.96f));
  Box("Cinematic bottom matte",0,630,1280,90,new Color(.012f,.01f,.025f,.96f));
  Box("Cinematic gold line",0,630,1280,1,new Color(.96f,.79f,.43f,.7f));
  finisherCaption=Label("ĐÒN KẾT LIỄU",380,643,520,36,27,Color.white,true);finisherCaption.color=new Color(1,.76f,.92f);finisherCaption.alignment=TextAnchor.MiddleCenter;
  var boss=Label(GameIdentity.BossDisplayName(game.LevelIndex),330,682,620,25,14,Color.white);boss.color=Color.white;boss.alignment=TextAnchor.UpperCenter;
  var skip=Label("Space / Esc  Bỏ qua",1060,685,200,22,12,Color.white);skip.color=new Color(.86f,.88f,1);skip.alignment=TextAnchor.MiddleRight;
  PlaySpecialOverlay(true,game.FinisherSkill);
  cinematicFlash=Box("Finisher impact flash",0,0,1280,720,new Color(1,.97f,.88f,0));
 }
 void UpdateCinematicHUD(){
  if(!game.IsFinishing)return;
  if(finisherCaption)finisherCaption.text=game.FinisherImpact?"THỦ LĨNH ĐÃ BỊ HẠ":"ĐÒN KẾT LIỄU";
  if(cinematicFlash){float age=game.FinisherAge-1.02f;var tint=Color.Lerp(game.HeroColor,Color.white,.85f);tint.a=age>=0&&age<.18f?.48f*(1-age/.18f):0;cinematicFlash.color=tint;}
 }
}
}
