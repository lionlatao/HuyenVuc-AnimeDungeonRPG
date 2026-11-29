using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace AnimeDungeon {
public static class EnemyVFX {
 static Material line,spark,flame,venom;
 public static Material Line {get{if(!line){line=new Material(Resources.Load<Material>("VFX/AtlasTemplate"));line.name="Enemy energy ribbons";var soft=new Texture2D(4,32,TextureFormat.RGBA32,false);soft.name="Soft ribbon cross section";soft.wrapMode=TextureWrapMode.Clamp;for(int y=0;y<32;y++)for(int x=0;x<4;x++){float a=Mathf.Pow(Mathf.Sin(y/31f*Mathf.PI),2);soft.SetPixel(x,y,new Color(1,1,1,a));}soft.Apply();line.mainTexture=soft;line.SetColor("_BaseColor",Color.white);}return line;}}
 static Material Spark {get{if(!spark){spark=new Material(Line);spark.mainTexture=Resources.Load<Texture2D>("VFX/spark_01_a");}return spark;}}
 static Material Flame {get{if(!flame){flame=new Material(Line);flame.mainTexture=Resources.Load<Texture2D>("VFX/fire_01_8x8");flame.SetFloat("_Monochrome",0);}return flame;}}
 static Material Venom {get{if(!venom){venom=new Material(Flame);venom.SetFloat("_Monochrome",1);}return venom;}}
 public static Color Tint(int chapter)=>chapter==1?new Color(.44f,.95f,.15f):chapter==2?new Color(.18f,.65f,1):new Color(1,.31f,.08f);
 static GameObject Root(Transform parent,string name,Vector3 position,float life){var go=new GameObject(name);go.layer=2;go.transform.SetParent(parent,false);go.transform.position=position;Object.Destroy(go,life);return go;}
 public static LineRenderer Ribbon(Transform parent,string name,Color color,float width,int points){var go=new GameObject(name);go.layer=2;go.transform.SetParent(parent,false);var lr=go.AddComponent<LineRenderer>();lr.sharedMaterial=Line;lr.numCornerVertices=4;lr.numCapVertices=4;lr.positionCount=points;lr.useWorldSpace=false;lr.widthCurve=new AnimationCurve(new Keyframe(0,0),new Keyframe(.15f,width),new Keyframe(.7f,width*.65f),new Keyframe(1,0));lr.startColor=SkillVFX.Bright(color,1.4f);lr.endColor=new Color(color.r,color.g,color.b,.3f);lr.shadowCastingMode=ShadowCastingMode.Off;lr.receiveShadows=false;return lr;}
 public static void Claws(Transform root,Vector3 position,Vector3 forward,Color color,float scale){
  var go=Root(root,"Enemy / claw impact",position,.32f);go.transform.rotation=Quaternion.LookRotation(forward);
  for(int k=0;k<3;k++){var lr=Ribbon(go.transform,"Claw streak",color,.085f*scale,20);for(int i=0;i<20;i++){float u=i/19f,a=Mathf.Lerp(-1.15f,1.15f,u);lr.SetPosition(i,new Vector3(Mathf.Sin(a)*scale+((k-1)*.24f),Mathf.Sin(a)*scale*.7f+(k-1)*.22f,Mathf.Cos(a)*scale*.65f));}var life=lr.gameObject.AddComponent<FxLife>();life.duration=.28f;}
  Particles(root,position+forward*.7f,color,.13f,20,5,.25f,.08f);
 }
 public static ParticleSystem Particles(Transform parent,Vector3 position,Color color,float duration,int count,float speed,float life,float size,bool fire=false){
  var go=Root(parent,fire?"Enemy / flame stream":"Enemy / energy particles",position,duration+life+.2f);var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
  bool warmFire=fire&&color.r>color.g;
  var main=ps.main;main.loop=false;main.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;main.duration=Mathf.Max(.05f,duration);main.startLifetime=new ParticleSystem.MinMaxCurve(life*.65f,life);main.startSpeed=new ParticleSystem.MinMaxCurve(speed*.65f,speed);main.startSize=new ParticleSystem.MinMaxCurve(size*.65f,size);main.startColor=warmFire?new Color(1.45f,1.15f,.9f,.8f):SkillVFX.Bright(color,1.2f);main.simulationSpace=ParticleSystemSimulationSpace.World;
  var emission=ps.emission;emission.rateOverTime=fire?count:0;if(!fire)emission.SetBursts(new[]{new ParticleSystem.Burst(0,(short)count)});
  var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.22f;
  var col=ps.colorOverLifetime;col.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(fire?Color.white:color,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(.85f,.1f),new GradientAlphaKey(0,1)});col.color=gradient;
  var sizeOver=ps.sizeOverLifetime;sizeOver.enabled=true;sizeOver.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,.5f,1,fire?1.8f:0));
  var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=fire?(warmFire?Flame:Venom):Spark;renderer.shadowCastingMode=ShadowCastingMode.Off;
  if(fire){var atlas=ps.textureSheetAnimation;atlas.enabled=true;atlas.numTilesX=8;atlas.numTilesY=8;atlas.frameOverTime=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,0,1,1));}
  else{renderer.renderMode=ParticleSystemRenderMode.Stretch;renderer.lengthScale=2;renderer.velocityScale=.025f;}
  ps.Play();return ps;
 }
 public static GameObject Windup(Transform root,DungeonGame game,DungeonGame.Foe foe,Color color,float duration,bool entrance=false){
  var go=Root(root,entrance?"Boss / rift arrival":"Enemy / attack anticipation",foe.go.transform.position,duration+.1f);
  var pulse=go.AddComponent<EnemyChargeGlow>();pulse.game=game;pulse.foe=foe;pulse.color=color;pulse.duration=duration;pulse.entrance=entrance;
  pulse.Build();return go;
 }
 public static void Impact(Transform root,Vector3 position,Color color,float scale){
  Claws(root,position+Vector3.up*.6f,Vector3.forward,color,scale*.8f);
  Particles(root,position+Vector3.up*.2f,color,.12f,Mathf.RoundToInt(28*scale),5*scale,.5f,.08f);
  SkillVFX.Smoke(position,new Color(.28f,.25f,.24f));
  CombatFX.SpriteFlash(position+Vector3.up*.4f,"flare_01_a",new Color(color.r,color.g,color.b,.55f),scale*2,.22f);
 }
 public static void Breath(Transform root,Vector3 origin,Vector3 direction,Color color,float duration){
  for(int i=-1;i<=1;i++){Vector3 side=Vector3.Cross(Vector3.up,direction)*i*.48f;
   var ps=Particles(root,origin+side,color,duration,32,13,.65f,.9f,true);ps.transform.rotation=Quaternion.LookRotation(direction);
   var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Cone;shape.angle=16;shape.radius=.2f;}
 }
 public static void Beam(Transform root,Vector3 from,Vector3 to,Color color){
  var go=Root(root,"Boss / rift lightning",Vector3.zero,.18f);
  for(int k=0;k<4;k++){var lr=Ribbon(go.transform,"Lightning filament",k==0?Color.Lerp(color,Color.white,.8f):color,k==0?.035f:k==1?.10f:.045f,18);lr.useWorldSpace=true;for(int i=0;i<18;i++){float u=i/17f;lr.SetPosition(i,Vector3.Lerp(from,to,u)+(i==0||i==17?Vector3.zero:Random.insideUnitSphere*(k<2?.08f:.24f)));}var life=lr.gameObject.AddComponent<FxLife>();life.duration=.17f;}
 }
 public static void Projectile(Transform root,DungeonGame game,DungeonGame.Foe owner,Vector3 origin,Vector3 target,Color color,float damage){
  var go=Root(root,"Boss / venom projectile",origin,2.5f);var shot=go.AddComponent<EnemyVenomShot>();shot.game=game;shot.owner=owner;shot.destination=target;shot.color=color;shot.damage=damage;
  var trail=go.AddComponent<TrailRenderer>();trail.sharedMaterial=Line;trail.time=.25f;trail.startWidth=.26f;trail.endWidth=0;trail.startColor=color;trail.endColor=new Color(color.r,color.g,color.b,0);trail.minVertexDistance=.06f;
  Particles(go.transform,origin,color,2,20,.5f,.28f,.16f,true);
 }
}
public class EnemyChargeGlow:MonoBehaviour {
 public DungeonGame game;public DungeonGame.Foe foe;public Color color;public float duration;public bool entrance;
 LineRenderer[] ribbons;LineRenderer outerRing,innerRing;bool laneTelegraph;float clock,next;Light glow;
 public void Build(){
  ribbons=new LineRenderer[entrance?5:2];for(int k=0;k<ribbons.Length;k++)ribbons[k]=EnemyVFX.Ribbon(transform,"Rising energy wisp",color,entrance?.065f:.035f,24);
  glow=gameObject.AddComponent<Light>();glow.type=LightType.Point;glow.color=color;glow.range=entrance?7:3;glow.intensity=0;
  if(entrance){EnemyVFX.Particles(transform,transform.position+Vector3.up*.2f,color,.4f,90,5,1,.09f);SkillVFX.Smoke(transform.position,new Color(.22f,.2f,.25f));}
  else if(foe.boss||foe.rank==EnemyRank.Elite||foe.rank==EnemyRank.MiniBoss){
   laneTelegraph=foe.boss&&(foe.pattern==2||(foe.pattern==1&&!(game.layout&&game.layout.spiderBoss)));
   int pts=laneTelegraph?5:37;
   outerRing=EnemyVFX.Ribbon(transform,"Ground telegraph boundary",new Color(1f,.26f,.20f,.85f),foe.boss?.075f:.05f,pts);
   outerRing.widthCurve=AnimationCurve.Constant(0,1,foe.boss?.075f:.05f);
   innerRing=EnemyVFX.Ribbon(transform,"Ground telegraph timing",new Color(1f,.72f,.25f,.85f),foe.boss?.055f:.04f,pts);
   innerRing.widthCurve=AnimationCurve.Constant(0,1,foe.boss?.055f:.04f);
  }
 }
 void Update(){
  if(!game||!foe.go||foe.dead||!game.CombatSession){Destroy(gameObject);return;}
  clock+=Time.deltaTime;float t=Mathf.Clamp01(clock/Mathf.Max(.05f,duration));transform.position=foe.go.transform.position;
  if(!entrance)transform.rotation=foe.go.transform.rotation;
  float alpha=entrance?Mathf.Sin(t*Mathf.PI):Mathf.Clamp01(t*3)*(.6f+.4f*Mathf.Sin(clock*23));glow.intensity=alpha*(entrance?5:2);
  for(int k=0;k<ribbons.Length;k++){var lr=ribbons[k];float radius=entrance?1.5f*(1-t*.25f):foe.boss?.65f:.25f;
   for(int i=0;i<lr.positionCount;i++){float u=i/(float)(lr.positionCount-1),a=u*4+clock*(k%2==0?4:-4)+k*Mathf.PI*2/ribbons.Length;
    Vector3 p=entrance?new Vector3(Mathf.Cos(a)*radius,u*4,Mathf.Sin(a)*radius):new Vector3(Mathf.Cos(a)*radius,1.05f+Mathf.Sin(a)*radius,.6f+u*.8f);lr.SetPosition(i,p);}
   var c=color;c.a=alpha*.7f;lr.startColor=SkillVFX.Bright(c,1.3f);lr.endColor=new Color(c.r,c.g,c.b,0);}
  if(outerRing&&innerRing){
   bool parryWindow=(duration-clock)<=.28f;
   Color edgeCol=parryWindow?new Color(.32f,.96f,1f,.95f):new Color(1f,.24f,.20f,.78f);
   Color fillCol=parryWindow?new Color(1f,.92f,.35f,.95f):new Color(1f,.62f,.22f,.72f);
   outerRing.startColor=outerRing.endColor=edgeCol;
   innerRing.startColor=innerRing.endColor=fillCol;
   float y=.06f;
   if(laneTelegraph){
    float len=foe.pattern==2?7.8f:9.6f,hw=foe.pattern==2?1.35f:1.15f,curLen=Mathf.Max(.3f,len*t);
    outerRing.SetPositions(new[]{new Vector3(-hw,y,.4f),new Vector3(-hw,y,len),new Vector3(hw,y,len),new Vector3(hw,y,.4f),new Vector3(-hw,y,.4f)});
    innerRing.SetPositions(new[]{new Vector3(-hw*.88f,y,.4f),new Vector3(-hw*.88f,y,curLen),new Vector3(hw*.88f,y,curLen),new Vector3(hw*.88f,y,.4f),new Vector3(-hw*.88f,y,.4f)});
   }else{
    float rad=foe.boss?4.25f:(foe.skin?foe.skin.attackReach:2.5f),curRad=Mathf.Max(.2f,rad*t);
    Vector3 centerOffset=foe.boss?new Vector3(0,y,.85f):new Vector3(0,y,.45f);
    for(int i=0;i<37;i++){
     float ang=i/36f*Mathf.PI*2f,cs=Mathf.Cos(ang),sn=Mathf.Sin(ang);
     outerRing.SetPosition(i,centerOffset+new Vector3(cs*rad,0,sn*rad));
     innerRing.SetPosition(i,centerOffset+new Vector3(cs*curRad,0,sn*curRad));
    }
   }
  }
  if(clock>=next){next=clock+.12f;EnemyVFX.Particles(transform,transform.position+Vector3.up*(entrance?.5f:1.1f)+foe.go.transform.forward*(entrance?0:.8f),color,.08f,entrance?6:2,2,.35f,.045f);}
 }
}
public class EnemyVenomShot:MonoBehaviour {
 static readonly List<EnemyVenomShot> active=new();
 public DungeonGame game;public DungeonGame.Foe owner;public Vector3 destination;public Color color;public float damage;float nextCore;
 public static bool AnyNear(Vector3 point,float radius){
  for(int i=active.Count-1;i>=0;i--){var s=active[i];if(!s){active.RemoveAt(i);continue;}if(Vector3.Distance(s.transform.position,point)<=radius)return true;}
  return false;
 }
 public static void ClearAll(){
  for(int i=active.Count-1;i>=0;i--)if(active[i])Object.Destroy(active[i].gameObject);
  active.Clear();
 }
 void OnEnable(){active.Add(this);}
 void OnDisable(){active.Remove(this);}
 void Update(){if(!game||!game.player||owner.dead||!owner.go||!game.CombatSession){Destroy(gameObject);return;}if(!game.IsPlaying)return;
  Vector3 old=transform.position,next=Vector3.MoveTowards(old,destination,Time.deltaTime*11);transform.position=next;
  if(Time.time>=nextCore){nextCore=Time.time+.055f;CombatFX.SpriteFlash(next,"flare_01_a",Color.Lerp(color,Color.white,.35f),.45f,.12f);}
  Vector3 center=(owner.decoy?owner.decoy.transform.position:game.player.transform.position)+Vector3.up*.85f;Vector3 line=next-old;float u=line.sqrMagnitude>.00001f?Mathf.Clamp01(Vector3.Dot(center-old,line)/line.sqrMagnitude):0;
  bool hit=Vector3.Distance(center,old+line*u)<.65f;bool wall=Physics.Linecast(old,next,1<<0,QueryTriggerInteraction.Ignore);
  if(hit||wall||Vector3.Distance(next,destination)<.06f){EnemyVFX.Impact(transform.parent,next,color,.7f);if(hit){if(owner.decoy)owner.decoy.Hurt(damage);else game.Hurt(damage);}Destroy(gameObject);}
 }
}
}
