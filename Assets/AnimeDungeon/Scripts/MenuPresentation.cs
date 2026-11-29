using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace AnimeDungeon {
public class MenuPresentation:MonoBehaviour {
 DungeonGame game;Volume volume;VolumeProfile profile;ParticleSystem dust;Material dustMaterial;float time;MenuRealmStage realm;
 void Start(){game=GetComponent<DungeonGame>();var post=new GameObject("Menu cinematic grading");post.transform.SetParent(transform);volume=post.AddComponent<Volume>();volume.isGlobal=true;volume.priority=80;profile=ScriptableObject.CreateInstance<VolumeProfile>();volume.sharedProfile=profile;var color=profile.Add<ColorAdjustments>(true);color.postExposure.value=.08f;color.contrast.value=12;color.saturation.value=8;var bloom=profile.Add<Bloom>(true);bloom.intensity.value=.35f;bloom.threshold.value=1.1f;var vignette=profile.Add<Vignette>(true);vignette.intensity.value=.22f;vignette.smoothness.value=.65f;
 var go=new GameObject("Menu drifting fireflies");go.transform.SetParent(transform);go.transform.position=new Vector3(1,1.7f,6);dust=go.AddComponent<ParticleSystem>();dust.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=dust.main;main.loop=true;main.startLifetime=5;main.startSize=new ParticleSystem.MinMaxCurve(.018f,.04f);main.startSpeed=.15f;main.maxParticles=80;main.startColor=new Color(1,.76f,.38f,.55f);main.simulationSpace=ParticleSystemSimulationSpace.World;var shape=dust.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(12,3,15);var emission=dust.emission;emission.rateOverTime=9;var velocity=dust.velocityOverLifetime;velocity.enabled=true;velocity.y=.12f;var fade=dust.colorOverLifetime;fade.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(.8f,.25f),new GradientAlphaKey(0,1)});fade.color=gradient;dustMaterial=new Material(Resources.Load<Material>("VFX/AtlasTemplate"));dustMaterial.mainTexture=Resources.Load<Texture2D>("VFX/flare_01_a");dust.GetComponent<ParticleSystemRenderer>().sharedMaterial=dustMaterial;}
 void LateUpdate(){
 if(!game)return;
 bool mainMenu=game.screen==DungeonGame.Screen.Menu;
 if(mainMenu&&SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Null){
   if(realm==null)realm=new MenuRealmStage(game,transform);
   realm.SetVisible(true);realm.Animate(Time.unscaledDeltaTime);
   volume.enabled=false;if(dust.isPlaying)dust.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
   return;
 }
 realm?.SetVisible(false);
 bool visible=!game.CombatSession&&(game.screen==DungeonGame.Screen.Chapters||game.screen==DungeonGame.Screen.Settings);
 volume.enabled=visible;
 if(!visible){if(dust.isPlaying)dust.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);return;}
 if(!dust.isPlaying)dust.Play();time+=Time.unscaledDeltaTime;
 float orbit=Mathf.Sin(time*.09f);Vector3 eye=new Vector3(1.2f+orbit*.5f,2.8f+Mathf.Sin(time*.13f)*.10f,-3.5f+Mathf.Cos(time*.08f)*.3f);
 game.view.transform.position=eye;game.view.transform.LookAt(new Vector3(.1f+orbit*.3f,2.15f,18));game.view.fieldOfView=55;
 }

 void OnDisable(){realm?.SetVisible(false);if(volume)volume.enabled=false;if(dust)dust.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}
 void OnDestroy(){realm?.Dispose();if(profile){foreach(var component in profile.components)if(component)Destroy(component);Destroy(profile);}if(dustMaterial)Destroy(dustMaterial);}
}
}
