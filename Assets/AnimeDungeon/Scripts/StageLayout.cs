using UnityEngine;
using UnityEngine.InputSystem;
namespace AnimeDungeon {
public class StageLayout:MonoBehaviour {
 [Range(0,6)] public int chapter;
 public string title="THE FALLEN VILLAGE",bossName="CERBERUS / GATEKEEPER";
 public Vector4 limits=new Vector4(-6.4f,6.4f,-6,63);
 public Vector3 firstWave=new Vector3(0,.12f,18),secondWave=new Vector3(0,.12f,33),bossPosition=new Vector3(0,.12f,53);
 public float bossGate=38;
 public GameObject bossPrefab;
 public GameObject[] mobs;
 public bool spiderBoss;
 public string bossObjective="Reach the village gate",clearMessage="The village is safe. Follow the rift into the city.";
 public ExpansionStage expansion;
 public Transform supplyChest;
 public GameObject supplyChestLid;
 public float BossHealth=>expansion?expansion.bossHealth:850+chapter*250;
 public float MobHealth=>expansion?expansion.mobHealth:90+chapter*20;

 public bool SupplyClaimed=>ExpansionSave.Read(chapter,"WaveChest")!=0;
 public bool NearSupplyChest(DungeonGame game)=>!expansion&&supplyChest&&game&&game.player&&Vector3.Distance(game.player.transform.position,supplyChest.position)<3.2f;
 public bool CanInteractSupply(DungeonGame game)=>NearSupplyChest(game)&&!SupplyClaimed&&game.IsPlaying;
 public void RefreshSupplyVisual(){if(supplyChestLid)supplyChestLid.transform.localRotation=Quaternion.Euler(SupplyClaimed?-36f:0f,0f,0f);}
 public void TickSupply(DungeonGame game){
  if(!supplyChest||expansion||!game||!game.IsPlaying||!game.player)return;
  RefreshSupplyVisual();
  if(Keyboard.current!=null&&Keyboard.current.gKey.wasPressedThisFrame&&NearSupplyChest(game))TryOpenSupply(game);
 }
 public bool TryOpenSupply(DungeonGame game){
  if(!CanInteractSupply(game))return false;
  foreach(var f in game.foes)if(!f.dead&&f.go&&Vector3.Distance(f.go.transform.position,supplyChest.position)<8.5f){game.Notify("Hạ quái quanh rương tiếp tế trước!");return false;}
  int gold=75+chapter*20,ess=2;
  if(!ProfileStore.Transaction(()=>{ExpansionSave.Write(chapter,"WaveChest",1);ProfileStore.SetInt("AD.Inventory.Coins",CombatInventory.Coins+gold);ProfileStore.SetInt("AD.Inventory.Essence",CombatInventory.Essences+ess);}))return false;
  game.hp=Mathf.Min(game.maxHp,game.hp+25);
  RefreshSupplyVisual();
  PixelFX.SpawnFlipbook("level-up",supplyChest.position+Vector3.up*.8f,new Color(1f,.82f,.28f),2.1f,.65f);
  game.CombatSound("ChestOpen",.6f);
  game.Notify("Rương tiếp tế mở! +"+gold+" vàng · +"+ess+" tinh chất · +25 HP");
  return true;
 }
}
}
