using UnityEngine;
namespace AnimeDungeon {
public partial class DungeonGame {
 Transform enemyEffects;
 Transform EnemyEffects {get{if(!enemyEffects){enemyEffects=new GameObject("Enemy combat effects").transform;enemyEffects.SetParent(transform,false);}return enemyEffects;}}
 void ClearEnemyEffects(){if(enemyEffects)Destroy(enemyEffects.gameObject);enemyEffects=null;}
 int BossStyle=>Expansion?(layout.spiderBoss?1:LevelIndex==3?0:2):LevelIndex;
 Color FoeColor(Foe f)=>f.boss?(f.enraged?new Color(1f,.18f,.36f):EnemyVFX.Tint(BossStyle)):f.skin?(f.skin.zombieMotion?new Color(.28f,.88f,.7f):new Color(.72f,.42f,1)):BossStyle==1?new Color(.6f,.9f,.2f):new Color(1,.49f,.17f);
 void EnterEnemy(Foe f){
  f.home=f.go.transform.position;f.pattern=-1;f.block=new MaterialPropertyBlock();
  AnimeStylizer.ApplyMonster(f.go,FoeColor(f),f.boss);
  if(LevelIndex>0){var fill=new GameObject("Monster soft fill").AddComponent<Light>();fill.transform.SetParent(f.go.transform,false);fill.transform.localPosition=new Vector3(0,f.boss?2.4f:1.5f,1.8f);fill.type=LightType.Point;fill.color=Color.Lerp(FoeColor(f),Color.white,.75f);fill.intensity=f.boss?2.5f:1;fill.range=f.boss?5:3;fill.shadows=LightShadows.None;fill.cullingMask=1<<10;}
  if(f.boss){f.introUntil=Time.time+1.75f;f.next=f.introUntil+.5f;AnimateFoe(f,"idleAggresive","idle");EnemyVFX.Windup(EnemyEffects,this,f,FoeColor(f),1.75f,true);Chime(.65f,EnemySound.Roar(LevelIndex));shake=.12f;}
  else EnemyVFX.Particles(EnemyEffects,f.go.transform.position+Vector3.up*.35f,FoeColor(f),.1f,12,1.4f,.5f,.045f);
 }
 void CheckBossPhaseAndBreak(Foe f){
  if(!f.boss||f.dead||!f.go||!IsPlaying)return;
  if(!f.enraged&&f.hp>0&&f.hp<=f.max*.5f){
   f.enraged=true;
   CancelEnemyAttack(f);
   f.recoverUntil=Time.time+.55f;
   Color rageCol=new Color(1f,.22f,.38f);
   AnimeStylizer.SetMonsterEnrage(f.renderers,rageCol);
   PixelFX.SpawnFlipbook("dark-explosion",f.go.transform.position+Vector3.up*1.3f,rageCol,2.6f,.75f);
   PixelFX.SpawnFlipbook("fire-ring",f.go.transform.position+Vector3.up*.12f,rageCol,3.2f,.85f,ground:true);
   Chime(.75f,CombatAudio.Get("BossEnrage"));
   CombatShake(.22f);
   Notify("⚠ "+BossName+" CUỒNG NỘ (PHA 2) · Tốc độ & Đòn thế cường hóa!");
  }
  if(f.staggerMeter>=f.staggerMax&&Time.time>=f.brokenUntil){
   f.staggerMeter=0;
   f.brokenUntil=Time.time+3.8f;
   CancelEnemyAttack(f);
   f.recoverUntil=f.brokenUntil;
   AnimateFoe(f,"getHitNormal","hit");
   PixelFX.SpawnFlipbook("plasma-explosion",f.go.transform.position+Vector3.up*1.25f,new Color(1f,.86f,.28f),2.4f,.55f);
   CombatFX.Ring(f.go.transform.position,2.4f,new Color(1f,.86f,.28f),.5f);
   Chime(.7f,CombatAudio.Get("HeavyImpact"));
   CombatShake(.18f);
   Notify("★ PHÁ GIÁP THỦ LĨNH! Sát thương ×1.35 trong 3.8 giây!");
  }
 }
 void CancelEnemyAttack(Foe f){f.attacking=false;f.resolved=false;f.travel=0;if(f.windupEffect)Destroy(f.windupEffect);f.windupEffect=null;}
 void TickEnemy(Foe f,float dt){
  if(screen!=Screen.Play||f.dead||!f.go||!player)return;
  bool flash=Time.time<f.flash;
  if(f.flashVisible!=flash){f.flashVisible=flash;foreach(var renderer in f.renderers){if(!renderer)continue;renderer.GetPropertyBlock(f.block);f.block.SetColor("_EmissionColor",flash?new Color(1,.46f,.16f)*1.6f:(renderer.sharedMaterial&&renderer.sharedMaterial.HasProperty("_EmissionColor")?renderer.sharedMaterial.GetColor("_EmissionColor"):Color.black));renderer.SetPropertyBlock(f.block);}}
  if(Time.time<f.introUntil){MoveFoe(f,Vector3.zero,dt);return;}
  if(f.boss&&Time.time<f.brokenUntil){f.brain=EnemyBrainState.Stunned;MoveFoe(f,Vector3.zero,dt);return;}
  if(f.boss&&f.staggerMeter>0&&!f.attacking)f.staggerMeter=Mathf.Max(0,f.staggerMeter-dt*3.2f);
  if(Time.time<f.stagger&&!f.boss){f.brain=EnemyBrainState.Stunned;MoveFoe(f,Vector3.zero,dt);return;}
  Vector3 delta=player.transform.position-f.go.transform.position;delta.y=0;float distance=delta.magnitude;
  if(AmbientBehavior(f,dt,ref delta,ref distance))return;
  if(f.attacking){
   if(!f.resolved){
    if(f.windup-Time.time>.28f){f.aim=f.decoy?f.decoy.transform.position:player.transform.position;TurnFoe(f,delta,dt,f.enraged?250:210);}
    MoveFoe(f,Vector3.zero,dt);
    if(Time.time>=f.windup){f.resolved=true;if(f.windupEffect)Destroy(f.windupEffect);ResolveEnemyAttack(f);}
   }else TickActiveAttack(f,dt);
   return;
  }
  if(Time.time<f.recoverUntil){MoveFoe(f,Vector3.zero,dt);return;}
  int pattern=f.boss?(f.pattern+1)%3:0;
  float reach=f.boss?(pattern==0?4.25f:12):(f.skin?f.skin.attackReach:2.5f);
  if(distance<reach&&Time.time>=f.next){BeginEnemyAttack(f,pattern);return;}
  float speed=f.boss?(f.enraged?2.95f:2.4f):f.skin?f.skin.speed:2.65f;
  float stopping=f.boss?3.1f:f.skin&&f.skin.ranged?6:1.65f;
  Vector3 direction=Vector3.zero;
  if(distance>stopping){
   direction=delta.normalized;
   foreach(var other in foes){if(other==f||other.dead||!other.go)continue;Vector3 away=f.go.transform.position-other.go.transform.position;away.y=0;float sq=away.sqrMagnitude;float radius=(f.boss||other.boss)?2.1f:1.4f;if(sq<radius*radius&&sq>.0001f)direction+=away.normalized*Mathf.Clamp01(1-Mathf.Sqrt(sq)/radius)*1.25f;}
   if(Physics.SphereCast(f.go.transform.position+Vector3.up*.7f,.3f,direction.normalized,out var wall,1.1f,1<<0,QueryTriggerInteraction.Ignore))direction+=Vector3.Cross(Vector3.up,wall.normal)*(f.go.GetInstanceID()%2==0?1:-1)*1.4f;
   TurnFoe(f,direction,dt,290);
   speed*=Mathf.Clamp01((distance-stopping)/1.1f)*Mathf.Lerp(.3f,1,Mathf.Clamp01(Vector3.Dot(f.go.transform.forward,delta.normalized)));
  }
  MoveFoe(f,direction.sqrMagnitude>.001f?f.go.transform.forward*speed:Vector3.zero,dt);
  AnimateFoe(f,f.anim.moveSpeed>.18f?"run":"idleBreathe",f.anim.moveSpeed>.18f?"walk":"idle");
 }
 void TurnFoe(Foe f,Vector3 direction,float dt,float speed){direction.y=0;if(direction.sqrMagnitude>.001f)f.go.transform.rotation=Quaternion.RotateTowards(f.go.transform.rotation,Quaternion.LookRotation(direction),speed*dt);}
 void MoveFoe(Foe f,Vector3 desired,float dt,bool direct=false){
  f.moveVelocity=direct?desired:Vector3.MoveTowards(f.moveVelocity,desired,dt*(desired.sqrMagnitude>.01f?7:12));
  var before=f.go.transform.position;
  if(f.controller&&f.controller.enabled)f.controller.Move((f.moveVelocity+f.knockVelocity+Vector3.down*8)*dt);
  f.knockVelocity=Vector3.MoveTowards(f.knockVelocity,Vector3.zero,dt*12);
  ClampFoe(f);Vector3 actual=f.go.transform.position-before;actual.y=0;
  f.anim.moveSpeed=Mathf.Lerp(f.anim.moveSpeed,actual.magnitude/Mathf.Max(.001f,dt),1-Mathf.Exp(-dt*12));
  if(f.go.transform.position.y< -3){f.controller.enabled=false;f.go.transform.position=f.home;f.controller.enabled=true;f.moveVelocity=Vector3.zero;}
 }
 void BeginEnemyAttack(Foe f,int pattern){
  f.pattern=pattern;f.attacking=true;f.resolved=false;f.didHit=false;f.aim=f.decoy?f.decoy.transform.position:player.transform.position;f.travel=0;
  float baseDelay=f.boss?(pattern==2?1.05f:pattern==1?.95f:.75f):f.skin?f.skin.windup:.58f;
  float delay=f.enraged?baseDelay*.84f:baseDelay;
  f.windup=Time.time+delay;f.activeUntil=f.windup+(f.boss?(pattern==1?1.1f:pattern==2?.62f:.24f):.2f);
  f.windupEffect=EnemyVFX.Windup(EnemyEffects,this,f,FoeColor(f),delay);
  if(f.boss)bossAction=pattern==0?"FANG STRIKE":pattern==1?(BossStyle==1?"VENOM SHOT":BossStyle==2?"RIFT LIGHTNING":"HELLFIRE"):"CHARGE";
  f.anim.AttackPose(f.anim.boss?(pattern==1?"blowFireAggressive":"biteAggressive"):"attack",delay+(pattern==1?1.1f:.35f));
 }
 void ResolveEnemyAttack(Foe f){
  Vector3 pos=f.go.transform.position,dir=f.go.transform.forward;Color color=FoeColor(f);
  if(!f.boss&&f.skin&&f.skin.ranged){EnemyVFX.Projectile(EnemyEffects,this,f,pos+Vector3.up,f.aim+Vector3.up,FoeColor(f),f.skin.damage);f.didHit=true;Chime(.4f,EnemySound.Hiss);}
  else if(!f.boss||f.pattern==0){
   float scale=f.boss?(f.enraged?2.75f:2.4f):f.skin?1.05f:.95f;
   EnemyVFX.Claws(EnemyEffects,pos+Vector3.up*(f.boss?1.3f:.95f)+dir*(f.boss?1.05f:.65f),dir,color,scale);
   if(f.boss&&f.enraged)PixelFX.SpawnFlipbook("fire-ring",pos+Vector3.up*.12f+dir*1.4f,color,2.4f,.55f,ground:true);
   Chime(f.boss?.55f:.28f,CombatAudio.Get(f.boss?"HeavyImpact":"Swing3"));
  }else if(f.pattern==1){
   Vector3 mouth=pos+Vector3.up*1.4f+dir*1.2f;
   if(BossStyle==1){
    Vector3 side=Vector3.Cross(Vector3.up,dir);
    int spread=f.enraged?2:1;
    for(int i=-spread;i<=spread;i++)EnemyVFX.Projectile(EnemyEffects,this,f,mouth,f.aim+Vector3.up*.8f+side*i*(f.enraged?1.25f:1.5f),color,BossDamage);
    Chime(.45f,EnemySound.Hiss);
   }
   else if(BossStyle==0){EnemyVFX.Breath(EnemyEffects,mouth,dir,color,1.1f);Chime(.6f,CombatAudio.Get("CerberusFire"));}
   else Chime(.5f,CombatAudio.Get("Lightning_Burst"));
  }else{
   Vector3 delta=f.aim-pos;delta.y=0;f.attackDirection=delta.sqrMagnitude>.01f?delta.normalized:dir;f.chargeDistance=Mathf.Clamp(delta.magnitude+(f.enraged?2f:1f),2,f.enraged?9.5f:8f);f.nextTrail=Time.time;
   f.anim.AttackPose(f.anim.boss?"runBite":"attack",.62f);Chime(.55f,CombatAudio.Get("Dash"));
  }
 }
 void TickActiveAttack(Foe f,float dt){
  Color color=FoeColor(f);Vector3 before=f.go.transform.position;
  if(f.boss&&f.pattern==2){
   float speed=f.chargeDistance/.62f;MoveFoe(f,f.attackDirection*speed,dt,true);f.travel+=Vector3.Distance(before,f.go.transform.position);
   if(Time.time>=f.nextTrail){f.nextTrail=Time.time+.07f;EnemyVFX.Particles(EnemyEffects,f.go.transform.position+Vector3.up*.45f,color,.05f,8,2,.35f,.055f);if(BossStyle==2||f.enraged)EnemyVFX.Beam(EnemyEffects,before+Vector3.up,f.go.transform.position+Vector3.up,color);}
   if(!f.didHit&&SegmentDistanceXZ(player.transform.position,before,f.go.transform.position)<1.65f){HitByEnemy(f,BossDamage);}
  }else{
   MoveFoe(f,!f.boss?f.go.transform.forward*1.5f:Vector3.zero,dt,!f.boss);
   Vector3 targetPosition=f.decoy?f.decoy.transform.position:player.transform.position;Vector3 delta=targetPosition-f.go.transform.position;delta.y=0;float distance=delta.magnitude;float facing=distance>.01f?Vector3.Dot(f.go.transform.forward,delta.normalized):1;
   bool visible=!Physics.Linecast(f.go.transform.position+Vector3.up,player.transform.position+Vector3.up,1<<0,QueryTriggerInteraction.Ignore);
   if(!f.boss||f.pattern==0){
    float reach=f.boss?(f.enraged?4.8f:4.5f):f.skin?f.skin.attackReach+.3f:2.8f;
    if(!f.didHit&&visible&&distance<reach&&facing>.2f)HitByEnemy(f,f.boss?BossDamage:f.skin?f.skin.damage:10+LevelIndex*2);
   }else if(f.pattern==1&&BossStyle!=1){
    if(BossStyle==2&&Time.time>=f.nextTrail){
     f.nextTrail=Time.time+.1f;Vector3 start=f.go.transform.position+Vector3.up*1.4f+f.go.transform.forward;Vector3 end=start+f.go.transform.forward*(f.enraged?11:9);EnemyVFX.Beam(EnemyEffects,start,end,color);
     if(f.enraged){Vector3 side=Vector3.Cross(Vector3.up,f.go.transform.forward)*.85f;EnemyVFX.Beam(EnemyEffects,start+side,end+side*1.5f,color);EnemyVFX.Beam(EnemyEffects,start-side,end-side*1.5f,color);}
    }
    float elapsed=Time.time-f.windup;bool reached=elapsed>Mathf.Max(.08f,(distance-1.3f)/13);
    bool inside=BossStyle==2?SegmentDistanceXZ(player.transform.position,f.go.transform.position,f.go.transform.position+f.go.transform.forward*11)<(f.enraged?1.45f:1.15f):distance<10&&facing>.9f;
    if(!f.didHit&&visible&&reached&&inside)HitByEnemy(f,BossDamage);
   }
  }
  if(Time.time>=f.activeUntil){
   if(f.boss&&f.pattern==2){EnemyVFX.Impact(EnemyEffects,f.go.transform.position,color,f.enraged?2.0f:1.6f);Chime(.5f,CombatAudio.Get("HeavyImpact"));shake=.1f;}
   f.attacking=false;f.recoverUntil=Time.time+(f.boss?.65f:.28f);
   f.next=Time.time+(f.boss?(f.enraged?1.15f:2.1f):f.skin?f.skin.attackCooldown:1.5f);
   f.moveVelocity*=.2f;AnimateFoe(f,"idleAggresive","idle");
  }
 }
 static float SegmentDistanceXZ(Vector3 p,Vector3 a,Vector3 b){p.y=a.y=b.y=0;Vector3 line=b-a;float u=line.sqrMagnitude>.00001f?Mathf.Clamp01(Vector3.Dot(p-a,line)/line.sqrMagnitude):0;return Vector3.Distance(p,a+line*u);}
 void HitByEnemy(Foe f,float amount){
  f.didHit=true;if(f.decoy&&f.decoy.hp>0){f.decoy.Hurt(amount);return;}float before=hp;Hurt(amount);if(hp<before){EnemyVFX.Particles(EnemyEffects,player.transform.position+Vector3.up*.9f,FoeColor(f),.08f,16,4,.24f,.06f);Chime(.3f,CombatAudio.Get("Impact"));}
 }
}
public static class EnemySound {
 static readonly AudioClip[] roars=new AudioClip[3];static AudioClip hiss;
 public static AudioClip Hiss=>hiss?hiss:hiss=Make("Spider hiss",1,true,1);
 public static AudioClip Roar(int chapter){chapter=Mathf.Clamp(chapter,0,2);return roars[chapter]?roars[chapter]:roars[chapter]=Make("Boss entrance "+chapter,1.65f,chapter==1,chapter==2?.8f:1);}
 static AudioClip Make(string name,float seconds,bool spider,float pitch){
  const int rate=24000;var data=new float[Mathf.CeilToInt(seconds*rate)];var random=new System.Random(936);float smooth=0,phase=0;
  for(int i=0;i<data.Length;i++){float t=i/(float)rate,u=t/seconds;float n=(float)random.NextDouble()*2-1;smooth=Mathf.Lerp(smooth,n,spider?.12f:.045f);phase+=2*Mathf.PI*(spider?170:Mathf.Lerp(95,42,u))*pitch/rate;float env=Mathf.Pow(Mathf.Max(0,Mathf.Sin(Mathf.PI*u)),.65f);float growl=(Mathf.Sin(phase)+.35f*Mathf.Sin(phase*2.03f))*(.7f+.3f*Mathf.Sin(t*35));data[i]=(smooth*.65f+growl*(spider?.09f:.22f))*env;}
  var clip=AudioClip.Create(name,data.Length,1,rate,false);clip.SetData(data,0);return clip;
 }
}
}
