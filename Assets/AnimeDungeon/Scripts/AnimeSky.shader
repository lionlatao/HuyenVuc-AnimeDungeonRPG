Shader "AnimeDungeon/AnimeSky"
{
    Properties
    {
        _ZenithColor("Zenith Color", Color) = (0.09, 0.22, 0.52, 1)
        _MidSkyColor("Mid Sky Color", Color) = (0.24, 0.46, 0.78, 1)
        _HorizonColor("Horizon Color", Color) = (0.72, 0.62, 0.58, 1)
        _GroundColor("Ground Color", Color) = (0.16, 0.18, 0.24, 1)
        _CloudColorLit("Cloud Lit Color", Color) = (1.0, 0.96, 0.90, 1)
        _CloudColorShadow("Cloud Shadow Color", Color) = (0.42, 0.46, 0.66, 1)
        _CloudCoverage("Cloud Coverage", Range(0, 1)) = 0.52
        _CloudSpeed("Cloud Speed", Range(0, 0.2)) = 0.018
        _StarIntensity("Star Intensity", Range(0, 2)) = 0.35
        _CelestialDir("Celestial Direction", Vector) = (0.32, 0.42, 0.85, 0)
        _CelestialColor("Celestial Color", Color) = (1.0, 0.92, 0.74, 1)
        _CelestialSize("Celestial Size", Range(0.01, 0.15)) = 0.048
        _MoonCrescent("Moon Crescent Cut", Range(0, 1)) = 0.0
        _RiftColor("Rift / Aurora Primary", Color) = (0.28, 0.78, 1.0, 1)
        _RiftSecondary("Rift / Aurora Secondary", Color) = (0.68, 0.34, 1.0, 1)
        _RiftStrength("Rift / Aurora Strength", Range(0, 1.5)) = 0.45
        _AuroraMode("Aurora Curtain Mode", Range(0, 1)) = 0.0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Background"
            "RenderType" = "Background"
            "PreviewType" = "Skybox"
            "RenderPipeline" = "UniversalPipeline"
        }

        Cull Off
        ZWrite Off

        Pass
        {
            Name "AnimeSkyPass"
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex SkyVert
            #pragma fragment SkyFrag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 rayDir     : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                half4  _ZenithColor;
                half4  _MidSkyColor;
                half4  _HorizonColor;
                half4  _GroundColor;
                half4  _CloudColorLit;
                half4  _CloudColorShadow;
                half   _CloudCoverage;
                half   _CloudSpeed;
                half   _StarIntensity;
                float4 _CelestialDir;
                half4  _CelestialColor;
                half   _CelestialSize;
                half   _MoonCrescent;
                half4  _RiftColor;
                half4  _RiftSecondary;
                half   _RiftStrength;
                half   _AuroraMode;
            CBUFFER_END

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float Hash31(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            float Noise2D(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = Hash21(i);
                float b = Hash21(i + float2(1.0, 0.0));
                float c = Hash21(i + float2(0.0, 1.0));
                float d = Hash21(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float FbmClouds(float2 uv)
            {
                float v = 0.0;
                float amp = 0.52;
                float2x2 rot = float2x2(0.80, -0.60, 0.60, 0.80);
                for (int k = 0; k < 5; k++)
                {
                    v += amp * Noise2D(uv);
                    uv = mul(rot, uv) * 2.04 + float2(13.7, 7.3);
                    amp *= 0.50;
                }
                return v;
            }

            Varyings SkyVert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.rayDir = input.positionOS.xyz;
                return o;
            }

            half4 SkyFrag(Varyings input) : SV_Target
            {
                float3 dir = normalize(input.rayDir);
                float y = dir.y;
                float up = saturate(y);

                // 1. Multi-stop atmospheric sky dome gradient
                half3 sky = lerp(_HorizonColor.rgb, _MidSkyColor.rgb, smoothstep(0.0, 0.34, up));
                sky = lerp(sky, _ZenithColor.rgb, smoothstep(0.26, 0.88, up));
                if (y < 0.0)
                {
                    sky = lerp(_HorizonColor.rgb, _GroundColor.rgb, smoothstep(0.0, 0.32, -y));
                }

                float3 sunDir = normalize(_CelestialDir.xyz);
                float sunDot = dot(dir, sunDir);

                // Warm/cool atmospheric scattering glow near sun/moon
                half sunHalo = pow(saturate(sunDot * 0.5 + 0.5), 6.0) * smoothstep(-0.08, 0.25, y);
                sky += _CelestialColor.rgb * (sunHalo * 0.22h);

                float t = _Time.y;

                // 2. Twinkling starfield in upper dome
                if (_StarIntensity > 0.01h && y > 0.02)
                {
                    float3 starCell = floor(dir * 210.0);
                    float3 starLocal = frac(dir * 210.0) - 0.5;
                    float rnd = Hash31(starCell);
                    if (rnd > 0.972)
                    {
                        float dist = length(starLocal);
                        float twinkle = 0.65 + 0.35 * sin(t * (2.2 + frac(rnd * 43.0) * 4.5) + rnd * 90.0);
                        float star = smoothstep(0.24, 0.02, dist) * twinkle * smoothstep(0.03, 0.35, y);
                        half3 starTint = lerp(half3(0.78, 0.88, 1.0), half3(1.0, 0.93, 0.78), frac(rnd * 17.3));
                        sky += starTint * (star * _StarIntensity);
                    }
                }

                // 3. Dimensional Rift Scar OR Polar Aurora Borealis
                if (_RiftStrength > 0.01h && y > 0.02)
                {
                    if (_AuroraMode > 0.5h)
                    {
                        float2 auv = dir.xz / (y + 0.28);
                        float wave = sin(auv.x * 1.6 + t * 0.35 + Noise2D(auv * 0.8) * 3.2);
                        float curtain = smoothstep(0.55, 0.0, abs(wave - 0.15)) * smoothstep(0.05, 0.35, y) * smoothstep(0.92, 0.38, y);
                        float shimmer = 0.55 + 0.45 * Noise2D(float2(auv.x * 4.5 + t * 0.25, y * 9.0 - t * 0.6));
                        half3 auroraCol = lerp(_RiftColor.rgb, _RiftSecondary.rgb, saturate(y * 1.4));
                        sky += auroraCol * (curtain * shimmer * _RiftStrength * 0.75h);
                    }
                    else
                    {
                        float3 riftAxis = normalize(float3(-0.35, 0.62, 0.70));
                        float3 riftSide = normalize(cross(float3(0, 1, 0), riftAxis));
                        float along = dot(dir, riftSide);
                        float across = dot(dir - riftAxis * 0.68, normalize(cross(riftSide, riftAxis)));
                        float warp = (Noise2D(float2(along * 4.2 + t * 0.08, across * 5.0)) - 0.5) * 0.11;
                        float band = exp(-abs(across + warp) * 15.0) * smoothstep(0.58, 0.0, abs(along));
                        float core = exp(-abs(across + warp * 0.6) * 52.0) * smoothstep(0.46, 0.0, abs(along));
                        float mask = smoothstep(0.08, 0.32, y);
                        sky += (_RiftSecondary.rgb * (band * 0.55h) + _RiftColor.rgb * (core * 1.15h)) * (_RiftStrength * mask);
                    }
                }

                // 4. Celestial Sun / Crescent Moon disc
                if (y > -0.02)
                {
                    float angDist = acos(clamp(sunDot, -1.0, 1.0));
                    float disc = smoothstep(_CelestialSize, _CelestialSize * 0.84, angDist);
                    if (_MoonCrescent > 0.05h)
                    {
                        float3 cutDir = normalize(sunDir + float3(0.028 * _MoonCrescent, 0.016 * _MoonCrescent, -0.012));
                        float cutDist = acos(clamp(dot(dir, cutDir), -1.0, 1.0));
                        float shadowCut = smoothstep(_CelestialSize * 0.88, _CelestialSize * 0.74, cutDist);
                        disc = saturate(disc - shadowCut * _MoonCrescent);
                    }
                    float corona = exp(-angDist / max(0.015, _CelestialSize * 2.4)) * 0.38;
                    sky += _CelestialColor.rgb * (disc * 1.35h + corona) * smoothstep(-0.02, 0.08, y);
                }

                // 5. Multi-layered stylized cel-shaded Anime Clouds
                if (_CloudCoverage > 0.01h && y > 0.01)
                {
                    float horizonFade = smoothstep(0.015, 0.20, y);
                    float2 cloudUV = dir.xz / (y + 0.22);

                    // High-altitude wispy cirrus streaks
                    float2 cirrusUV = cloudUV * 0.95 + float2(t * _CloudSpeed * 0.45, -t * _CloudSpeed * 0.2);
                    float cirrus = FbmClouds(cirrusUV * float2(2.4, 0.75));
                    float cirrusMask = smoothstep(0.64, 0.88, cirrus) * horizonFade * 0.32;
                    sky = lerp(sky, _CloudColorLit.rgb, cirrusMask * _CloudCoverage);

                    // Main puffy anime cumulus layer with directional cel rim lighting
                    float2 mainUV = cloudUV * 1.35 + float2(t * _CloudSpeed, t * _CloudSpeed * 0.42);
                    float nBase = FbmClouds(mainUV);
                    float2 lightStep = normalize(sunDir.xz + float2(0.001, 0.001)) * 0.085;
                    float nLit = FbmClouds(mainUV + lightStep);

                    float threshold = lerp(0.72, 0.34, _CloudCoverage);
                    float cloudAlpha = smoothstep(threshold, threshold + 0.14, nBase) * horizonFade;

                    // Cel-shaded bright silver/gold rim vs soft painted shadow belly
                    float rimGrad = saturate((nBase - nLit) * 4.5 + 0.48 + saturate(sunDot) * 0.32);
                    float celBand = smoothstep(0.36, 0.56, rimGrad);
                    float silverLining = smoothstep(threshold, threshold + 0.045, nBase) * (1.0 - smoothstep(threshold + 0.045, threshold + 0.13, nBase));

                    half3 cloudRgb = lerp(_CloudColorShadow.rgb, _CloudColorLit.rgb, celBand);
                    cloudRgb += _CelestialColor.rgb * (silverLining * (0.35h + 0.45h * saturate(sunDot)));

                    // Blend clouds seamlessly toward horizon haze
                    cloudRgb = lerp(_HorizonColor.rgb, cloudRgb, smoothstep(0.01, 0.24, y));
                    sky = lerp(sky, cloudRgb, cloudAlpha * 0.94h);
                }

                return half4(sky, 1.0h);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
