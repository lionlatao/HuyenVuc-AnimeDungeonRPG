Shader "AnimeDungeon/AtlasVFX" {
 Properties { [MainTexture] _BaseMap("Atlas",2D)="white"{} [MainColor] _BaseColor("Tint",Color)=(1,1,1,1) _Monochrome("Recolor",Float)=1 _DstBlend("DstBlend",Float)=1 }
 SubShader {Tags{"RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline"} Blend SrcAlpha [_DstBlend] ZWrite Off Cull Off
 Pass {Name "Unlit" Tags{"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct Attributes{float4 positionOS:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
 struct Varyings{float4 positionCS:SV_POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
 TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
 CBUFFER_START(UnityPerMaterial)
 float4 _BaseMap_ST;float4 _BaseColor;float _Monochrome;
 CBUFFER_END
 Varyings vert(Attributes i){Varyings o;o.positionCS=TransformObjectToHClip(i.positionOS.xyz);o.uv=TRANSFORM_TEX(i.uv,_BaseMap);o.color=i.color*_BaseColor;return o;}
 half4 frag(Varyings i):SV_Target{half4 t=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv);half intensity=max(t.r,max(t.g,t.b));half3 rgb=lerp(t.rgb,intensity.xxx,_Monochrome);return half4(rgb*i.color.rgb,t.a*i.color.a);}
 ENDHLSL
 }
 }
}
