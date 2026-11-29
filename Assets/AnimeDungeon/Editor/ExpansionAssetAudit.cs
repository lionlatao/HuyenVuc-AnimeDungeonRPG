using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEditor;
namespace AnimeDungeon {
public static class ExpansionAssetAudit {
 public const string Root="Assets/AnimeDungeon/Environments/";
 public static void Run(){var log=new StringBuilder();foreach(var guid in AssetDatabase.FindAssets("t:Texture2D",new[]{Root})){var path=AssetDatabase.GUIDToAssetPath(guid);var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.maxTextureSize=1024;if(path.Contains("Normal"))importer.textureType=TextureImporterType.NormalMap;importer.SaveAndReimport();}
 foreach(var guid in AssetDatabase.FindAssets("t:Model",new[]{Root})){var path=AssetDatabase.GUIDToAssetPath(guid);var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);var go=Object.Instantiate(prefab);var rr=go.GetComponentsInChildren<Renderer>();if(rr.Length==0)throw new System.Exception("Empty model "+path);var b=rr[0].bounds;foreach(var r in rr)b.Encapsulate(r.bounds);log.AppendLine(path+" bounds="+b+" mats="+string.Join(",",rr.SelectMany(r=>r.sharedMaterials).Select(m=>m?m.name:"NULL").Distinct()));Object.DestroyImmediate(go);}
 File.WriteAllText("Documentation/ExpansionAssetAudit.txt",log.ToString());AssetDatabase.SaveAssets();Debug.Log("EXPANSION_ASSET_AUDIT_PASS");}
}
}
