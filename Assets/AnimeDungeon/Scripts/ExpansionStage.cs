using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AnimeDungeon {
// Small authored encounter/objective director. Original three chapters keep their
// wave progression; only scenes that reference this component use exploration.
public class ExpansionStage:MonoBehaviour {
 [Serializable]public class Objective {
  public string title;public Transform marker;public GameObject glow;public Transform[] guards;
  [NonSerialized]public bool spawned;
  [NonSerialized]public List<DungeonGame.Foe> enemies=new();
 }
 public Objective[] objectives=Array.Empty<Objective>();
 public Transform bossCheckpoint,bossTrigger,chest;
 public GameObject gate,chestLid;
 public string missionLabel="Phá phong ấn";
 public float bossHealth=1100,mobHealth=140,bossDamage=28;
 public float bossRadius=7;
 DungeonGame game;int mask;bool active,bossSpawned,chestGuardSpawned;
 public Vector3 GuidanceTarget {get{
  if(!game||!game.player||GateOpen||NearestObjective(float.MaxValue)<0)return bossTrigger.position;
  Vector3 raw=objectives[NearestObjective(float.MaxValue)].marker.position;
  if(game.LevelIndex==6&&Mathf.Abs(raw.x)>9f&&Mathf.Abs(game.player.transform.position.x)<8.5f&&Mathf.Abs(game.player.transform.position.z-raw.z)>6.5f)
   return new Vector3(Mathf.Sign(raw.x)*3.5f,raw.y,raw.z);
  return raw;
 }}
 public int Completed {get{int n=0;for(int i=0;i<objectives.Length;i++)if((mask&(1<<i))!=0)n++;return n;}}
 public bool GateOpen=>Completed==objectives.Length;
 public bool CanInteractNow=>active&&game&&game.IsPlaying&&game.player&&((NearChest&&!ChestClaimed)||NearestObjective(3.6f)>=0);
 public string ObjectiveText=>bossSpawned?"Vượt qua thủ lĩnh":missionLabel+"  "+Completed+" / "+objectives.Length;
 public string DetailText {get{
  if(!game||!game.player)return "";
  if(NearChest&&!ChestClaimed)return TouchPresentation.Enabled?"Chạm TƯƠNG TÁC để mở rương":"G · Mở rương kho báu";
  int near=NearestObjective(3);
  if(near>=0)return GuardsAlive(near)?"Hạ quái canh giữ trước khi tương tác":(TouchPresentation.Enabled?"Chạm TƯƠNG TÁC · ":"G · ")+objectives[near].title;
  if(GateOpen)return "Cổng đã mở · Tiến đến thủ lĩnh";
  int next=NearestObjective(float.MaxValue);return next>=0?objectives[next].title+" · "+Mathf.CeilToInt(Vector3.Distance(game.player.transform.position,objectives[next].marker.position))+" m":"";
 }}
 public bool ChestClaimed=>game&&ExpansionSave.Read(game.LevelIndex,"Chest")!=0;
 bool NearChest=>chest&&game&&game.player&&Vector3.Distance(game.player.transform.position,chest.position)<3;
 public void BeginRun(DungeonGame owner,int phase){
  game=owner;active=true;bossSpawned=false;chestGuardSpawned=false;
  mask=(game.ResumingRun?ExpansionSave.Read(game.LevelIndex,"Objectives"):0)&((1<<objectives.Length)-1);
  if(phase>=3)mask=(1<<objectives.Length)-1;
  foreach(var objective in objectives){objective.spawned=false;objective.enemies.Clear();}
  game.wave=GateOpen?2:1;RefreshVisuals();
  ProfileStore.Transaction(()=>{ExpansionSave.Write(game.LevelIndex,"Objectives",mask);game.ExpansionCheckpoint(GateOpen?3:1);});
  game.Notify(GateOpen?"Điểm nghỉ trước thủ lĩnh · Cổng đã mở.":missionLabel+" · G để tương tác gần mục tiêu.");
 }
 public void EndRun(){active=false;}
 public void TickRun(){
  if(!active||!game.IsPlaying||!game.player)return;
  for(int i=0;i<objectives.Length;i++){
   var objective=objectives[i];if((mask&(1<<i))!=0||objective.spawned)continue;
   if(Vector3.Distance(game.player.transform.position,objective.marker.position)<15){
    objective.spawned=true;for(int j=0;j<objective.guards.Length;j++){game.SpawnEnemy(objective.guards[j].position,false,j);var foe=game.foes[game.foes.Count-1];ConfigureGuard(foe,j);objective.enemies.Add(foe);}
   }
  }
  if(chest&&!ChestClaimed&&!chestGuardSpawned&&Vector3.Distance(game.player.transform.position,chest.position)<12){chestGuardSpawned=true;game.SpawnEnemy(chest.position+Vector3.right*3,false,1);var guard=game.foes[game.foes.Count-1];ConfigureGuard(guard,1);guard.optional=true;}
  if(Keyboard.current!=null&&Keyboard.current.gKey.wasPressedThisFrame)TryInteract();
  if(GateOpen&&!bossSpawned&&Vector3.Distance(game.player.transform.position,bossTrigger.position)<bossRadius){
   bossSpawned=true;game.wave=3;game.ExpansionCheckpoint(3);game.SpawnEnemy(game.layout.bossPosition,true,0);game.Notify("Thủ lĩnh xuất hiện · "+game.BossName);
  }
 }
 public bool TryInteract(){
  if(!active||!game.IsPlaying||!game.player)return false;
  if(NearChest&&!ChestClaimed){
   if(EnemiesNear(chest.position,7)){game.Notify("Hạ quái quanh rương trước.");return false;}
   int chestGold=90+game.LevelIndex*10;
   if(!ExpansionSave.ClaimChest(game.LevelIndex,chestGold,3)){game.Notify("Chưa thể lưu phần thưởng. Hãy thử lại.");return false;}
   game.RecordLoot(chestGold,3);
   RefreshVisuals();
   PixelFX.SpawnFlipbook("level-up",chest.position+Vector3.up*.8f,new Color(1f,.82f,.28f),2.1f,.65f);
   game.CombatSound("ChestOpen",.6f);
   game.Notify("Rương đã mở · Nhận "+chestGold+" vàng và 3 tinh chất.");
   RiftBlessings.GrantCharge(game);
   return true;
  }
  int index=NearestObjective(3);if(index<0){game.Notify("Lại gần phong ấn, đèn hoặc rương để tương tác.");return false;}
  if(!objectives[index].spawned||GuardsAlive(index)){game.Notify("Hạ quái canh giữ trước.");return false;}
  int previousMask=mask;mask|=1<<index;
  if(!ProfileStore.Transaction(()=>{ExpansionSave.Write(game.LevelIndex,"Objectives",mask);if(GateOpen)CampaignProgress.RecordCheckpoint(game.LevelIndex,game.selected,3);})){
   mask=previousMask;game.Notify("Chưa thể lưu mục tiêu. Hãy thử lại.");return false;
  }
  RefreshVisuals();
  PixelFX.SpawnFlipbook("portal",objectives[index].marker.position+Vector3.up*1.4f,new Color(.35f,.9f,1f),1.9f,.55f);
  game.CombatSound("SealActivate",.55f);
  RiftBlessings.GrantCharge(game);
  if(GateOpen){game.wave=2;game.ExpansionCheckpoint(3);game.hp=Mathf.Min(game.maxHp,game.hp+30);game.Notify("Đã mở cổng · Lưu điểm nghỉ trước thủ lĩnh.");}
  else game.Notify(objectives[index].title+" · "+Completed+" / "+objectives.Length);
  return true;
 }
 void ConfigureGuard(DungeonGame.Foe foe,int index){
  var skin=foe.skin?foe.skin:foe.go.AddComponent<EnemySkin>();foe.skin=skin;
  skin.displayName=game.LevelIndex==4?"Nhện canh thành":game.LevelIndex==5?"Băng khuyển":game.LevelIndex==6?"Thú hộ ấn":"Sơn khuyển";
  skin.speed=2.7f;skin.damage=15+Mathf.Min(game.LevelIndex-3,3)*2;skin.attackReach=2.5f;skin.windup=.7f;skin.attackCooldown=1.8f;
  if(index==2){skin.ranged=true;skin.speed=2;skin.attackReach=9;skin.damage=14;skin.displayName+=" · Phóng thuật";}
  if(index==1){foe.rank=EnemyRank.Elite;skin.rank=EnemyRank.Elite;foe.hp*=1.35f;foe.max=foe.hp;skin.displayName="Tinh Anh · "+skin.displayName;}
 }
 bool GuardsAlive(int index){foreach(var foe in objectives[index].enemies)if(!foe.dead&&foe.go)return true;return false;}
 bool EnemiesNear(Vector3 point,float radius){foreach(var foe in game.foes)if(!foe.dead&&foe.go&&Vector3.Distance(foe.go.transform.position,point)<radius)return true;return false;}
 int NearestObjective(float radius){int result=-1;float best=radius;for(int i=0;i<objectives.Length;i++){if((mask&(1<<i))!=0)continue;float d=Vector3.Distance(game.player.transform.position,objectives[i].marker.position);if(d<best){best=d;result=i;}}return result;}
 void RefreshVisuals(){
  if(gate)gate.SetActive(!GateOpen);
  for(int i=0;i<objectives.Length;i++)if(objectives[i].glow){
   bool completed=(mask&(1<<i))!=0;
   bool showGlow=game.LevelIndex==5?completed:!completed;
   objectives[i].glow.SetActive(showGlow);
   var mr=objectives[i].glow.GetComponent<MeshRenderer>();if(mr)mr.enabled=false;
   if(showGlow&&!objectives[i].glow.transform.Find("PixelFX_portal")&&!objectives[i].glow.transform.Find("PixelFX_fire-wall")){
    PixelFX.AttachFlipbook(game.LevelIndex==5?"fire-wall":"portal",objectives[i].glow.transform,Vector3.up*(game.LevelIndex==5?.1f:.35f),game.LevelIndex==5?new Color(1f,.65f,.22f):new Color(.35f,.85f,1f),game.LevelIndex==5?1.35f:2.1f,true,3600f);
   }
  }
  if(chestLid)chestLid.transform.localRotation=Quaternion.Euler(ChestClaimed?-35:0,0,0);
 }
 void OnDrawGizmosSelected(){Gizmos.color=Color.cyan;foreach(var objective in objectives)if(objective.marker)Gizmos.DrawWireSphere(objective.marker.position,3);if(bossTrigger){Gizmos.color=Color.red;Gizmos.DrawWireSphere(bossTrigger.position,bossRadius);}}
}
}
