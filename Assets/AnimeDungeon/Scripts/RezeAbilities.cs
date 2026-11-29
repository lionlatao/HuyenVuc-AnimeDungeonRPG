using UnityEngine;
namespace AnimeDungeon {
public class RezeAbilities:IHeroAbility {
 public void Begin(SkillCast c){if(c.data.mechanic==SkillMechanic.GrandExplosion||c.data.mechanic==SkillMechanic.Bomb)c.effect=AbilityPresentation.Hold(c);}
 public void Tick(SkillCast c,float dt){var g=c.game;var d=c.data;
  if(d.mechanic==SkillMechanic.Rocket){if(c.ActiveDeltaTime>0){if(c.Release()){c.effect=new GameObject("Reze / rocket exhaust");var wake=c.effect.AddComponent<RezeRocketExhaust>();wake.game=g;wake.actor=g.player;wake.color=d.color;c.previous=g.player.transform.position+Vector3.up;g.GrantInvulnerability(.35f);}if(g.enabled&&c.runner!=null&&c.runner.LastMoveInput.sqrMagnitude>.04f)c.forward=Vector3.RotateTowards(c.forward,g.player.transform.forward,dt*4.2f,0f).normalized;g.CombatMove(c.forward*c.ActiveDeltaTime*15);var p=g.player.transform.position+Vector3.up;int hits=CombatHit.Sweep(g,c.previous,p,1.05f,d.damage,6,.4f,c.hit);c.previous=p;if(hits>0){g.CombatSound(!string.IsNullOrEmpty(d.impactSfx)?d.impactSfx:"Reze_Rocket_Impact",.68f);AbilityPresentation.Impact(g,d.mechanic,p,d.color,2.4f);g.CombatShake(.15f);}}return;}
  if(d.mechanic==SkillMechanic.ChainBomb){float stepGap=Mathf.Min(.2f,d.active/Mathf.Max(1,d.hits));while(c.age>=d.windup+c.emitted*stepGap&&c.emitted<d.hits){int step=c.emitted;var center=c.start+c.forward*(2+step*2)+Vector3.up*.6f;c.emitted++;c.soundPlayed=true;g.CombatSound(!string.IsNullOrEmpty(d.castSfx)?d.castSfx:"Reze_Chain_Step",.60f,1f+step*.08f);AbilityPresentation.Impact(g,d.mechanic,center,d.color,d.radius);CombatHit.Area(g,center,d.radius,d.damage,3,.3f);g.CombatShake(.1f);}return;}
  if(d.mechanic==SkillMechanic.BombRain){float stepGap=Mathf.Min(.18f,d.active/Mathf.Max(1,d.hits));while(c.age>=d.windup+c.emitted*stepGap&&c.emitted<d.hits){int i=c.emitted++;c.soundPlayed=true;g.CombatSound(!string.IsNullOrEmpty(d.castSfx)?d.castSfx:"Reze_Mortar_Volley",.48f,.96f+i*.04f);var target=c.Target(d.range)+new Vector3((i%3-1)*2.2f,0,(i/3)*2);CombatEnergy.Launch(g,target+Vector3.up*8,target,d,false,d.radius,d.damage);}return;}
  if(!c.Release())return;
  AbilityPresentation.Release(c);
  if(d.mechanic==SkillMechanic.Bomb){CombatEnergy.Launch(g,c.Hand,c.Target(d.range),d,true);}
  else if(d.mechanic==SkillMechanic.GrandExplosion){AbilityPresentation.Impact(g,d.mechanic,g.player.transform.position+Vector3.up,d.color,5);CombatHit.Area(g,g.player.transform.position+Vector3.up,d.radius,d.damage,9,.8f);g.CombatShake(.28f);}
  else if(d.mechanic==SkillMechanic.BombForm){g.Buffs.Activate(d.mechanic,d.duration);g.hp=Mathf.Min(g.maxHp,g.hp+(d.heal>0?d.heal:35f));g.GrantInvulnerability(.6f);CombatHit.Area(g,g.player.transform.position+Vector3.up,3.2f,d.damage>0?d.damage:65f,4f,.3f);SkillVFX.Smoke(g.player.transform.position+Vector3.up,d.color);PixelFX.SpawnFlipbook("dark-explosion",g.player.transform.position+Vector3.up*.9f,new Color(1f,.35f,.15f),2.4f,.75f);}
  else{g.hp=Mathf.Min(g.maxHp,g.hp+d.heal);g.GrantInvulnerability(1.0f);CombatHit.Area(g,g.player.transform.position+Vector3.up,2.8f,d.damage>0?d.damage:55f,4f,.35f);SkillVFX.Heal(g.player.transform.position,d.color);PixelFX.SpawnFlipbook("spell-charge",g.player.transform.position+Vector3.up*.9f,new Color(1f,.25f,.4f),2.0f,.75f);}
 }
 public void End(SkillCast c,bool interrupted){}
}
public class RezeRocketExhaust:MonoBehaviour {
 public DungeonGame game;public GameObject actor;public Color color;Transform[] jetRoots;float age,nextSmoke;
 void Start(){
  jetRoots=new Transform[2];
  for(int i=0;i<2;i++){
   var root=new GameObject("Foot thruster "+i).transform;
   root.SetParent(transform,false);
   PixelFX.AttachFlipbook("jetpack",root,Vector3.zero,Color.white,1.35f,true,1.2f);
   jetRoots[i]=root;
  }
 }
 void LateUpdate(){
  if(!game||!actor||game.player!=actor||!game.CombatSession){Destroy(gameObject);return;}
  if(!game.IsPlaying||game.SkillRuntime&&game.SkillRuntime.Frozen)return;
  age+=Time.deltaTime;
  transform.position=actor.transform.position;
  for(int i=0;i<2;i++)if(jetRoots[i]){
   var foot=game.motion.Bone(i==0?"foot_l":"foot_r").position;
   jetRoots[i].position=foot-actor.transform.forward*.18f+Vector3.up*.12f;
   jetRoots[i].rotation=Quaternion.LookRotation(-actor.transform.forward);
  }
  if(age>nextSmoke){nextSmoke=age+.11f;var exhaust=actor.transform.position-actor.transform.forward*.45f+Vector3.up*.4f;SkillVFX.Sparks(exhaust,new Color(1,.45f,.1f),8,2.5f);}
 }
}
}
