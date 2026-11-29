using UnityEngine;
namespace AnimeDungeon {
public static class CombatInventory {
 public const int MaxArmorLevel=9;
 public const int MaxWeaponLevel=10;
 public const int MaxEssenceAwakening=5;
 public static int Coins=>ProfileStore.GetInt("AD.Inventory.Coins",0);
 public static int Essences=>ProfileStore.GetInt("AD.Inventory.Essence",0);
 public static int Flasks=>ProfileStore.GetInt("AD.Inventory.Flasks",2);
 public static int Weapon=>ProfileStore.GetInt("AD.Inventory.Weapon",0);
 public static int Armor=>ProfileStore.GetInt("AD.Inventory.Armor",0);
 public static int EssenceAwakening=>ProfileStore.GetInt("AD.Inventory.EssenceAwakening",0);
 public static bool WeaponEquipped=>ProfileStore.GetInt("AD.Inventory.WeaponEquipped",1)==1;
 public static bool ArmorEquipped=>ProfileStore.GetInt("AD.Inventory.ArmorEquipped",1)==1;
 public static int FlaskHealAmount=>50+CombatRelics.BonusFlaskHeal;
 public static int WeaponBonusPercent(int level)=>Mathf.Max(0,level)*5+(level>=10?5:level>=5?2:0);
 public static float Power=>(WeaponEquipped?1+WeaponBonusPercent(Weapon)*.01f:1f)+(EssenceAwakening*.04f);
 public static float ArmorMultiplier(int level)=>Mathf.Max(.62f,1-Mathf.Max(0,level)*.04f-(level>=5?.02f:0f));
 public static float Defense=>ArmorEquipped?ArmorMultiplier(Armor):1;
 public static int EssencePrice=>EssenceAwakening>=MaxEssenceAwakening?-1:(EssenceAwakening+1)*8;
 public static bool AwakenEssence(){int price=EssencePrice;if(price<0||Essences<price)return false;return ProfileStore.Transaction(()=>{ProfileStore.SetInt("AD.Inventory.Essence",Essences-price);ProfileStore.SetInt("AD.Inventory.EssenceAwakening",EssenceAwakening+1);});}
 public static bool ToggleEquipment(bool weapon){string key="AD.Inventory."+(weapon?"WeaponEquipped":"ArmorEquipped");return ProfileStore.Transaction(()=>ProfileStore.SetInt(key,ProfileStore.GetInt(key,1)==1?0:1));}
 public static void Award(int coins,int essence){ProfileStore.SetInt("AD.Inventory.Coins",Coins+coins);ProfileStore.SetInt("AD.Inventory.Essence",Essences+essence);ProfileStore.Save();}
 public static int Price(string product){
  if(product=="Flask")return Flasks>=1000000000?-1:35;
  if(product=="EssenceAwakening")return EssencePrice;
  if(product!="Weapon"&&product!="Armor"||product=="Armor"&&Armor>=MaxArmorLevel||product=="Weapon"&&Weapon>=MaxWeaponLevel)return -1;
  long price=100L+(product=="Weapon"?Weapon:Armor)*70L;return price>int.MaxValue?-1:(int)price;
 }
 public static bool Buy(string product){
  if(product=="EssenceAwakening")return AwakenEssence();
  int price=Price(product);if(price<0||Coins<price)return false;
  return ProfileStore.Transaction(()=>{ProfileStore.SetInt("AD.Inventory.Coins",Coins-price);string key=product=="Flask"?"Flasks":product;ProfileStore.SetInt("AD.Inventory."+key,ProfileStore.GetInt("AD.Inventory."+key,product=="Flask"?2:0)+1);});
 }
 public static bool Drink(DungeonGame game){
  if(!game||!game.player||game.hp>=game.maxHp||Flasks<=0)return false;
  if(!ProfileStore.Transaction(()=>ProfileStore.SetInt("AD.Inventory.Flasks",Flasks-1)))return false;
  float before=game.hp;int healAmt=50+CombatRelics.BonusFlaskHeal;game.hp=Mathf.Min(game.maxHp,game.hp+healAmt);
  int healed=Mathf.Max(1,Mathf.RoundToInt(game.hp-before));
  SkillVFX.Heal(game.player.transform.position,game.HeroColor);
  PixelFX.SpawnFlipbook("heal",game.player.transform.position+Vector3.up*.95f,new Color(.25f,1f,.65f),1.75f,.55f);
  game.CombatSound("HealFlask",.55f);
  game.numbers.Add(new DungeonGame.DamageNumber{pos=game.player.transform.position+Vector3.up*1.9f,text="+"+healed+" HP",color=new Color(.22f,.98f,.62f),expires=Time.time+1.1f});
  return true;
 }
}
public class CombatLoot:MonoBehaviour {
 public DungeonGame game;int coins,essence;float age;Vector3 origin;Mesh mesh;
 public static void Drop(DungeonGame game,Vector3 position,bool boss){var go=new GameObject("Loot / chakra crystal");go.transform.position=position+Vector3.up*.7f;var loot=go.AddComponent<CombatLoot>();loot.game=game;loot.origin=go.transform.position;loot.coins=boss?120:8+game.LevelIndex*3;loot.essence=boss?5:1;
  loot.mesh=new Mesh();loot.mesh.vertices=new[]{Vector3.up*.26f,Vector3.down*.2f,Vector3.left*.14f,Vector3.right*.14f,Vector3.forward*.14f,Vector3.back*.14f};loot.mesh.triangles=new[]{0,2,4,0,4,3,0,3,5,0,5,2,1,4,2,1,3,4,1,5,3,1,2,5};loot.mesh.RecalculateNormals();go.AddComponent<MeshFilter>().sharedMesh=loot.mesh;go.AddComponent<MeshRenderer>().sharedMaterial=SkillVFX.Energy;}
 void Update(){if(!game||!game.CombatSession){if(game&&game.screen==DungeonGame.Screen.Win)Collect();else Destroy(gameObject);return;}if(!game.IsPlaying)return;age+=Time.deltaTime;transform.Rotate(0,Time.deltaTime*80,0);var destination=game.player.transform.position+Vector3.up*.8f;float distance=Vector3.Distance(destination,transform.position);if(distance<4||age>14)transform.position=Vector3.MoveTowards(transform.position,destination,Time.deltaTime*7);else transform.position=origin+Vector3.up*Mathf.Sin(age*3)*.12f;if(distance<1.1f)Collect();}
 void Collect(){CombatInventory.Award(coins,essence);if(game){game.RecordLoot(coins,essence);game.Notify("+"+coins+" vàng  ·  +"+essence+" tinh chất");}Destroy(gameObject);}
 void OnDestroy(){if(mesh)Destroy(mesh);}
}
}
