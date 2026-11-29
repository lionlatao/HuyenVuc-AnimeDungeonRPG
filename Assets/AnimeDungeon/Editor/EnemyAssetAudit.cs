using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
namespace AnimeDungeon {
public static class EnemyAssetAudit {
 public static void Run(){var log=new StringBuilder();foreach(var guid in AssetDatabase.FindAssets("t:Model",new[]{"Assets/AnimeDungeon/Resources/Models/tribal-monster","Assets/AnimeDungeon/Resources/Models/zombie-monster-slasher-necromorph"})){var path=AssetDatabase.GUIDToAssetPath(guid);var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);log.AppendLine(path);foreach(var clip in AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>())log.AppendLine("CLIP "+clip.name+" seconds="+clip.length+" human="+clip.humanMotion);foreach(var renderer in model.GetComponentsInChildren<Renderer>(true))log.AppendLine("RENDERER "+renderer.name+" materials="+string.Join(",",renderer.sharedMaterials.Select(m=>m?m.name:"NULL")));foreach(var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))log.AppendLine("BONES "+string.Join(",",skin.bones.Where(b=>b).Select(b=>b.name)));}File.WriteAllText("Documentation/EnemyAssetAudit.txt",log.ToString());Debug.Log("ENEMY_ASSET_AUDIT_COMPLETE");}
}
}
