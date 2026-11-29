using UnityEngine;
using UnityEngine.Rendering;
namespace AnimeDungeon {
// Test-only pipeline: Null graphics devices cannot create URP render targets.
// Physics, input and gameplay still run; production render settings are not saved.
public static class HeadlessTestGraphics {
 static HeadlessPipelineAsset asset;
 public static void Apply(){if(SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Null)return;if(!asset)asset=ScriptableObject.CreateInstance<HeadlessPipelineAsset>();QualitySettings.renderPipeline=asset;}
}
public class HeadlessPipelineAsset:RenderPipelineAsset {
 protected override RenderPipeline CreatePipeline()=>new HeadlessPipeline();
 class HeadlessPipeline:RenderPipeline {[System.Obsolete]protected override void Render(ScriptableRenderContext context,Camera[] cameras){}}
}
}
