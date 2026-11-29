using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace AnimeDungeon {
// A complete progress snapshot; preferences stay in PlayerPrefs.
// No PlayerPrefs writes or deletions are performed during legacy import.
public sealed class ProgressRepository {
 public const int SchemaVersion=1;
 [Serializable]public class Entry {public string key;public int value;}
 [Serializable]public class Data {public int schemaVersion=SchemaVersion;public long revision;public string utc;public Entry[] entries;}
 [Serializable]public class Envelope {public int schemaVersion=SchemaVersion;public string payload,sha256;}
 readonly string path;
 readonly Func<string,bool> legacyHas;
 readonly Func<string,int> legacyRead;
 Dictionary<string,int> values=new();
 bool loaded,dirty,primaryValid,blocked;
 long revision;
 public string LastError{get;private set;}="";
 public string LoadSource{get;private set;}="";
 public string FilePath=>path;
 public ProgressRepository(string path,Func<string,bool> legacyHas=null,Func<string,int> legacyRead=null){this.path=path;this.legacyHas=legacyHas;this.legacyRead=legacyRead;}

 public static IEnumerable<string> Keys(){
  foreach(var key in new[]{"AnimeDungeonRPG.UnlockedChapter.v1","AnimeDungeonRPG.ResumeChapter.v1","AnimeDungeonRPG.ResumeHero.v1","AnimeDungeonRPG.CompletedMask.v1","AnimeDungeonRPG.CheckpointWave.v1","AnimeDungeonRPG.FirstRewardMask.v1","AD.Expansion.Migrated.v1","AD.Relics.Slot0","AD.Relics.Slot1"})yield return key;
  foreach(var field in new[]{"Coins","Essence","Flasks","Weapon","Armor","EssenceAwakening","WeaponEquipped","ArmorEquipped"})yield return "AD.Inventory."+field;
  for(int c=0;c<CampaignProgress.Scenes.Length;c++){
   yield return "AnimeDungeonRPG.Waves."+c;
   yield return "AD.Record.Rank."+c;
   yield return "AD.Expansion.v1."+c+".Objectives";
   yield return "AD.Expansion.v1."+c+".Chest";
   yield return "AD.Expansion.v1."+c+".WaveChest";
  }
  for(int h=0;h<3;h++)for(int s=0;s<4;s++)yield return "AD.SkillSlot."+h+"."+s;
 }
 static IEnumerable<string> SupplementalLegacyKeys(){
  yield return "AnimeDungeonRPG.FirstRewardMask.v1";
  yield return "AD.Inventory.EssenceAwakening";
  yield return "AD.Relics.Slot0";
  yield return "AD.Relics.Slot1";
  for(int c=0;c<CampaignProgress.Scenes.Length;c++){
   yield return "AD.Record.Rank."+c;
   yield return "AD.Expansion.v1."+c+".WaveChest";
  }
 }
 static readonly HashSet<string> known=new(Keys());
 public static bool Owns(string key)=>known.Contains(key);
 static int Normalize(string key,int value){
  if(key.Contains("CompletedMask")||key.Contains("FirstRewardMask"))return Mathf.Max(0,value)&((1<<CampaignProgress.Scenes.Length)-1);
  if(key.Contains("UnlockedChapter")||key.Contains("ResumeChapter"))return Mathf.Clamp(value,0,CampaignProgress.Scenes.Length-1);
  if(key.Contains("ResumeHero"))return Mathf.Clamp(value,0,2);
  if(key.Contains("CheckpointWave"))return Mathf.Clamp(value,1,3);
  if(key=="AD.Inventory.EssenceAwakening")return Mathf.Clamp(value,0,CombatInventory.MaxEssenceAwakening);
  if(key=="AD.Relics.Slot0"||key=="AD.Relics.Slot1")return Mathf.Clamp(value,0,CombatRelics.Catalog.Length);
  if(key.StartsWith("AD.Record.Rank.",StringComparison.Ordinal))return Mathf.Clamp(value,0,4);
  if(key.StartsWith("AnimeDungeonRPG.Waves.",StringComparison.Ordinal))return Mathf.Clamp(value,0,3);
  if(key.EndsWith("Objectives",StringComparison.Ordinal))return Mathf.Max(0,value)&7;
  if(key.EndsWith("Chest",StringComparison.Ordinal)||key.EndsWith("Equipped",StringComparison.Ordinal)||key=="AD.Expansion.Migrated.v1")return value==0?0:1;
  return Mathf.Clamp(value,0,1000000000);
 }
 public int Get(string key,int fallback=0){EnsureLoaded();return values.TryGetValue(key,out var value)?value:fallback;}
 public bool Has(string key){EnsureLoaded();return values.ContainsKey(key);}
 public void Set(string key,int value){EnsureLoaded();if(!Owns(key))throw new ArgumentException("Unknown progress key: "+key);if(blocked)return;value=Normalize(key,value);if(!values.TryGetValue(key,out var old)||old!=value){values[key]=value;dirty=true;}}
 public Dictionary<string,int> Capture(){EnsureLoaded();return new Dictionary<string,int>(values);}
 public void Restore(Dictionary<string,int> snapshot){values=new Dictionary<string,int>(snapshot);dirty=true;}
 static string Hash(string text){using(var hash=SHA256.Create())return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-","");}

 // A future schema is protected even if an older backup is readable.
 Data Read(string file){
  if(new FileInfo(file).Length>1024*1024)throw new InvalidDataException("Save exceeds size limit");
  var envelope=JsonUtility.FromJson<Envelope>(File.ReadAllText(file,Encoding.UTF8));
  if(envelope==null)throw new InvalidDataException("Empty save envelope");
  if(envelope.schemaVersion>SchemaVersion)throw new NotSupportedException("Save belongs to a newer game version");
  if(envelope.schemaVersion!=SchemaVersion||string.IsNullOrEmpty(envelope.payload)||Hash(envelope.payload)!=envelope.sha256)throw new InvalidDataException("Save checksum or schema is invalid");
  var data=JsonUtility.FromJson<Data>(envelope.payload);
  if(data==null||data.schemaVersion!=SchemaVersion||data.revision<1||data.entries==null||data.entries.Length>known.Count)throw new InvalidDataException("Save structure is invalid");
  var keys=new HashSet<string>();
  foreach(var entry in data.entries)if(entry==null||entry.key==null||!Owns(entry.key)||!keys.Add(entry.key)||Normalize(entry.key,entry.value)!=entry.value)throw new InvalidDataException("Save contains invalid progress values");
  return data;
 }
 void Accept(Data data,string source){
  values=data.entries.ToDictionary(e=>e.key,e=>e.value);revision=data.revision;LoadSource=source;
  if(source=="primary"&&legacyHas!=null&&legacyRead!=null){
   foreach(var key in SupplementalLegacyKeys()){
    if(!values.ContainsKey(key)&&legacyHas(key)){values[key]=Normalize(key,legacyRead(key));dirty=true;}
   }
  }
 }
 void EnsureLoaded(){
  if(loaded)return;loaded=true;
  try{
   if(File.Exists(path)){
    try{Accept(Read(path),"primary");primaryValid=true;return;}
    catch(NotSupportedException){throw;}
    catch(Exception e)when(e is IOException||e is InvalidDataException||e is ArgumentException||e is FormatException){LastError=e.Message;}
   }
   if(File.Exists(path+".bak")){
    try{Accept(Read(path+".bak"),"backup");dirty=true;LastError="";return;}
    catch(NotSupportedException){throw;}
    catch(Exception e)when(e is IOException||e is InvalidDataException||e is ArgumentException||e is FormatException){LastError=e.Message;}
   }
   if(File.Exists(path)||File.Exists(path+".bak"))throw new InvalidDataException("No readable progress snapshot; existing files are preserved");
   foreach(var key in known)if(legacyHas!=null&&legacyRead!=null&&legacyHas(key))values[key]=Normalize(key,legacyRead(key));
   LoadSource="legacy";dirty=true;LastError="";
  }catch(Exception e)when(e is IOException||e is InvalidDataException||e is UnauthorizedAccessException||e is NotSupportedException||e is ArgumentException){blocked=true;LastError=e.Message;LoadSource="blocked";}
 }
 public bool Save(){
  EnsureLoaded();if(blocked)return false;if(!dirty){LastError="";return true;}
  try{
   var data=new Data{revision=revision+1,utc=DateTime.UtcNow.ToString("O"),entries=values.OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>new Entry{key=p.Key,value=p.Value}).ToArray()};
   string payload=JsonUtility.ToJson(data),json=JsonUtility.ToJson(new Envelope{payload=payload,sha256=Hash(payload)},true);
   string directory=Path.GetDirectoryName(path);if(!string.IsNullOrEmpty(directory))Directory.CreateDirectory(directory);
   byte[] bytes=Encoding.UTF8.GetBytes(json);
   using(var stream=new FileStream(path+".tmp",FileMode.Create,FileAccess.Write,FileShare.None)){stream.Write(bytes,0,bytes.Length);stream.Flush(true);}
   // Replace is atomic on the supported Windows filesystem. When recovering,
   // do not replace the good backup with the corrupt primary.
   if(File.Exists(path))File.Replace(path+".tmp",path,primaryValid?path+".bak":null);
   else File.Move(path+".tmp",path);
   revision=data.revision;primaryValid=true;dirty=false;LoadSource="primary";LastError="";return true;
  }catch(Exception e)when(e is IOException||e is UnauthorizedAccessException||e is NotSupportedException||e is ArgumentException){LastError=e.Message;return false;}
 }
}
}
