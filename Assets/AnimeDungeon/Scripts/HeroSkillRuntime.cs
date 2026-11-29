using System.Collections.Generic;
using UnityEngine;
namespace AnimeDungeon {
public interface IHeroAbility {void Begin(SkillCast c);void Tick(SkillCast c,float dt);void End(SkillCast c,bool interrupted);}
public class SkillCast {
 public DungeonGame game;public HeroSkillRuntime runner;public HeroSkill data;public float age,previousAge;public bool released,soundPlayed;public int emitted;
 public readonly HashSet<DungeonGame.Foe> hit=new();public GameObject effect;public Vector3 start,forward,previous;public Transform hand;
 public bool Active=>age>=data.windup&&age<data.windup+data.active;
 public float ActiveDeltaTime=>Mathf.Max(0,Mathf.Min(age,data.windup+data.active)-Mathf.Max(previousAge,data.windup));
 public bool Release(){if(released||age<data.windup)return false;released=true;return true;}
 public Vector3 Hand=>hand?hand.position:game.player.transform.position+Vector3.up+forward*.5f;
 public Vector3 Target(float range){var f=game.FindCombatTarget(range);return f!=null?CombatHit.Center(f):game.player.transform.position+forward*range+Vector3.up;}
}
[DefaultExecutionOrder(120)]
public class HeroSkillRuntime:MonoBehaviour {
 public DungeonGame game;public HeroCombatPose pose;public SkillCast Cast{get;private set;}
 IHeroAbility ability;readonly HashSet<DungeonGame.Foe> meleeHits=new();float meleeAge=-1,previousMeleeAge,hitstopUntil,basicRate=1,basicWindup,basicActive,basicRecovery;int comboStep;Vector3 lastLimb;bool queuedBasic,swingPlayed;
 public bool Busy=>Cast!=null||meleeAge>=0;
 public bool Frozen=>!game||!game.IsPlaying||Time.unscaledTime<Mathf.Max(hitstopUntil,game.HitstopUntil);
 public float ActionAge=>Cast!=null?Cast.age:Mathf.Max(0,meleeAge);
 public float ActionDuration=>Cast!=null?Cast.data.windup+Cast.data.active+Cast.data.recovery:basicWindup+basicActive+basicRecovery;
 public bool ActionIsBasic=>meleeAge>=0;public int ComboStep=>comboStep;
 public bool CanCancel=>Cast==null||Cast.age>=Cast.data.cancelAfter;
 public bool CanMoveJump=>Cast==null||(Cast.age>=Cast.data.cancelAfter);
 public Vector2 LastMoveInput{get;set;}
 public float MoveScale{
  get{
   if(meleeAge>=0)return .84f;
   if(Cast==null)return 1f;
   var m=Cast.data.mechanic;
   bool selfDash=m==SkillMechanic.Rasengan||m==SkillMechanic.Chidori||m==SkillMechanic.Rocket||m==SkillMechanic.ShadowStep;
   bool heavyNova=m==SkillMechanic.ChakraNova||m==SkillMechanic.GrandExplosion||m==SkillMechanic.Kirin;
   if(Cast.age<Cast.data.windup)return selfDash?.68f:heavyNova?.48f:.80f;
   if(Cast.Active)return selfDash?0f:heavyNova?.28f:.78f;
   return .94f;
  }
 }
 public void BufferBasic(){if(meleeAge>.16f/basicRate||(Cast!=null&&Cast.age>=Cast.data.cancelAfter*.75f))queuedBasic=true;}
 public string Phase=>Cast==null?"":Cast.age<Cast.data.windup?"Chuẩn bị":Cast.Active?"Ra đòn":"Thu chiêu";
 public void Initialize(DungeonGame owner){game=owner;pose=game.motion.gameObject.AddComponent<HeroCombatPose>();pose.motion=game.motion;pose.game=game;if(game.selected==1)pose.CreateSword();}
 static bool AllowAirSkill(SkillMechanic m)=>m!=SkillMechanic.ChakraNova&&m!=SkillMechanic.GrandExplosion;
 public bool StartSkill(HeroSkill data){
  if(game.IsAirborne&&!AllowAirSkill(data.mechanic))return false;
  if(Cast!=null){
   if(Cast.age<Cast.data.cancelAfter)return false;
   End(true);
  }
  if(meleeAge>=0){queuedBasic=false;meleeAge=-1;pose?.End(true);game.motion.ClearAction();}
  var assist=game.FindCombatTarget(Mathf.Max(10f,data.range*.85f));
  if(assist!=null&&assist.go){Vector3 dir=assist.go.transform.position-transform.position;dir.y=0;if(dir.sqrMagnitude>.04f)game.SoftAssistYaw(dir.normalized,.85f);}
  ability=game.selected==0?(IHeroAbility)new NarutoAbilities():game.selected==1?new SasukeAbilities():new RezeAbilities();
  Cast=new SkillCast{game=game,runner=this,data=data,start=transform.position,forward=transform.forward,hand=game.motion.Bone("hand_r")};
  CombatMotionProfile.Skill(game.motion,data);pose.Begin(data.mechanic,data.windup+data.active+data.recovery,data.windup);pose.SetActionTime(0);
  if(!string.IsNullOrEmpty(data.windupSfx))game.PlayWindupSound(data.windupSfx,data.ultimate?.62f:.52f);
  ability.Begin(Cast);return true;
 }
 public bool Basic(int step){
  if(step<1||step>3)return false;
  if(Cast!=null){
   if(Cast.age<Cast.data.cancelAfter)return false;
   End(true);
  }else if(Busy)return false;
  var assist=game.FindCombatTarget(3.6f);
  if(assist!=null&&assist.go){Vector3 dir=assist.go.transform.position-transform.position;dir.y=0;if(dir.sqrMagnitude>.04f)game.SoftAssistYaw(dir.normalized,.75f);}
  comboStep=step;meleeAge=previousMeleeAge=0;basicRate=Mathf.Max(.1f,game.AttackSpeed);meleeHits.Clear();swingPlayed=false;
  CombatMotionProfile.Basic(game.motion,game.selected,step,basicRate,out basicWindup,out basicActive,out basicRecovery);
  pose.BeginBasic(step,.50f/basicRate);pose.SetActionTime(0);lastLimb=game.selected==1?pose.SwordTip:pose.Limb(step).position;return true;
 }
 void Update(){
  if(!game)return;if(!game.CombatSession&&Busy)Interrupt(true);
  if(game.motion)game.motion.ActionFrozen=Frozen&&!game.IsFinishing;
  if(Frozen||!Busy)return;
  float dt=Time.deltaTime;
  if(Cast!=null){
   Cast.previousAge=Cast.age;Cast.age+=dt;
   if(game.enabled&&Cast.age<=Cast.data.windup+.02f){
    Cast.start=transform.position;
    Cast.forward=transform.forward;
   }
  }
  if(meleeAge>=0){previousMeleeAge=meleeAge;meleeAge+=dt;}
  game.motion.SetActionTime(ActionAge);pose.SetActionTime(ActionAge);
 }
 void LateUpdate(){if(!game||Frozen)return;float dt=Time.deltaTime;
  if(Cast!=null){var current=Cast;ability.Tick(current,dt);
   if(!current.soundPlayed&&current.age>=current.data.windup&&(current.released||current.emitted>0)){
    current.soundPlayed=true;
    string sfx=!string.IsNullOrEmpty(current.data.castSfx)?current.data.castSfx:HeroSkillCatalog.DefaultAudioFor(current.data.mechanic).cast;
    if(!string.IsNullOrEmpty(sfx))game.CombatSound(sfx,current.data.ultimate?.70f:.62f);
   }
   if(Cast==current&&current.age>=current.data.windup+current.data.active+current.data.recovery)End(false);
  }
  if(meleeAge<0)return;
  if(!swingPlayed&&meleeAge>=Mathf.Max(.02f,basicWindup-.045f)){
   swingPlayed=true;
   game.CombatSound((game.selected==1?"SwordSwing":"Swing")+comboStep,.48f,1f+(comboStep-1)*.04f);
   Color slashColor=game.selected==1?new Color(.55f,.42f,1f):game.selected==2?new Color(1f,.32f,.48f):new Color(1f,.65f,.2f);
   PixelFX.PlaySwordSlash(transform.position,transform.forward,slashColor,comboStep);
  }
  if(meleeAge<basicWindup+.055f){
   var target=game.FindCombatTarget(3.3f);
   bool holdingAway=LastMoveInput.y<-.25f;
   if(!holdingAway&&target!=null&&Vector3.Distance(transform.position,target.go.transform.position)>1.12f)
    game.CombatMove(transform.forward*dt*4.2f);
  }
  var point=game.selected==1?pose.SwordTip:pose.Limb(comboStep).position;
  if(meleeAge>=basicWindup&&previousMeleeAge<=basicWindup+basicActive){
   float damage=game.HeroAttack(comboStep),knock=comboStep==3?4:1.5f;
   int count=CombatHit.Sweep(game,lastLimb,point,game.selected==1?.42f:.48f,damage,knock,.22f,meleeHits);
   if(game.selected==1)count+=CombatHit.Sweep(game,pose.Limb(comboStep).position,point,.42f,damage,knock,.22f,meleeHits);
   if(count>0){
    hitstopUntil=Time.unscaledTime+.035f;game.motion.freezeUntil=Mathf.Max(game.motion.freezeUntil,hitstopUntil);SkillVFX.Sparks(point,game.HeroColor,12,4);game.CombatSound("Impact",.42f);
    if(comboStep==3){
     float finMult=RiftBlessings.ComboFinisherMult,radMult=RiftBlessings.Has(3)?1.3f:1f;
     if(game.selected==0){CombatHit.Area(game,point,1.65f*radMult,11f*finMult,3.2f,.22f);PixelFX.SpawnFlipbook("wind-burst",point,new Color(1f,.72f,.22f),1.45f*radMult,.38f);game.CombatSound("Combo3_Wind",.52f);}
     else if(game.selected==1){CombatHit.Area(game,point,1.6f*radMult,12f*finMult,2.4f,.22f);PixelFX.SpawnFlipbook("spark",point,new Color(.48f,.62f,1f),1.45f*radMult,.36f);game.CombatSound("Combo3_Lightning",.52f);}
     else{CombatHit.Area(game,point,1.8f*radMult,16f*finMult,3f,.25f);PixelFX.SpawnFlipbook("grenade",point,new Color(1f,.45f,.18f),1.5f*radMult,.42f);game.CombatSound("Combo3_Blast",.55f);}
    }
   }
  }
  lastLimb=point;
  if(meleeAge>=ActionDuration){meleeAge=-1;pose.End();game.motion.ClearAction();bool buffered=queuedBasic;queuedBasic=false;if(buffered)game.Attack();}
 }
 public void Interrupt(bool force=false){queuedBasic=false;if(Cast!=null&&(force||Cast.age<Cast.data.interruptUntil))End(true);if(meleeAge>=0){meleeAge=-1;pose.End(true);game.motion.ClearAction();}}
 public bool Cancel(){if(!CanCancel)return false;queuedBasic=false;End(true);meleeAge=-1;pose?.End(true);game.motion.ClearAction();return true;}
 void End(bool interrupted){if(interrupted&&game)game.StopWindupSound();if(Cast!=null){ability.End(Cast,interrupted);if(Cast.effect)Destroy(Cast.effect);Cast=null;}pose?.End(interrupted);if(game&&game.motion)game.motion.ClearAction();}
 void OnDisable(){queuedBasic=false;meleeAge=-1;End(true);}
}
}
