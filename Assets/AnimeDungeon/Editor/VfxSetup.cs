using UnityEditor;
using UnityEngine;
using System.IO;
namespace AnimeDungeon {
public static class VfxSetup {
 public static void Run(){
  Directory.CreateDirectory("Assets/AnimeDungeon/Resources/VFX");
  Make("ParticleTemplate","Universal Render Pipeline/Particles/Unlit",true);
  Make("AtlasTemplate","AnimeDungeon/AtlasVFX",true);
  EnsureCelTemplate();
  EnsureSkyTemplate();
  ImportFantasyUI();
  AssetDatabase.SaveAssets();
  Debug.Log("VFX_MATERIALS_READY");
 }
 public static void RebuildSkiesAndAssets(){
  Run();
  CombatAudioExport.SyncHeroSkillCatalogAsset();
  CampaignBuilder.Build();
  ExpansionBuilder.Run();
  ChapterPreviewBaker.Run();
  AssetDatabase.SaveAssets();
  Debug.Log("WORLD_SKIES_AND_UI_READY");
 }
 public static void ImportFantasyUI(){
  const string folder="Assets/AnimeDungeon/Resources/UI/Fantasy";
  if(!Directory.Exists(folder))return;
  AssetDatabase.Refresh();
  foreach(var file in Directory.GetFiles(folder,"*.png")){
   string assetPath=file.Replace('\\','/');
   var imp=AssetImporter.GetAtPath(assetPath) as TextureImporter;
   if(!imp)continue;
   bool isPanel=Path.GetFileNameWithoutExtension(assetPath)=="ui_panel_frame";
   Vector4 desiredBorder=isPanel?new Vector4(120,120,120,120):Vector4.zero;
   bool dirty=imp.textureType!=TextureImporterType.Sprite||imp.spriteImportMode!=SpriteImportMode.Single||!imp.alphaIsTransparency||imp.mipmapEnabled||imp.maxTextureSize!=1024||imp.textureCompression!=TextureImporterCompression.Uncompressed||(imp.spriteBorder-desiredBorder).sqrMagnitude>.5f;
   if(!dirty)continue;
   imp.textureType=TextureImporterType.Sprite;
   imp.spriteImportMode=SpriteImportMode.Single;
   imp.alphaIsTransparency=true;
   imp.mipmapEnabled=false;
   imp.maxTextureSize=1024;
   imp.textureCompression=TextureImporterCompression.Uncompressed;
   imp.spriteBorder=desiredBorder;
   imp.SaveAndReimport();
  }
 }
 public static void EnsureSkyTemplate(){
  Directory.CreateDirectory("Assets/AnimeDungeon/Resources/VFX");
  const string path="Assets/AnimeDungeon/Resources/VFX/AnimeSkyTemplate.mat";
  var shader=Shader.Find("AnimeDungeon/AnimeSky");
  if(!shader)return;
  var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(!mat){mat=new Material(shader);AnimeSkySystem.ConfigureMaterial(mat,0);AssetDatabase.CreateAsset(mat,path);}
  else if(mat.shader!=shader){mat.shader=shader;AnimeSkySystem.ConfigureMaterial(mat,0);EditorUtility.SetDirty(mat);}
 }
 public static void EnsureCelTemplate(){
  Directory.CreateDirectory("Assets/AnimeDungeon/Resources/VFX");
  const string path="Assets/AnimeDungeon/Resources/VFX/AnimeCelTemplate.mat";
  var shader=Shader.Find("AnimeDungeon/AnimeCel");
  if(!shader)return;
  var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
  else if(mat.shader!=shader){mat.shader=shader;EditorUtility.SetDirty(mat);}
 }
 static void Make(string name,string shader,bool transparent){
  string p="Assets/AnimeDungeon/Resources/VFX/"+name+".mat";
  var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m)return;
  m=new Material(Shader.Find(shader));m.SetColor("_BaseColor",Color.white);
  if(transparent&&m.HasProperty("_Surface")){m.SetFloat("_Surface",1);m.SetFloat("_Blend",1);m.SetInt("_SrcBlend",5);m.SetInt("_DstBlend",1);m.SetInt("_ZWrite",0);m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");}
  if(transparent)m.renderQueue=3000;
  AssetDatabase.CreateAsset(m,p);
 }
}
}
