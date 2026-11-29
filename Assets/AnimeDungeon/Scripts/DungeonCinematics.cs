using UnityEngine;

namespace AnimeDungeon {
public partial class DungeonGame {
 Foe finishingBoss;
 float finisherAge,finisherFov,finisherMotionSpeed;
 Vector3 finisherCameraStart;Quaternion finisherRotationStart;
 bool finisherImpact;
 public bool IsFinishing=>screen==Screen.Finisher;
 public float FinisherAge=>finisherAge;
 public bool FinisherImpact=>finisherImpact;
 public HeroSkill FinisherSkill{get;private set;}
 const float FinisherLength=3.35f;

 void BeginBossFinisher(Foe boss){
  if(IsFinishing||!player||!boss.go)return;
  SkillRuntime?.Interrupt(true);FinisherSkill=Skill(2);foreach(var skill in SkillSet.skills)if(skill.ultimate&&SkillLoadout.Unlocked(skill))FinisherSkill=skill;finishingBoss=boss;finisherAge=0;finisherImpact=false;
  finisherCameraStart=view.transform.position;finisherRotationStart=view.transform.rotation;finisherFov=view.fieldOfView;
  finisherMotionSpeed=motion?motion.speed:1;
  ClearEnemyEffects();numbers.Clear();velocity=Vector3.zero;
  var direction=boss.go.transform.position-player.transform.position;direction.y=0;
  if(direction.sqrMagnitude>.01f)player.transform.rotation=Quaternion.LookRotation(direction);
  motion?.Play(FinisherSkill.animation,3.8f);
  boss.anim.rate=2;AnimateFoe(boss,"getHitNormal","hit");
  Show(Screen.Finisher);Time.timeScale=.22f;
  string castSfx=FinisherSkill!=null&&!string.IsNullOrEmpty(FinisherSkill.windupSfx)?FinisherSkill.windupSfx:CombatAudio.SkillKey(selected,2);
  Chime(.62f,CombatAudio.Get(castSfx),1f,0f);
 }
 void TickBossFinisher(){
  finisherAge+=Mathf.Min(Time.unscaledDeltaTime,.05f);
  if(!finishingBoss?.go||!player){FinishBossFinisher();return;}
  if(!finisherImpact&&finisherAge>=1.02f){
   finisherImpact=true;var target=finishingBoss.go.transform.position+Vector3.up*1.3f;
   SkillVFX.Impact(target,HeroColor,3.8f);
   if(selected==1){for(int i=0;i<4;i++)SkillVFX.Lightning(target+new Vector3((i-1.5f)*1.2f,6+i*.3f,1),target,HeroColor);}
   else if(selected==2){SkillVFX.Smoke(target,HeroColor);SkillVFX.Sparks(target,HeroColor,65,9);}
   else{SkillVFX.Burst(0,finishingBoss.go.transform.position,player.transform.forward,HeroColor);SkillVFX.Motes(target,HeroColor,.6f,75);}
   finishingBoss.anim.rate=6;AnimateFoe(finishingBoss,"deathNormal","death");
   string impSfx=FinisherSkill!=null&&!string.IsNullOrEmpty(FinisherSkill.impactSfx)?FinisherSkill.impactSfx:"HeavyImpact";
   Chime(.85f,CombatAudio.Get(impSfx),1f,0f);
  }
  // All combat input and AI remain suspended until this presentation completes.
  if(finisherAge>=FinisherLength)FinishBossFinisher();
 }
 void FinisherCamera(){
  if(!finishingBoss?.go||!player)return;
  Vector3 hero=player.transform.position+Vector3.up*1.15f,boss=finishingBoss.go.transform.position+Vector3.up*1.3f;
  Vector3 direction=boss-hero;direction.y=0;direction=direction.sqrMagnitude>.1f?direction.normalized:Vector3.forward;
  Vector3 right=Vector3.Cross(Vector3.up,direction),focus,desired;
  float angle=Mathf.SmoothStep(0,1,Mathf.Clamp01((finisherAge-1.05f)/2));
  if(finisherAge<1.02f){focus=hero+Vector3.up*.08f;desired=hero+direction*2.9f+right*2.1f+Vector3.up*.6f;}
  else{focus=boss+Vector3.up*.1f;desired=boss-direction*(4.8f+angle*.8f)+right*(2.6f-angle*.9f)+Vector3.up*(1.3f+angle*.4f);}
  Vector3 offset=desired-focus;
  if(Physics.SphereCast(focus,.22f,offset.normalized,out var hit,offset.magnitude,1<<0,QueryTriggerInteraction.Ignore))desired=focus+offset.normalized*Mathf.Max(.02f,hit.distance-.03f);
  float enter=Mathf.SmoothStep(0,1,Mathf.Clamp01(finisherAge/.24f));
  view.transform.position=Vector3.Lerp(finisherCameraStart,desired,enter);
  var rotation=Quaternion.LookRotation(focus-view.transform.position);
  view.transform.rotation=Quaternion.Slerp(finisherRotationStart,rotation,enter);
  view.fieldOfView=Mathf.Lerp(finisherFov,finisherAge<1.02f?47:53,enter);
  // A single decaying impact jolt, not continuous random camera shake.
  float impactAge=finisherAge-1.02f;
  if(impactAge>=0&&impactAge<.23f)view.transform.position+=right*Mathf.Sin(impactAge*85)*.075f*(1-impactAge/.23f);
 }
 public void SkipFinisher(){if(IsFinishing&&finisherAge>.45f)FinishBossFinisher();}
 void FinishBossFinisher(){
  if(!IsFinishing)return;
  if(finishingBoss?.go)Destroy(finishingBoss.go);
  finishingBoss=null;Time.timeScale=1;if(view)view.fieldOfView=finisherFov;
  if(motion){motion.speed=finisherMotionSpeed;motion.Play("Idle_Loop");}
  CampaignProgress.RecordWave(LevelIndex,wave);CompleteChapter();
 }
 void CancelFinisher(){
  if(!IsFinishing&&finishingBoss==null)return;
  finishingBoss=null;Time.timeScale=1;if(view)view.fieldOfView=finisherFov;
  if(motion)motion.speed=finisherMotionSpeed;
 }
}
}
