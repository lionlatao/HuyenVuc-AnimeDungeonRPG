using System.Collections.Generic;
using UnityEngine;
namespace AnimeDungeon {
public class CombatBuffs:MonoBehaviour {
 public DungeonGame game;readonly Dictionary<SkillMechanic,float> until=new();GameObject form;float nextAura,nextGuardian;
 public bool Has(SkillMechanic kind)=>until.TryGetValue(kind,out float end)&&Time.time<end;
 public float Power=>Has(SkillMechanic.Kurama)&&Has(SkillMechanic.Sage)?1.55f:Has(SkillMechanic.BombForm)?1.45f:Has(SkillMechanic.Kurama)?1.40f:Has(SkillMechanic.Sage)?1.30f:Has(SkillMechanic.Susanoo)?1.20f:1;
 public float Speed=>Has(SkillMechanic.Kurama)||Has(SkillMechanic.BombForm)?1.25f:Has(SkillMechanic.Sage)?1.12f:1;
 public float AttackSpeed=>Has(SkillMechanic.Kurama)||Has(SkillMechanic.Sage)?1.25f:Has(SkillMechanic.BombForm)?1.20f:Has(SkillMechanic.Susanoo)?1.12f:1;
 public float Defense=>Has(SkillMechanic.Susanoo)?.55f:Has(SkillMechanic.Sage)?.72f:Has(SkillMechanic.BombForm)?.80f:Has(SkillMechanic.Kurama)?.85f:1;
 public string Status {get{string text="";foreach(var pair in until)if(Time.time<pair.Value)text+=(text.Length>0?"  •  ":"")+Name(pair.Key)+" "+Mathf.CeilToInt(pair.Value-Time.time)+"s";return text;}}
 static string Name(SkillMechanic kind)=>kind==SkillMechanic.Kurama?"Chakra Kurama":kind==SkillMechanic.Sage?"Hiền Nhân":kind==SkillMechanic.Susanoo?"Susanoo · Hộ Thể":"Hóa Thân Quỷ Bom";
 public void Activate(SkillMechanic kind,float duration){until[kind]=Time.time+Mathf.Max(1,duration);RebuildForm(kind,Mathf.Max(1,duration));}
 public Dictionary<SkillMechanic,float> ExportTimers(){
  var copy=new Dictionary<SkillMechanic,float>();
  foreach(var pair in until)if(pair.Value>Time.time+.05f)copy[pair.Key]=pair.Value;
  return copy;
 }
 public void ImportTimers(Dictionary<SkillMechanic,float> saved){
  until.Clear();if(form){Destroy(form);form=null;}
  if(saved==null||saved.Count==0)return;
  SkillMechanic visualKind=default;float longest=0f;
  foreach(var pair in saved){
   float rem=pair.Value-Time.time;
   if(rem<=.05f)continue;
   until[pair.Key]=pair.Value;
   if(rem>longest){longest=rem;visualKind=pair.Key;}
  }
  if(longest>.05f)RebuildForm(visualKind,longest);
 }
 void RebuildForm(SkillMechanic kind,float duration){
  if(form)Destroy(form);form=null;
  if(kind==SkillMechanic.Susanoo){
   form=new GameObject("Susanoo / skeletal energy guard");form.transform.SetParent(transform,false);
   PixelFX.AttachFlipbook("shadow-flames",form.transform,Vector3.up*1.05f,new Color(.68f,.35f,1f,.95f),2.3f,true,duration);
   PixelFX.AttachFlipbook("spell-charge",form.transform,Vector3.up*1.0f,new Color(.55f,.25f,1f,.9f),2.0f,true,duration);
  }
  else if(kind==SkillMechanic.BombForm){
   form=new GameObject("Reze / crafted bomb helmet");form.AddComponent<BombHelmet>().head=game.motion.Bone("Head");
  }
  else if(kind==SkillMechanic.Kurama||kind==SkillMechanic.Sage){
   form=new GameObject(kind+" / chakra aura");form.transform.SetParent(transform,false);
   Color c=kind==SkillMechanic.Kurama?new Color(1f,.45f,.12f,.9f):new Color(1f,.82f,.28f,.88f);
   PixelFX.AttachFlipbook("spell-charge",form.transform,Vector3.up*.95f,c,1.95f,true,duration);
  }
 }
 void Update(){if(!game||!game.CombatSession){Destroy(this);return;}if(!game.IsPlaying)return;
  if(form&&!Has(SkillMechanic.Susanoo)&&!Has(SkillMechanic.BombForm)&&!Has(SkillMechanic.Kurama)&&!Has(SkillMechanic.Sage)){Destroy(form);form=null;}
  if((Has(SkillMechanic.Kurama)||Has(SkillMechanic.Sage)||Has(SkillMechanic.BombForm))&&Time.time>=nextAura){nextAura=Time.time+.28f;SkillVFX.Motes(transform.position,game.HeroColor,.3f,12);}
  if(Has(SkillMechanic.Susanoo)&&Time.time>nextGuardian){nextGuardian=Time.time+1.35f;var target=game.FindCombatTarget(5.2f);if(target!=null){SkillVFX.Slash(transform.position+Vector3.up,transform.forward,game.HeroColor,3);PixelFX.PlaySwordSlash(transform.position,transform.forward,new Color(.65f,.3f,1f),3);game.CombatSound("Sasuke_Susanoo_Slash",.50f);CombatHit.Area(game,CombatHit.Center(target),1.8f,36,4,.4f);}}
 }
 void OnDestroy(){if(form)Destroy(form);}
}
public class BombHelmet:MonoBehaviour {
 public Transform head;
 void Start(){
  PixelFX.AttachFlipbook("shadow-flames",transform,Vector3.zero,new Color(1f,.35f,.12f,.92f),1.15f,true,12f);
  PixelFX.AttachFlipbook("spell-charge",transform,Vector3.zero,new Color(1f,.55f,.18f,.85f),.95f,true,12f);
 }
 void LateUpdate(){if(head){transform.SetPositionAndRotation(head.position,head.rotation);transform.localScale=Vector3.one;}else Destroy(gameObject);}
}
}
