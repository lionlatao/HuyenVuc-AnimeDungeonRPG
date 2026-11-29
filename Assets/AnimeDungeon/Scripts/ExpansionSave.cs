using UnityEngine;

namespace AnimeDungeon {
// Separate namespace preserves all existing campaign keys. Test mode never writes
// expansion progress/chests into the player's profile.
public static class ExpansionSave {
 static string Key(int chapter,string field)=>"AD.Expansion.v1."+chapter+"."+field;
 public static int Read(int chapter,string field)=>ProfileStore.GetInt(Key(chapter,field),0);
 public static void Write(int chapter,string field,int value){ProfileStore.SetInt(Key(chapter,field),value);ProfileStore.Save();}
 public static bool ClaimChest(int chapter,int coins,int essence){
  if(Read(chapter,"Chest")!=0)return false;
  return ProfileStore.Transaction(()=>{Write(chapter,"Chest",1);CombatInventory.Award(coins,essence);});
 }
 // Kept for existing test harnesses; ProfileStore owns all sandbox data now.
 public static void ResetTest(){}
}
}
