using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace AnimeDungeon {
// Exercises the production cast paths at a fixed simulation step, with real hero/enemy assets and full WAV bank validation.
[InitializeOnLoad] public static class SkillReview {
 static DungeonGame game;static int frame,last=-1,hero,action,stage;static float since,health,health2;static bool errors,captured;static readonly List<string> checks=new();
 static readonly string[] actions={"Combo","Q","E","R","F"};
 static SkillReview(){if(SessionState.GetBool("AD.SkillReview",false)){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}}
 public static void Run(){QualitySettings.globalTextureMipmapLimit=1;HeadlessTestGraphics.Apply();Time.captureDeltaTime=1f/60;EditorSceneManager.OpenScene("Assets/AnimeDungeon/Scenes/MainMenu.unity");SessionState.SetBool("AD.SkillReview",true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
 static void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors=true;}
 static void Check(bool pass,string text){if(!pass)throw new Exception(text);checks.Add(text);Debug.Log("SKILL_PASS "+text);}
 static void StartHero(){
  game.Select(hero);game.Begin();game.testing=true;game.movementProvider=()=>Vector2.zero;game.SendMessage("OnApplicationFocus",false);
  foreach(var point in UnityEngine.Object.FindObjectsByType<EnemyRespawnPoint>(FindObjectsSortMode.None))point.enabled=false;
  var victim=game.foes[0];foreach(var other in game.foes.Skip(2))UnityEngine.Object.Destroy(other.go);game.foes.RemoveRange(2,game.foes.Count-2);
  victim.controller.enabled=false;victim.go.transform.position=game.player.transform.position+Vector3.forward*2.2f;victim.controller.enabled=true;victim.hp=victim.max=5000;victim.stagger=Time.time+100;
  var secondary=game.foes[1];secondary.controller.enabled=false;secondary.go.transform.position=game.player.transform.position+new Vector3(3.2f,0,2.2f);secondary.controller.enabled=true;secondary.hp=secondary.max=5000;secondary.stagger=Time.time+100;
  since=Time.time;stage=2;action=0;
 }
 static void Tick(){
  if(!EditorApplication.isPlaying||last==Time.frameCount)return;last=Time.frameCount;frame++;Time.captureDeltaTime=1f/60;HeadlessTestGraphics.Apply();
  try{
   if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)foreach(var camera in Camera.allCameras)camera.enabled=false;
   if(game)foreach(var f in game.foes)f.stagger=Time.time+100;
   if(stage==0&&frame>40){
    game=UnityEngine.Object.FindFirstObjectByType<DungeonGame>();CampaignProgress.BeginTest();
    for(int c=0;c<CampaignProgress.Scenes.Length;c++)CampaignProgress.Complete(c);
    var allSkills=HeroSkillCatalog.Current.heroes.SelectMany((h,hi)=>HeroSkillCatalog.Current.ForHero(hi).skills).ToArray();
    Check(allSkills.Length==21&&allSkills.Select(s=>s.icon).Where(ic=>ic!=null).Distinct().Count()==21&&game.names.SequenceEqual(new[]{"Naruto","Sasuke","Reze"})&&game.heroes.Length==3&&game.portraits.Length==3,"Three hero roster, 21 unique skill icons and portrait references");
    foreach(var sk in allSkills){
     Check(!string.IsNullOrEmpty(sk.castSfx)&&CombatAudio.Get(sk.castSfx)!=null,"Skill castSfx valid: "+sk.title+" -> "+sk.castSfx);
     Check(!string.IsNullOrEmpty(sk.impactSfx)&&CombatAudio.Get(sk.impactSfx)!=null,"Skill impactSfx valid: "+sk.title+" -> "+sk.impactSfx);
     if(!string.IsNullOrEmpty(sk.windupSfx))Check(CombatAudio.Get(sk.windupSfx)!=null,"Skill windupSfx valid: "+sk.title+" -> "+sk.windupSfx);
    }
    foreach(var name in CombatAudio.Names()){
     var clip=Resources.Load<AudioClip>("CombatAudio/"+name);
     Check(clip&&clip.samples>1000&&clip.frequency==CombatAudio.Rate,"WAV resource loads: "+name);
    }
    foreach(var sheet in new[]{"fire-wall","wind-burst","spark","heal","level-up"}){
     Check(PixelFX.GetMaterial(sheet)!=null,"PixelFX sheet material resolves: "+sheet);
    }
    game.OpenSelect();game.Select(2);since=Time.time;stage=1;
   }
   else if(stage==1&&Time.time-since>.65f){VisualProbe.Capture("CharacterSelect_ThreeHeroes");StartHero();}
   else if(stage==2&&Time.time-since>.7f){
    var victim=game.foes[0];victim.hp=victim.max=5000;health=victim.hp;
    var secondary=game.foes[1];secondary.hp=secondary.max=5000;health2=secondary.hp;
    game.energy=100;Array.Clear(game.cooldown,0,4);
    var cc=game.player.GetComponent<CharacterController>();cc.enabled=false;game.player.transform.SetPositionAndRotation(game.spawn.position,Quaternion.identity);cc.enabled=true;
    float dist=action==0?1.6f:2.4f;
    victim.controller.enabled=false;victim.go.transform.position=game.player.transform.position+Vector3.forward*dist;victim.controller.enabled=true;
    secondary.controller.enabled=false;secondary.go.transform.position=game.player.transform.position+new Vector3(3.4f,0,dist);secondary.controller.enabled=true;
    Physics.SyncTransforms();
    if(action==0)game.Attack();
    else{
     game.hp=60;
     Check(game.UseSkill(action-1),game.names[hero]+" "+actions[action]+" casts");
     Check(game.motion.HasClip(game.Skill(action-1).animation),game.names[hero]+" animation exists "+game.Skill(action-1).animation);
     Check(!game.UseSkill(action-1),game.names[hero]+" "+actions[action]+" cooldown blocks repeat");
     Check(Mathf.Abs(game.energy-(100-game.Skill(action-1).mp))<.01f,"Energy cost "+actions[action]);
    }
    since=Time.time;captured=false;stage=3;
   }
   else if(stage==3){
    float t=Time.time-since;
    float settle=(action==2&&hero==0)?1.85f:(action==3)?1.55f:.95f;
    float captureAt=action==1?.25f:action==3?.45f:action==4?.35f:.18f;
    if(t>=captureAt&&!captured){captured=true;VisualProbe.Capture(game.names[hero]+"_New_"+actions[action]);}
    if(t>settle){
     if(action==0){
      float expected=game.HeroAttack(1);
      Check(Mathf.Abs((health-game.foes[0].hp)-expected)<.05f,game.names[hero]+" Combo step 1 actual damage = "+expected+" (got "+(health-game.foes[0].hp)+")");
     }else if(action<4){
      var sk=game.Skill(action-1);
      if(sk.mechanic==SkillMechanic.ShadowClones){
       Check((health-game.foes[0].hp)>0f,game.names[hero]+" ShadowClones summoned and damaged target");
       for(int i=ShadowClone.All.Count-1;i>=0;i--)if(ShadowClone.All[i])UnityEngine.Object.Destroy(ShadowClone.All[i].gameObject);
       ShadowClone.All.Clear();
      }else{
       Check(Mathf.Abs((health-game.foes[0].hp)-sk.damage)<.05f,game.names[hero]+" "+actions[action]+" actual damage = "+sk.damage+" (got "+(health-game.foes[0].hp)+")");
      }
     }else{
      var sk=game.Skill(3);
      Check(Mathf.Abs(game.hp-(60+sk.heal))<.05f,game.names[hero]+" F actual recovery = "+sk.heal+" (hp="+game.hp+")");
     }
     since=Time.time;
     if(++action<5)stage=2;
     else if(++hero<3)StartHero();
     else{since=Time.time;stage=4;}
    }
   }
   else if(stage==4&&Time.time-since>2.5f){
    Check(UnityEngine.Object.FindObjectsByType<AnimeProjectile>(FindObjectsSortMode.None).Length==0&&UnityEngine.Object.FindObjectsByType<ChakraOrb>(FindObjectsSortMode.None).Length==0&&UnityEngine.Object.FindObjectsByType<LightningArc>(FindObjectsSortMode.None).Length==0,"Projectiles and timed VFX clean up");
    Finish();
   }
   if(frame>4800)throw new Exception("Skill review timeout stage "+stage);
  }catch(Exception e){Debug.LogException(e);Finish(false);}
 }
 static void Finish(bool success=true){CampaignProgress.EndTest();SessionState.SetBool("AD.SkillReview",false);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;bool pass=success&&!errors;File.WriteAllText("Documentation/SkillReviewReport.txt","Passed="+pass+"\nGraphics="+SystemInfo.graphicsDeviceType+"\nTestTextureMipmapLimit="+QualitySettings.globalTextureMipmapLimit+"\n"+string.Join("\n",checks));Debug.Log("SKILL_REVIEW_"+(pass?"PASS":"FAIL"));EditorApplication.Exit(pass?0:1);}
}
}
