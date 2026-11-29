Shader "AnimeDungeon/Menu Realm Rift" {
 Properties {
  _Tint("Rift tint",Color)=(.22,.32,.85,1)
  _MenuTime("Menu animation time",Float)=0
  _Opacity("Opening fade",Range(0,1))=1
 }
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"}
  Blend SrcAlpha One ZWrite Off Cull Off
  Pass {
   Tags {"LightMode"="UniversalForward"}
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct A {float4 positionOS:POSITION;float2 uv:TEXCOORD0;};
   struct V {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;};
   CBUFFER_START(UnityPerMaterial)
    float4 _Tint;float _MenuTime;float _Opacity;
   CBUFFER_END
   V vert(A i){V o;o.positionCS=TransformObjectToHClip(i.positionOS.xyz);o.uv=i.uv;return o;}
   half4 frag(V i):SV_Target {
    float2 p=(i.uv-.5)*2;float radius=length(p);float a=atan2(p.y,p.x);
    float t=_MenuTime*.28;
    float spiral=sin(a*4-radius*13+t*3)*.5+.5;
    float filaments=pow(saturate(sin(a*7+radius*20-t*5)*.5+.5),10);
    float edge=exp(-abs(radius-.85)*35);
    float mask=(1-smoothstep(.85,1,radius))*smoothstep(.12,.6,radius);
    half3 c=lerp(half3(.16,.11,.5),half3(.15,.65,1),spiral);
    c=(c*(.18+.3*filaments)+edge*half3(.32,.65,1))*_Tint.rgb*1.8;
    return half4(c,(mask*.36+edge*.5)*_Opacity);
   }
   ENDHLSL
  }
 }
}
