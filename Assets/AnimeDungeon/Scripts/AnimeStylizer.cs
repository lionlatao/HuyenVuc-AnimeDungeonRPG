using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimeDungeon {
// Converts imported PBR character/monster materials at runtime to the unified AnimeCel
// ramp + palette-tinted shadow + rim light + inverted-hull ink outline look.
public static class AnimeStylizer {
 static Shader celShader;
 struct StyleKey:IEquatable<StyleKey> {
  public int srcId;
  public Color32 rim,shadow;
  public int outlineQ,softQ,rimStrengthQ;
  public bool blade,enraged;
  public bool Equals(StyleKey other)=>srcId==other.srcId&&rim.r==other.rim.r&&rim.g==other.rim.g&&rim.b==other.rim.b&&shadow.r==other.shadow.r&&shadow.g==other.shadow.g&&shadow.b==other.shadow.b&&outlineQ==other.outlineQ&&softQ==other.softQ&&rimStrengthQ==other.rimStrengthQ&&blade==other.blade&&enraged==other.enraged;
  public override bool Equals(object obj)=>obj is StyleKey other&&Equals(other);
  public override int GetHashCode()=>HashCode.Combine(srcId,rim.r,rim.g,rim.b,outlineQ,softQ,rimStrengthQ,(blade?2:0)|(enraged?1:0));
 }
 static readonly Dictionary<StyleKey,Material> cache=new();
 static readonly Dictionary<Material,(Material src,StyleKey key)> reverseLookup=new();

 static Shader Cel {
  get {
   if(celShader)return celShader;
   var tpl=Resources.Load<Material>("VFX/AnimeCelTemplate");
   if(tpl&&tpl.shader)celShader=tpl.shader;
   if(!celShader)celShader=Shader.Find("AnimeDungeon/AnimeCel");
   return celShader;
  }
 }

 public static void ApplyHero(GameObject actor,int heroIndex,float outlineWidth=1.35f){
  Color accent=heroIndex==1?new Color(.52f,.58f,1f):heroIndex==2?new Color(1f,.36f,.48f):new Color(1f,.72f,.28f);
  Color shadowTint=heroIndex==1?new Color(.60f,.62f,.82f):heroIndex==2?new Color(.72f,.60f,.74f):new Color(.72f,.64f,.76f);
  Apply(actor,accent,shadowTint,outlineWidth,softNormal:.32f,rimStrength:.26f);
 }

 public static void ApplyMonster(GameObject foeGo,Color accent,bool boss){
  Color shadowTint=boss?new Color(.56f,.52f,.72f):new Color(.60f,.58f,.74f);
  Apply(foeGo,Color.Lerp(accent,Color.white,.25f),shadowTint,boss?1.55f:1.10f,softNormal:.10f,rimStrength:boss?.36f:.22f);
 }

 public static void SetMonsterEnrage(Renderer[] renderers,Color rageColor){
  if(renderers==null)return;
  var shader=Cel;if(!shader||!shader.isSupported)return;
  foreach(var r in renderers){
   if(!r||r is ParticleSystemRenderer||r is LineRenderer||r is TrailRenderer)continue;
   var shared=r.sharedMaterials;if(shared==null||shared.Length==0)continue;
   var next=new Material[shared.Length];
   bool changed=false;
   for(int i=0;i<shared.Length;i++){
    var cur=shared[i];
    if(!cur||!cur.HasProperty("_RimColor")){next[i]=cur;continue;}
    if(reverseLookup.TryGetValue(cur,out var info)&&info.src){
     var eKey=info.key;eKey.rim=rageColor;eKey.rimStrengthQ=680;eKey.enraged=true;
     next[i]=GetOrBuild(shader,info.src,eKey,rageColor,info.key.shadow,info.key.outlineQ*.001f,info.key.softQ*.001f,.68f,info.key.blade,true);
    }else{
     next[i]=cur;
    }
    changed|=next[i]!=cur;
   }
   if(changed)r.sharedMaterials=next;
  }
 }

 static Material GetOrBuild(Shader shader,Material src,StyleKey key,Color rimColor,Color shadowTint,float outlineWidth,float softNormal,float rimStrength,bool blade,bool enraged){
  if(cache.TryGetValue(key,out var existing)&&existing)return existing;
  Texture mainTex=src.HasProperty("_BaseMap")?src.GetTexture("_BaseMap"):null;
  if(!mainTex&&src.HasProperty("_MainTex"))mainTex=src.GetTexture("_MainTex");
  Color baseCol=src.HasProperty("_BaseColor")?src.GetColor("_BaseColor"):src.HasProperty("_Color")?src.GetColor("_Color"):Color.white;
  Texture emisMap=src.HasProperty("_EmissionMap")?src.GetTexture("_EmissionMap"):null;
  Color emisCol=src.HasProperty("_EmissionColor")&&src.IsKeywordEnabled("_EMISSION")?src.GetColor("_EmissionColor"):Color.black;

  var mat=new Material(shader){name=src.name+(enraged?" (AnimeCel Enraged)":" (AnimeCel)"),hideFlags=HideFlags.HideAndDontSave};
  if(mainTex)mat.SetTexture("_BaseMap",mainTex);
  mat.SetColor("_BaseColor",baseCol);
  mat.SetColor("_Color",baseCol);
  mat.SetColor("_ShadowTint",shadowTint);
  mat.SetFloat("_RampThreshold",.05f);
  mat.SetFloat("_RampSmooth",.042f);
  mat.SetFloat("_SoftNormal",softNormal);
  mat.SetColor("_RimColor",rimColor);
  mat.SetFloat("_RimPower",3.3f);
  mat.SetFloat("_RimStrength",rimStrength);
  if(emisMap)mat.SetTexture("_EmissionMap",emisMap);
  mat.SetColor("_EmissionColor",emisCol);
  mat.SetColor("_OutlineColor",enraged?Color.Lerp(new Color(.08f,.07f,.15f,1f),rimColor,.35f):new Color(.085f,.075f,.155f,1f));
  mat.SetFloat("_OutlineWidth",blade?.65f:outlineWidth);
  cache[key]=mat;
  reverseLookup[mat]=(src,key);
  return mat;
 }

 static void Apply(GameObject root,Color rimColor,Color shadowTint,float outlineWidth,float softNormal,float rimStrength){
  if(!root)return;
  var shader=Cel;if(!shader||!shader.isSupported)return;
  foreach(var r in root.GetComponentsInChildren<Renderer>(true)){
   if(!r||r is ParticleSystemRenderer||r is LineRenderer||r is TrailRenderer)continue;
   var shared=r.sharedMaterials;if(shared==null||shared.Length==0)continue;
   var upgraded=new Material[shared.Length];
   bool changed=false;
   bool blade=r.name.Contains("Kusanagi")||r.name.Contains("blade");
   for(int i=0;i<shared.Length;i++){
    var src=shared[i];
    if(!src||!src.shader){upgraded[i]=src;continue;}
    if(reverseLookup.TryGetValue(src,out var prev)&&prev.src)src=prev.src;
    if(src.renderQueue>=2500||(src.HasProperty("_Surface")&&src.GetFloat("_Surface")>.5f)||(src.HasProperty("_AlphaClip")&&src.GetFloat("_AlphaClip")>.5f)){
     upgraded[i]=src;continue;
    }
    var key=new StyleKey{
     srcId=src.GetInstanceID(),rim=rimColor,shadow=shadowTint,
     outlineQ=Mathf.RoundToInt(outlineWidth*1000f),softQ=Mathf.RoundToInt(softNormal*1000f),rimStrengthQ=Mathf.RoundToInt(rimStrength*1000f),
     blade=blade,enraged=false
    };
    upgraded[i]=GetOrBuild(shader,src,key,rimColor,shadowTint,outlineWidth,softNormal,rimStrength,blade,false);
    changed|=upgraded[i]!=shared[i];
   }
   if(changed)r.sharedMaterials=upgraded;
  }
 }
}
}
