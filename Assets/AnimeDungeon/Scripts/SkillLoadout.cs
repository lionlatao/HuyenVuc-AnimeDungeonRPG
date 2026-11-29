using System.Linq;
using UnityEngine;
namespace AnimeDungeon {
public static class SkillLoadout {
 public static bool Unlocked(HeroSkill skill)=>CampaignProgress.IsUnlocked(Mathf.Clamp(skill.unlockChapter,0,2));
 public static HeroSkill At(int hero,int slot){var list=HeroSkillCatalog.Current.ForHero(hero).skills;int id=ProfileStore.GetInt("AD.SkillSlot."+hero+"."+slot,slot);return list.FirstOrDefault(s=>s.id==id&&Unlocked(s))??list.FirstOrDefault(s=>s.id==slot)??list[0];}
 public static bool Equip(int hero,int slot,int id){var skill=HeroSkillCatalog.Current.ForHero(hero).skills.FirstOrDefault(s=>s.id==id);if(skill==null||!Unlocked(skill)||slot<0||slot>3)return false;
  int other=-1;for(int i=0;i<4;i++)if(i!=slot&&At(hero,i).id==id)other=i;int old=At(hero,slot).id;
  return ProfileStore.Transaction(()=>{ProfileStore.SetInt("AD.SkillSlot."+hero+"."+slot,id);if(other>=0)ProfileStore.SetInt("AD.SkillSlot."+hero+"."+other,old);});
 }
}
}
