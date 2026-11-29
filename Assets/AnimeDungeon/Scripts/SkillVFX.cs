using System;
using UnityEngine;
using UnityEngine.Rendering;
namespace AnimeDungeon {
public static class SkillVFX {
 static Material energy,spark;
 public static Material Energy {get{if(!energy){energy=new Material(Resources.Load<Material>("VFX/AtlasTemplate"));energy.name="Chakra additive";energy.SetColor("_BaseColor",new Color(1.1f,1.1f,1.1f,1));}return energy;}}
 static Material Spark {get{if(!spark){spark=new Material(Energy);spark.mainTexture=Resources.Load<Texture2D>("VFX/spark_01_a");}return spark;}}
 public static Color Bright(Color color,float intensity=2)=>new Color(color.r*intensity,color.g*intensity,color.b*intensity,color.a);
 public static void Shoot(int hero,Vector3 from,Vector3 destination,Color color,Transform target,Action hit){
 if(hero==1){Lightning(from,destination,color);Impact(destination,color,1.1f);PixelFX.PlayChidoriBurst(destination,color,1.6f);hit?.Invoke();return;}
 var go=new GameObject(hero==2?"Crimson seed":"Spiralling chakra orb");go.transform.position=from;
 var projectile=go.AddComponent<ChakraOrb>();projectile.destination=destination;projectile.target=target;projectile.color=color;projectile.hit=hit;projectile.hero=hero;
 var trail=go.AddComponent<TrailRenderer>();trail.sharedMaterial=Energy;trail.time=.18f;trail.startWidth=.22f;trail.endWidth=0;trail.startColor=color;trail.endColor=new Color(color.r,color.g,color.b,0);trail.minVertexDistance=.08f;
 var core=GameObject.CreatePrimitive(PrimitiveType.Sphere);core.name="Energy core";core.layer=2;core.GetComponent<Collider>().enabled=false;UnityEngine.Object.Destroy(core.GetComponent<Collider>());core.transform.SetParent(go.transform,false);core.transform.localScale=Vector3.one*.16f;core.GetComponent<Renderer>().sharedMaterial=Energy;core.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",Bright(color,1.7f));core.GetComponent<Renderer>().SetPropertyBlock(block);
 projectile.ribbons=new LineRenderer[hero==2?0:2];if(hero==2){core.transform.localScale=Vector3.one*.25f;Smoke(from,color);}for(int j=0;j<projectile.ribbons.Length;j++){var line=new GameObject("Orbital wind ribbon").AddComponent<LineRenderer>();line.transform.SetParent(go.transform,false);line.sharedMaterial=Energy;line.useWorldSpace=false;line.positionCount=40;line.widthMultiplier=.035f;line.startColor=Bright(color,1.15f);line.endColor=new Color(color.r,color.g,color.b,.15f);projectile.ribbons[j]=line;}
 UnityEngine.Object.Destroy(go,2);
 }
 public static void Slash(Vector3 pos,Vector3 forward,Color color,int combo){
 var go=new GameObject("Anime slash ribbon");go.transform.SetPositionAndRotation(pos+Vector3.up*.95f,Quaternion.LookRotation(forward));var line=go.AddComponent<LineRenderer>();line.sharedMaterial=Energy;line.useWorldSpace=false;line.positionCount=28;line.widthCurve=new AnimationCurve(new Keyframe(0,0),new Keyframe(.3f,.18f),new Keyframe(.8f,.09f),new Keyframe(1,0));line.startColor=Bright(color,1.15f);line.endColor=color;
 for(int i=0;i<28;i++){float t=i/27f,a=Mathf.Lerp(-1.35f,1.35f,t);line.SetPosition(i,new Vector3(Mathf.Sin(a)*1.7f,Mathf.Sin(a)*(combo==2?-.5f:.4f),Mathf.Cos(a)*1.7f));}
 var life=go.AddComponent<FxLife>();life.duration=.22f;UnityEngine.Object.Destroy(go,.22f);
 }
 public static void Burst(int hero,Vector3 pos,Vector3 forward,Color color){
 if(hero==1){for(int i=0;i<5;i++){var direction=Quaternion.Euler(0,-55+i*27.5f,0)*forward;Lightning(pos+Vector3.up*.9f,pos+direction*3.2f+Vector3.up*.8f,color);}}
 else if(hero==2){for(int i=-1;i<=1;i++)Impact(pos+forward*1.7f+Vector3.Cross(Vector3.up,forward)*i*1.2f+Vector3.up*.8f,color,1.3f);}
 else{for(int i=0;i<3;i++){Slash(pos+forward*(i*.5f)+Vector3.up*(i*.23f),Quaternion.Euler(0,i*30-30,0)*forward,color,i+1);}Motes(pos+forward*.8f,color,.45f,55);}
 Sparks(pos+forward+Vector3.up,color,35,5);
 }
 public static void Ultimate(int hero,Vector3 pos,Vector3 forward,Color color){var go=new GameObject("Liberation sequence");go.transform.position=pos;var sequence=go.AddComponent<LiberationSequence>();sequence.hero=hero;sequence.forward=forward;sequence.color=color;UnityEngine.Object.Destroy(go,1.4f);}
 public static void Heal(Vector3 pos){Heal(pos,new Color(.3f,1,.68f));}
 public static void Heal(Vector3 pos,Color color){Motes(pos,color,1,45);var c=color;c.a=.3f;CombatFX.SpriteFlash(pos+Vector3.up,"light_01_a",c,1.5f,.6f);}
 static Material smokeMaterial;
 public static void Smoke(Vector3 pos,Color tint){
 if(!smokeMaterial){smokeMaterial=new Material(Resources.Load<Material>("VFX/ParticleTemplate"));smokeMaterial.SetInt("_SrcBlend",5);smokeMaterial.SetInt("_DstBlend",10);smokeMaterial.SetInt("_ZWrite",0);smokeMaterial.SetFloat("_Surface",1);smokeMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");smokeMaterial.renderQueue=3000;
 var tex=new Texture2D(64,64,TextureFormat.RGBA32,false);for(int y=0;y<64;y++)for(int x=0;x<64;x++){float d=Vector2.Distance(new Vector2(x,y),new Vector2(31.5f,31.5f))/31.5f;tex.SetPixel(x,y,new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-d),1.5f)));}tex.Apply();smokeMaterial.mainTexture=tex;}
 var go=new GameObject("Reze smoke plume");go.transform.position=pos;var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.loop=false;main.duration=.1f;main.startLifetime=new ParticleSystem.MinMaxCurve(.5f,.9f);main.startSpeed=new ParticleSystem.MinMaxCurve(.7f,2);main.startSize=new ParticleSystem.MinMaxCurve(.7f,1.3f);main.startColor=Color.white;main.gravityModifier=-.12f;
 var emission=ps.emission;emission.rateOverTime=0;emission.SetBursts(new[]{new ParticleSystem.Burst(0,14)});var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.45f;
 var fade=ps.colorOverLifetime;fade.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(tint,0),new GradientColorKey(new Color(.12f,.12f,.14f),.35f),new GradientColorKey(new Color(.18f,.17f,.2f),1)},new[]{new GradientAlphaKey(.65f,0),new GradientAlphaKey(.55f,.4f),new GradientAlphaKey(0,1)});fade.color=gradient;var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,.6f,1,1.7f));ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=smokeMaterial;ps.Play();UnityEngine.Object.Destroy(go,1.2f);
 }
 public static void RocketTrail(Transform actor,Color color){var go=new GameObject("Reze rocket wake");var wake=go.AddComponent<HeroSkillWake>();wake.actor=actor;wake.color=color;wake.rocket=true;UnityEngine.Object.Destroy(go,.35f);}
 public static void Afterimages(Transform actor,Color color){var go=new GameObject("Sasuke lightning afterimages");var wake=go.AddComponent<HeroSkillWake>();wake.actor=actor;wake.color=color;UnityEngine.Object.Destroy(go,.35f);}
 public static void Impact(Vector3 pos,Color color,float scale){var flare=Bright(color,1.2f);flare.a=.5f;CombatFX.SpriteFlash(pos,"flare_01_a",flare,scale*1.35f,.16f);Sparks(pos,color,Mathf.Min(34,Mathf.RoundToInt(15*scale)),Mathf.Min(8,4*scale));CombatFX.Explosion(pos,color,scale*1.7f);}
 public static void Lightning(Vector3 from,Vector3 to,Color color){var go=new GameObject("Animated lightning arc");var arc=go.AddComponent<LightningArc>();arc.from=from;arc.to=to;arc.color=color;UnityEngine.Object.Destroy(go,.28f);}
 public static void Motes(Vector3 pos,Color color,float duration,int rate){rate=Mathf.Max(5,Mathf.RoundToInt(rate*TouchPresentation.ParticleBudget));
 var go=new GameObject("Rising energy wisps");go.transform.SetPositionAndRotation(pos+Vector3.up*.25f,Quaternion.Euler(-90,0,0));var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.loop=false;main.duration=duration;main.startLifetime=new ParticleSystem.MinMaxCurve(.35f,.65f);main.startSpeed=new ParticleSystem.MinMaxCurve(2,4);main.startSize=new ParticleSystem.MinMaxCurve(.035f,.09f);main.startColor=Bright(color,1.15f);FadeParticles(ps,color);main.simulationSpace=ParticleSystemSimulationSpace.World;var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Cone;shape.angle=18;shape.radius=.55f;var em=ps.emission;em.rateOverTime=rate;var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,1,1,0));var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=Spark;renderer.renderMode=ParticleSystemRenderMode.Stretch;renderer.lengthScale=2;renderer.velocityScale=.02f;ps.Play();UnityEngine.Object.Destroy(go,duration+1);
 }
 static void FadeParticles(ParticleSystem ps,Color color){var fade=ps.colorOverLifetime;fade.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.06f),new GradientAlphaKey(0,1)});fade.color=gradient;}
 public static void Sparks(Vector3 pos,Color color,int count,float speed){
 count=Mathf.Max(4,Mathf.RoundToInt(count*TouchPresentation.ParticleBudget));var go=new GameObject("Impact streaks");go.transform.position=pos;var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.loop=false;main.duration=.1f;main.startLifetime=new ParticleSystem.MinMaxCurve(.12f,.3f);main.startSpeed=new ParticleSystem.MinMaxCurve(speed*.6f,speed);main.startSize=new ParticleSystem.MinMaxCurve(.025f,.055f);main.startColor=Bright(color,1.15f);FadeParticles(ps,color);main.gravityModifier=.2f;main.simulationSpace=ParticleSystemSimulationSpace.World;var em=ps.emission;em.rateOverTime=0;em.SetBursts(new[]{new ParticleSystem.Burst(0,(short)count)});var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.12f;var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=Spark;renderer.renderMode=ParticleSystemRenderMode.Stretch;renderer.lengthScale=2.5f;renderer.velocityScale=.03f;ps.Play();UnityEngine.Object.Destroy(go,.65f);
 }
}
public class ChakraOrb:MonoBehaviour {
 public Vector3 destination;public Transform target;public Color color;public int hero;public Action hit;public LineRenderer[] ribbons;float t;
 void Update(){t+=Time.deltaTime;if(target)destination=target.position+Vector3.up;transform.position=Vector3.MoveTowards(transform.position,destination,Time.deltaTime*(hero==2?22:29));
 for(int j=0;j<ribbons.Length;j++){var line=ribbons[j];for(int i=0;i<line.positionCount;i++){float u=i/(float)(line.positionCount-1),a=u*Mathf.PI*4+t*(j==0?17:-14);var p=new Vector3(Mathf.Cos(a),Mathf.Sin(a),Mathf.Sin(u*Mathf.PI*2+j))*Mathf.Sin(u*Mathf.PI)*.26f;line.SetPosition(i,j==0?p:new Vector3(p.z,p.x,p.y));}}
 if(Vector3.Distance(transform.position,destination)<.1f){SkillVFX.Impact(destination,color,hero==2?1.6f:1.1f);if(hero==2){SkillVFX.Smoke(destination,color);PixelFX.PlayRezeBomb(destination,2.2f);}else if(hero==1){PixelFX.PlayChidoriBurst(destination,color,1.5f);}else{PixelFX.PlayRasenganImpact(destination,color,2f);}hit?.Invoke();Destroy(gameObject);}}
}
public class LightningArc:MonoBehaviour {
 public Vector3 from,to;public Color color;LineRenderer[] lines;float t,next;
 void Start(){lines=new LineRenderer[3];for(int k=0;k<3;k++){var go=new GameObject("Electrical branch");go.transform.SetParent(transform);var line=go.AddComponent<LineRenderer>();line.sharedMaterial=SkillVFX.Energy;line.positionCount=k==0?15:7;line.widthMultiplier=k==0?.07f:.035f;lines[k]=line;}Refresh();}
 void Refresh(){for(int k=0;k<3;k++){var line=lines[k];var a=k==0?from:Vector3.Lerp(from,to,k*.25f);var b=k==0?to:Vector3.Lerp(from,to,.75f)+UnityEngine.Random.insideUnitSphere*.9f;for(int i=0;i<line.positionCount;i++){float u=i/(float)(line.positionCount-1);line.SetPosition(i,Vector3.Lerp(a,b,u)+(i>0&&i<line.positionCount-1?UnityEngine.Random.insideUnitSphere*.18f:Vector3.zero));}}}
 void Update(){t+=Time.deltaTime;if(t>next){next=t+.035f;Refresh();}var c=color;c.a=Mathf.Clamp01(1-t/.28f);foreach(var line in lines){line.startColor=SkillVFX.Bright(c,1.1f);line.endColor=c;}}
}
public class LiberationSequence:MonoBehaviour {
 public int hero;public Vector3 forward;public Color color;float time;int burst;
 void Update(){time+=Time.deltaTime;if(burst>=3||time<burst*.13f)return;Vector3 side=Vector3.Cross(Vector3.up,forward);Vector3 center=transform.position+forward*(2.5f+burst*.7f)+Vector3.up*.9f;if(hero==1){center+=side*(burst-1)*1.5f;SkillVFX.Lightning(center+Vector3.up*6,center,color);SkillVFX.Impact(center,color,2.2f);PixelFX.PlayAmaterasu(center,2.5f);}else{center+=side*(burst-1)*.85f;SkillVFX.Impact(center,color,hero==2?3:2.2f);if(hero==2)PixelFX.PlayRezeBomb(center,3.4f);else{PixelFX.PlayRasenganImpact(center,color,3f);SkillVFX.Motes(transform.position+forward,color,.8f,90);}}burst++;}
}
public class HeroSkillWake:MonoBehaviour {
 public Transform actor;public Color color;public bool rocket;float next;
 void Update(){if(!actor){Destroy(gameObject);return;}if(Time.time<next)return;next=Time.time+.055f;var p=actor.position+Vector3.up*.7f;
 if(rocket){SkillVFX.Sparks(p,color,8,3);SkillVFX.Smoke(p,color);if(actor)PixelFX.PlayRocketTrail(p,actor.forward,color);}else{SkillVFX.Lightning(p-actor.forward*.6f,p+Vector3.up*.8f,color);SkillVFX.Motes(actor.position,color,.15f,40);}
 }
}
}


