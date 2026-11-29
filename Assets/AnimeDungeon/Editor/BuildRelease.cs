using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
namespace AnimeDungeon {
public static class BuildRelease {
 [Serializable]class Report{public string result,path,version,utc;public ulong bytes;public int warnings,errors,saveSchema;public double seconds;}
 public static void Run(){Build();EditorApplication.Exit(0);}
 public static void Build(){
  VfxSetup.EnsureCelTemplate();
  VfxSetup.EnsureSkyTemplate();
  VfxSetup.ImportFantasyUI();
  const string folder="Builds/HuyenVuc";Directory.CreateDirectory(folder);string output=Path.GetFullPath(folder+"/HuyenVuc.exe");
  // Product/company identifiers deliberately stay unchanged for existing saves.
  PlayerSettings.defaultScreenWidth=1600;PlayerSettings.defaultScreenHeight=900;PlayerSettings.resizableWindow=true;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.bundleVersion="0.9.4";
  var backend=PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone);bool auto=PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64);var graphics=PlayerSettings.GetGraphicsAPIs(BuildTarget.StandaloneWindows64);
  try{
   PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{GraphicsDeviceType.Direct3D11});
   var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=CampaignProgress.Scenes,locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.CompressWithLz4HC});var summary=result.summary;
   string utcNow=DateTime.UtcNow.ToString("O");
   File.WriteAllText("Documentation/ReleaseBuildReport.json",JsonUtility.ToJson(new Report{result=summary.result.ToString(),path=output,version=PlayerSettings.bundleVersion,utc=utcNow,saveSchema=ProgressRepository.SchemaVersion,bytes=summary.totalSize,warnings=summary.totalWarnings,errors=summary.totalErrors,seconds=summary.totalTime.TotalSeconds},true));
   if(summary.result!=BuildResult.Succeeded)throw new Exception("Windows build failed: "+summary.result);
   File.Copy("Documentation/README.md",folder+"/HUONG_DAN.md",true);File.Copy("Documentation/EXPANSION_GUIDE.md",folder+"/CHUONG_MOI.md",true);File.Copy("Documentation/COMBAT_PRESENTATION_041.md",folder+"/CHIEN_DAU.md",true);Directory.CreateDirectory(folder+"/Licenses");foreach(string name in new[]{"BeVietnamPro-OFL.txt","Cormorant-OFL.txt","NOTICE.md"})File.Copy("Assets/Art/UI/Fonts/"+name,folder+"/Licenses/"+name,true);
   File.Copy("Documentation/SAVE_042.md",folder+"/LUU_TIEN_TRINH.md",true);
   File.Copy("Documentation/COMBAT_FIXES_043.md",folder+"/SUA_LOI_043.md",true);
   File.Copy("Documentation/PRESENTATION_044.md",folder+"/GIAO_DIEN_HOAT_ANH_044.md",true);
   File.Copy("Assets/Art/UI/SkillIcons/NOTICE.md",folder+"/Licenses/SkillIcons-NOTICE.md",true);
   File.Copy("Assets/AnimeDungeon/Resources/VFX/KenneyParticleLicense.txt",folder+"/Licenses/KenneyParticleLicense.txt",true);
   File.Copy("Assets/AnimeDungeon/Resources/EnemyExpansion/Source_License_Standard.txt",folder+"/Licenses/EnemyExpansion-License.txt",true);
   File.Copy("Documentation/EXPANSION_GUIDE.md",folder+"/Licenses/Expansion-Sources.md",true);
   File.Copy("Documentation/PIXELFX_THUC_TINH_050.md",folder+"/PIXELFX_THUC_TINH_050.md",true);
   File.Copy("Documentation/VFX_UI_OVERHAUL_060.md",folder+"/VFX_UI_OVERHAUL_060.md",true);
   File.Copy("Documentation/OVERHAUL_070.md",folder+"/DAI_TU_TOAN_DIEN_070.md",true);
   if(File.Exists("Documentation/OVERHAUL_080.md"))File.Copy("Documentation/OVERHAUL_080.md",folder+"/DAI_TU_TOAN_DIEN_080.md",true);
   if(File.Exists("Documentation/OVERHAUL_090.md"))File.Copy("Documentation/OVERHAUL_090.md",folder+"/TAM_ANH_HOP_KICH_090.md",true);
   File.Copy("Assets/AnimeDungeon/Resources/VFX/PixelFX/PixelFX-License.txt",folder+"/Licenses/PixelFX-License.txt",true);
   WriteManifest(folder,PlayerSettings.bundleVersion,utcNow,ProgressRepository.SchemaVersion);
   Debug.Log("HUYEN_VUC_BUILD_SUCCEEDED "+output);
  }finally{PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,backend);PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,auto);PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,graphics);AssetDatabase.SaveAssets();}
 }
 static void WriteManifest(string folder,string version,string utc,int schema){
  string[] tracked={"HuyenVuc.exe","UnityPlayer.dll","HuyenVuc_Data\\Managed\\Assembly-CSharp.dll","HuyenVuc_Data\\data.unity3d"};
  var sb=new StringBuilder();
  sb.AppendLine("{");
  sb.AppendLine("    \"version\":  \""+version+"\",");
  sb.AppendLine("    \"utc\":  \""+utc+"\",");
  sb.AppendLine("    \"saveSchema\":  "+schema+",");
  sb.AppendLine("    \"files\":  [");
  using var sha=SHA256.Create();
  var present=tracked.Where(rel=>File.Exists(Path.Combine(folder,rel))).ToArray();
  for(int i=0;i<present.Length;i++){
   string rel=present[i],full=Path.Combine(folder,rel);
   var info=new FileInfo(full);
   using var stream=File.OpenRead(full);
   string hash=BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","");
   sb.AppendLine("                  {");
   sb.AppendLine("                      \"path\":  \""+rel.Replace("\\","\\\\")+"\",");
   sb.AppendLine("                      \"sha256\":  \""+hash+"\",");
   sb.AppendLine("                      \"bytes\":  "+info.Length);
   sb.AppendLine(i==present.Length-1?"                  }":"                  },");
  }
  sb.AppendLine("              ]");
  sb.AppendLine("}");
  File.WriteAllText(Path.Combine(folder,"BUILD_MANIFEST.json"),sb.ToString());
 }
}
}
