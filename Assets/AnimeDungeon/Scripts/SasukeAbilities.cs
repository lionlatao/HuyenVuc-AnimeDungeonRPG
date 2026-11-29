using UnityEngine;
namespace AnimeDungeon {
public class SasukeAbilities:IHeroAbility {
 public void Begin(SkillCast c){
  if(c.data.mechanic==SkillMechanic.Chidori||c.data.mechanic==SkillMechanic.IndraArrow||c.data.mechanic==SkillMechanic.Fireball||c.data.mechanic==SkillMechanic.Nagashi||c.data.mechanic==SkillMechanic.Kirin||c.data.mechanic==SkillMechanic.Amaterasu)c.effect=AbilityPresentation.Hold(c);
 }
 public void Tick(SkillCast c,float dt){var g=c.game;var d=c.data;
  if(d.mechanic==SkillMechanic.Chidori){if(c.ActiveDeltaTime>0){if(!c.released){c.released=true;c.previous=c.Hand;}if(g.enabled&&c.runner!=null&&c.runner.LastMoveInput.sqrMagnitude>.04f)c.forward=Vector3.RotateTowards(c.forward,g.player.transform.forward,dt*4.5f,0f).normalized;g.CombatMove(c.forward*c.ActiveDeltaTime*15);int contacts=CombatHit.Sweep(g,c.previous,c.Hand,.72f,d.damage,d.knockback,d.stun,c.hit);c.previous=c.Hand;if(contacts>0){g.CombatSound(!string.IsNullOrEmpty(d.impactSfx)?d.impactSfx:"Sasuke_Chidori_Pierce",.68f);AbilityPresentation.Impact(g,d.mechanic,c.Hand,d.color,1.6f);g.CombatShake(.12f);AbilityPresentation.Release(c);}}return;}
  if(!c.Release())return;
  AbilityPresentation.Release(c);
  if(d.mechanic==SkillMechanic.Nagashi){AbilityPresentation.Impact(g,d.mechanic,g.player.transform.position+Vector3.up,d.color,d.radius);int shocked=0;foreach(var foe in g.foes.ToArray()){if(foe.dead||!foe.go||Vector3.Distance(foe.go.transform.position,g.player.transform.position)>d.range||Physics.Linecast(g.player.transform.position+Vector3.up,CombatHit.Center(foe),1<<0))continue;SkillVFX.Lightning(g.player.transform.position+Vector3.up,CombatHit.Center(foe),AbilityPresentation.Tint(d.mechanic,d.color));g.ApplyCombatHit(foe,d.damage,1,d.stun);shocked++;}if(shocked>0)g.CombatSound(!string.IsNullOrEmpty(d.impactSfx)?d.impactSfx:"Lightning_Impact",.52f);}
  else if(d.mechanic==SkillMechanic.Kirin){var target=c.Target(d.range);var tint=AbilityPresentation.Tint(d.mechanic,d.color);SkillVFX.Lightning(target+Vector3.up*12,target,tint);for(int i=0;i<3;i++){Vector3 fork=new Vector3((i-1)*1.4f,5+i*.8f,.6f);SkillVFX.Lightning(target+fork,target,tint);}AbilityPresentation.Impact(g,d.mechanic,target,tint,3);CombatHit.Area(g,target,d.radius,d.damage,4,.6f);g.CombatSound(!string.IsNullOrEmpty(d.impactSfx)?d.impactSfx:"Sasuke_Kirin_Strike",.78f);g.CombatShake(.22f);}
  else if(d.mechanic==SkillMechanic.Fireball){CombatEnergy.Launch(g,AbilityPresentation.Mouth(g)+c.forward*.18f,c.Target(d.range),d,false);}
  else if(d.mechanic==SkillMechanic.IndraArrow){CombatEnergy.Launch(g,g.motion.Bone("hand_l").position+c.forward*.35f,c.Target(d.range),d);}
  else if(d.mechanic==SkillMechanic.Amaterasu){var foe=g.FindCombatTarget(d.range);if(foe!=null){AbilityPresentation.Impact(g,d.mechanic,CombatHit.Center(foe),d.color,2f);var burn=foe.go.AddComponent<CombatBurn>();burn.game=g;burn.foe=foe;burn.damage=d.damage/5;burn.remaining=5;burn.tint=new Color(.16f,.055f,.24f);}}
  else if(d.mechanic==SkillMechanic.Susanoo){g.Buffs.Activate(d.mechanic,d.duration);g.hp=Mathf.Min(g.maxHp,g.hp+(d.heal>0?d.heal:30f));g.CombatSound("Lightning_Heal",.42f);}
  else if(d.mechanic==SkillMechanic.ShadowStep){Vector3 before=g.player.transform.position;g.CombatMove(c.forward*5);g.hp=Mathf.Min(g.maxHp,g.hp+(d.heal>0?d.heal:25f));g.energy=Mathf.Min(100,g.energy+15);int hitCount=CombatHit.Sweep(g,before+Vector3.up,g.player.transform.position+Vector3.up,1.25f,d.damage>0?d.damage:52f,2f,.45f);if(hitCount>0)g.CombatSound(!string.IsNullOrEmpty(d.impactSfx)?d.impactSfx:"Lightning_Impact",.52f);Color arcCol=AbilityPresentation.Tint(SkillMechanic.Chidori,d.color);SkillVFX.Lightning(before+Vector3.up,g.player.transform.position+Vector3.up,arcCol);PixelFX.SpawnFlipbook("chain-lightning",before+Vector3.up*.9f,arcCol,2.0f,.4f);PixelFX.SpawnFlipbook("chain-lightning",g.player.transform.position+Vector3.up*.9f,arcCol,2.0f,.4f);g.GrantInvulnerability(1.2f);}
 }
 public void End(SkillCast c,bool interrupted){}
}
public class CombatBurn:MonoBehaviour {
 public DungeonGame game;public DungeonGame.Foe foe;public float damage;public int remaining;public Color tint;float next;
 void Update(){if(!game||!game.CombatSession||foe.dead){Destroy(this);return;}if(!game.IsPlaying||Time.time<next)return;next=Time.time+.75f;game.ApplyCombatHit(foe,damage,0,0);foreach(var other in game.foes.ToArray())if(other!=foe&&!other.dead&&other.go&&Vector3.Distance(other.go.transform.position,transform.position)<=2.2f)game.ApplyCombatHit(other,damage*.5f,0,0);SkillVFX.Smoke(transform.position+Vector3.up,tint);PixelFX.SpawnFlipbook("burning",transform.position+Vector3.up*.6f,new Color(.55f,.2f,.95f),1.5f,.75f);game.CombatSound("Sasuke_Amaterasu_Burn",.36f,.95f+(5-remaining)*.04f);if(--remaining<=0)Destroy(this);}
}
}
