using UnityEngine;
using UnityEngine.Rendering;

namespace AnimeDungeon {
// Configures vivid, chapter-themed anime skies (clouds, stars, moon/sun, aurora & astral rift)
// for every outdoor or windowed map while keeping underground dungeons enclosed.
public static class AnimeSkySystem {
 static Shader skyShader;
 static readonly Material[] runtimeMaterials=new Material[7];

 public static Shader SkyShader {
  get {
   if(skyShader)return skyShader;
   var tpl=Resources.Load<Material>("VFX/AnimeSkyTemplate");
   if(tpl&&tpl.shader)skyShader=tpl.shader;
   if(!skyShader)skyShader=Shader.Find("AnimeDungeon/AnimeSky");
   return skyShader;
  }
 }

 public static void ApplyForChapter(int chapter,Camera cam){
  chapter=Mathf.Clamp(chapter,0,6);
  if(chapter==6){
   // Chapter 7 (Sealed Dungeon) is an enclosed underground stone vault
   if(cam){cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.035f,.045f,.065f);}
   RenderSettings.skybox=null;
   return;
  }
  var shader=SkyShader;
  if(!shader||!shader.isSupported)return;
  if(!runtimeMaterials[chapter]){
   var mat=new Material(shader){name="Runtime AnimeSky Ch"+chapter,hideFlags=HideFlags.HideAndDontSave};
   ConfigureMaterial(mat,chapter);
   runtimeMaterials[chapter]=mat;
  }
  RenderSettings.skybox=runtimeMaterials[chapter];
  if(cam)cam.clearFlags=CameraClearFlags.Skybox;
 }

