using UnityEditor;
using UnityEngine;
namespace AnimeDungeon {
public static class OverhaulPipeline {
 public static void RebuildAllAndRelease(){
  VfxSetup.Run();
  CombatAudioExport.Export();
  CampaignBuilder.Build();
  ChapterPreviewBaker.Run();
  BuildRelease.Build();
  AssetDatabase.SaveAssets();
  Debug.Log("OVERHAUL_REBUILD_AND_RELEASE_OK");
 }
}
}
