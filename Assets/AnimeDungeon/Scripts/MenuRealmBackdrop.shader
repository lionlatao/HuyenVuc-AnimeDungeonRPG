Shader "AnimeDungeon/Menu Realm Backdrop" {
 Properties {
  [MainTexture] _BaseMap("Fantasy panorama",2D)="black"{}
  _Crop("Aspect preserving crop",Vector)=(1,1,0,0)
  _Pan("Slow parallax",Vector)=(0,0,0,0)
 }
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Background"}
  ZWrite Off ZTest LEqual Cull Off
  Pass {
   Tags {"LightMode"="UniversalForward"}
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct A {float4 positionOS:POSITION;float2 uv:TEXCOORD0;};
   struct V {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;};
   TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
   CBUFFER_START(UnityPerMaterial)
    float4 _Crop;float4 _Pan;float4 _BaseMap_ST;
   CBUFFER_END
   V vert(A i){V o;o.positionCS=TransformObjectToHClip(i.positionOS.xyz);o.uv=i.uv;return o;}
   half4 frag(V i):SV_Target {
    float2 uv=(i.uv-.5)*_Crop.xy+.5+_Pan.xy;
    half3 c=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,saturate(uv)).rgb;
    float left=1-smoothstep(.04,.48,i.uv.x);
    c=lerp(c,c*half3(.55,.66,.83),left*.48);
    return half4(c,1);
   }
   ENDHLSL
  }
 }
}
