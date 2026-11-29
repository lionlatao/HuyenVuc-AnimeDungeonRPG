using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace AnimeDungeon {
public static class BuildPlaytest {
 [Serializable]class Report {public string result,path,version,product,utc,define;public int errors,warnings,scenes;public ulong bytes;public double seconds;}
 public static void Run(){Build();EditorApplication.Exit(0);}
 [MenuItem("Anime Dungeon/Build/Separate playtest Windows")]
 public static void Build(){
  const string folder="Builds/HuyenVuc_Test";Directory.CreateDirectory(folder);
  string output=Path.GetFullPath(folder+"/HuyenVuc_Test.exe");
  var backend=PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone);bool auto=PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64);var graphics=PlayerSettings.GetGraphicsAPIs(BuildTarget.StandaloneWindows64);
  string product=PlayerSettings.productName,version=PlayerSettings.bundleVersion;
  try{
   // A distinct product also isolates Unity's native window/display preferences.
   PlayerSettings.productName="HuyenVuc_Test";PlayerSettings.bundleVersion="0.4.4-test";
   PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{GraphicsDeviceType.Direct3D11});
   var build=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=CampaignProgress.Scenes,locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.CompressWithLz4HC,extraScriptingDefines=new[]{"HUYENVUC_PLAYTEST"}});var summary=build.summary;
   Directory.CreateDirectory("Documentation/Playtest");File.WriteAllText("Documentation/Playtest/BuildReport.json",JsonUtility.ToJson(new Report{result=summary.result.ToString(),path=output,version=PlayerSettings.bundleVersion,product=PlayerSettings.productName,utc=DateTime.UtcNow.ToString("O"),define="HUYENVUC_PLAYTEST",errors=summary.totalErrors,warnings=summary.totalWarnings,scenes=CampaignProgress.Scenes.Length,bytes=summary.totalSize,seconds=summary.totalTime.TotalSeconds},true));
   if(summary.result!=BuildResult.Succeeded)throw new Exception("Playtest build failed: "+summary.result);
   File.Copy("Documentation/PLAYTEST_GUIDE.md",folder+"/DOC_TRUOC_KHI_THU.md",true);
   File.Copy("Documentation/COMBAT_FIXES_043.md",folder+"/SUA_LOI_043.md",true);
   File.Copy("Documentation/PRESENTATION_044.md",folder+"/GIAO_DIEN_HOAT_ANH_044.md",true);
   Directory.CreateDirectory(folder+"/Licenses");foreach(var file in Directory.GetFiles("Builds/HuyenVuc/Licenses"))File.Copy(file,folder+"/Licenses/"+Path.GetFileName(file),true);
  }finally{
   PlayerSettings.productName=product;PlayerSettings.bundleVersion=version;PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,backend);PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,auto);PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,graphics);AssetDatabase.SaveAssets();
  }
 }
}
}

