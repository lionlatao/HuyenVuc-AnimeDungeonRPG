using System.IO;
using UnityEditor;
using UnityEngine;
namespace AnimeDungeon {
// Import utility only. The existing ScriptableObject is the source of skill IDs and timelines.
public static class HeroSkillBuilder {
 public static void Run(){AssetDatabase.Refresh();foreach(var file in Directory.GetFiles("Assets/Art/UI/SkillIcons","*.png",SearchOption.AllDirectories)){var path=file.Replace('\\','/');var importer=AssetImporter.GetAtPath(path) as TextureImporter;if(!importer)continue;importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.maxTextureSize=256;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();}AssetDatabase.SaveAssets();Debug.Log("Skill Sprite imports updated; catalog data preserved.");}
}
}
