using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;
namespace AnimeDungeon {
// Campaign artwork uses framed views inside the actual levels, not floating
// floor-plan thumbnails. Generated source PNGs remain separate from scene assets.
public static class ChapterPreviewBaker {
 public static void Run(){
  var notes=new List<string>();Directory.CreateDirectory("Assets/AnimeDungeon/Resources/ChapterPreviews");Directory.CreateDirectory("Documentation/Screenshots");
  var cameras=new[]{
   new Vector3(0f,4.3f,-3.5f),
   new Vector3(-3.2f,4.6f,6f),
   new Vector3(0f,3.9f,45f),
   new Vector3(11f,4.8f,10f),
   new Vector3(8.5f,4.2f,9f),
   new Vector3(8.5f,4.0f,10f),
   new Vector3(4.2f,3.1f,6f)
  };
  var targets=new[]{
   new Vector3(0f,2.6f,46f),
   new Vector3(.5f,3.0f,62f),
   new Vector3(0f,3.1f,84f),
   new Vector3(-4f,4.5f,60f),
   new Vector3(-4f,3.8f,52f),
   new Vector3(-5f,3.0f,52f),
   new Vector3(-6f,2.2f,34f)
  };
  for(int chapter=0;chapter<CampaignProgress.Scenes.Length;chapter++){
   EditorSceneManager.OpenScene(CampaignProgress.Scenes[chapter]);var game=Object.FindFirstObjectByType<DungeonGame>();var camera=game.view;
   AnimeSkySystem.ApplyForChapter(chapter,camera);
   camera.transform.position=cameras[chapter];camera.transform.LookAt(targets[chapter]);camera.orthographic=false;camera.fieldOfView=56;camera.nearClipPlane=.15f;camera.farClipPlane=500;camera.aspect=16f/9;
   var camData=camera.GetUniversalAdditionalCameraData();camData.renderPostProcessing=true;
   var broken=Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).SelectMany(r=>r.sharedMaterials).Where(m=>!m||!m.shader||m.shader.name.Contains("InternalError")).ToArray();if(broken.Length>0)throw new Exception("Missing/invalid materials in chapter "+chapter+": "+broken.Length);
   var active=RenderTexture.active;var previous=camera.targetTexture;var rt=new RenderTexture(1600,900,24);camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;var image=new Texture2D(1600,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply();
   int pink=0;var pixels=image.GetPixels32();foreach(var color in pixels)if(color.r>190&&color.g<75&&color.b>190)pink++;
   if(pink>pixels.Length*.025f)throw new Exception("Magenta shader-error pixels in chapter "+chapter+": "+pink);
   var bytes=image.EncodeToPNG();string path="Assets/AnimeDungeon/Resources/ChapterPreviews/Chapter"+chapter+".png";File.WriteAllBytes(path,bytes);File.WriteAllBytes("Documentation/Screenshots/Journey_"+(chapter+1)+".png",bytes);notes.Add("Chapter "+(chapter+1)+": 1600x900 framed level view; invalid materials=0; magenta pixels="+pink);
   camera.targetTexture=previous;RenderTexture.active=active;Object.DestroyImmediate(image);Object.DestroyImmediate(rt);
   AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Default;importer.mipmapEnabled=false;importer.maxTextureSize=2048;importer.wrapMode=TextureWrapMode.Clamp;importer.SaveAndReimport();
  }
  File.WriteAllText("Documentation/ChapterPreviewReport.txt","Passed=True\nUTC="+DateTime.UtcNow.ToString("O")+"\n"+string.Join("\n",notes));EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);Debug.Log("CHAPTER_PREVIEWS_BAKED");
 }
}
}
