using UnityEngine;
using UnityEngine.Rendering;
namespace AnimeDungeon {
public static class CombatEnergy {
 public static GameObject Orb(Vector3 position,Color tint,float size=.3f){var go=GameObject.CreatePrimitive(PrimitiveType.Sphere);go.name="Skill energy core";go.GetComponent<Collider>().enabled=false;Object.Destroy(go.GetComponent<Collider>());go.layer=2;go.transform.position=position;go.transform.localScale=Vector3.one*size;var renderer=go.GetComponent<Renderer>();renderer.sharedMaterial=SkillVFX.Energy;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;renderer.enabled=false;var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",SkillVFX.Bright(tint));renderer.SetPropertyBlock(block);return go;}
 public static void StyleBomb(GameObject core){
  var renderer=core.GetComponent<Renderer>();if(renderer)renderer.enabled=false;
  PixelFX.AttachFlipbook("grenade",core.transform,Vector3.zero,Color.white,1.25f,true,3.5f);
 }
 public static LineRenderer Ribbon(Transform parent,Color tint,float width,params Vector3[] points){var line=new GameObject("Energy ribbon").AddComponent<LineRenderer>();line.gameObject.layer=2;line.transform.SetParent(parent,false);line.useWorldSpace=false;line.sharedMaterial=SkillVFX.Energy;line.widthMultiplier=width;line.startColor=line.endColor=tint;line.positionCount=points.Length;line.SetPositions(points);line.numCornerVertices=2;line.numCapVertices=2;line.shadowCastingMode=ShadowCastingMode.Off;line.receiveShadows=false;return line;}
 // Kept for callers outside authored skills. Preserve world size when attaching.
 public static GameObject Charge(Transform hand,Color color,bool lightning=false){var orb=Orb(hand.position,color,lightning?.16f:.3f);orb.transform.SetParent(hand,true);orb.AddComponent<SpiralCharge>().lightning=lightning;PixelFX.AttachFlipbook(lightning?"charge-up":"spell-charge",orb.transform,Vector3.zero,color,1.2f,true,2f);return orb;}
 public static void Launch(DungeonGame game,Vector3 from,Vector3 to,HeroSkill skill,bool ballistic=false,float radius=-1,float damage=-1){
  var color=AbilityPresentation.Tint(skill.mechanic,skill.color);var go=new GameObject(skill.mechanic+" / projectile");go.layer=2;go.transform.position=from;var direction=to-from;if(direction.sqrMagnitude>.0001f)go.transform.rotation=Quaternion.LookRotation(direction);
  var projectile=go.AddComponent<AnimeProjectile>();projectile.game=game;projectile.actor=game.player;projectile.skill=skill;projectile.from=from;projectile.destination=to;projectile.ballistic=ballistic;projectile.radius=radius<0?skill.radius:radius;projectile.damage=damage<0?skill.damage:damage;
  if(!ballistic&&game&&game.enabled&&skill.mechanic!=SkillMechanic.BombRain)projectile.trackedFoe=game.FindCombatTarget(skill.range+4f);
  var core=Orb(from,color,skill.mechanic==SkillMechanic.Fireball?.5f:skill.mechanic==SkillMechanic.Rasenshuriken?.45f:.2f);core.transform.SetParent(go.transform,true);if(skill.mechanic==SkillMechanic.Bomb)StyleBomb(core);
  var style=go.AddComponent<AbilityProjectileVisual>();style.game=game;style.actor=game.player;style.kind=skill.mechanic;style.core=core.transform;style.color=color;
  var trail=go.AddComponent<TrailRenderer>();trail.sharedMaterial=SkillVFX.Energy;trail.time=skill.mechanic==SkillMechanic.Fireball?.2f:.12f;trail.minVertexDistance=.055f;trail.startWidth=skill.mechanic==SkillMechanic.Fireball?.38f:skill.mechanic==SkillMechanic.Bomb?.08f:.18f;trail.endWidth=0;trail.startColor=color;trail.endColor=Color.clear;
 }
}
public class SpiralCharge:MonoBehaviour {
 public bool lightning;float next;
 void Update(){if(Time.deltaTime<=0)return;transform.Rotate(0,0,Time.deltaTime*600);if(lightning&&Time.time>next){next=Time.time+.07f;SkillVFX.Lightning(transform.position,transform.position+Random.onUnitSphere*.5f,Color.cyan);}}
}
public class AbilityProjectileVisual:MonoBehaviour {
 public DungeonGame game;public GameObject actor;public SkillMechanic kind;public Transform core;public Color color;
 LineRenderer[] lines;float age,nextFire;Vector3 previous;
 void Start(){
  int count=kind==SkillMechanic.Rasenshuriken?2:kind==SkillMechanic.IndraArrow?2:kind==SkillMechanic.Fireball?1:1;lines=new LineRenderer[count];
  for(int i=0;i<count;i++){lines[i]=CombatEnergy.Ribbon(transform,i==0?Color.white:color,kind==SkillMechanic.IndraArrow?.045f:.02f,Vector3.zero,Vector3.zero);lines[i].positionCount=kind==SkillMechanic.IndraArrow?3:24;}
  if(kind==SkillMechanic.Fireball)PixelFX.AttachFlipbook("fireball",transform,Vector3.zero,Color.white,1.75f,true,4f);
  else if(kind==SkillMechanic.Rasenshuriken){PixelFX.AttachFlipbook("energy-disc",transform,Vector3.zero,Color.white,2.1f,true,4f);PixelFX.AttachFlipbook("tornado",transform,Vector3.zero,color,1.7f,true,4f);}
  else if(kind==SkillMechanic.IndraArrow)PixelFX.AttachFlipbook("chain-lightning",transform,Vector3.zero,color,2.1f,true,4f);
  else if(kind==SkillMechanic.BombRain)PixelFX.AttachFlipbook("grenade",transform,Vector3.zero,Color.white,1.3f,true,4f);
  previous=transform.position;Draw();
 }
 void Update(){
  if(!game||!actor||game.player!=actor||!game.CombatSession){Destroy(gameObject);return;}if(!game.IsPlaying||Time.unscaledTime<game.HitstopUntil)return;
  age+=Time.deltaTime;if(kind==SkillMechanic.Bomb&&core)core.localRotation=Quaternion.Euler(age*440,age*120,0);Vector3 direction=transform.position-previous;if(direction.sqrMagnitude>.001f)transform.rotation=Quaternion.LookRotation(direction);previous=transform.position;
  if(core)core.localScale=Vector3.one*(kind==SkillMechanic.Fireball?.5f+Mathf.Sin(age*29)*.035f:kind==SkillMechanic.Rasenshuriken?.45f:.2f);
  if(kind==SkillMechanic.Fireball&&age>nextFire){nextFire=age+.075f;SkillVFX.Sparks(transform.position,color,5,1.2f);}Draw();
 }
 void Draw(){if(lines==null)return;if(kind==SkillMechanic.Bomb||kind==SkillMechanic.BombRain){foreach(var line in lines)line.enabled=false;return;}for(int k=0;k<lines.Length;k++)for(int i=0;i<lines[k].positionCount;i++){
   float u=i/(float)(lines[k].positionCount-1),a=u*Mathf.PI*2+age*23;Vector3 p;
   if(kind==SkillMechanic.Rasenshuriken){float arm=k*Mathf.PI+age*29,r=Mathf.Sin(u*Mathf.PI)*.85f;p=new Vector3(Mathf.Cos(arm)*r,Mathf.Sin(arm)*r,(u-.5f)*.06f);}
   else if(kind==SkillMechanic.IndraArrow)p=k==0?new Vector3(0,0,Mathf.Lerp(-1.2f,1.2f,u)):new Vector3((k==1?1:-1)*(.55f-Mathf.Abs(u-.5f)*1.1f),0,Mathf.Lerp(.2f,1.2f,u));
   else if(kind==SkillMechanic.Fireball)p=new Vector3(Mathf.Cos(a)*.28f,Mathf.Sin(a)*.28f,-u*.5f);
   else p=new Vector3(Mathf.Cos(a)*.12f,Mathf.Sin(a)*.12f,-.1f-u*.2f);
   lines[k].SetPosition(i,p);
  }}
}
public class AnimeProjectile:MonoBehaviour {
 public DungeonGame game;public GameObject actor;public HeroSkill skill;public Vector3 from,destination;public bool ballistic;public float radius,damage;public DungeonGame.Foe trackedFoe;float age,progress;Vector3 previous;
 void Start(){previous=from;if(!actor&&game)actor=game.player;}
 void Update(){
  if(!game||!actor||game.player!=actor||!game.CombatSession){Destroy(gameObject);return;}if(!game.IsPlaying||Time.unscaledTime<game.HitstopUntil)return;
  if(trackedFoe!=null&&!trackedFoe.dead&&trackedFoe.go&&!ballistic){
   Vector3 tc=CombatHit.Center(trackedFoe);
   if(!Physics.Linecast(previous,tc,1<<0,QueryTriggerInteraction.Ignore))
    destination=Vector3.MoveTowards(destination,tc,Time.deltaTime*16f);
  }
  age+=Time.deltaTime;progress+=Time.deltaTime*Mathf.Max(22f,skill.projectileSpeed)/Mathf.Max(1,Vector3.Distance(from,destination));var next=Vector3.Lerp(from,destination,Mathf.Clamp01(progress));if(ballistic)next+=Vector3.up*Mathf.Sin(Mathf.Clamp01(progress)*Mathf.PI)*Mathf.Min(3.4f,Vector3.Distance(from,destination)*.18f);
  bool impact=Physics.Linecast(previous,next,out var hit,1<<0,QueryTriggerInteraction.Ignore);if(impact)next=hit.point-(next-previous).normalized*.01f;
  // Place the explosion at the first contact, not at the end of a long frame's
  // segment. Otherwise a projectile can cross a foe but explode far beyond it.
  float earliest=1;var end=next;
  foreach(var foe in game.foes){if(foe.dead||!foe.go)continue;if(CombatHit.FirstSphereContact(previous,end,CombatHit.Center(foe),foe.boss?1.5f:.8f,out float contact)&&contact<=earliest){earliest=contact;impact=true;}}
  if(impact)next=Vector3.Lerp(previous,end,earliest);
  transform.position=next;previous=next;
  if(impact||progress>=1||age>4){AbilityPresentation.Impact(game,skill.mechanic,next,skill.color,Mathf.Max(1,radius));CombatHit.Area(game,next,radius,damage,skill.knockback,skill.stun);string impSfx=!string.IsNullOrEmpty(skill.impactSfx)&&skill.impactSfx!="HeavyImpact"?skill.impactSfx:HeroSkillCatalog.DefaultAudioFor(skill.mechanic).impact;game.CombatSound(string.IsNullOrEmpty(impSfx)?"HeavyImpact":impSfx,.62f);game.CombatShake(skill.ultimate?.2f:.08f);Destroy(gameObject);}
 }
}
}
