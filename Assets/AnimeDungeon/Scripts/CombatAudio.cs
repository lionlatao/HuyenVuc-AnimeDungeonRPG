using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimeDungeon {
// Multi-layer 44.1 kHz anime combat & skill synthesizer.
// Runtime loads pre-baked WAV assets from Resources/CombatAudio/ when present,
// falling back seamlessly to deterministic synthesis.
public static class CombatAudio {
 public const int Rate=44100;
 static readonly Dictionary<string,AudioClip> cache=new();

 public static string SkillKey(int hero,int skill)=>(hero==1?"Lightning":hero==2?"Crimson":"Chakra")+"_"+new[]{"Bolt","Burst","Ultimate","Heal"}[skill];
 public static AudioClip Skill(int hero,int skill)=>Get(SkillKey(hero,skill));

 public static AudioClip Get(string name){
  if(string.IsNullOrEmpty(name))return null;
  if(cache.TryGetValue(name,out var clip)&&clip)return clip;
  clip=Resources.Load<AudioClip>("CombatAudio/"+name);
  if(!clip)clip=Generate(name);
  cache[name]=clip;
  return clip;
 }

 public static IEnumerable<string> Names(){
  foreach(int hero in new[]{0,1,2})for(int skill=0;skill<4;skill++)yield return SkillKey(hero,skill);
  foreach(var n in new[]{
   // Core combat, movement & world
   "Swing1","Swing2","Swing3","SwordSwing1","SwordSwing2","SwordSwing3",
   "Combo3_Wind","Combo3_Lightning","Combo3_Blast",
   "Impact","HeavyImpact","Lightning_Impact","Hurt","Dash","Jump","Select","Footstep","HeroSwap",
   "CerberusFire","PerfectDodge","HealFlask","SealActivate","ChestOpen","BossEnrage","Ultimate_CutIn",
   // Shared ninja seal
   "Ninja_HandSeal",
   // Naruto (6 skills)
   "Naruto_Rasengan_Charge","Naruto_Rasengan_Rush","Naruto_Rasengan_Impact",
   "Naruto_Clone_Poof",
   "Naruto_Rasenshuriken_Spin","Naruto_Rasenshuriken_Throw","Naruto_Rasenshuriken_Detonate",
   "Naruto_Kurama_Roar",
   "Naruto_Sage_Gather","Naruto_Sage_Awaken",
   "Naruto_Oodama_Charge","Naruto_Oodama_Release","Naruto_Oodama_Impact",
   // Sasuke (8 skills)
   "Sasuke_Chidori_Chirp","Sasuke_Chidori_Dash","Sasuke_Chidori_Pierce",
   "Sasuke_Nagashi_Burst",
   "Sasuke_Kirin_Rumble","Sasuke_Kirin_Call","Sasuke_Kirin_Strike",
   "Sasuke_ShadowStep",
   "Sasuke_Katon_Inhale","Katon_Fireball","Sasuke_Katon_Impact",
   "Sasuke_Sharingan_Eye","Sasuke_Amaterasu_Ignite","Sasuke_Amaterasu_Burn",
   "Sasuke_Susanoo_Manifest","Sasuke_Susanoo_Slash",
   "Sasuke_Indra_BowDraw","Sasuke_Indra_Release","Sasuke_Indra_Impact",
   // Reze (7 skills)
   "Reze_PinFlick","Reze_Bomb_Throw","Reze_Bomb_Explode",
   "Reze_Rocket_Boost","Reze_Rocket_Impact",
   "Reze_Nuclear_Charge","Reze_GrandExplosion",
   "Reze_Blood_Focus","Reze_Blood_Burst",
   "Reze_Mortar_Volley",
   "Reze_NeckPin_Pull","Reze_BombDevil_Transform",
   "Reze_Chain_Step"
  })yield return n;
 }

 // 2-pole Chamberlin State-Variable Filter for resonant wind, fire, jet &whoosh synthesis
 struct Svf {
  float low,band;
  public float Step(float input,float cutoffHz,float q,out float bp,out float hp){
   float f=2f*Mathf.Sin(Mathf.PI*Mathf.Clamp(cutoffHz,30f,Rate*.42f)/Rate);
   float damp=Mathf.Clamp(1f/Mathf.Max(.5f,q),.06f,1.8f);
   low+=f*band;
   hp=input-low-damp*band;
   band+=f*hp;
   low=Mathf.Clamp(low,-4f,4f);
   band=Mathf.Clamp(band,-4f,4f);
   bp=band;
   return low;
  }
 }

 static float DurationFor(string key){
  switch(key){
   case "Footstep":return .085f;
   case "Select":return .18f;
   case "Reze_PinFlick":return .22f;
   case "Jump":return .24f;
   case "Ninja_HandSeal":return .30f;
   case "Swing1":case "SwordSwing1":return .25f;
   case "Swing2":case "SwordSwing2":return .28f;
   case "Swing3":case "SwordSwing3":return .34f;
   case "Impact":return .24f;
   case "HeavyImpact":case "Lightning_Impact":return .36f;
   case "Combo3_Wind":case "Combo3_Lightning":case "Combo3_Blast":return .48f;
   case "Dash":case "Sasuke_ShadowStep":case "Reze_Bomb_Throw":return .32f;
   case "HeroSwap":case "Naruto_Clone_Poof":case "Sasuke_Amaterasu_Burn":return .40f;
   case "Hurt":return .34f;
   case "PerfectDodge":case "Sasuke_Susanoo_Slash":case "Reze_Mortar_Volley":return .52f;
   case "Reze_Chain_Step":return .50f;
   case "Naruto_Rasengan_Charge":return .45f;
   case "Naruto_Rasengan_Rush":case "Sasuke_Chidori_Dash":return .46f;
   case "Sasuke_Chidori_Chirp":return .55f;
   case "Reze_NeckPin_Pull":return .62f;
   case "Sasuke_Sharingan_Eye":case "Sasuke_Katon_Inhale":case "Naruto_Sage_Gather":case "Reze_Blood_Focus":return .56f;
   case "Ultimate_CutIn":return .72f;
   case "Reze_Rocket_Boost":return .68f;
   case "Naruto_Rasengan_Impact":case "Sasuke_Chidori_Pierce":case "Reze_Rocket_Impact":case "Reze_Bomb_Explode":return .72f;
   case "Sasuke_Nagashi_Burst":case "Sasuke_Amaterasu_Ignite":case "Reze_Blood_Burst":return .78f;
   case "Sasuke_Katon_Impact":case "ChestOpen":case "SealActivate":return .85f;
   case "HealFlask":case "Chakra_Heal":case "Lightning_Heal":case "Crimson_Heal":case "Naruto_Sage_Awaken":return .95f;
   case "Naruto_Rasenshuriken_Spin":case "Sasuke_Kirin_Rumble":return .72f;
   case "Naruto_Rasenshuriken_Throw":case "Sasuke_Indra_Release":case "Sasuke_Kirin_Call":case "Naruto_Oodama_Release":return .54f;
   case "Naruto_Oodama_Charge":case "Reze_Nuclear_Charge":return .88f;
   case "Sasuke_Indra_BowDraw":return .92f;
   case "Naruto_Kurama_Roar":case "Sasuke_Susanoo_Manifest":case "Reze_BombDevil_Transform":return 1.05f;
   case "Katon_Fireball":return .92f;
   case "BossEnrage":return 1.45f;
   case "CerberusFire":return 1.55f;
   case "Naruto_Rasenshuriken_Detonate":case "Naruto_Oodama_Impact":case "Sasuke_Kirin_Strike":case "Sasuke_Indra_Impact":return 1.42f;
   case "Reze_GrandExplosion":return 1.62f;
   default:
    if(key.EndsWith("Ultimate"))return 1.35f;
    if(key.EndsWith("Burst"))return .72f;
    return .58f;
  }
 }

 public static AudioClip Generate(string key){
  float seconds=DurationFor(key);
  int length=Mathf.CeilToInt(seconds*Rate);
  var samples=new float[length];
  int seed=17;foreach(char c in key)seed=seed*31+c;
  var rng=new System.Random(seed);
  Svf f1=default,f2=default;
  float ph1=0f,ph2=0f,ph3=0f,lastN=0f,crackleHold=0f;

  for(int i=0;i<length;i++){
   float t=i/(float)Rate,u=t/seconds;
   float n=(float)rng.NextDouble()*2f-1f;
   float diff=n-lastN;lastN=n;
   if(i%18==0)crackleHold=(float)rng.NextDouble();
   float attack=Mathf.SmoothStep(0f,1f,Mathf.Min(1f,t/.006f));
   float tailFade=Mathf.Min(1f,(seconds-t)/.022f);
   float s=0f;

   switch(key){
    // --- MOVEMENT & UI ---
    case "Footstep":{
     float env=Mathf.Exp(-t*38f)*attack;
     float low=f1.Step(n,240f,1.2f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(135f,58f,u)/Rate;
     s=(low*.65f+bp*.35f+Mathf.Sin(ph1)*.38f)*env;
     break;
    }
    case "Jump":{
     float env=Mathf.Sin(Mathf.PI*u)*Mathf.Exp(-u*1.8f)*attack;
     f1.Step(n,Mathf.Lerp(320f,1450f,u*u),2.2f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(165f,390f,u)/Rate;
     s=(bp*.75f+Mathf.Sin(ph1)*.26f)*env;
     break;
    }
    case "Dash":{
     float env=Mathf.Pow(Mathf.Sin(Mathf.PI*u),.75f)*Mathf.Exp(-u*2.1f)*attack;
     f1.Step(n,Mathf.Lerp(2100f,340f,u),2.6f,out float bp,out float hp);
     ph1+=2f*Mathf.PI*Mathf.Lerp(260f,95f,u)/Rate;
     s=(bp*.85f+hp*.14f+Mathf.Sin(ph1)*.22f)*env;
     break;
    }
    case "Select":{
     float env=Mathf.Exp(-t*18f)*attack;
     s=(Mathf.Sin(2f*Mathf.PI*660f*t)*.28f+Mathf.Sin(2f*Mathf.PI*990f*t)*.16f+Mathf.Sin(2f*Mathf.PI*1320f*t)*.08f)*env;
     break;
    }
    case "HeroSwap":{
     float env=Mathf.Exp(-u*3.8f)*attack;
     f1.Step(n,Mathf.Lerp(2800f,620f,u),3.0f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(440f,1046.5f,Mathf.SmoothStep(0f,1f,u*1.4f))/Rate;
     s=(Mathf.Sin(ph1)*.26f+Mathf.Sin(2f*Mathf.PI*659.25f*t)*.16f+Mathf.Sin(2f*Mathf.PI*1318.5f*t)*Mathf.Exp(-t*22f)*.18f+bp*.42f)*env;
     break;
    }
    case "PerfectDodge":{
     float env=Mathf.Exp(-u*3.2f)*attack;
     ph1+=2f*Mathf.PI*Mathf.Lerp(1950f,480f,Mathf.Pow(u,.65f))/Rate;
     float chime=Mathf.Sin(2f*Mathf.PI*1046.5f*t)*.24f+Mathf.Sin(2f*Mathf.PI*1567.98f*t)*.20f+Mathf.Sin(2f*Mathf.PI*2093f*t)*Mathf.Exp(-t*14f)*.16f;
     f1.Step(n,2600f,3.5f,out float bp,out _);
     s=(chime+Mathf.Sin(ph1)*.20f+bp*.18f)*env;
     break;
    }
    case "Ultimate_CutIn":{
     float shing=Mathf.Exp(-t*11f)*(Mathf.Sin(2f*Mathf.PI*2637f*t)*.22f+Mathf.Sin(2f*Mathf.PI*3951f*t)*.15f+Mathf.Sin(2f*Mathf.PI*5587f*t)*.10f);
     ph1+=2f*Mathf.PI*Mathf.Lerp(145f,52f,u)/Rate;
     ph2+=2f*Mathf.PI*Mathf.Lerp(293.66f,587.33f,Mathf.SmoothStep(0f,1f,u*1.3f))/Rate;
     f1.Step(n,Mathf.Lerp(3600f,750f,u),2.8f,out float bp,out _);
     float env=Mathf.Exp(-u*2.4f)*attack;
     s=(shing+Mathf.Sin(ph1)*.42f+Mathf.Sin(ph2)*.20f+bp*.28f)*env;
     break;
    }

    // --- MELEE SWINGS, SWORD SLASHES & COMBO FINISHERS ---
    case "Swing1":case "Swing2":case "Swing3":{
     int step=key=="Swing1"?1:key=="Swing2"?2:3;
     float hi=step==1?1550f:step==2?1950f:2450f,lo=step==1?290f:step==2?230f:165f;
     float env=Mathf.Pow(Mathf.Sin(Mathf.PI*u),1.25f)*Mathf.Exp(-u*(step==3?1.6f:2.3f))*attack;
     f1.Step(n,Mathf.Lerp(hi,lo,Mathf.Pow(u,.75f)),2.4f+step*.35f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(step==3?210f:170f,68f,u)/Rate;
     s=(bp*.88f+Mathf.Sin(ph1)*(step==3?.34f:.22f))*env;
     break;
    }
    case "SwordSwing1":case "SwordSwing2":case "SwordSwing3":{
     int step=key=="SwordSwing1"?1:key=="SwordSwing2"?2:3;
     float hi=step==1?3200f:step==2?3800f:4400f,lo=step==1?480f:step==2?390f:280f;
     float env=Mathf.Pow(Mathf.Sin(Mathf.PI*u),1.15f)*Mathf.Exp(-u*2.1f)*attack;
     f1.Step(n,Mathf.Lerp(hi,lo,Mathf.Pow(u,.7f)),3.4f,out float bp,out float hp);
     float ringFreq=step==1?2960f:step==2?3322f:3729f;
     float metal=(Mathf.Sin(2f*Mathf.PI*ringFreq*t)+.55f*Mathf.Sin(2f*Mathf.PI*ringFreq*1.47f*t)+.3f*Mathf.Sin(2f*Mathf.PI*ringFreq*2.13f*t))*Mathf.Exp(-t*22f);
     s=(bp*.78f+hp*.18f+metal*.22f)*env;
     break;
    }
    case "Combo3_Wind":{
     float env=Mathf.Exp(-u*3.2f)*attack;
     f1.Step(n,Mathf.Lerp(2600f,420f,u)+Mathf.Sin(t*42f)*260f,4.2f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(175f,48f,u)/Rate;
     s=(bp*.82f+Mathf.Sin(ph1)*.46f)*env;
     break;
    }
    case "Combo3_Lightning":{
     float env=Mathf.Exp(-u*3.6f)*attack;
     float zap=crackleHold>.68f?diff*.9f:0f;
     f1.Step(n,Mathf.Lerp(4200f,780f,u),3.6f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(920f,110f,Mathf.Pow(u,.55f))/Rate;
     s=(bp*.55f+zap*.55f+Mathf.Sin(ph1)*.44f)*env;
     break;
    }
    case "Combo3_Blast":{
     float env=Mathf.Exp(-u*4.2f)*attack;
     float low=f1.Step(n,Mathf.Lerp(1600f,180f,u),1.5f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(155f,34f,Mathf.Pow(u,.6f))/Rate;
     s=(float)Math.Tanh((Mathf.Sin(ph1)*.85f+low*.65f+bp*.5f)*1.6f)*env;
     break;
    }

    // --- IMPACTS, HURT & WORLD EVENTS ---
    case "Impact":case "HeavyImpact":case "Hurt":{
     bool heavy=key=="HeavyImpact",hurt=key=="Hurt";
     float env=Mathf.Exp(-u*(heavy?4.4f:hurt?5.0f:6.2f))*attack;
     float low=f1.Step(n,Mathf.Lerp(heavy?1800f:2400f,220f,u),1.6f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(heavy?135f:hurt?210f:185f,heavy?32f:46f,Mathf.Pow(u,.55f))/Rate;
     float snap=Mathf.Exp(-t*95f)*diff*.55f;
     s=(float)Math.Tanh((Mathf.Sin(ph1)*(heavy?.82f:.62f)+low*.48f+bp*.42f+snap)*1.4f)*env;
     break;
    }
    case "Lightning_Impact":{
     float env=Mathf.Exp(-u*4.8f)*attack;
     float arc=(crackleHold>.62f?diff:0f)*Mathf.Exp(-u*2.8f);
     f1.Step(n,Mathf.Lerp(4800f,650f,u),3.2f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(420f,52f,Mathf.Pow(u,.5f))/Rate;
     s=(Mathf.Sin(ph1)*.58f+bp*.52f+arc*.68f)*env;
     break;
    }
    case "ChestOpen":case "SealActivate":{
     float n1=key=="SealActivate"?440f:523.25f;
     float arp=u<.28f?n1:u<.56f?n1*1.25f:n1*1.5f;
     float env=Mathf.Sin(Mathf.PI*Mathf.Min(1f,u*1.15f))*Mathf.Exp(-u*1.5f)*attack;
     f1.Step(n,1800f+u*1400f,3.8f,out float bp,out _);
     s=(Mathf.Sin(2f*Mathf.PI*arp*t)*.28f+Mathf.Sin(2f*Mathf.PI*arp*2f*t)*.14f+Mathf.Sin(2f*Mathf.PI*n1*3f*t)*Mathf.Exp(-t*6f)*.08f+bp*.10f)*env;
     break;
    }
    case "HealFlask":case "Chakra_Heal":case "Lightning_Heal":case "Crimson_Heal":{
     float root=key=="Lightning_Heal"?440f:key=="Crimson_Heal"?349.23f:392f;
     float env=Mathf.Sin(Mathf.PI*u)*Mathf.Exp(-u*1.45f)*attack;
     f1.Step(n,Mathf.Lerp(900f,2800f,u),4.0f,out float bp,out _);
     float chord=Mathf.Sin(2f*Mathf.PI*root*t)*.24f+Mathf.Sin(2f*Mathf.PI*root*1.25f*t)*.18f+Mathf.Sin(2f*Mathf.PI*root*1.5f*t)*.15f+Mathf.Sin(2f*Mathf.PI*root*2f*Mathf.SmoothStep(.8f,1f,u)*t)*.10f;
     s=(chord+bp*.12f)*env;
     break;
    }
    case "BossEnrage":{
     float env=Mathf.Sin(Mathf.PI*u)*attack;
     ph1+=2f*Mathf.PI*(Mathf.Lerp(118f,44f,u)+Mathf.Sin(t*34f)*14f)/Rate;
     ph2+=2f*Mathf.PI*Mathf.Lerp(177f,65f,u)/Rate;
     f1.Step(n,Mathf.Lerp(1400f,340f,u),2.4f,out float bp,out _);
     s=(float)Math.Tanh((Mathf.Sin(ph1)*.62f+Mathf.Sin(ph2)*.34f+bp*.58f)*1.5f)*env;
     break;
    }
    case "CerberusFire":{
     float env=Mathf.Sin(Mathf.PI*u)*(.82f+.18f*Mathf.Sin(t*29f))*attack;
     float low=f1.Step(n,Mathf.Lerp(1100f,480f,u)+Mathf.Sin(t*19f)*180f,1.8f,out float bp,out _);
     s=(low*.55f+bp*.65f+Mathf.Sin(2f*Mathf.PI*52f*t)*.18f)*env;
     break;
    }

    // --- SHARED NINJA HAND SEAL ---
    case "Ninja_HandSeal":{
     float tap1=t>=.005f?Mathf.Exp(-(t-.005f)*75f):0f;
     float tap2=t>=.125f?Mathf.Exp(-(t-.125f)*70f):0f;
     f1.Step(n,1850f,3.2f,out float wood1,out _);
     f2.Step(n,2450f,3.6f,out float wood2,out _);
     float clack=tap1*(wood1*.9f+Mathf.Sin(2f*Mathf.PI*620f*t)*.45f)+tap2*(wood2*.95f+Mathf.Sin(2f*Mathf.PI*780f*t)*.45f);
     float chime=t>=.125f?Mathf.Exp(-(t-.125f)*12f)*Mathf.Sin(2f*Mathf.PI*1174.66f*t)*.16f:0f;
     s=clack+chime;
     break;
    }

    // --- NARUTO (6 SKILLS) ---
    case "Naruto_Rasengan_Charge":{
     float rise=Mathf.SmoothStep(0f,1f,u);
     float swirl=Mathf.Sin(t*(24f+rise*34f));
     f1.Step(n,480f+rise*1550f+swirl*260f,4.5f,out float bp,out _);
     ph1+=2f*Mathf.PI*(185f+rise*340f)/Rate;
     ph2+=2f*Mathf.PI*(188f+rise*347f)/Rate;
     float env=Mathf.Sin(Mathf.PI*Mathf.Min(1f,u*1.12f))*attack;
     s=(bp*.68f+(Mathf.Sin(ph1)+Mathf.Sin(ph2))*.22f*(.7f+.3f*swirl))*env;
     break;
    }
    case "Naruto_Rasengan_Rush":{
     float swirl=Mathf.Sin(t*48f);
     f1.Step(n,Mathf.Lerp(1900f,720f,u)+swirl*320f,4.2f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(420f,195f,u)/Rate;
     float env=Mathf.Pow(Mathf.Sin(Mathf.PI*u),.7f)*attack;
     s=(bp*.78f+Mathf.Sin(ph1)*.32f)*env;
     break;
    }
    case "Naruto_Rasengan_Impact":{
     // High-RPM spiral drill burst (0..0.18s) -> massive wind vortex release
     float drill=Mathf.Exp(-t*12f)*Mathf.Sin(2f*Mathf.PI*(640f*t+14f*Mathf.Sin(t*58f)))*.38f;
     f1.Step(n,Mathf.Lerp(2900f,360f,u)+Mathf.Sin(t*44f)*280f,3.4f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(165f,36f,Mathf.Pow(u,.52f))/Rate;
     float env=Mathf.Exp(-u*3.4f)*attack;
     s=(float)Math.Tanh((drill+bp*.72f+Mathf.Sin(ph1)*.75f)*1.45f)*env;
     break;
    }
    case "Naruto_Clone_Poof":{
     float popEnv=Mathf.Exp(-t*28f)*attack;
     ph1+=2f*Mathf.PI*Mathf.Lerp(230f,62f,Mathf.Min(1f,t/.12f))/Rate;
     float puffEnv=Mathf.Sin(Mathf.PI*u)*Mathf.Exp(-u*2.4f);
     f1.Step(n,Mathf.Lerp(1350f,380f,u),2.1f,out float bp,out _);
     s=Mathf.Sin(ph1)*.68f*popEnv+bp*.62f*puffEnv;
     break;
    }
    case "Naruto_Rasenshuriken_Spin":{
     // Iconic high-RPM 4-blade wind shuriken shriek
     float bladeMod=.62f+.38f*Mathf.Sin(t*(36f+u*28f)*2f*Mathf.PI*.25f);
     float freq=Mathf.Lerp(980f,2350f,Mathf.SmoothStep(0f,1f,u));
     ph1+=2f*Mathf.PI*freq/Rate;
     ph2+=2f*Mathf.PI*(freq*1.502f)/Rate;
     f1.Step(n,freq*1.35f,5.2f,out float bp,out _);
     float env=Mathf.Sin(Mathf.PI*Mathf.Min(1f,u*1.1f))*attack;
     s=((Mathf.Sin(ph1)*.26f+Mathf.Sin(ph2)*.16f)+bp*.65f)*bladeMod*env;
     break;
    }
    case "Naruto_Rasenshuriken_Throw":{
     float bladeMod=.65f+.35f*Mathf.Sin(t*52f);
     f1.Step(n,Mathf.Lerp(3400f,820f,u),4.4f,out float bp,out float hp);
     ph1+=2f*Mathf.PI*Mathf.Lerp(2200f,680f,u)/Rate;
     float env=Mathf.Exp(-u*2.8f)*attack;
     s=(bp*.72f+hp*.20f+Mathf.Sin(ph1)*.28f)*bladeMod*env;
     break;
    }
    case "Naruto_Rasenshuriken_Detonate":{
     // Cellular wind-blade storm: sharp initial boom + screaming razor vortex + deep sub wave
     float blade=Mathf.Sin(t*68f);
     f1.Step(n,Mathf.Lerp(3800f,480f,u)+blade*420f,4.0f,out float bp,out float hp);
     ph1+=2f*Mathf.PI*Mathf.Lerp(150f,30f,Mathf.Pow(u,.48f))/Rate;
     ph2+=2f*Mathf.PI*Mathf.Lerp(1850f,420f,u)/Rate;
     float env=Mathf.Exp(-u*2.3f)*attack;
     s=(float)Math.Tanh((Mathf.Sin(ph1)*.78f+bp*.70f+hp*.22f*(.5f+.5f*blade)+Mathf.Sin(ph2)*.18f*Mathf.Exp(-u*4f))*1.4f)*env;
     break;
    }
    case "Naruto_Kurama_Roar":{
     // Nine-Tails fiery chakra roar + warm healing resonance
     float env=Mathf.Sin(Mathf.PI*Mathf.Min(1f,u*1.15f))*Mathf.Exp(-u*1.2f)*attack;
     float fm=Mathf.Sin(2f*Mathf.PI*46f*t)*1.8f;
     ph1+=2f*Mathf.PI*Mathf.Lerp(128f,64f,u)/Rate;
     f1.Step(n,Mathf.Lerp(1500f,520f,u)+Mathf.Sin(t*28f)*160f,2.6f,out float roarNoise,out _);
     float aura=Mathf.Sin(2f*Mathf.PI*440f*t)*.14f+Mathf.Sin(2f*Mathf.PI*659.25f*t)*.11f;
     s=(float)Math.Tanh((Mathf.Sin(ph1+fm)*.52f+roarNoise*.55f+aura)*1.35f)*env;
     break;
    }
    case "Naruto_Sage_Gather":{
     float env=Mathf.Sin(Mathf.PI*u)*attack;
     float bell=Mathf.Sin(2f*Mathf.PI*587.33f*t)*.26f+Mathf.Sin(2f*Mathf.PI*880f*t)*.18f+Mathf.Sin(2f*Mathf.PI*1760f*t)*Mathf.Exp(-t*9f)*.14f;
     f1.Step(n,Mathf.Lerp(600f,1900f,u),4.8f,out float bp,out _);
     s=(bell+bp*.16f)*env;
     break;
    }
    case "Naruto_Sage_Awaken":{
     float env=Mathf.Exp(-u*2.0f)*attack;
     // Japanese Yo-scale pentatonic harmonic (D5 - E5 - A5 - B5 - D6)
     float chord=Mathf.Sin(2f*Mathf.PI*587.33f*t)*.24f+Mathf.Sin(2f*Mathf.PI*659.25f*t)*.16f+Mathf.Sin(2f*Mathf.PI*880f*t)*.20f+Mathf.Sin(2f*Mathf.PI*987.77f*t)*.14f+Mathf.Sin(2f*Mathf.PI*1174.66f*t)*Mathf.Exp(-t*4.5f)*.18f;
     f1.Step(n,2200f,4.2f,out float bp,out _);
     s=(chord+bp*.14f+Mathf.Sin(2f*Mathf.PI*146.83f*t)*.18f)*env;
     break;
    }
    case "Naruto_Oodama_Charge":{
     float rise=u*u;
     f1.Step(n,Mathf.Lerp(260f,1850f,rise)+Mathf.Sin(t*36f)*240f,4.6f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(75f,290f,rise)/Rate;
     float env=Mathf.Sin(Mathf.PI*Mathf.Min(1f,u*1.08f))*attack;
     s=(bp*.70f+Mathf.Sin(ph1)*.45f)*env;
     break;
    }
    case "Naruto_Oodama_Release":{
     f1.Step(n,Mathf.Lerp(2400f,420f,u),3.5f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(280f,65f,u)/Rate;
     s=(bp*.72f+Mathf.Sin(ph1)*.48f)*Mathf.Exp(-u*3.2f)*attack;
     break;
    }
    case "Naruto_Oodama_Impact":{
     float low=f1.Step(n,Mathf.Lerp(2600f,240f,u),2.2f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(130f,26f,Mathf.Pow(u,.45f))/Rate;
     float swirl=Mathf.Sin(t*38f)*bp*.45f;
     float env=Mathf.Exp(-u*2.4f)*attack;
     s=(float)Math.Tanh((Mathf.Sin(ph1)*.88f+low*.55f+bp*.55f+swirl)*1.55f)*env;
     break;
    }

    // --- SASUKE (8 SKILLS) ---
    case "Sasuke_Chidori_Chirp":{
     // Signature "One Thousand Birds" high-frequency electric chirps + arc crackle
     float birdSlice=(t*19f)%1f;
     float birdGate=Mathf.Pow(Mathf.Sin(Mathf.PI*birdSlice),2.2f);
     float birdFreq=Mathf.Lerp(2350f,4650f,Mathf.Repeat(seed*.013f+Mathf.Floor(t*19f)*.37f,1f))*(1f-.32f*birdSlice);
     ph1+=2f*Mathf.PI*birdFreq/Rate;
     float bird2Slice=((t+.027f)*23f)%1f;
     ph2+=2f*Mathf.PI*Mathf.Lerp(4900f,2700f,bird2Slice)/Rate;
     float arcs=crackleHold>.66f?diff*.75f:0f;
     f1.Step(n,3400f,4.2f,out float bp,out _);
     float env=Mathf.Sin(Mathf.PI*Mathf.Min(1f,u*1.12f))*attack;
     s=(Mathf.Sin(ph1)*birdGate*.34f+Mathf.Sin(ph2)*Mathf.Pow(Mathf.Sin(Mathf.PI*bird2Slice),3f)*.22f+arcs*.55f+bp*.28f+Mathf.Sin(2f*Mathf.PI*135f*t)*.14f)*env;
     break;
    }
    case "Sasuke_Chidori_Dash":{
     float chirpGate=Mathf.Pow(Mathf.Max(0f,Mathf.Sin(t*135f)),4f);
     ph1+=2f*Mathf.PI*(3100f+850f*Mathf.Sin(t*64f))/Rate;
     f1.Step(n,Mathf.Lerp(4200f,900f,u),3.4f,out float bp,out float hp);
     float env=Mathf.Exp(-u*2.4f)*attack;
     s=(Mathf.Sin(ph1)*chirpGate*.30f+bp*.68f+hp*.28f+(crackleHold>.65f?diff*.45f:0f))*env;
     break;
    }
    case "Sasuke_Chidori_Pierce":{
     float snap=Mathf.Exp(-t*65f)*(diff*.9f+Mathf.Sin(2f*Mathf.PI*3400f*t)*.4f);
     float chirpTail=Mathf.Exp(-t*8f)*Mathf.Pow(Mathf.Max(0f,Mathf.Sin(t*120f)),6f)*Mathf.Sin(2f*Mathf.PI*3250f*t)*.28f;
     f1.Step(n,Mathf.Lerp(4600f,520f,u),3.0f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(260f,42f,Mathf.Pow(u,.48f))/Rate;
     float env=Mathf.Exp(-u*3.5f)*attack;
     s=(float)Math.Tanh((snap+chirpTail+bp*.62f+Mathf.Sin(ph1)*.72f)*1.45f)*env;
     break;
    }
    case "Sasuke_Nagashi_Burst":{
     float pulse=.55f+.45f*Mathf.Sin(t*78f);
     float arcs=crackleHold>.58f?diff*.85f:0f;
     f1.Step(n,Mathf.Lerp(4500f,850f,u),3.8f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(320f,68f,u)/Rate;
     float env=Mathf.Exp(-u*2.8f)*attack;
     s=(bp*.62f*pulse+arcs*.65f+Mathf.Sin(ph1)*.45f)*env;
     break;
    }
    case "Sasuke_Kirin_Rumble":{
     float low=f1.Step(n,Mathf.Lerp(180f,620f,u),2.2f,out float bp,out _);
     ph1+=2f*Mathf.PI*(58f+24f*Mathf.Sin(t*13f))/Rate;
     float arc=crackleHold>.74f?diff*.5f:0f;
     float env=Mathf.Sin(Mathf.PI*Mathf.Min(1f,u*1.1f))*attack;
     s=(low*.65f+bp*.38f+Mathf.Sin(ph1)*.46f+arc)*env;
     break;
    }
    case "Sasuke_Kirin_Call":{
     ph1+=2f*Mathf.PI*Mathf.Lerp(1800f,380f,u)/Rate;
     f1.Step(n,3200f,3.6f,out float bp,out _);
     s=(Mathf.Sin(ph1)*.38f+bp*.55f+(crackleHold>.62f?diff*.6f:0f))*Mathf.Exp(-u*3.0f)*attack;
     break;
    }
    case "Sasuke_Kirin_Strike":{
     // Instant sky-splitting thunderclap + dragon roar resonance + rolling sub-thunder
     float crack=Mathf.Exp(-t*48f)*(diff*1.2f+Mathf.Sin(2f*Mathf.PI*2850f*t)*.45f);
     float low=f1.Step(n,Mathf.Lerp(5200f,220f,Mathf.Pow(u,.55f)),2.1f,out float bp,out float hp);
     ph1+=2f*Mathf.PI*Mathf.Lerp(165f,27f,Mathf.Pow(u,.42f))/Rate;
     float rumbleMod=.72f+.28f*Mathf.Sin(t*23f);
     float env=Mathf.Exp(-u*2.1f)*attack;
     s=(float)Math.Tanh((crack+Mathf.Sin(ph1)*.86f+low*.55f*rumbleMod+bp*.62f+(crackleHold>.68f?hp*.45f:0f))*1.6f)*env;
     break;
    }
    case "Sasuke_ShadowStep":{
     float env=Mathf.Exp(-u*4.2f)*attack;
     f1.Step(n,Mathf.Lerp(4600f,580f,u),3.8f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(1450f,220f,Mathf.Pow(u,.55f))/Rate;
     s=(bp*.68f+Mathf.Sin(ph1)*.34f+(crackleHold>.64f?diff*.5f:0f))*env;
     break;
    }
    case "Sasuke_Katon_Inhale":{
     float tap=t<.14f?Mathf.Exp(-t*55f)*Mathf.Sin(2f*Mathf.PI*690f*t)*.45f:0f;
     float breath=t>=.10f?Mathf.Sin(Mathf.PI*Mathf.Clamp01((t-.10f)/(seconds-.10f))):0f;
     f1.Step(n,Mathf.Lerp(520f,1950f,u),3.4f,out float bp,out _);
     s=tap+bp*.65f*breath;
     break;
    }
    case "Katon_Fireball":{
     float roarEnv=Mathf.Pow(Mathf.Sin(Mathf.PI*Mathf.Min(1f,u*1.08f)),.65f)*Mathf.Exp(-u*1.1f)*attack;
     float low=f1.Step(n,Mathf.Lerp(1900f,460f,u)+Mathf.Sin(t*31f)*180f,1.9f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(145f,54f,u)/Rate;
     s=(float)Math.Tanh((low*.58f+bp*.74f+Mathf.Sin(ph1)*.42f)*1.35f)*roarEnv;
     break;
    }
    case "Sasuke_Katon_Impact":{
     float low=f1.Step(n,Mathf.Lerp(2400f,280f,u),1.7f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(148f,34f,Mathf.Pow(u,.52f))/Rate;
     float env=Mathf.Exp(-u*3.1f)*attack;
     s=(float)Math.Tanh((Mathf.Sin(ph1)*.76f+low*.58f+bp*.65f)*1.45f)*env;
     break;
    }
    case "Sasuke_Sharingan_Eye":{
     // Iconic Mangekyo Sharingan downward-bending crystalline FM resonance
     float bend=Mathf.Lerp(1980f,1240f,Mathf.SmoothStep(0f,1f,Mathf.Min(1f,u*1.5f)));
     float mod=Mathf.Sin(2f*Mathf.PI*(bend*2.41f)*t)*Mathf.Exp(-t*7f)*1.65f;
     ph1+=2f*Mathf.PI*bend/Rate;
     ph2+=2f*Mathf.PI*(bend*.502f)/Rate;
     ph3+=2f*Mathf.PI*Mathf.Lerp(98f,41f,u)/Rate;
     float env=Mathf.Exp(-u*2.6f)*attack;
     s=(Mathf.Sin(ph1+mod)*.34f+Mathf.Sin(ph2+mod*.5f)*.22f+Mathf.Sin(ph3)*.30f)*env;
     break;
    }
    case "Sasuke_Amaterasu_Ignite":{
     // Reverse vacuum swell (0..0.16s) -> dark violet-black flame eruption
     float swell=t<.16f?Mathf.Pow(t/.16f,2f):Mathf.Exp(-(t-.16f)*3.8f);
     float low=f1.Step(n,t<.16f?Mathf.Lerp(400f,2600f,t/.16f):Mathf.Lerp(2200f,380f,u),2.6f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(112f,42f,u)/Rate;
     float crackle=crackleHold>.70f?diff*.48f:0f;
     s=(bp*.68f+low*.38f+Mathf.Sin(ph1)*.42f+crackle)*swell*attack;
     break;
    }
    case "Sasuke_Amaterasu_Burn":{
     float env=Mathf.Sin(Mathf.PI*u)*Mathf.Exp(-u*1.8f)*attack;
     f1.Step(n,Mathf.Lerp(1650f,620f,u),2.8f,out float bp,out _);
     float crackle=crackleHold>.72f?diff*.42f:0f;
     s=(bp*.55f+crackle+Mathf.Sin(2f*Mathf.PI*78f*t)*.16f)*env;
     break;
    }
    case "Sasuke_Susanoo_Manifest":{
     // Deep spectral armor chord + bone/crystal lock resonance
     float env=Mathf.Sin(Mathf.PI*Mathf.Min(1f,u*1.2f))*Mathf.Exp(-u*1.3f)*attack;
     float chord=Mathf.Sin(2f*Mathf.PI*110f*t)*.36f+Mathf.Sin(2f*Mathf.PI*164.81f*t)*.26f+Mathf.Sin(2f*Mathf.PI*220f*t)*.20f+Mathf.Sin(2f*Mathf.PI*311.13f*t)*.16f;
     f1.Step(n,Mathf.Lerp(1800f,480f,u),3.2f,out float bp,out _);
     s=(float)Math.Tanh((chord+bp*.38f)*1.3f)*env;
     break;
    }
    case "Sasuke_Susanoo_Slash":{
     float env=Mathf.Exp(-u*3.6f)*attack;
     f1.Step(n,Mathf.Lerp(2800f,320f,u),3.0f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(240f,58f,u)/Rate;
     float edge=Mathf.Sin(2f*Mathf.PI*1480f*t)*Mathf.Exp(-t*18f)*.22f;
     s=(bp*.72f+Mathf.Sin(ph1)*.44f+edge)*env;
     break;
    }
    case "Sasuke_Indra_BowDraw":{
     // Electric bowstring tension rising over 0.9s + crackling lightning arcs
     float rise=Mathf.SmoothStep(0f,1f,u);
     ph1+=2f*Mathf.PI*Mathf.Lerp(196f,784f,rise)/Rate;
     ph2+=2f*Mathf.PI*Mathf.Lerp(294f,1176f,rise)/Rate;
     f1.Step(n,Mathf.Lerp(900f,3800f,rise),4.2f,out float bp,out _);
     float arcs=crackleHold>.67f?diff*.55f:0f;
     float env=Mathf.Sin(Mathf.PI*Mathf.Min(1f,u*1.08f))*attack;
     s=(Mathf.Sin(ph1)*.26f+Mathf.Sin(ph2)*.18f+bp*.35f+arcs)*env;
     break;
    }
    case "Sasuke_Indra_Release":{
     float twang=Mathf.Exp(-t*18f)*Mathf.Sin(2f*Mathf.PI*Mathf.Lerp(920f,210f,u)*t)*.45f;
     f1.Step(n,Mathf.Lerp(4800f,720f,u),3.5f,out float bp,out float hp);
     s=(twang+bp*.65f+hp*.28f)*Mathf.Exp(-u*2.8f)*attack;
     break;
    }
    case "Sasuke_Indra_Impact":{
     float crack=Mathf.Exp(-t*50f)*diff*1.1f;
     float low=f1.Step(n,Mathf.Lerp(4800f,200f,Mathf.Pow(u,.5f)),2.0f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(175f,25f,Mathf.Pow(u,.42f))/Rate;
     float env=Mathf.Exp(-u*2.0f)*attack;
     s=(float)Math.Tanh((crack+Mathf.Sin(ph1)*.90f+low*.58f+bp*.62f+(crackleHold>.66f?diff*.48f:0f))*1.65f)*env;
     break;
    }

    // --- REZE (7 SKILLS) ---
    case "Reze_PinFlick":{
     // Crisp metallic grenade pin ring: click + high steel partials
     float click=Mathf.Exp(-t*120f)*diff*.85f;
     float ring=Mathf.Exp(-t*20f)*(Mathf.Sin(2f*Mathf.PI*3951f*t)*.32f+Mathf.Sin(2f*Mathf.PI*6170f*t)*.22f+Mathf.Sin(2f*Mathf.PI*8372f*t)*.14f);
     s=(click+ring)*attack;
     break;
    }
    case "Reze_NeckPin_Pull":{
     // Iconic collar-pin pull: metallic grip click (0.02s) -> steel slide (0.06..0.24s) -> bright ring + heartbeat thump
     float click=t>=.01f?Mathf.Exp(-(t-.01f)*110f)*diff*.85f:0f;
     float slide=(t>=.05f&&t<.26f)?Mathf.Sin(Mathf.PI*(t-.05f)/.21f):0f;
     f1.Step(n,Mathf.Lerp(2600f,5800f,Mathf.Clamp01((t-.05f)/.21f)),5.5f,out float scrape,out _);
     float ringEnv=t>=.22f?Mathf.Exp(-(t-.22f)*9.5f):0f;
     float ring=(Mathf.Sin(2f*Mathf.PI*4186f*t)*.30f+Mathf.Sin(2f*Mathf.PI*6540f*t)*.20f+Mathf.Sin(2f*Mathf.PI*9120f*t)*.11f)*ringEnv;
     float pulse=t>=.22f?Mathf.Exp(-(t-.22f)*14f)*Mathf.Sin(2f*Mathf.PI*Mathf.Lerp(115f,42f,(t-.22f)/.4f)*t)*.42f:0f;
     s=(click+scrape*slide*.48f+ring+pulse)*attack;
     break;
    }
    case "Reze_Bomb_Throw":{
     float flick=Mathf.Exp(-t*32f)*Mathf.Sin(2f*Mathf.PI*4435f*t)*.22f;
     f1.Step(n,Mathf.Lerp(2200f,380f,u),2.6f,out float bp,out _);
     s=(flick+bp*.78f)*Mathf.Exp(-u*2.4f)*attack;
     break;
    }
    case "Reze_Bomb_Explode":case "Reze_Rocket_Impact":case "Reze_Chain_Step":{
     bool chain=key=="Reze_Chain_Step";
     float env=Mathf.Exp(-u*(chain?4.4f:3.4f))*attack;
     float snap=Mathf.Exp(-t*85f)*diff*.95f;
     float low=f1.Step(n,Mathf.Lerp(3200f,190f,Mathf.Pow(u,.5f)),1.6f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(chain?170f:152f,30f,Mathf.Pow(u,.48f))/Rate;
     float debris=crackleHold>.72f?diff*.32f*Mathf.Exp(-u*2.5f):0f;
     s=(float)Math.Tanh((snap+Mathf.Sin(ph1)*.88f+low*.62f+bp*.56f+debris)*1.6f)*env;
     break;
    }
    case "Reze_Rocket_Boost":{
     // Explosive foot thruster ignition + screaming jetpack turbine
     float pop=Mathf.Exp(-t*35f)*Mathf.Sin(2f*Mathf.PI*Mathf.Lerp(160f,48f,Mathf.Min(1f,t/.12f))*t)*.65f;
     float jetEnv=Mathf.Sin(Mathf.PI*Mathf.Min(1f,u*1.12f))*Mathf.Exp(-u*1.2f);
     f1.Step(n,Mathf.Lerp(850f,2450f,Mathf.Min(1f,u*1.6f)),2.8f,out float jetNoise,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(620f,1420f,Mathf.SmoothStep(0f,1f,u))/Rate;
     s=(pop+(jetNoise*.72f+Mathf.Sin(ph1)*.22f)*jetEnv)*attack;
     break;
    }
    case "Reze_Nuclear_Charge":{
     // High-tension thermobaric core whine + accelerating warning pulses
     float rise=u*u;
     ph1+=2f*Mathf.PI*Mathf.Lerp(150f,1680f,rise)/Rate;
     ph2+=2f*Mathf.PI*Mathf.Lerp(75f,420f,rise)/Rate;
     float pulse=.65f+.35f*Mathf.Sin(t*(14f+rise*48f));
     f1.Step(n,Mathf.Lerp(400f,3200f,rise),4.2f,out float bp,out _);
     // Brief pre-detonation vacuum dip in the final 60ms
     float dip=u>.92f?Mathf.Lerp(1f,.25f,(u-.92f)/.08f):1f;
     s=(Mathf.Sin(ph1)*.30f+Mathf.Sin(ph2)*.24f+bp*.42f)*pulse*dip*attack;
     break;
    }
    case "Reze_GrandExplosion":{
     // Two-stage nuclear blast: blinding initial shockwave + colossal sub-bass shock & rumble tail
     float snap=Mathf.Exp(-t*55f)*diff*1.25f;
     float wave2=t>=.11f?Mathf.Exp(-(t-.11f)*2.6f)*.55f:0f;
     float low=f1.Step(n,Mathf.Lerp(3800f,145f,Mathf.Pow(u,.45f)),1.5f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(145f,23f,Mathf.Pow(u,.38f))/Rate;
     float env=Mathf.Exp(-u*1.85f)*attack;
     s=(float)Math.Tanh((snap+Mathf.Sin(ph1)*(.92f+wave2)+low*(.68f+wave2)+bp*.60f)*1.75f)*env;
     break;
    }
    case "Reze_Blood_Focus":{
     float env=Mathf.Sin(Mathf.PI*u)*attack;
     ph1+=2f*Mathf.PI*Mathf.Lerp(280f,560f,u)/Rate;
     f1.Step(n,1200f,3.5f,out float bp,out _);
     s=(Mathf.Sin(ph1)*.28f+bp*.25f)*env;
     break;
    }
    case "Reze_Blood_Burst":{
     float blastEnv=Mathf.Exp(-t*12f)*attack;
     ph1+=2f*Mathf.PI*Mathf.Lerp(155f,44f,Mathf.Min(1f,t/.25f))/Rate;
     float healEnv=Mathf.Sin(Mathf.PI*u)*Mathf.Exp(-u*1.5f)*attack;
     float chord=Mathf.Sin(2f*Mathf.PI*392f*t)*.22f+Mathf.Sin(2f*Mathf.PI*493.88f*t)*.17f+Mathf.Sin(2f*Mathf.PI*587.33f*t)*.15f+Mathf.Sin(2f*Mathf.PI*783.99f*t)*.11f;
     f1.Step(n,Mathf.Lerp(1800f,520f,u),2.6f,out float bp,out _);
     s=Mathf.Sin(ph1)*.52f*blastEnv+(chord+bp*.22f)*healEnv;
     break;
    }
    case "Reze_Mortar_Volley":{
     // Mortar tube thump + falling bomb whistle
     float thump=Mathf.Exp(-t*32f)*Mathf.Sin(2f*Mathf.PI*Mathf.Lerp(185f,58f,Mathf.Min(1f,t/.12f))*t)*.58f;
     float whistleEnv=t>=.05f?Mathf.Sin(Mathf.PI*Mathf.Clamp01((t-.05f)/(seconds-.05f)))*.34f:0f;
     ph1+=2f*Mathf.PI*Mathf.Lerp(1480f,540f,u)/Rate;
     f1.Step(n,1100f,3.0f,out float bp,out _);
     s=(thump+Mathf.Sin(ph1)*whistleEnv+bp*.22f*Mathf.Exp(-u*3f))*attack;
     break;
    }
    case "Reze_BombDevil_Transform":{
     // Devil hybrid detonation + metallic harmonic roar
     float snap=Mathf.Exp(-t*60f)*diff*1.0f;
     float low=f1.Step(n,Mathf.Lerp(3200f,260f,u),1.8f,out float bp,out _);
     ph1+=2f*Mathf.PI*Mathf.Lerp(150f,32f,Mathf.Pow(u,.46f))/Rate;
     float devilRing=Mathf.Exp(-u*2.4f)*(Mathf.Sin(2f*Mathf.PI*293.66f*t)*.22f+Mathf.Sin(2f*Mathf.PI*440f*t)*.16f+Mathf.Sin(2f*Mathf.PI*622.25f*t)*.14f);
     s=(float)Math.Tanh((snap+Mathf.Sin(ph1)*.82f+low*.55f+bp*.52f+devilRing)*1.5f)*Mathf.Exp(-u*2.2f)*attack;
     break;
    }

    // --- LEGACY SKILL KEYS (kept distinct & upgraded for backward compatibility) ---
    default:{
     bool lightning=key.StartsWith("Lightning"),crimson=key.StartsWith("Crimson"),ultimate=key.EndsWith("Ultimate");
     if(lightning){
      float env=Mathf.Exp(-u*(ultimate?2.2f:3.2f))*attack;
      f1.Step(n,Mathf.Lerp(4500f,650f,u),3.4f,out float bp,out _);
      ph1+=2f*Mathf.PI*Mathf.Lerp(ultimate?220f:540f,ultimate?32f:85f,Mathf.Pow(u,.5f))/Rate;
      s=(bp*.58f+(crackleHold>.63f?diff*.65f:0f)+Mathf.Sin(ph1)*.48f)*env;
     }else if(crimson){
      float env=Mathf.Exp(-u*(ultimate?2.0f:3.4f))*attack;
      float low=f1.Step(n,Mathf.Lerp(2800f,200f,u),1.6f,out float bp,out _);
      ph1+=2f*Mathf.PI*Mathf.Lerp(ultimate?145f:160f,28f,Mathf.Pow(u,.46f))/Rate;
      s=(float)Math.Tanh((Mathf.Sin(ph1)*.82f+low*.55f+bp*.52f)*1.5f)*env;
     }else{
      // Chakra wind vortex (never routed into Crimson!)
      float swirl=Mathf.Sin(t*(ultimate?46f:34f));
      float env=Mathf.Exp(-u*(ultimate?2.2f:3.0f))*attack;
      f1.Step(n,Mathf.Lerp(ultimate?3200f:2200f,380f,u)+swirl*280f,3.8f,out float bp,out _);
      ph1+=2f*Mathf.PI*Mathf.Lerp(ultimate?260f:320f,ultimate?40f:88f,u)/Rate;
      s=(bp*.72f+Mathf.Sin(ph1)*.45f)*env;
     }
     break;
    }
   }
   samples[i]=Mathf.Clamp(s,-.92f,.92f)*tailFade;
  }

  float peak=.001f;
  for(int i=0;i<samples.Length;i++)peak=Mathf.Max(peak,Mathf.Abs(samples[i]));
  float targetPeak=key.Contains("Impact")||key.Contains("Explo")||key.Contains("Strike")||key.Contains("Detonate")||key.Contains("Pierce")?.78f:.64f;
  float gain=Mathf.Min(2.2f,targetPeak/peak);
  for(int i=0;i<samples.Length;i++)samples[i]=Mathf.Clamp(samples[i]*gain,-.95f,.95f);

  var clip=AudioClip.Create(key,samples.Length,1,Rate,false);
  clip.SetData(samples,0);
  return clip;
 }
}
}
