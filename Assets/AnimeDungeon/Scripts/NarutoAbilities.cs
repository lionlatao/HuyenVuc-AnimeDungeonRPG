using UnityEngine;
namespace AnimeDungeon {
public class NarutoAbilities:IHeroAbility {
 public void Begin(SkillCast c){if(c.data.mechanic==SkillMechanic.Rasengan||c.data.mechanic==SkillMechanic.Rasenshuriken||c.data.mechanic==SkillMechanic.ChakraNova)c.effect=AbilityPresentation.Hold(c);}
 public void Tick(SkillCast c,float dt){
  var g=c.game;var d=c.data;
  if(d.mechanic==SkillMechanic.Rasengan){if(c.ActiveDeltaTime>0){if(!c.released){c.released=true;c.previous=c.Hand;}if(g.enabled&&c.runner!=null&&c.runner.LastMoveInput.sqrMagnitude>.04f)c.forward=Vector3.RotateTowards(c.forward,g.player.transform.forward,dt*4.2f,0f).normalized;g.CombatMove(c.forward*c.ActiveDeltaTime*11);int contacts=CombatHit.Sweep(g,c.previous,c.Hand,.85f,d.damage,d.knockback,d.stun,c.hit);c.previous=c.Hand;if(contacts>0){CombatHit.Area(g,c.Hand,1.85f,d.damage*.45f,3f,.2f,c.hit);g.CombatShake(.12f);g.CombatSound(!string.IsNullOrEmpty(d.impactSfx)?d.impactSfx:"Naruto_Rasengan_Impact",.68f);AbilityPresentation.Impact(g,d.mechanic,c.Hand,d.color,1.5f);AbilityPresentation.Release(c);}}return;}
  if(d.mechanic==SkillMechanic.ShadowClones){if(c.Release()){SkillVFX.Smoke(g.player.transform.position,new Color(.78f,.85f,.9f));PixelFX.PlayCloneSmoke(g.player.transform.position);for(int i=0;i<2;i++)ShadowClone.Summon(g,c.start+g.player.transform.right*(i==0?-1.35f:1.35f)+c.forward*.8f,d.damage/6f,8,i);}return;}
  if(d.mechanic==SkillMechanic.Rasenshuriken){if(c.Release()){AbilityPresentation.Release(c);CombatEnergy.Launch(g,c.Hand,c.Target(d.range),d,false);}return;}
  if(c.Release()){
   if(d.mechanic==SkillMechanic.ChakraNova){AbilityPresentation.Release(c);AbilityPresentation.Impact(g,d.mechanic,g.player.transform.position+Vector3.up,d.color,d.radius);CombatHit.Area(g,g.player.transform.position+Vector3.up,d.radius,d.damage,7,.6f);g.CombatSound(!string.IsNullOrEmpty(d.impactSfx)?d.impactSfx:"Naruto_Oodama_Impact",.75f);g.CombatShake(.25f);}
   else{g.Buffs.Activate(d.mechanic,d.duration);g.hp=Mathf.Min(g.maxHp,g.hp+d.heal);if(d.heal>0)g.CombatSound("Chakra_Heal",.44f);Color auraCol=d.mechanic==SkillMechanic.Sage?new Color(1,.8f,.4f):d.color;SkillVFX.Motes(g.player.transform.position,auraCol,.7f,40);PixelFX.SpawnFlipbook("fire-ring",g.player.transform.position+Vector3.up*.15f,auraCol,2.5f,.85f,ground:true);}
  }
 }
 public void End(SkillCast c,bool interrupted){}
}
public class ShadowClone:MonoBehaviour {
 public static readonly System.Collections.Generic.List<ShadowClone> All=new();
 public DungeonGame game;GameObject ownerActor;public float hp=45;float expires,damage,attackAt,impactAt,attackStarted=-1;int landedHits,slot;RigMotion motion;HeroCombatPose pose;CharacterController controller;DungeonGame.Foe victim;bool hit;Renderer[] renderers;
 public static void Summon(DungeonGame owner,Vector3 p,float damage,float life,int index=0){var go=new GameObject("Naruto / Kage Bunshin");go.transform.position=p;var clone=go.AddComponent<ShadowClone>();clone.game=owner;clone.ownerActor=owner.player;clone.damage=damage;clone.expires=Time.time+life;clone.slot=index;var model=Object.Instantiate(owner.heroes[0],go.transform);model.transform.localPosition=Vector3.zero;foreach(var r in model.GetComponentsInChildren<Renderer>(true))if(!r.gameObject.activeSelf)Object.Destroy(r.gameObject);AnimeStylizer.ApplyHero(model,0,1.1f);foreach(var t in model.GetComponentsInChildren<Transform>())t.gameObject.layer=9;clone.renderers=model.GetComponentsInChildren<Renderer>();clone.motion=model.AddComponent<RigMotion>();clone.pose=model.AddComponent<HeroCombatPose>();clone.pose.motion=clone.motion;clone.pose.game=owner;clone.controller=go.AddComponent<CharacterController>();clone.controller.height=1.75f;clone.controller.center=Vector3.up*.875f;clone.controller.radius=.25f;SkillVFX.Smoke(p+Vector3.up*.4f,owner.HeroColor);PixelFX.PlayCloneSmoke(p);All.Add(clone);}
 void Update(){if(!game||!game.CombatSession||game.player!=ownerActor||hp<=0||landedHits>=6||Time.time>expires){if(game&&game.CombatSession){SkillVFX.Smoke(transform.position+Vector3.up,game.HeroColor);PixelFX.PlayCloneSmoke(transform.position);game.CombatSound("Naruto_Clone_Poof",.40f,1.12f);}Destroy(gameObject);return;}if(!game.IsPlaying)return;
  float near=18;victim=null;foreach(var foe in game.foes){if(foe.dead||!foe.go)continue;float distance=Vector3.Distance(transform.position,foe.go.transform.position);if(distance<near){near=distance;victim=foe;}}
  if(victim==null){
   if(ownerActor){
    Vector3 follow=ownerActor.transform.position-ownerActor.transform.forward*1.15f+ownerActor.transform.right*(slot==0?-1.45f:1.45f);
    Vector3 toFollow=follow-transform.position;toFollow.y=0;
    if(toFollow.magnitude>.65f){transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(toFollow.normalized),Time.deltaTime*10);float spd=Mathf.Clamp(toFollow.magnitude*2.4f,1.8f,5.4f);controller.Move((toFollow.normalized*spd+Vector3.down*6)*Time.deltaTime);motion.Locomotion(spd,false);}
    else{transform.rotation=Quaternion.Slerp(transform.rotation,ownerActor.transform.rotation,Time.deltaTime*8);motion.Play("Idle_Loop");}
   }else motion.Play("Idle_Loop");
   return;
  }
  var delta=victim.go.transform.position-transform.position;delta.y=0;transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(delta.normalized),Time.deltaTime*11);
  if(attackStarted>=0){float elapsed=Time.time-attackStarted;motion.SetActionTime(elapsed);pose.SetActionTime(elapsed);if(elapsed>=.50f){attackStarted=-1;motion.ClearAction();pose.End();}}
  if(near>1.15f&&attackStarted<0){controller.Move((delta.normalized*6.8f+Vector3.down*6)*Time.deltaTime);motion.Locomotion(6.8f,true);}else if(near<=1.15f&&Time.time>attackAt){attackAt=Time.time+.52f;attackStarted=Time.time;CombatMotionProfile.Basic(motion,0,2,1.35f,out float preparation,out _,out _);impactAt=Time.time+preparation+.05f;hit=false;pose.BeginBasic(2,.42f);pose.SetActionTime(0);}else if(attackStarted<0)motion.Play("Idle_Loop");
  if(!hit&&Time.time>=impactAt&&Time.time<attackAt-.12f){hit=true;var hand=motion.Bone("hand_r").position;if(CombatHit.Sweep(game,hand-transform.forward*.42f,hand,.80f,damage,1.4f,.15f)>0){landedHits++;game.CombatSound("Impact",.32f,1.08f);}}
 }
 void LateUpdate(){if(renderers==null||!game||!game.view)return;Vector3 cam=game.view.transform.position;bool hide=Vector3.Distance(transform.position+Vector3.up*.9f,cam)<1.45f||Vector3.Distance(transform.position,cam)<1.25f;for(int i=0;i<renderers.Length;i++)if(renderers[i])renderers[i].enabled=!hide;}
 public void Hurt(float amount){hp-=amount;motion?.Play("Hit_Chest",2);}
 void OnDisable(){All.Remove(this);}
}
}
