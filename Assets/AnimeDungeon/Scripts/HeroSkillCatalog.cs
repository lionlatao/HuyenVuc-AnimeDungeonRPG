using System;
using UnityEngine;
namespace AnimeDungeon {
[Serializable] public class HeroSkill {
 public int id; public string key,title,description,animation; public Sprite icon;
 public float mp,cooldown,damage,range,heal; public Color color;
 public SkillMechanic mechanic;
 public float windup=.28f,active=.22f,recovery=.3f,interruptUntil=.25f,cancelAfter=.45f;
 public float knockback=2,stun=.18f,duration,projectileSpeed=22,radius=2.4f;
 public int hits=1,unlockChapter;public bool ultimate;
 public string windupSfx,castSfx,impactSfx;
}
public enum SkillMechanic { Rasengan,ShadowClones,Rasenshuriken,Kurama,Sage,ChakraNova,Chidori,Nagashi,Kirin,ShadowStep,Fireball,Amaterasu,Susanoo,IndraArrow,Bomb,Rocket,ChainBomb,BloodRecovery,BombRain,BombForm,GrandExplosion }
[Serializable] public class HeroSkillSet {public string hero;public Color accent;public HeroSkill[] skills;}
public class HeroSkillCatalog:ScriptableObject {
 public HeroSkillSet[] heroes;
 static HeroSkillCatalog cached;
 public static HeroSkillCatalog Current=>cached?cached:cached=Resources.Load<HeroSkillCatalog>("UI/HeroSkills");
 public static (string windup,string cast,string impact) DefaultAudioFor(SkillMechanic m){
  switch(m){
   case SkillMechanic.Rasengan:return("Naruto_Rasengan_Charge","Naruto_Rasengan_Rush","Naruto_Rasengan_Impact");
   case SkillMechanic.ShadowClones:return("Ninja_HandSeal","Naruto_Clone_Poof","Impact");
   case SkillMechanic.Rasenshuriken:return("Naruto_Rasenshuriken_Spin","Naruto_Rasenshuriken_Throw","Naruto_Rasenshuriken_Detonate");
   case SkillMechanic.Kurama:return("Ninja_HandSeal","Naruto_Kurama_Roar","Chakra_Heal");
   case SkillMechanic.Sage:return("Naruto_Sage_Gather","Naruto_Sage_Awaken","Chakra_Heal");
   case SkillMechanic.ChakraNova:return("Naruto_Oodama_Charge","Naruto_Oodama_Release","Naruto_Oodama_Impact");
   case SkillMechanic.Chidori:return("Sasuke_Chidori_Chirp","Sasuke_Chidori_Dash","Sasuke_Chidori_Pierce");
   case SkillMechanic.Nagashi:return("Ninja_HandSeal","Sasuke_Nagashi_Burst","Lightning_Impact");
   case SkillMechanic.Kirin:return("Sasuke_Kirin_Rumble","Sasuke_Kirin_Call","Sasuke_Kirin_Strike");
   case SkillMechanic.ShadowStep:return("","Sasuke_ShadowStep","Lightning_Impact");
   case SkillMechanic.Fireball:return("Sasuke_Katon_Inhale","Katon_Fireball","Sasuke_Katon_Impact");
   case SkillMechanic.Amaterasu:return("Sasuke_Sharingan_Eye","Sasuke_Amaterasu_Ignite","Sasuke_Amaterasu_Burn");
   case SkillMechanic.Susanoo:return("Sasuke_Sharingan_Eye","Sasuke_Susanoo_Manifest","Sasuke_Susanoo_Slash");
   case SkillMechanic.IndraArrow:return("Sasuke_Indra_BowDraw","Sasuke_Indra_Release","Sasuke_Indra_Impact");
   case SkillMechanic.Bomb:return("Reze_PinFlick","Reze_Bomb_Throw","Reze_Bomb_Explode");
   case SkillMechanic.Rocket:return("Reze_PinFlick","Reze_Rocket_Boost","Reze_Rocket_Impact");
   case SkillMechanic.GrandExplosion:return("Reze_Nuclear_Charge","Reze_GrandExplosion","Reze_GrandExplosion");
   case SkillMechanic.BloodRecovery:return("Reze_Blood_Focus","Reze_Blood_Burst","Crimson_Heal");
   case SkillMechanic.BombRain:return("Reze_PinFlick","Reze_Mortar_Volley","Reze_Bomb_Explode");
   case SkillMechanic.BombForm:return("Reze_NeckPin_Pull","Reze_BombDevil_Transform","Reze_Bomb_Explode");
   case SkillMechanic.ChainBomb:return("Reze_PinFlick","Reze_Chain_Step","Reze_Bomb_Explode");
   default:return("","Chakra_Burst","HeavyImpact");
  }
 }
 public static void ApplySkillAudioAndStatDefaults(HeroSkill skill){
  if(skill==null)return;
  var def=DefaultAudioFor(skill.mechanic);
  if(string.IsNullOrEmpty(skill.windupSfx))skill.windupSfx=def.windup;
  if(string.IsNullOrEmpty(skill.castSfx)||skill.castSfx.EndsWith("_Burst")||skill.castSfx.EndsWith("_Ultimate"))skill.castSfx=def.cast;
  if(string.IsNullOrEmpty(skill.impactSfx)||skill.impactSfx=="HeavyImpact")skill.impactSfx=def.impact;
  if(skill.mechanic==SkillMechanic.ShadowStep){if(skill.damage<=0)skill.damage=52;if(skill.heal<=0)skill.heal=25;}
  else if(skill.mechanic==SkillMechanic.Susanoo){if(skill.heal<=0)skill.heal=30;}
  else if(skill.mechanic==SkillMechanic.BloodRecovery){if(skill.damage<=0)skill.damage=55;}
  else if(skill.mechanic==SkillMechanic.BombForm){if(skill.damage<=0)skill.damage=65;if(skill.heal<=0)skill.heal=35;}
  OptimizeSkillTimeline(skill);
 }
 public static void OptimizeSkillTimeline(HeroSkill s){
  switch(s.mechanic){
   case SkillMechanic.Rasengan:SetTimeline(s,.24f,.36f,.16f,28f);break;
   case SkillMechanic.ShadowClones:SetTimeline(s,.28f,.12f,.16f,28f);break;
   case SkillMechanic.Rasenshuriken:SetTimeline(s,.40f,.16f,.22f,33f);break;
   case SkillMechanic.Kurama:SetTimeline(s,.25f,.10f,.16f,28f);break;
   case SkillMechanic.Sage:SetTimeline(s,.30f,.10f,.18f,28f);break;
   case SkillMechanic.ChakraNova:SetTimeline(s,.52f,.22f,.24f,28f);break;
   case SkillMechanic.Chidori:SetTimeline(s,.25f,.34f,.16f,28f);break;
   case SkillMechanic.Nagashi:SetTimeline(s,.24f,.16f,.16f,28f);break;
   case SkillMechanic.Kirin:SetTimeline(s,.42f,.16f,.22f,28f);break;
   case SkillMechanic.ShadowStep:SetTimeline(s,.08f,.12f,.14f,28f);break;
   case SkillMechanic.Fireball:SetTimeline(s,.32f,.16f,.18f,31f);break;
   case SkillMechanic.Amaterasu:SetTimeline(s,.30f,.12f,.16f,28f);break;
   case SkillMechanic.Susanoo:SetTimeline(s,.32f,.14f,.20f,28f);break;
   case SkillMechanic.IndraArrow:SetTimeline(s,.54f,.16f,.24f,36f);break;
   case SkillMechanic.Bomb:SetTimeline(s,.24f,.14f,.16f,28f);break;
   case SkillMechanic.Rocket:SetTimeline(s,.18f,.36f,.16f,28f);break;
   case SkillMechanic.GrandExplosion:SetTimeline(s,.50f,.22f,.24f,28f);break;
   case SkillMechanic.BloodRecovery:SetTimeline(s,.20f,.12f,.16f,28f);break;
   case SkillMechanic.BombRain:SetTimeline(s,.28f,.72f,.18f,30f);break;
   case SkillMechanic.BombForm:SetTimeline(s,.36f,.14f,.18f,28f);break;
   case SkillMechanic.ChainBomb:SetTimeline(s,.22f,.52f,.16f,28f);break;
  }
 }
 static void SetTimeline(HeroSkill s,float windup,float active,float recovery,float projSpeed){
  s.windup=windup;s.active=active;s.recovery=recovery;
  s.interruptUntil=windup*.75f;
  s.cancelAfter=windup+active*.80f;
  s.projectileSpeed=projSpeed;
 }
 public HeroSkillSet ForHero(int index){
  var set=heroes[Mathf.Clamp(index,0,heroes.Length-1)];
  foreach(var skill in set.skills){
   if(!skill.icon)skill.icon=SkillIconFactory.Get(skill.mechanic,set.accent);
   ApplySkillAudioAndStatDefaults(skill);
  }
  return set;
 }
}
}
