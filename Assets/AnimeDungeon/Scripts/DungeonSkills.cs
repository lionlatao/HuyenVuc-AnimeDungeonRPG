using UnityEngine;
namespace AnimeDungeon {
public partial class DungeonGame {
 public HeroSkillSet SkillSet=>HeroSkillCatalog.Current.ForHero(selected);
 public HeroSkill Skill(int slot)=>SkillLoadout.At(selected,slot);
 public string SkillTitle(int slot)=>Skill(slot).title;
 public float EffectiveSkillMp(int slot)=>Mathf.Max(5f,Mathf.Round(Skill(slot).mp*RiftBlessings.MpCostMult));
 public float EffectiveSkillCooldown(int slot)=>Skill(slot).cooldown*CombatRelics.CooldownMultiplier;
 public Color HeroColor=>SkillSet.accent;
 public HeroSkillRuntime SkillRuntime{get;private set;}
 public CombatBuffs Buffs{get;private set;}
 public float AttackSpeed=>(Buffs?Buffs.AttackSpeed:1)*(HasSwapSurge?1.20f:1f);
 public float CombatPower=>(Buffs?Buffs.Power:1)*CombatInventory.Power*(HasSwapSurge?1.28f:1f)*RiftBlessings.SkillDamageMult;
 public float SpeedMultiplier=>(Buffs?Buffs.Speed:1)*HeroMoveMultiplier;
 public float HeroMoveMultiplier=>selected==1?1.08f:selected==2?1.04f:1f;
 public float HeroCritChance=>Mathf.Min(.85f,(selected==1?.24f:selected==2?.18f:.15f)+CombatRelics.BonusCritChance);
 public float HeroCritMultiplier=>(selected==1?1.60f:selected==2?1.55f:1.50f)+CombatRelics.BonusCritMult;
 public float HeroEnergyRegen=>((selected==0?9.5f:selected==1?8.5f:9f)+CombatRelics.BonusMpRegen+(Buffs&&Buffs.Has(SkillMechanic.Sage)?6f:0f))*RiftBlessings.MpRegenMult;
 public float EffectiveDefenseMultiplier=>CombatInventory.Defense*(Buffs?Buffs.Defense:1f)*RiftBlessings.DefenseMult;
 public float HeroAttack(int step)=>selected==1?(step==3?42f:27f):selected==2?(step==3?44f:26f):(step==3?40f:25f);
 public float HitstopUntil{get;private set;}
 public void TriggerMicroHitstop(float duration){HitstopUntil=Mathf.Max(HitstopUntil,Time.unscaledTime+duration);if(motion)motion.freezeUntil=Mathf.Max(motion.freezeUntil,HitstopUntil);}
 void PrepareSkills(){for(int i=0;i<4;i++)cooldownMax[i]=EffectiveSkillCooldown(i);motion.EnableCombatSet();motion.SwordStance=selected==1;Buffs=player.AddComponent<CombatBuffs>();Buffs.game=this;SkillRuntime=player.AddComponent<HeroSkillRuntime>();SkillRuntime.Initialize(this);}
 public bool UseSkill(int slot){
  if(slot<0||slot>3||!IsPlaying||!player||!SkillRuntime)return false;
  var skill=Skill(slot);float mpReq=EffectiveSkillMp(slot);
  if(cooldown[slot]>.001f||energy<mpReq||!SkillLoadout.Unlocked(skill))return false;
  if(!SkillRuntime.StartSkill(skill))return false;
  energy-=mpReq;cooldownMax[slot]=cooldown[slot]=EffectiveSkillCooldown(slot);
  attackEnd=Time.time+skill.windup+skill.active+skill.recovery;
  if(skill.ultimate)ui?.PlaySpecialOverlay(false,skill);
  return true;
 }
 public void CombatSound(string sound,float volume=.5f,float pitch=1f)=>Chime(volume,CombatAudio.Get(sound),pitch);
 public void CombatSkillSound()=>Chime(.65f,CombatAudio.Skill(selected,2),1f,0f);
 public void CombatMove(Vector3 delta){if(!IsPlaying||!controller||!controller.enabled)return;delta.y=0;controller.Move(delta);}
 public void CombatShake(float strength){if(!GamePreferences.CameraShake)return;shake=Mathf.Max(shake,Mathf.Clamp(strength,0,.3f));}
 public void ApplyCombatHit(Foe foe,float amount,float knock=2,float stun=.15f){
  if(!IsPlaying||foe.dead||!foe.go)return;
  bool counterHit=amount>0&&Time.time<PerfectCounterUntil;
  if(counterHit){TriggerPerfectDodgeWindow(0);amount*=(1.35f+CombatRelics.CounterDamageBonus);}
  bool critical=counterHit||(!testing&&amount>0&&UnityEngine.Random.value<HeroCritChance);
  if(amount>0){if(Time.time>comboUntil)combo=0;combo++;comboUntil=Time.time+2.5f;RecordComboPeak(combo);}
  if(critical&&RiftBlessings.Has(2)&&hp>0&&hp<maxHp)hp=Mathf.Min(maxHp,hp+2f*RiftBlessings.Stacks(2));
  if(foe.boss&&Time.time>=foe.brokenUntil&&amount>0){
   float breakGain=((amount>=55?24f:amount>=32?14f:9f)+(counterHit?28f:critical?5f:0f))*CombatRelics.BreakGainMultiplier*RiftBlessings.BreakGainMult;
   foe.staggerMeter=Mathf.Min(foe.staggerMax,foe.staggerMeter+breakGain);
  }
  Damage(foe,amount*CombatPower*(critical?HeroCritMultiplier:1));
  if(critical&&numbers.Count>0){
   var number=numbers[numbers.Count-1];
   number.text+=(counterHit?"! ⚡":"!");
   number.color=counterHit?new Color(.35f,.95f,1f):new Color(1,.82f,.32f);
   SkillVFX.Sparks(CombatHit.Center(foe),Color.white,20,6);
   PixelFX.PlayCritNumber(CombatHit.Center(foe));
  }
  if(!IsFinishing&&amount>=35){TriggerMicroHitstop(critical?.055f:.035f);}
  if(!foe.dead){var direction=foe.go.transform.position-player.transform.position;direction.y=0;foe.knockVelocity+=direction.normalized*knock*(foe.boss?.15f:1);foe.stagger=Mathf.Max(foe.stagger,Time.time+stun*(foe.boss?.25f:1));}
 }
 public Foe FindCombatTarget(float range=25){if(!player)return null;if(LockedTarget!=null&&!LockedTarget.dead&&LockedTarget.go&&Vector3.Distance(player.transform.position,LockedTarget.go.transform.position)<range&&!Physics.Linecast(player.transform.position+Vector3.up,CombatHit.Center(LockedTarget),1<<0,QueryTriggerInteraction.Ignore))return LockedTarget;Foe best=null;float distance=range;foreach(var f in foes){if(f.dead||!f.go)continue;var d=f.go.transform.position-player.transform.position;float length=d.magnitude;if(length<distance&&Vector3.Dot(player.transform.forward,d.normalized)>-.15f&&!Physics.Linecast(player.transform.position+Vector3.up,CombatHit.Center(f),1<<0,QueryTriggerInteraction.Ignore)){best=f;distance=length;}}return best;}
}
}
