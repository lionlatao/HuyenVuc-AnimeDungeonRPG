using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace AnimeDungeon {
[InitializeOnLoad]public static class CombatRegressionReview {
 const string Flag="AD.CombatRegressionReview";
 static readonly List<string> passed=new(),failed=new();static DungeonGame game;static IEnumerator routine;static int frame=-1;static double started;static bool finishing;static Vector3 arena;
 [Serializable]class Report {public bool success;public string utc,method;public int checks;public string[] passed,failed;}
 static CombatRegressionReview(){if(SessionState.GetBool(Flag,false))Subscribe();}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Boot(){if(SessionState.GetBool(Flag,false)){CampaignProgress.BeginTest();for(int c=0;c<CampaignProgress.Scenes.Length;c++)CampaignProgress.Complete(c);}}
 public static void Run(){SessionState.SetBool(Flag,true);EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);Subscribe();EditorApplication.isPlaying=true;}
 static void Subscribe(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;started=EditorApplication.timeSinceStartup;}
 static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)failed.Add(message);}
 static void Check(bool ok,string message){(ok?passed:failed).Add(message);}
 static void Tick(){if(finishing)return;if(EditorApplication.timeSinceStartup-started>180){failed.Add("Timeout");Finish();return;}if(!EditorApplication.isPlaying||frame==Time.frameCount)return;frame=Time.frameCount;HeadlessTestGraphics.Apply();try{routine??=Scenario();if(!routine.MoveNext())Finish();}catch(Exception e){failed.Add(e.ToString());Finish();}}
 static IEnumerator Fresh(int hero){
  Time.captureDeltaTime=1f/60;game.enabled=true;game.selected=hero;game.Begin();game.enabled=false;game.testing=true;game.movementProvider=()=>Vector2.zero;game.Show(DungeonGame.Screen.Play);
  foreach(var point in Object.FindObjectsByType<EnemyRespawnPoint>(FindObjectsSortMode.None))point.enabled=false;
  foreach(var foe in game.foes)if(foe.go)Object.Destroy(foe.go);game.foes.Clear();var cc=game.player.GetComponent<CharacterController>();cc.enabled=false;game.player.transform.SetPositionAndRotation(arena,Quaternion.identity);cc.enabled=true;Physics.SyncTransforms();for(int i=0;i<3;i++)yield return null;
 }
 static SkillCast Cast(SkillMechanic mechanic,float age)=>new SkillCast{game=game,runner=game.SkillRuntime,data=game.SkillSet.skills.First(s=>s.mechanic==mechanic),age=age,start=game.player.transform.position,forward=Vector3.forward,hand=game.motion.Bone("hand_r")};
 static IEnumerator Scenario(){
  Time.captureDeltaTime=1f/60;for(int i=0;i<15;i++)yield return null;game=Object.FindFirstObjectByType<DungeonGame>();arena=game.spawn.position+Vector3.forward*10;Check(CampaignProgress.TestMode,"Fixture is isolated from player progress");
  for(int hero=0;hero<3;hero++){
   var setup=Fresh(hero);while(setup.MoveNext())yield return null;
   var mechanic=hero==0?SkillMechanic.Rasengan:hero==1?SkillMechanic.Chidori:SkillMechanic.Rocket;var c=Cast(mechanic,0);c.age=c.data.windup+c.data.active+.1f;
   Vector3 before=game.player.transform.position;IHeroAbility ability=hero==0?(IHeroAbility)new NarutoAbilities():hero==1?new SasukeAbilities():new RezeAbilities();ability.Tick(c,c.age);
   float distance=Vector3.Distance(before,game.player.transform.position),expected=c.data.active*(hero==0?11:15);
   Check(Mathf.Abs(distance-expected)<.15f,mechanic+" preserves active movement after a frame skips the whole active window (actual="+distance+", expected="+expected+")");
   if(c.effect)Object.Destroy(c.effect);
  }
  foreach(var mechanic in new[]{SkillMechanic.ChainBomb,SkillMechanic.BombRain}){
   var setup=Fresh(2);while(setup.MoveNext())yield return null;var c=Cast(mechanic,0);c.age=c.data.windup+c.data.active+c.data.recovery+.1f;var ability=new RezeAbilities();ability.Tick(c,c.age);
   Check(c.emitted==c.data.hits,mechanic+" emits all scheduled pulses after a stalled frame (actual="+c.emitted+", expected="+c.data.hits+")");
   if(c.emitted==c.data.hits){ability.Tick(c,0);Check(c.emitted==c.data.hits,mechanic+" does not repeat completed pulses");}
  }
  {
   var setup=Fresh(1);while(setup.MoveNext())yield return null;game.SpawnEnemy(arena+Vector3.forward*4,false,0);var foe=game.foes[0];foe.hp=foe.max=10000;foe.optional=true;
   typeof(DungeonGame).GetProperty("LockedTarget").SetValue(game,foe);
   var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.name="Regression line-of-sight wall";wall.transform.position=arena+Vector3.forward*2+Vector3.up;wall.transform.localScale=new Vector3(3,4,.5f);Physics.SyncTransforms();
   Check(Physics.Linecast(game.player.transform.position+Vector3.up,CombatHit.Center(foe),1<<0),"Fixture wall actually blocks target visibility");
   Check(game.FindCombatTarget(20)==null,"Locked target behind a wall cannot bypass visibility checks");
   var c=Cast(SkillMechanic.Amaterasu,1);new SasukeAbilities().Tick(c,1);Check(!foe.go.GetComponent<CombatBurn>(),"Amaterasu cannot attach damage through the occluding wall");
   Object.Destroy(wall);for(int i=0;i<3;i++)yield return null;Physics.SyncTransforms();Check(game.FindCombatTarget(20)==foe,"Visible locked target is still preferred");
  }
  {
   var setup=Fresh(1);while(setup.MoveNext())yield return null;game.SpawnEnemy(arena+Vector3.forward*4,false,0);var foe=game.foes[0];foe.hp=foe.max=10000;foe.optional=true;
   var data=new HeroSkill{mechanic=SkillMechanic.Fireball,projectileSpeed=30,radius=.5f,damage=40,color=Color.red,knockback=0,stun=0};
   var projectile=new GameObject("Regression fast projectile").AddComponent<AnimeProjectile>();projectile.game=game;projectile.actor=game.player;projectile.skill=data;projectile.from=arena+Vector3.up;projectile.destination=arena+Vector3.forward*12+Vector3.up;projectile.radius=data.radius;projectile.damage=data.damage;projectile.transform.position=projectile.from;
   Time.captureDeltaTime=.75f;yield return null;yield return null;Time.captureDeltaTime=1f/60;
   Check(foe.hp<10000,"Fast projectile damages the first crossed target instead of exploding beyond it");
  }
  game.hp=20;ProfileStore.SetInt("AD.Inventory.Flasks",2);Check(CombatInventory.Drink(game)&&game.hp==70&&CombatInventory.Flasks==1,"Healing flask consumes one charge and restores exactly 50 HP");game.hp=game.maxHp;Check(!CombatInventory.Drink(game)&&CombatInventory.Flasks==1,"Full-health player cannot waste a healing flask");
  ProfileStore.SetInt("AD.Inventory.Coins",50000);ProfileStore.SetInt("AD.Inventory.Armor",9);int coins=CombatInventory.Coins;
  Check(!CombatInventory.Buy("Armor")&&CombatInventory.Coins==coins&&CombatInventory.Armor==9,"Buying armor beyond its effective cap does not charge currency");
  coins=CombatInventory.Coins;Check(!CombatInventory.Buy("Unknown")&&CombatInventory.Coins==coins&&!ProfileStore.HasKey("AD.Inventory.Unknown"),"Unknown shop product cannot charge currency or create a save key");
  ProfileStore.SetInt("AD.Inventory.Armor",9);game.OpenShop();var capButton=Object.FindObjectsByType<Button>(FindObjectsSortMode.None).First(b=>b.name=="Shop.Buy.2");Check(!capButton.interactable,"Shop disables max-level armor purchase");
  ProfileStore.SetInt("AD.Inventory.WeaponEquipped",0);ProfileStore.SetInt("AD.Inventory.ArmorEquipped",0);game.OpenInventory();Check(!Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Any(t=>t.gameObject.activeInHierarchy&&t.text.Contains("đang trang bị")),"Inventory does not claim removed equipment is worn");
 }
 static void Finish(){
  if(finishing)return;finishing=true;SessionState.SetBool(Flag,false);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;Time.captureDeltaTime=0;CampaignProgress.EndTest();
  Directory.CreateDirectory("Documentation/Quota03");var report=new Report{success=failed.Count==0,utc=DateTime.UtcNow.ToString("O"),method="Real runtime abilities, synthetic stalled frames, occluding wall, projectile contact and isolated shop data; no balance/traversal/FPS claim",checks=passed.Count+failed.Count,passed=passed.ToArray(),failed=failed.ToArray()};File.WriteAllText("Documentation/Quota03/CombatRegression.json",JsonUtility.ToJson(report,true));Debug.Log("COMBAT_REGRESSION_"+(report.success?"PASS":"FAIL"));EditorTaskBridge.Finish(report.success);
 }
}
}
