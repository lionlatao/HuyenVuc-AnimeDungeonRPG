Shader "AnimeDungeon/AnimeCel"
{
    Properties
    {
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        _Color("Legacy Color", Color) = (1, 1, 1, 1)
        _ShadowTint("Shadow Band Tint", Color) = (0.66, 0.63, 0.79, 1)
        _RampThreshold("Cel Threshold", Range(-0.3, 0.5)) = 0.05
        _RampSmooth("Cel Smoothness", Range(0.005, 0.15)) = 0.042
        _SoftNormal("Face Normal Softening", Range(0, 0.7)) = 0.30
        _RimColor("Rim Tint", Color) = (0.55, 0.68, 1, 1)
        _RimPower("Rim Power", Range(1.2, 8.0)) = 3.4
        _RimStrength("Rim Strength", Range(0, 1.5)) = 0.26
        [HDR] _EmissionColor("Emission Color", Color) = (0, 0, 0, 0)
        [NoScaleOffset] _EmissionMap("Emission Map", 2D) = "white" {}
        _OutlineColor("Outline Ink Color", Color) = (0.08, 0.07, 0.15, 1)
        _OutlineWidth("Outline Width", Range(0, 4.0)) = 1.35
        _Cull("Cull", Float) = 2.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "AnimeCelForward"
            Tags { "LightMode" = "UniversalForward" }
            Cull [_Cull]
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex CelVert
            #pragma fragment CelFrag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float2 uv         : TEXCOORD2;
                half   fogFactor  : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_EmissionMap);
            SAMPLER(sampler_EmissionMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4  _BaseColor;
                half4  _Color;
                half4  _ShadowTint;
                half   _RampThreshold;
                half   _RampSmooth;
                half   _SoftNormal;
                half4  _RimColor;
                half   _RimPower;
                half   _RimStrength;
                half4  _EmissionColor;
                half4  _OutlineColor;
                half   _OutlineWidth;
                half   _Cull;
            CBUFFER_END

            Varyings CelVert(Attributes input)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, o);

                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);

                o.positionCS = posInputs.positionCS;
                o.positionWS = posInputs.positionWS;
                o.normalWS = normInputs.normalWS;
                o.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                o.fogFactor = ComputeFogFactor(posInputs.positionCS.z);
                return o;
            }

            half4 CelFrag(Varyings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);

                half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                half3 albedo = tex.rgb * _BaseColor.rgb;

                float3 V = GetWorldSpaceNormalizeViewDir(i.positionWS);
                float3 rawN = normalize(i.normalWS);
                float3 softProxy = normalize(V * 0.62 + float3(0.0, 0.38, 0.0));
                float3 N = normalize(lerp(rawN, softProxy, _SoftNormal));

                float4 shadowCoord = TransformWorldToShadowCoord(i.positionWS);
                Light mainLight = GetMainLight(shadowCoord);

                half ndl = dot(N, mainLight.direction);
                half shadowAtten = lerp(0.35h, 1.0h, mainLight.shadowAttenuation * mainLight.distanceAttenuation);
                half bandInput = ndl * shadowAtten;
                half band = smoothstep(_RampThreshold - _RampSmooth, _RampThreshold + _RampSmooth, bandInput);
                half midBand = smoothstep(_RampThreshold + 0.28h - _RampSmooth, _RampThreshold + 0.28h + _RampSmooth, bandInput);

                half3 shadowCol = albedo * _ShadowTint.rgb;
                half3 litCol = albedo * (1.0h + 0.08h * midBand);
                half3 lightTint = lerp(half3(1.0h, 1.0h, 1.0h), mainLight.color, 0.55h);
                half3 celRgb = lerp(shadowCol, litCol, band) * lightTint;

                half3 ambient = SampleSH(N) * albedo * 0.28h;
                celRgb += ambient;

                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = i.positionWS;
                inputData.normalWS = N;
                inputData.viewDirectionWS = V;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);

                uint pixelLightCount = GetAdditionalLightsCount();
                half3 extraLight = half3(0, 0, 0);
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    Light addL = GetAdditionalLight(lightIndex, inputData.positionWS, half4(1, 1, 1, 1));
                    half addNdl = smoothstep(-0.05h, 0.25h, dot(N, addL.direction));
                    half atten = addL.distanceAttenuation * addL.shadowAttenuation;
                    extraLight += albedo * addL.color * (addNdl * atten * 0.55h);
                LIGHT_LOOP_END
                celRgb += min(extraLight, albedo * 0.95h);
                #endif

                half fresnel = pow(1.0h - saturate(dot(rawN, V)), _RimPower);
                half rimMask = smoothstep(0.32h, 0.62h, fresnel) * lerp(0.35h, 1.0h, band);
                celRgb += _RimColor.rgb * (rimMask * _RimStrength);

                half3 emis = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, i.uv).rgb * _EmissionColor.rgb;
                celRgb += emis;

                celRgb = MixFog(celRgb, i.fogFactor);
                return half4(celRgb, tex.a * _BaseColor.a);
            }
            ENDHLSL
        }

        Pass
        {
            Name "AnimeOutline"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Front
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex OutlineVert
            #pragma fragment OutlineFrag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half   fogFactor  : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4  _BaseColor;
                half4  _Color;
                half4  _ShadowTint;
                half   _RampThreshold;
                half   _RampSmooth;
                half   _SoftNormal;
                half4  _RimColor;
                half   _RimPower;
                half   _RimStrength;
                half4  _EmissionColor;
                half4  _OutlineColor;
                half   _OutlineWidth;
                half   _Cull;
            CBUFFER_END

            Varyings OutlineVert(Attributes input)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, o);

                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                float4 posCS = posInputs.positionCS;

                if (_OutlineWidth > 0.001h)
                {
                    float3 normWS = TransformObjectToWorldNormal(input.normalOS);
                    float3 normVS = TransformWorldToViewDir(normWS, true);
                    float2 projDir = float2(normVS.x * UNITY_MATRIX_P[0][0], normVS.y * UNITY_MATRIX_P[1][1]);
                    float len = length(projDir);
                    float2 offsetDir = len > 0.0001 ? (projDir / len) : float2(0, 0);
                    float scaleW = clamp(posCS.w, 0.35, 7.5);
                    posCS.xy += offsetDir * (_OutlineWidth * 0.00115 * scaleW);
                    posCS.z -= 0.00008 * posCS.w;
                }
                else
                {
                    posCS = float4(0, 0, 0, 0);
                }

                o.positionCS = posCS;
                o.fogFactor = ComputeFogFactor(posInputs.positionCS.z);
                return o;
            }

            half4 OutlineFrag(Varyings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                half3 col = MixFog(_OutlineColor.rgb, i.fogFactor);
                return half4(col, 1.0h);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings ShadowVert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                float3 posWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normWS = TransformObjectToWorldNormal(input.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 lightDir = normalize(_LightPosition - posWS);
                #else
                float3 lightDir = _LightDirection;
                #endif
                float4 posCS = TransformWorldToHClip(ApplyShadowBias(posWS, normWS, lightDir));
                #if UNITY_REVERSED_Z
                posCS.z = min(posCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                posCS.z = max(posCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                o.positionCS = posCS;
                return o;
            }

            half4 ShadowFrag(Varyings i) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings DepthVert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                return o;
            }

            half4 DepthFrag(Varyings i) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Simple Lit"
}
