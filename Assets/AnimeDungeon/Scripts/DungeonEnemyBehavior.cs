using UnityEngine;
namespace AnimeDungeon {
public partial class DungeonGame {
 bool HasRequiredEnemies(){foreach(var f in foes)if(!f.dead&&f.go&&!f.optional)return true;return false;}
 bool AmbientBehavior(Foe f,float dt,ref Vector3 delta,ref float distance){
  f.decoy=null;foreach(var clone in ShadowClone.All){if(!clone||clone.game!=this||clone.hp<=0)continue;float d=Vector3.Distance(f.go.transform.position,clone.transform.position);if(d<distance&&d<12){f.decoy=clone;distance=d;delta=clone.transform.position-f.go.transform.position;delta.y=0;}}
  if(Time.time<f.stagger){f.brain=EnemyBrainState.Stunned;return false;}
  var target=f.decoy?f.decoy.transform.position:player.transform.position;
  bool seen=distance<(f.skin&&f.skin.ranged?23:17)&&!Physics.Linecast(f.go.transform.position+Vector3.up,target+Vector3.up,1<<0,QueryTriggerInteraction.Ignore);
  if(seen){f.lastSeen=Time.time;f.brain=EnemyBrainState.Detect;foreach(var ally in foes)if(ally!=f&&!ally.dead&&ally.go&&Vector3.Distance(ally.go.transform.position,f.go.transform.position)<7)ally.lastSeen=Time.time;}
  if(!f.boss&&distance>25&&Time.time-f.lastSeen>4){f.brain=EnemyBrainState.Return;Vector3 home=f.home-f.go.transform.position;home.y=0;TurnFoe(f,home,dt,180);MoveFoe(f,home.magnitude>1?home.normalized*2:Vector3.zero,dt);AnimateFoe(f,"walk",home.magnitude>1?"walk":"idle");if(home.magnitude<1)f.hp=Mathf.Min(f.max,f.hp+f.max*dt*.15f);return true;}
  if(!f.boss&&Time.time-f.lastSeen>4&&!seen){f.brain=EnemyBrainState.Patrol;float phase=Time.time*.4f+f.go.GetInstanceID();Vector3 goal=f.home+new Vector3(Mathf.Sin(phase)*1.8f,0,Mathf.Cos(phase)*1.5f);Vector3 patrol=goal-f.go.transform.position;patrol.y=0;TurnFoe(f,patrol,dt,100);MoveFoe(f,patrol.sqrMagnitude>.2f?patrol.normalized*.85f:Vector3.zero,dt);AnimateFoe(f,"walk",f.anim.moveSpeed>.1f?"walk":"idle");return true;}
  if(!f.boss&&!f.attacking&&Time.time>=f.retreatAt&&(f.skin&&f.skin.ranged&&distance<4||f.rank==EnemyRank.Elite&&SkillRuntime&&SkillRuntime.Busy&&distance<3)){
   f.brain=EnemyBrainState.Retreat;var side=Vector3.Cross(Vector3.up,delta.normalized);MoveFoe(f,(-delta.normalized+side)*3.7f,dt);AnimateFoe(f,"run","walk");if(distance>4||Time.time%1<dt)f.retreatAt=Time.time+3;return true;
  }f.brain=f.attacking?EnemyBrainState.Attack:EnemyBrainState.Chase;return false;
 }
}
}
