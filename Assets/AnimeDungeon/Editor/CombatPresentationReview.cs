using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace AnimeDungeon {
// Runs the actual skill and pose components against stationary, high-HP targets.
// Actor placement, target HP and protection are test-only; damage is not forced.
[InitializeOnLoad] public static class CombatPresentationReview {
 const string Flag="AD.CombatPresentationReview",VisualKey="AD.CombatPresentationVisual";
 const string Output="Documentation/CombatPresentation";
 static readonly List<string> notes=new(),errors=new(),contacts=new();
 static readonly HashSet<string> ownedEffects=new(){"AbilityHoldVisual","AbilityBurstVisual","AbilityTransientLifetime","AnimeProjectile","CombatBurn","BombHelmet","ShadowClone"};
 static readonly BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
 static DungeonGame game;static IEnumerator routine;static bool finishing,visual;static int frame=-1,checks,skills,basicSteps,captures;
 static double started;static RenderTexture contact;static int contactRows,contactRow;static Vector3 arena;
 static CombatPresentationReview(){if(SessionState.GetBool(Flag,false))Subscribe();}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void IsolateProfile(){if(!SessionState.GetBool(Flag,false))return;CampaignProgress.BeginTest();for(int i=0;i<CampaignProgress.Scenes.Length;i++)CampaignProgress.Complete(i);GamePreferences.Set("AD.Audio.Master",0);}
 [MenuItem("Anime Dungeon/Combat/Review presentation (headless-compatible)")]public static void Run()=>Begin(false);
 [MenuItem("Anime Dungeon/Combat/Render skill phase sheets")]public static void RunVisual()=>Begin(true);
 static void Begin(bool render){
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode before starting combat review.");
  SessionState.SetBool(Flag,true);SessionState.SetBool(VisualKey,render);SessionState.SetInt("AD.CombatPresentationMip",QualitySettings.globalTextureMipmapLimit);
  EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);Subscribe();EditorApplication.isPlaying=true;
 }
 static void Subscribe(){visual=SessionState.GetBool(VisualKey,false);EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;started=EditorApplication.timeSinceStartup;}
 static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors.Add(message);}
 static void Check(bool passed,string label){checks++;if(!passed)throw new Exception(label);notes.Add(label);}
 static void Tick(){
  if(finishing)return;
  if(EditorApplication.timeSinceStartup-started>1200){Finish(false,"Review timed out.");return;}
  if(!EditorApplication.isPlaying||frame==Time.frameCount)return;frame=Time.frameCount;
  Time.captureDeltaTime=1f/60;HeadlessTestGraphics.Apply();
  try{routine??=Scenario();if(!routine.MoveNext())Finish(true,"");}catch(Exception ex){Finish(false,ex.ToString());}
 }
 static IEnumerator Frames(int count){for(int i=0;i<count;i++)yield return null;}
 static IEnumerator SimWait(float seconds){float end=Time.time+seconds;while(Time.time<end)yield return null;}
 static IEnumerator UntilAge(float age,float maxSeconds=8){float end=Time.time+maxSeconds;while(game.SkillRuntime.Cast!=null&&game.SkillRuntime.Cast.age<age&&Time.time<end)yield return null;if(Time.time>=end)throw new Exception("Cast clock failed to reach "+age);}
 static IEnumerator UntilIdle(float maxSeconds=8){float end=Time.time+maxSeconds;while(game.SkillRuntime.Busy&&Time.time<end)yield return null;Check(!game.SkillRuntime.Busy,"Action returns to idle without a stuck cast");}
 static void Place(Vector3 position){var cc=game.player.GetComponent<CharacterController>();cc.enabled=false;game.player.transform.position=position;game.player.transform.rotation=Quaternion.identity;cc.enabled=true;Physics.SyncTransforms();}
 static IEnumerator Fresh(int hero,float targetDistance=3.5f){
  game.enabled=true;game.selected=hero;game.Begin();game.enabled=false;foreach(var roaming in Object.FindObjectsByType<EnemyRespawnPoint>(FindObjectsSortMode.None))roaming.enabled=false;game.testing=true;game.movementProvider=()=>Vector2.zero;game.SendMessage("OnApplicationFocus",false);game.Show(DungeonGame.Screen.Play);
  foreach(var foe in game.foes)if(foe.go)Object.Destroy(foe.go);game.foes.Clear();
  Place(arena);typeof(DungeonGame).GetField("yaw",Hidden)?.SetValue(game,0f);
  // A surviving, immobile foe makes effects, homing and real impact damage observable.
  game.SpawnEnemy(arena+Vector3.forward*targetDistance,false,0);var target=game.foes[0];target.hp=target.max=100000;target.optional=true;game.hp=Mathf.Max(1,game.maxHp-50);game.energy=100;
  for(int i=0;i<4;i++)yield return null;
 }
 static float TargetHealth()=>game.foes.Count>0?game.foes[0].hp:0;
 static bool Finite(Vector3 p)=>!float.IsNaN(p.x)&&!float.IsNaN(p.y)&&!float.IsNaN(p.z)&&!float.IsInfinity(p.x)&&!float.IsInfinity(p.y)&&!float.IsInfinity(p.z);
 static void CheckPoseAndEffects(string label){
  foreach(string name in new[]{"Head","hand_l","hand_r","foot_l","foot_r"}){
   var bone=game.motion.Bone(name);if(!Finite(bone.position)||Vector3.Distance(game.player.transform.position,bone.position)>4)throw new Exception(label+": non-finite or implausible bone "+name+" at "+bone.position);
  }
  if(game.selected==1){
   var sword=game.player.GetComponentsInChildren<Transform>().FirstOrDefault(t=>t.name=="Kusanagi / hand-mounted blade");
   if(!sword)throw new Exception(label+": Sasuke sword missing");
   float length=Vector3.Distance(sword.TransformPoint(Vector3.down*.22f),sword.TransformPoint(Vector3.up*1.16f));float grip=Vector3.Distance(sword.position,game.motion.Bone("hand_r").position);
   if(Mathf.Abs(length-1.38f)>.03f||!game.SkillRuntime.pose.SwordStowed&&grip>.1f)throw new Exception(label+": sword scaled or detached; length="+length+" grip="+grip);
  }
  var effect=game.SkillRuntime.Cast?.effect;if(!effect)return;
  var scale=effect.transform.lossyScale;
  if(!Finite(scale)||Mathf.Max(Mathf.Abs(scale.x),Mathf.Abs(scale.y),Mathf.Abs(scale.z))>4)throw new Exception(label+": held effect inherited rig scale "+scale);
  foreach(var renderer in effect.GetComponentsInChildren<Renderer>())if(renderer.enabled&&renderer.gameObject.activeInHierarchy&&renderer is not ParticleSystemRenderer){
   if(!Finite(renderer.bounds.size)||renderer.bounds.size.magnitude>12)throw new Exception(label+": held effect has unbounded geometry "+renderer.name+" "+renderer.bounds.size);
  }
 }
 static int Orphans()=>Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).Count(c=>c&&ownedEffects.Contains(c.GetType().Name));
 static Vector3[] PosePoints()=>new[]{"hand_l","hand_r","foot_l","foot_r"}.Select(name=>game.player.transform.InverseTransformPoint(game.motion.Bone(name).position)).ToArray();
 static float PoseTravel(IList<Vector3[]> samples){float distance=0;for(int i=1;i<samples.Count;i++)for(int bone=0;bone<samples[i].Length;bone++)distance=Mathf.Max(distance,Vector3.Distance(samples[i-1][bone],samples[i][bone]));return distance;}
 static bool IsDamageSkill(HeroSkill skill)=>skill.damage>0&&skill.mechanic!=SkillMechanic.ShadowStep;
 static float SettleTime(HeroSkill skill)=>skill.mechanic==SkillMechanic.ShadowClones?8.5f:skill.mechanic==SkillMechanic.Amaterasu?4.6f:4.8f;
 static IEnumerator Scenario(){
  Directory.CreateDirectory(Output);for(int i=0;i<15;i++)yield return null;
  if(visual){Check(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null,"Visual mode has a real render device");QualitySettings.globalTextureMipmapLimit=1;}
  game=Object.FindFirstObjectByType<DungeonGame>();Check(game,"DungeonGame bootstrap available");arena=game.spawn.position+Vector3.forward*10;
  Check(CampaignProgress.TestMode,"Review profile is isolated before scene Start");
  int catalogCount=HeroSkillCatalog.Current.heroes.Sum(h=>h.skills.Length);notes.Add("Catalog skills="+catalogCount);
  for(int hero=0;hero<game.heroes.Length;hero++){
   var set=HeroSkillCatalog.Current.ForHero(hero);if(visual)StartContact(set.skills.Length+3);contactRow=0;
   for(int step=1;step<=3;step++){
    var reset=Fresh(hero,1.65f);while(reset.MoveNext())yield return null;
    float health=TargetHealth();Check(game.SkillRuntime.Basic(step),set.hero+" basic "+step+" starts");basicSteps++;
    float[] points={.075f,.25f,.46f};var samples=new List<Vector3[]>();
    for(int phase=0;phase<3;phase++){
     float goal=Time.time+Mathf.Max(0,points[phase]-(phase==0?0:points[phase-1]))/Mathf.Max(1,game.AttackSpeed);var wait=SimWait(goal-Time.time);while(wait.MoveNext()){CheckPoseAndEffects(set.hero+" basic "+step);yield return null;}
     samples.Add(PosePoints());notes.Add(set.hero+" basic "+step+" sample "+phase+" age="+game.SkillRuntime.ActionAge+" actor="+game.player.transform.position+" handL="+game.motion.Bone("hand_l").position+" handR="+game.motion.Bone("hand_r").position+" swordTip="+game.SkillRuntime.pose.SwordTip+" target="+CombatHit.Center(game.foes[0])+" occluded="+Physics.Linecast(game.motion.Bone("hand_l").position,CombatHit.Center(game.foes[0]),1<<0));if(visual)CapturePhase(set.hero+"_Basic"+step,phase);
    }
    var idle=UntilIdle();while(idle.MoveNext()){CheckPoseAndEffects(set.hero+" basic "+step);yield return null;}
    Check(TargetHealth()<health,set.hero+" basic "+step+" causes real contact damage");Check(PoseTravel(samples)>.035f,set.hero+" basic "+step+" visibly deforms limbs between phases; peak sample travel="+PoseTravel(samples));contactRow++;
   }
   foreach(var skill in set.skills){
    var reset=Fresh(hero);while(reset.MoveNext())yield return null;float health=TargetHealth();var phaseSamples=new List<Vector3[]>();
    Check(!string.IsNullOrEmpty(skill.animation)&&game.motion.HasClip(skill.animation),set.hero+" / "+skill.title+" animation clip resolves");
    Check(game.SkillRuntime.StartSkill(skill),set.hero+" / "+skill.title+" cast starts");skills++;
    var windup=UntilAge(skill.windup*.6f);while(windup.MoveNext()){CheckPoseAndEffects(skill.title+" windup");yield return null;}
    phaseSamples.Add(PosePoints());notes.Add(skill.title+" phase="+phaseSamples.Count+" age="+game.SkillRuntime.ActionAge+" actor="+game.player.transform.position+" hand="+game.motion.Bone("hand_r").position+" target="+CombatHit.Center(game.foes[0])+" hp="+TargetHealth());if(visual)CapturePhase(set.hero+"_"+skill.mechanic,0);
    // The same real clock must stop for animation and charging geometry on pause.
    var cast=game.SkillRuntime.Cast;float pausedAge=cast.age,pausedTime=Time.time;var charge=cast.effect;Vector3 effectPosition=charge?charge.transform.position:Vector3.zero;
    game.Show(DungeonGame.Screen.Pause);for(int i=0;i<8;i++)yield return null;
    Check(game.SkillRuntime.Cast==cast&&Mathf.Approximately(cast.age,pausedAge)&&Mathf.Approximately(Time.time,pausedTime),skill.title+" pause freezes cast clock");
    Check(!charge||Vector3.Distance(charge.transform.position,effectPosition)<.002f,skill.title+" pause freezes held effect");game.Show(DungeonGame.Screen.Play);
    var active=UntilAge(skill.windup+Mathf.Min(skill.active*.5f,.09f));while(active.MoveNext()){CheckPoseAndEffects(skill.title+" release");yield return null;}
    phaseSamples.Add(PosePoints());notes.Add(skill.title+" phase="+phaseSamples.Count+" age="+game.SkillRuntime.ActionAge+" actor="+game.player.transform.position+" hand="+game.motion.Bone("hand_r").position+" target="+CombatHit.Center(game.foes[0])+" hp="+TargetHealth());if(visual)CapturePhase(set.hero+"_"+skill.mechanic,1);
    var recovery=UntilAge(skill.windup+skill.active+skill.recovery*.6f);while(recovery.MoveNext()){CheckPoseAndEffects(skill.title+" recovery");yield return null;}
    phaseSamples.Add(PosePoints());notes.Add(skill.title+" phase="+phaseSamples.Count+" age="+game.SkillRuntime.ActionAge+" actor="+game.player.transform.position+" hand="+game.motion.Bone("hand_r").position+" target="+CombatHit.Center(game.foes[0])+" hp="+TargetHealth());if(visual)CapturePhase(set.hero+"_"+skill.mechanic,2);notes.Add(skill.title+" actor-space limb travel between sampled phases="+PoseTravel(phaseSamples)+" m");
    var idle=UntilIdle();while(idle.MoveNext()){CheckPoseAndEffects(skill.title);yield return null;}
    var settle=SimWait(SettleTime(skill));while(settle.MoveNext())yield return null;
    if(IsDamageSkill(skill))Check(TargetHealth()<health,skill.title+" causes real skill damage against the visible target");
    Check(game.IsPlaying,skill.title+" finishes without changing session screen");
    // Interrupt before release: no late ability spawn or held-object residue.
    reset=Fresh(hero);while(reset.MoveNext())yield return null;
    Check(game.SkillRuntime.StartSkill(skill),skill.title+" interruption scenario starts");var beforeRelease=UntilAge(skill.windup*.3f);while(beforeRelease.MoveNext())yield return null;
    var interruptedEffect=game.SkillRuntime.Cast?.effect;float beforeDamage=TargetHealth();game.SkillRuntime.Interrupt(true);for(int i=0;i<3;i++)yield return null;
    Check(!game.SkillRuntime.Busy&&game.SkillRuntime.Cast==null,skill.title+" forced interruption ends action");Check(!interruptedEffect,skill.title+" interruption cleans charging object");
    var noLate=SimWait(skill.windup+skill.active+.1f);while(noLate.MoveNext())yield return null;Check(Mathf.Approximately(TargetHealth(),beforeDamage),skill.title+" interrupted windup cannot apply late damage");
    // Cancel after its declared window must also stop pose/trail and queued work.
    Check(game.SkillRuntime.StartSkill(skill),skill.title+" cancellation scenario starts");
    var cancellable=UntilAge(Mathf.Min(skill.cancelAfter+.025f,skill.windup+skill.active+skill.recovery-.04f));while(cancellable.MoveNext())yield return null;
    if(game.SkillRuntime.Busy){var cancelledEffect=game.SkillRuntime.Cast?.effect;Check(game.SkillRuntime.CanCancel&&game.SkillRuntime.Cancel(),skill.title+" declared cancel window is usable");for(int i=0;i<2;i++)yield return null;Check(!game.SkillRuntime.Busy&&!cancelledEffect,skill.title+" cancel clears held effect and action");}
    game.ReturnToMainMenu();for(int i=0;i<5;i++)yield return null;Check(Orphans()==0,skill.title+" menu/retry cleanup removes owned effects");contactRow++;
   }
   // Buffered basic attacks cannot survive a dodge/cancel.
   var fresh=Fresh(hero,1.65f);while(fresh.MoveNext())yield return null;Check(game.SkillRuntime.Basic(1),set.hero+" queued cancel scenario starts");
   var queueWait=SimWait(.32f);while(queueWait.MoveNext())yield return null;game.SkillRuntime.BufferBasic();Check(game.SkillRuntime.Cancel(),set.hero+" basic cancels");var queueDrain=SimWait(.9f);while(queueDrain.MoveNext())yield return null;
   Check(!game.SkillRuntime.Busy,set.hero+" queued basic does not restart after cancel");Check(!game.player.GetComponentsInChildren<TrailRenderer>().Any(t=>t.emitting),set.hero+" cancellation stops blade trails");
   // Input-facing default slot still consumes MP and respects cooldown/pause.
   fresh=Fresh(hero);while(fresh.MoveNext())yield return null;var equipped=game.Skill(0);float mp=game.energy;Check(game.UseSkill(0),set.hero+" default skill input accepts cast");Check(Mathf.Abs(game.energy-(mp-equipped.mp))<.01f,set.hero+" input skill consumes declared MP once");Check(!game.UseSkill(0),set.hero+" input rejects repeated skill during cooldown");game.SkillRuntime.Interrupt(true);
   game.Show(DungeonGame.Screen.Pause);float pauseMP=game.energy;Check(!game.UseSkill(0)&&Mathf.Approximately(game.energy,pauseMP),set.hero+" pause blocks skill costs");game.ReturnToMainMenu();for(int i=0;i<5;i++)yield return null;
   if(visual)SaveContact(set.hero);
  }
  Check(skills==catalogCount,"All catalog skills reviewed");Check(basicSteps==game.heroes.Length*3,"All three basic steps reviewed for every hero");
 }
 static void StartContact(int rows){contactRows=rows;contact=new RenderTexture(1080,rows*360,24);contact.Create();var old=RenderTexture.active;RenderTexture.active=contact;GL.Clear(true,true,new Color(.025f,.035f,.055f));RenderTexture.active=old;}
 static void CapturePhase(string name,int phase){
  var camera=game.view;var previous=camera.targetTexture;var rect=camera.rect;var pos=camera.transform.position;var rot=camera.transform.rotation;float fov=camera.fieldOfView,aspect=camera.aspect;bool orthographic=camera.orthographic;int culling=camera.cullingMask;
  try{
   // A three-quarter front view keeps anatomy, hands and weapon readable at full size.
   var actor=game.player.transform;camera.transform.position=actor.position+actor.right*2.65f+actor.forward*2.65f+Vector3.up*1.5f;camera.transform.LookAt(actor.position+Vector3.up*1.02f+actor.forward*.15f);camera.fieldOfView=37;camera.aspect=1;camera.orthographic=false;camera.cullingMask&=~(1<<10);camera.targetTexture=contact;
   camera.rect=new Rect(phase/3f,1-(contactRow+1f)/contactRows,1f/3,1f/contactRows);camera.Render();
   var active=RenderTexture.active;RenderTexture.active=contact;var tile=new Texture2D(360,360,TextureFormat.RGB24,false);tile.ReadPixels(new Rect(phase*360,(contactRows-contactRow-1)*360,360,360),0,0);tile.Apply();File.WriteAllBytes(Output+"/"+name+"_"+new[]{"Windup","Active","Recovery"}[phase]+".png",tile.EncodeToPNG());Object.Destroy(tile);RenderTexture.active=active;captures++;
  }finally{camera.targetTexture=previous;camera.rect=rect;camera.fieldOfView=fov;camera.aspect=aspect;camera.orthographic=orthographic;camera.cullingMask=culling;camera.transform.SetPositionAndRotation(pos,rot);}
 }
 static void SaveContact(string hero){var active=RenderTexture.active;RenderTexture.active=contact;var image=new Texture2D(contact.width,contact.height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,contact.width,contact.height),0,0);image.Apply();var path=Output+"/"+hero+"_Phases.png";File.WriteAllBytes(path,image.EncodeToPNG());contacts.Add(path+"; rows: basic 1/2/3 then catalog skill order; columns: windup/active/recovery");Object.Destroy(image);RenderTexture.active=active;contact.Release();Object.Destroy(contact);contact=null;}
 static void Finish(bool passed,string reason){
  if(finishing)return;finishing=true;SessionState.SetBool(Flag,false);SessionState.SetBool(VisualKey,false);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;
  Time.captureDeltaTime=0;QualitySettings.globalTextureMipmapLimit=SessionState.GetInt("AD.CombatPresentationMip",0);if(game)game.enabled=true;CampaignProgress.EndTest();GamePreferences.ResetTest();if(contact){contact.Release();Object.Destroy(contact);contact=null;}
  Directory.CreateDirectory(Output);bool success=passed&&errors.Count==0;string report="Passed="+success+"\nUTC="+DateTime.UtcNow.ToString("O")+"\nGraphics="+SystemInfo.graphicsDeviceName+"\nVisual="+visual+"\nSkillCount="+skills+"\nBasicSteps="+basicSteps+"\nChecks="+checks+"\nCaptures="+captures+"\nMethod=Runtime cast/pose/VFX and real impact damage against stationary high-HP targets; protected player and authored arena placement; not balance or traversal testing; enemy rendering hidden only in pose sheets for readability\nProfile=TestMode isolated before StartCampaign\nReason="+reason+"\n"+string.Join("\n",notes)+"\nCONTACT SHEETS\n"+string.Join("\n",contacts)+"\nERRORS\n"+string.Join("\n",errors.Distinct());
  File.WriteAllText(Output+"/"+(visual?"VisualReport.txt":"RuntimeReport.txt"),report);Debug.Log("COMBAT_PRESENTATION_"+(success?"PASS":"FAIL"));EditorTaskBridge.Finish(success);
 }
}
}
