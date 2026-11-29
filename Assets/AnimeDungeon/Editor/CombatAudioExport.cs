using System.IO;
using UnityEditor;
using UnityEngine;
namespace AnimeDungeon {
public static class CombatAudioExport {
 [MenuItem("Anime Dungeon/Audio/Export Combat & Skill Bank")]
 public static void Export(){
  const string folder="Assets/AnimeDungeon/Resources/CombatAudio";
  Directory.CreateDirectory(folder);
  int exported=0;
  foreach(var name in CombatAudio.Names()){
   var clip=CombatAudio.Generate(name);
   var data=new float[clip.samples*clip.channels];
   clip.GetData(data,0);
   using(var writer=new BinaryWriter(File.Create(folder+"/"+name+".wav"))){
    int bytes=data.Length*2;
    writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
    writer.Write(36+bytes);
    writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
    writer.Write(16);
    writer.Write((short)1);
    writer.Write((short)clip.channels);
    writer.Write(clip.frequency);
    writer.Write(clip.frequency*clip.channels*2);
    writer.Write((short)(clip.channels*2));
    writer.Write((short)16);
    writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
    writer.Write(bytes);
    foreach(float value in data)writer.Write((short)(Mathf.Clamp(value,-1,1)*32767));
   }
   Object.DestroyImmediate(clip);
   exported++;
  }
  SyncHeroSkillCatalogAsset();
  AssetDatabase.SaveAssets();
  AssetDatabase.Refresh();
  Debug.Log("COMBAT_AUDIO_BANK_EXPORTED count="+exported);
 }

 public static void SyncHeroSkillCatalogAsset(){
  var catalog=AssetDatabase.LoadAssetAtPath<HeroSkillCatalog>("Assets/AnimeDungeon/Resources/UI/HeroSkills.asset");
  if(!catalog||catalog.heroes==null)return;
  foreach(var heroSet in catalog.heroes){
   if(heroSet?.skills==null)continue;
   foreach(var skill in heroSet.skills){
    var def=HeroSkillCatalog.DefaultAudioFor(skill.mechanic);
    skill.windupSfx=def.windup;
    skill.castSfx=def.cast;
    skill.impactSfx=def.impact;
    HeroSkillCatalog.ApplySkillAudioAndStatDefaults(skill);
   }
  }
  EditorUtility.SetDirty(catalog);
 }

 public static void ExportAndExit(){
  Export();
  if(Application.isBatchMode)EditorApplication.Exit(0);
 }
}
}
