using UnityEngine;

namespace AnimeDungeon {
// Authored, metre-sized energy shapes. Effect roots never inherit an FBX bone's
// scale; their position is sampled after the combat pose and attack movement.
public static class AbilityPresentation {
 public static Color Tint(SkillMechanic kind,Color fallback){
  switch(kind){
   case SkillMechanic.Rasengan:case SkillMechanic.Rasenshuriken:case SkillMechanic.ChakraNova:return new Color(.16f,.7f,1);
   case SkillMechanic.Chidori:case SkillMechanic.Nagashi:case SkillMechanic.Kirin:return new Color(.36f,.75f,1);
   case SkillMechanic.Fireball:return new Color(1,.36f,.055f);
   case SkillMechanic.Amaterasu:return new Color(.3f,.095f,.48f);
   case SkillMechanic.IndraArrow:return new Color(.64f,.35f,1);
   default:return fallback;
  }
 }
 public static GameObject Hold(SkillCast cast){
  var go=new GameObject(cast.data.mechanic+" / anticipation");go.layer=2;
  go.transform.SetParent(cast.game.player.transform,false);
  var visual=go.AddComponent<AbilityHoldVisual>();visual.Initialize(cast);return go;
 }
 public static void Release(SkillCast cast){if(cast.effect){Object.Destroy(cast.effect);cast.effect=null;}}
 public static Vector3 Eye(DungeonGame game)=>game.motion.Bone("Head").position+Vector3.up*.08f-game.player.transform.right*.04f+game.player.transform.forward*.12f;
 public static Vector3 Mouth(DungeonGame game)=>game.motion.Bone("Head").position+game.player.transform.forward*.28f;
 public static void Impact(DungeonGame game,SkillMechanic kind,Vector3 position,Color color,float scale){
  color=Tint(kind,color);bool electrical=kind==SkillMechanic.Chidori||kind==SkillMechanic.Kirin||kind==SkillMechanic.Nagashi||kind==SkillMechanic.IndraArrow;
  bool wind=kind==SkillMechanic.Rasengan||kind==SkillMechanic.Rasenshuriken||kind==SkillMechanic.ChakraNova;
  var go=new GameObject(kind+" / contact wave");go.layer=2;go.transform.position=position;
  var visual=go.AddComponent<AbilityBurstVisual>();visual.Initialize(game,kind,color,Mathf.Clamp(scale,.6f,9));
  if(electrical){SkillVFX.Sparks(position,color,26,5);SkillVFX.Lightning(position+Vector3.up*1.1f,position+Vector3.down*.4f,color);}
  else if(wind){SkillVFX.Sparks(position,new Color(.65f,.91f,1),22,4);CombatFX.SpriteFlash(position,"flare_01_a",new Color(.45f,.8f,1,.42f),Mathf.Min(3,scale*1.2f),.14f);}
  else{SkillVFX.Impact(position,new Color(1,.36f,.08f),scale);SkillVFX.Smoke(position,new Color(.45f,.28f,.2f));}
  if(kind==SkillMechanic.Kirin)PixelFX.PlayKirinStrike(position,color);
  else if(kind==SkillMechanic.Nagashi)PixelFX.PlayNagashiBurst(position,color,scale);
  else if(kind==SkillMechanic.Chidori)PixelFX.PlayChidoriBurst(position,color,scale);
  else if(kind==SkillMechanic.Rasengan)PixelFX.PlayRasenganImpact(position,color,scale);
  else if(kind==SkillMechanic.Rasenshuriken)PixelFX.PlayRasenshurikenDisc(position,color,scale);
  else if(kind==SkillMechanic.ChakraNova)PixelFX.PlayChakraNova(position,color);
  else if(kind==SkillMechanic.Fireball)PixelFX.PlayFireballBurst(position,color,scale);
  else if(kind==SkillMechanic.Amaterasu)PixelFX.PlayAmaterasu(position);
  else if(kind==SkillMechanic.Bomb)PixelFX.PlayRezeBomb(position,scale);
  else if(kind==SkillMechanic.ChainBomb||kind==SkillMechanic.BombRain){PixelFX.SpawnFlipbook("grenade",position+Vector3.up*.5f,Color.white,scale*.9f,.65f);PixelFX.SpawnFlipbook("plasma-explosion",position+Vector3.up*.6f,color,scale*1.2f,.5f);}
  else if(kind==SkillMechanic.GrandExplosion)PixelFX.PlayGrandExplosion(position,color);
  else if(kind==SkillMechanic.Rocket)PixelFX.SpawnFlipbook("plasma-explosion",position+Vector3.up*.7f,color,scale*1.3f,.55f);
  else if(kind==SkillMechanic.IndraArrow)PixelFX.SpawnFlipbook("plasma-explosion",position+Vector3.up*.7f,color,scale*1.5f,.6f);
 }
 public static void BindLifetime(GameObject go,DungeonGame game,float seconds){var life=go.AddComponent<AbilityTransientLifetime>();life.game=game;life.actor=game.player;life.remaining=seconds;}
}

[DefaultExecutionOrder(135)]public class AbilityHoldVisual:MonoBehaviour {
 SkillCast cast;GameObject actor,core;LineRenderer[] lines;TrailRenderer trail;float age;Vector3 target;
 public void Initialize(SkillCast value){
  cast=value;actor=cast.game.player;target=cast.Target(cast.data.range);var kind=cast.data.mechanic;Color color=AbilityPresentation.Tint(kind,cast.data.color);
  core=CombatEnergy.Orb(transform.position,color,.12f);core.name="Charge core";core.transform.SetParent(transform,true);if(kind==SkillMechanic.Bomb)CombatEnergy.StyleBomb(core);
  int count=kind==SkillMechanic.IndraArrow?3:kind==SkillMechanic.Chidori?3:kind==SkillMechanic.Rasenshuriken?4:2;
  lines=new LineRenderer[count];for(int i=0;i<count;i++){lines[i]=CombatEnergy.Ribbon(transform,i==0?Color.white:color,kind==SkillMechanic.Chidori?.016f:.012f,Vector3.zero,Vector3.zero);lines[i].positionCount=kind==SkillMechanic.IndraArrow?25:kind==SkillMechanic.Chidori?10:28;}
  if(kind==SkillMechanic.Chidori||kind==SkillMechanic.Rasengan){trail=gameObject.AddComponent<TrailRenderer>();trail.sharedMaterial=SkillVFX.Energy;trail.time=.11f;trail.minVertexDistance=.04f;trail.startWidth=.24f;trail.endWidth=0;trail.startColor=color;trail.endColor=Color.clear;trail.emitting=false;}
  if(kind==SkillMechanic.Chidori||kind==SkillMechanic.Nagashi||kind==SkillMechanic.Kirin||kind==SkillMechanic.IndraArrow)PixelFX.AttachFlipbook("charge-up",transform,Vector3.zero,color,kind==SkillMechanic.Nagashi?1.6f:1.35f,true,2.2f);
  else if(kind==SkillMechanic.Rasengan||kind==SkillMechanic.ChakraNova)PixelFX.AttachFlipbook("spell-charge",transform,Vector3.zero,color,kind==SkillMechanic.ChakraNova?1.65f:1.25f,true,2.2f);
  else if(kind==SkillMechanic.Rasenshuriken){PixelFX.AttachFlipbook("energy-disc",transform,Vector3.zero,Color.white,1.55f,true,2.2f);PixelFX.AttachFlipbook("tornado",transform,Vector3.zero,color,1.3f,true,2.2f);}
  else if(kind==SkillMechanic.Fireball)PixelFX.AttachFlipbook("fireball",transform,Vector3.zero,Color.white,1.15f,true,2.2f);
  else if(kind==SkillMechanic.Amaterasu)PixelFX.AttachFlipbook("shadow-flames",transform,Vector3.zero,new Color(.55f,.2f,.95f),1.1f,true,2.2f);
  else if(kind==SkillMechanic.Bomb)PixelFX.AttachFlipbook("grenade",transform,Vector3.zero,Color.white,1.15f,true,2.2f);
  else if(kind==SkillMechanic.GrandExplosion)PixelFX.AttachFlipbook("spell-charge",transform,Vector3.zero,new Color(1f,.45f,.15f),1.6f,true,2.2f);
  Follow();Draw(0);
 }
 void Follow(){
  if(cast==null||!actor)return;var kind=cast.data.mechanic;var game=cast.game;
  Vector3 position=kind==SkillMechanic.IndraArrow?game.motion.Bone("hand_l").position:cast.Hand;
  if(kind==SkillMechanic.Fireball)position=AbilityPresentation.Mouth(game);if(kind==SkillMechanic.Amaterasu)position=AbilityPresentation.Eye(game);
  if(kind==SkillMechanic.Nagashi)position=actor.transform.position+Vector3.up;
  transform.SetPositionAndRotation(position,actor.transform.rotation);transform.localScale=Vector3.one;
 }
 void LateUpdate(){
  if(cast==null||!cast.game||!actor||cast.game.player!=actor||!cast.game.CombatSession){Destroy(gameObject);return;}
  if(!cast.game.IsPlaying||cast.runner&&cast.runner.Frozen)return;
  age+=Time.deltaTime;Follow();Draw(Mathf.Clamp01(cast.age/Mathf.Max(.01f,cast.data.windup)));
 }
 void Draw(float charge){
  var kind=cast.data.mechanic;float grow=Mathf.SmoothStep(.35f,1,charge),radius=.22f*grow;
  bool lightning=kind==SkillMechanic.Chidori||kind==SkillMechanic.Kirin;
  if(kind==SkillMechanic.IndraArrow){
   core.SetActive(false);for(int k=0;k<lines.Length;k++)for(int i=0;i<lines[k].positionCount;i++){float u=i/(float)(lines[k].positionCount-1),y=Mathf.Lerp(-.8f,.8f,u);var point=k==0?new Vector3(0,y,Mathf.Sin(u*Mathf.PI)*.35f):k==1?new Vector3(0,y,-Mathf.Sin(u*Mathf.PI)*charge*.5f):new Vector3(0,0,Mathf.Lerp(-charge*.5f,.9f,u));lines[k].SetPosition(i,point);}return;
  }
  if(kind==SkillMechanic.Kirin){core.SetActive(false);radius=.18f*grow;}
  else if(kind==SkillMechanic.Rasengan)radius=.14f*grow;
  else if(kind==SkillMechanic.Amaterasu)radius=.04f*grow;
  else if(kind==SkillMechanic.ChakraNova)radius=.48f*grow;
  else if(kind==SkillMechanic.Rasenshuriken)radius=.28f*grow;
  else if(kind==SkillMechanic.Fireball)radius=.11f*grow;
  else if(kind==SkillMechanic.Bomb||kind==SkillMechanic.GrandExplosion)radius=(kind==SkillMechanic.Bomb?.12f:.2f)*grow;
  else if(lightning)radius=.11f*(1+Mathf.Sin(age*37)*.13f);
  core.transform.localPosition=Vector3.zero;core.transform.localScale=Vector3.one*radius*2;
  if(trail)trail.emitting=cast.Active;
  if(kind==SkillMechanic.Bomb){foreach(var line in lines)line.enabled=false;return;}
  for(int k=0;k<lines.Length;k++)for(int i=0;i<lines[k].positionCount;i++){
   float u=i/(float)(lines[k].positionCount-1),a=u*Mathf.PI*2+age*(k%2==0?12:-15)+k*1.7f;Vector3 p;
   if(lightning){float reach=.32f+.08f*Mathf.Sin(age*24+k);p=new Vector3(Mathf.Cos(k*2.4f),Mathf.Sin(k*2.4f),.5f)*reach*u;float envelope=Mathf.Sin(u*Mathf.PI);p+=new Vector3(Mathf.Sin(i*4+age*75),Mathf.Cos(i*3-age*81),Mathf.Sin(i*7-age*49))*.055f*envelope;}
   else if(kind==SkillMechanic.Rasenshuriken&&k>=2){float arm=(k-2)*Mathf.PI*.5f+age*18;float r=Mathf.Sin(u*Mathf.PI)*.75f*grow;p=new Vector3(Mathf.Cos(arm)*r,Mathf.Sin(arm)*r,(u-.5f)*.05f);}
   else{float r=radius*(1.05f+.1f*Mathf.Sin(u*Mathf.PI*4+age*9));p=new Vector3(Mathf.Cos(a)*r,Mathf.Sin(a)*r,Mathf.Sin(u*Mathf.PI*4+age*6)*radius*.4f);if(k%3==1)p=new Vector3(p.z,p.x,p.y);if(k%3==2)p=new Vector3(p.y,p.z,p.x);}
   lines[k].SetPosition(i,p);
  }
 }
}

public class AbilityBurstVisual:MonoBehaviour {
 DungeonGame game;GameObject actor;SkillMechanic kind;Color color;float scale,age,floor;LineRenderer[] lines;
 public void Initialize(DungeonGame owner,SkillMechanic mechanic,Color tint,float size){
  game=owner;actor=owner.player;kind=mechanic;color=tint;scale=size;floor=-.5f;
  if(Physics.Raycast(transform.position+Vector3.up,Vector3.down,out var hit,8,1<<0,QueryTriggerInteraction.Ignore))floor=hit.point.y-transform.position.y+.07f;
  lines=new LineRenderer[2];for(int k=0;k<2;k++){lines[k]=CombatEnergy.Ribbon(transform,color,k==0?.045f:.025f,Vector3.zero,Vector3.zero);lines[k].positionCount=36;}
  Draw();
 }
 void Update(){if(!game||!actor||game.player!=actor||!game.CombatSession){Destroy(gameObject);return;}if(game.SimulationPaused||Time.unscaledTime<game.HitstopUntil)return;age+=Time.deltaTime;if(age>.5f){Destroy(gameObject);return;}Draw();}
 void Draw(){float u=Mathf.Clamp01(age/.5f),r=Mathf.Lerp(.16f,scale,1-Mathf.Pow(1-u,3));var tint=SkillVFX.Bright(color,1.15f);tint.a=(1-u)*(1-u)*.65f;
  bool wind=kind==SkillMechanic.Rasengan||kind==SkillMechanic.Rasenshuriken||kind==SkillMechanic.ChakraNova;
  bool electricity=kind==SkillMechanic.Chidori||kind==SkillMechanic.Kirin||kind==SkillMechanic.Nagashi||kind==SkillMechanic.IndraArrow;
  for(int k=0;k<lines.Length;k++){lines[k].startColor=lines[k].endColor=tint;for(int i=0;i<lines[k].positionCount;i++){float t=i/(float)(lines[k].positionCount-1),a=t*Mathf.PI*2+age*(wind?14:2)+k*.5f;float radius=r*(1-k*.17f);if(electricity)radius*=1+.06f*Mathf.Sin(i*5+age*50);Vector3 p=new Vector3(Mathf.Cos(a)*radius,floor+.04f*k,Mathf.Sin(a)*radius);if(wind&&k>0)p=new Vector3(Mathf.Cos(a)*radius,Mathf.Sin(a)*radius,.1f*k);lines[k].SetPosition(i,p);}}
 }
}
public class AbilityTransientLifetime:MonoBehaviour {
 public DungeonGame game;public GameObject actor;public float remaining;
 void Update(){if(!game||!actor||game.player!=actor||!game.CombatSession){Destroy(gameObject);return;}if(game.SimulationPaused||Time.unscaledTime<game.HitstopUntil)return;remaining-=Time.deltaTime;if(remaining<=0)Destroy(gameObject);}
}
}