 public static void ConfigureMaterial(Material m,int chapter){
  if(!m)return;
  switch(chapter){
   case 0: // Fallen Village: Warm golden-violet dusk sky, sunlit cumulus clouds & dimensional rift
    m.SetColor("_ZenithColor",new Color(.11f,.20f,.46f));
    m.SetColor("_MidSkyColor",new Color(.28f,.44f,.74f));
    m.SetColor("_HorizonColor",new Color(.82f,.56f,.46f));
    m.SetColor("_GroundColor",new Color(.20f,.22f,.26f));
    m.SetColor("_CloudColorLit",new Color(1f,.93f,.84f));
    m.SetColor("_CloudColorShadow",new Color(.44f,.42f,.64f));
    m.SetFloat("_CloudCoverage",.56f);
    m.SetFloat("_CloudSpeed",.016f);
    m.SetFloat("_StarIntensity",.28f);
    m.SetVector("_CelestialDir",new Vector4(.34f,.30f,.89f,0));
    m.SetColor("_CelestialColor",new Color(1f,.84f,.58f));
    m.SetFloat("_CelestialSize",.052f);
    m.SetFloat("_MoonCrescent",0f);
    m.SetColor("_RiftColor",new Color(.42f,.82f,1f));
    m.SetColor("_RiftSecondary",new Color(.76f,.38f,1f));
    m.SetFloat("_RiftStrength",.55f);
    m.SetFloat("_AuroraMode",0f);
    break;

   case 1: // Downtown City: Midnight crescent moon, silver-rimmed night clouds, stars & cyan urban rift
    m.SetColor("_ZenithColor",new Color(.035f,.065f,.18f));
    m.SetColor("_MidSkyColor",new Color(.09f,.16f,.34f));
    m.SetColor("_HorizonColor",new Color(.20f,.27f,.46f));
    m.SetColor("_GroundColor",new Color(.06f,.08f,.14f));
    m.SetColor("_CloudColorLit",new Color(.74f,.84f,1f));
    m.SetColor("_CloudColorShadow",new Color(.15f,.20f,.36f));
    m.SetFloat("_CloudCoverage",.48f);
    m.SetFloat("_CloudSpeed",.014f);
    m.SetFloat("_StarIntensity",.95f);
    m.SetVector("_CelestialDir",new Vector4(-.28f,.48f,.83f,0));
    m.SetColor("_CelestialColor",new Color(.86f,.93f,1f));
    m.SetFloat("_CelestialSize",.050f);
    m.SetFloat("_MoonCrescent",.72f);
    m.SetColor("_RiftColor",new Color(.22f,.78f,1f));
    m.SetColor("_RiftSecondary",new Color(.52f,.30f,.98f));
    m.SetFloat("_RiftStrength",.65f);
    m.SetFloat("_AuroraMode",0f);
    break;

   case 2: // Astral Station: Deep space starfield & twin cosmic nebulae visible through station windows
    m.SetColor("_ZenithColor",new Color(.015f,.025f,.08f));
    m.SetColor("_MidSkyColor",new Color(.04f,.08f,.20f));
    m.SetColor("_HorizonColor",new Color(.08f,.18f,.36f));
    m.SetColor("_GroundColor",new Color(.02f,.04f,.10f));
    m.SetColor("_CloudColorLit",new Color(.32f,.72f,1f));
    m.SetColor("_CloudColorShadow",new Color(.14f,.10f,.34f));
    m.SetFloat("_CloudCoverage",.32f);
    m.SetFloat("_CloudSpeed",.008f);
    m.SetFloat("_StarIntensity",1.55f);
    m.SetVector("_CelestialDir",new Vector4(.45f,.38f,.81f,0));
    m.SetColor("_CelestialColor",new Color(.48f,.88f,1f));
    m.SetFloat("_CelestialSize",.068f);
    m.SetFloat("_MoonCrescent",.55f);
    m.SetColor("_RiftColor",new Color(.18f,.88f,1f));
    m.SetColor("_RiftSecondary",new Color(.75f,.24f,1f));
    m.SetFloat("_RiftStrength",1.15f);
    m.SetFloat("_AuroraMode",0f);
    break;

   case 3: // Mountain Pass: Crisp Makoto-Shinkai cerulean alpine sky with fluffy white cumulus clouds
    m.SetColor("_ZenithColor",new Color(.08f,.32f,.72f));
    m.SetColor("_MidSkyColor",new Color(.26f,.58f,.92f));
    m.SetColor("_HorizonColor",new Color(.68f,.84f,.96f));
    m.SetColor("_GroundColor",new Color(.24f,.32f,.24f));
    m.SetColor("_CloudColorLit",new Color(1f,.99f,.97f));
    m.SetColor("_CloudColorShadow",new Color(.56f,.68f,.86f));
    m.SetFloat("_CloudCoverage",.60f);
    m.SetFloat("_CloudSpeed",.022f);
    m.SetFloat("_StarIntensity",0f);
    m.SetVector("_CelestialDir",new Vector4(-.36f,.55f,.75f,0));
    m.SetColor("_CelestialColor",new Color(1f,.96f,.84f));
    m.SetFloat("_CelestialSize",.045f);
    m.SetFloat("_MoonCrescent",0f);
    m.SetColor("_RiftColor",new Color(.35f,.92f,1f));
    m.SetColor("_RiftSecondary",new Color(.48f,.62f,1f));
    m.SetFloat("_RiftStrength",.38f);
    m.SetFloat("_AuroraMode",0f);
    break;

   case 4: // Medieval Citadel: Dramatic twilight-crimson & gold siege clouds over castle towers
    m.SetColor("_ZenithColor",new Color(.12f,.11f,.32f));
    m.SetColor("_MidSkyColor",new Color(.34f,.24f,.48f));
    m.SetColor("_HorizonColor",new Color(.88f,.48f,.32f));
    m.SetColor("_GroundColor",new Color(.20f,.17f,.18f));
    m.SetColor("_CloudColorLit",new Color(1f,.82f,.62f));
    m.SetColor("_CloudColorShadow",new Color(.34f,.24f,.44f));
    m.SetFloat("_CloudCoverage",.58f);
    m.SetFloat("_CloudSpeed",.017f);
    m.SetFloat("_StarIntensity",.42f);
    m.SetVector("_CelestialDir",new Vector4(.28f,.24f,.93f,0));
    m.SetColor("_CelestialColor",new Color(1f,.76f,.46f));
    m.SetFloat("_CelestialSize",.056f);
    m.SetFloat("_MoonCrescent",0f);
    m.SetColor("_RiftColor",new Color(1f,.56f,.32f));
    m.SetColor("_RiftSecondary",new Color(.68f,.32f,.96f));
    m.SetFloat("_RiftStrength",.52f);
    m.SetFloat("_AuroraMode",0f);
    break;

   case 5: // Winter Village: Polar twilight sky with dancing emerald-cyan Aurora Borealis & stars
    m.SetColor("_ZenithColor",new Color(.05f,.13f,.30f));
    m.SetColor("_MidSkyColor",new Color(.15f,.32f,.54f));
    m.SetColor("_HorizonColor",new Color(.56f,.74f,.88f));
    m.SetColor("_GroundColor",new Color(.52f,.62f,.74f));
    m.SetColor("_CloudColorLit",new Color(.90f,.96f,1f));
    m.SetColor("_CloudColorShadow",new Color(.38f,.50f,.68f));
    m.SetFloat("_CloudCoverage",.44f);
    m.SetFloat("_CloudSpeed",.015f);
    m.SetFloat("_StarIntensity",.85f);
    m.SetVector("_CelestialDir",new Vector4(-.32f,.44f,.84f,0));
    m.SetColor("_CelestialColor",new Color(.88f,.95f,1f));
    m.SetFloat("_CelestialSize",.046f);
    m.SetFloat("_MoonCrescent",.65f);
    m.SetColor("_RiftColor",new Color(.20f,.96f,.76f));
    m.SetColor("_RiftSecondary",new Color(.32f,.62f,1f));
    m.SetFloat("_RiftStrength",.95f);
    m.SetFloat("_AuroraMode",1f);
    break;
  }
 }
}
}
