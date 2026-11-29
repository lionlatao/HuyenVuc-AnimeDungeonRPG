using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
namespace AnimeDungeon{public static class RetargetAudit{
 public static void Run(){var log=new StringBuilder();var prefab=Resources.Load<GameObject>("Animations/UAL1_Standard");foreach(var name in new[]{"A_TPose","Idle_Loop","Jog_Fwd_Loop","Punch_Jab"}){var go=Object.Instantiate(prefab);var clip=Resources.LoadAll<AnimationClip>("Animations/UAL1_Standard").First(c=>!c.name.StartsWith("__")&&c.name.EndsWith("|"+name));clip.SampleAnimation(go,.5f);var bones=go.GetComponentsInChildren<Transform>().ToDictionary(t=>t.name,t=>t);log.AppendLine(name+" rootrot="+go.transform.eulerAngles+" upper="+(bones["lowerarm_l"].position-bones["upperarm_l"].position).normalized+" lower="+(bones["hand_l"].position-bones["lowerarm_l"].position).normalized+" leg="+(bones["calf_l"].position-bones["thigh_l"].position).normalized);Object.DestroyImmediate(go);}File.WriteAllText("Documentation/RetargetAudit.txt",log.ToString());}}
}
