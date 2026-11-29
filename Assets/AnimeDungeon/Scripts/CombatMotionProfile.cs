using UnityEngine;
namespace AnimeDungeon {
// Contact frames come from the supplied clip curves, then are remapped onto the
// gameplay windup. Tuning presentation does not change cooldowns, costs or IDs.
public static class CombatMotionProfile {
 public static float Contact(string clip)=>clip=="Sword_Regular_A"?.52f:clip=="Sword_Regular_B"?.45f:clip=="Sword_Regular_C"?.10f:clip=="OverhandThrow"?.28f:clip=="Melee_Hook"?.55f:clip=="Punch_Cross"?.25f:.3f;
 public static void Basic(RigMotion motion,int hero,int step,float rate,out float preparation,out float active,out float recovery){
  preparation=(step==3?.22f:step==2?.18f:.16f)/rate;active=(step==3?.18f:.16f)/rate;recovery=.54f/rate-preparation-active;
  string clip=hero==1?(step==1?"Sword_Regular_A":step==2?"Sword_Regular_B":"Sword_Regular_C"):(step==3?"Melee_Hook":step==2?"Punch_Cross":"Punch_Jab");
  motion.PlayAction(clip,preparation,active,recovery,Contact(clip),hero==1&&step==3?.24f:1,true);
 }
 public static void Skill(RigMotion motion,HeroSkill data){
  switch(data.mechanic){
   case SkillMechanic.Rasengan:motion.PlayPhasedAction("Spell_Simple_Enter","Sprint_Loop","Spell_Simple_Exit",data.windup,data.active,data.recovery);break;
   case SkillMechanic.Chidori:motion.PlayPhasedAction("Sword_Idle","Sprint_Loop","Sword_Regular_B_Rec",data.windup,data.active,data.recovery);break;
   case SkillMechanic.Rocket:motion.PlayPhasedAction("Idle_Loop","Sprint_Loop","Idle_Loop",data.windup,data.active,data.recovery);break;
   case SkillMechanic.ShadowStep:motion.PlayAction("Sword_Dash",data.windup,data.active,data.recovery,.2f,.7f);break;
   case SkillMechanic.Rasenshuriken:
   case SkillMechanic.Bomb:motion.PlayAction("OverhandThrow",data.windup,data.active,data.recovery,.28f);break;
   case SkillMechanic.IndraArrow:motion.PlayPhasedAction("Spell_Simple_Enter","Spell_Simple_Idle_Loop","Spell_Simple_Exit",data.windup,data.active,data.recovery);break;
   case SkillMechanic.BombRain:motion.PlayPhasedAction("Spell_Simple_Enter","Spell_Simple_Idle_Loop","Spell_Simple_Exit",data.windup,data.active,data.recovery);break;
   default:motion.PlayPhasedAction("Spell_Simple_Enter","Spell_Simple_Shoot","Spell_Simple_Exit",data.windup,data.active,data.recovery);break;
  }
 }
}
}
