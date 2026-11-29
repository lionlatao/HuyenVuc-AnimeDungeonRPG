using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace AnimeDungeon {
public static class EnemyMotionAudit {
 public static void Run(){var report=new System.Text.StringBuilder();foreach(var path in new[]{"Models/dog-monster/source/Doggy","Models/ragno-monster/source/Ragno monster"}){
 report.AppendLine(path);var prefab=Resources.Load<GameObject>(path);var go=Object.Instantiate(prefab);foreach(var skin in go.GetComponentsInChildren<SkinnedMeshRenderer>())foreach(var b in skin.bones.Where(b=>b).Distinct())report.AppendLine("BONE "+b.name+" parent="+b.parent.name+" pos="+go.transform.InverseTransformPoint(b.position));
 foreach(var clip in Resources.LoadAll<AnimationClip>(path).Where(c=>!c.name.StartsWith("__"))){var bindings=AnimationUtility.GetCurveBindings(clip);report.AppendLine(clip.name+" duration="+clip.length+" curves="+bindings.Length);foreach(var binding in bindings.Take(6)){var c=AnimationUtility.GetEditorCurve(clip,binding);report.AppendLine(binding.path+" "+binding.propertyName+" min="+c.keys.Min(k=>k.value)+" max="+c.keys.Max(k=>k.value));}}Object.DestroyImmediate(go);}
 File.WriteAllText("Documentation/EnemyMotionBones.txt",report.ToString());Debug.Log("ENEMY_MOTION_AUDIT_DONE");EditorApplication.Exit(0);}
}
}
