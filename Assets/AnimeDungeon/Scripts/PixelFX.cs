using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace AnimeDungeon {
    /// <summary>
    /// Procedural Anime & Pixel VFX flipbook engine integrated from patch-gg/pixelfx.
    /// Manages 2D/3D sprite sheet particle flipbooks for combat abilities, projectiles, and status effects.
    /// </summary>
    public static class PixelFX {
        public struct SheetInfo {
            public string resourcePath;
            public int tilesX;
            public int tilesY;
            public int totalFrames;
            public float defaultDuration;
            public bool isAdditive;
            public bool isLooping;
        }

        private static readonly Dictionary<string, SheetInfo> s_Sheets = new(StringComparer.OrdinalIgnoreCase) {
            ["portal"] = new SheetInfo { resourcePath = "VFX/PixelFX/portal", tilesX = 8, tilesY = 9, totalFrames = 72, defaultDuration = 1.8f, isAdditive = true, isLooping = true },
            ["spell-charge"] = new SheetInfo { resourcePath = "VFX/PixelFX/spell-charge", tilesX = 6, tilesY = 8, totalFrames = 48, defaultDuration = 0.75f, isAdditive = true, isLooping = true },
            ["big-explosion"] = new SheetInfo { resourcePath = "VFX/PixelFX/big-explosion", tilesX = 14, tilesY = 16, totalFrames = 217, defaultDuration = 1.1f, isAdditive = false, isLooping = false },
            ["grenade"] = new SheetInfo { resourcePath = "VFX/PixelFX/grenade", tilesX = 10, tilesY = 13, totalFrames = 127, defaultDuration = 0.8f, isAdditive = false, isLooping = false },
            ["plasma-explosion"] = new SheetInfo { resourcePath = "VFX/PixelFX/plasma-explosion", tilesX = 7, tilesY = 8, totalFrames = 52, defaultDuration = 0.55f, isAdditive = true, isLooping = false },
            ["smoke-bomb"] = new SheetInfo { resourcePath = "VFX/PixelFX/smoke-bomb", tilesX = 11, tilesY = 14, totalFrames = 151, defaultDuration = 1.2f, isAdditive = false, isLooping = false },
            ["fire-ring"] = new SheetInfo { resourcePath = "VFX/PixelFX/fire-ring", tilesX = 9, tilesY = 14, totalFrames = 118, defaultDuration = 0.95f, isAdditive = true, isLooping = false },
            ["fireball"] = new SheetInfo { resourcePath = "VFX/PixelFX/fireball", tilesX = 4, tilesY = 9, totalFrames = 36, defaultDuration = 0.55f, isAdditive = true, isLooping = true },
            ["chain-lightning"] = new SheetInfo { resourcePath = "VFX/PixelFX/chain-lightning", tilesX = 5, tilesY = 11, totalFrames = 55, defaultDuration = 0.45f, isAdditive = true, isLooping = false },
            ["charge-up"] = new SheetInfo { resourcePath = "VFX/PixelFX/charge-up", tilesX = 8, tilesY = 11, totalFrames = 82, defaultDuration = 0.65f, isAdditive = true, isLooping = true },
            ["lightning-strike"] = new SheetInfo { resourcePath = "VFX/PixelFX/lightning-strike", tilesX = 11, tilesY = 9, totalFrames = 91, defaultDuration = 0.85f, isAdditive = true, isLooping = false },
            ["thunderclap"] = new SheetInfo { resourcePath = "VFX/PixelFX/thunderclap", tilesX = 6, tilesY = 10, totalFrames = 58, defaultDuration = 0.6f, isAdditive = true, isLooping = false },
            ["double-slash"] = new SheetInfo { resourcePath = "VFX/PixelFX/double-slash", tilesX = 5, tilesY = 5, totalFrames = 25, defaultDuration = 0.32f, isAdditive = true, isLooping = false },
            ["sword-slash"] = new SheetInfo { resourcePath = "VFX/PixelFX/sword-slash", tilesX = 5, tilesY = 5, totalFrames = 24, defaultDuration = 0.28f, isAdditive = true, isLooping = false },
            ["tornado"] = new SheetInfo { resourcePath = "VFX/PixelFX/tornado", tilesX = 8, tilesY = 8, totalFrames = 60, defaultDuration = 0.7f, isAdditive = true, isLooping = true },
            ["energy-disc"] = new SheetInfo { resourcePath = "VFX/PixelFX/energy-disc", tilesX = 3, tilesY = 5, totalFrames = 15, defaultDuration = 0.38f, isAdditive = true, isLooping = true },
            ["rocket"] = new SheetInfo { resourcePath = "VFX/PixelFX/rocket", tilesX = 4, tilesY = 9, totalFrames = 36, defaultDuration = 0.55f, isAdditive = true, isLooping = true },
            ["jetpack"] = new SheetInfo { resourcePath = "VFX/PixelFX/jetpack", tilesX = 9, tilesY = 7, totalFrames = 60, defaultDuration = 0.5f, isAdditive = true, isLooping = true },
            ["dark-explosion"] = new SheetInfo { resourcePath = "VFX/PixelFX/dark-explosion", tilesX = 11, tilesY = 11, totalFrames = 115, defaultDuration = 0.9f, isAdditive = false, isLooping = false },
            ["shadow-flames"] = new SheetInfo { resourcePath = "VFX/PixelFX/shadow-flames", tilesX = 9, tilesY = 8, totalFrames = 72, defaultDuration = 0.95f, isAdditive = false, isLooping = true },
            ["burning"] = new SheetInfo { resourcePath = "VFX/PixelFX/burning", tilesX = 7, tilesY = 6, totalFrames = 36, defaultDuration = 0.7f, isAdditive = true, isLooping = true },
            ["fire-wall"] = new SheetInfo { resourcePath = "VFX/PixelFX/burning", tilesX = 7, tilesY = 6, totalFrames = 36, defaultDuration = 0.7f, isAdditive = true, isLooping = true },
            ["wind-burst"] = new SheetInfo { resourcePath = "VFX/PixelFX/tornado", tilesX = 8, tilesY = 8, totalFrames = 60, defaultDuration = 0.45f, isAdditive = true, isLooping = false },
            ["spark"] = new SheetInfo { resourcePath = "VFX/PixelFX/chain-lightning", tilesX = 5, tilesY = 11, totalFrames = 55, defaultDuration = 0.40f, isAdditive = true, isLooping = false },
            ["heal"] = new SheetInfo { resourcePath = "VFX/PixelFX/spell-charge", tilesX = 6, tilesY = 8, totalFrames = 48, defaultDuration = 0.60f, isAdditive = true, isLooping = false },
            ["level-up"] = new SheetInfo { resourcePath = "VFX/PixelFX/charge-up", tilesX = 8, tilesY = 11, totalFrames = 82, defaultDuration = 0.65f, isAdditive = true, isLooping = false },
            ["combo-counter"] = new SheetInfo { resourcePath = "VFX/PixelFX/combo-counter", tilesX = 5, tilesY = 9, totalFrames = 45, defaultDuration = 0.55f, isAdditive = true, isLooping = false },
            ["crit-number"] = new SheetInfo { resourcePath = "VFX/PixelFX/crit-number", tilesX = 7, tilesY = 7, totalFrames = 46, defaultDuration = 0.55f, isAdditive = true, isLooping = false }
        };

        private static readonly Dictionary<string, Material> s_MaterialCache = new(StringComparer.OrdinalIgnoreCase);

        public static Material GetMaterial(string sheetKey) {
            if (s_MaterialCache.TryGetValue(sheetKey, out var existing) && existing != null)
                return existing;

            if (!s_Sheets.TryGetValue(sheetKey, out var info))
                return null;

            var texture = Resources.Load<Texture2D>(info.resourcePath);
            if (texture == null) return null;

            var atlasTemplate = Resources.Load<Material>("VFX/AtlasTemplate");
            Material mat;
            if (atlasTemplate != null) {
                mat = new Material(atlasTemplate);
            } else {
                Shader shader = Shader.Find("AnimeDungeon/AtlasVFX");
                if (shader == null) shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
                mat = new Material(shader);
            }

            mat.name = "PixelFX_" + sheetKey;
            mat.mainTexture = texture;
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", texture);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
            if (mat.HasProperty("_Monochrome")) mat.SetFloat("_Monochrome", 0f);
            if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", info.isAdditive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);

            if (info.isAdditive) {
                mat.SetFloat("_Surface", 1);
                mat.SetFloat("_Blend", 1);
                mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)BlendMode.One);
                mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)RenderQueue.Transparent + 15;
            } else {
                mat.SetFloat("_Surface", 1);
                mat.SetFloat("_Blend", 0);
                mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)RenderQueue.Transparent + 10;
            }

            s_MaterialCache[sheetKey] = mat;
            return mat;
        }

        /// <summary>
        /// Spawn a 3D Particle System Flipbook playing a PixelFX sheet.
        /// </summary>
        public static GameObject SpawnFlipbook(string sheetKey, Vector3 position, Color tint, float scale = 1.5f, float duration = -1f, bool faceCamera = true, bool ground = false) {
            if (!s_Sheets.TryGetValue(sheetKey, out var info)) return null;

            var mat = GetMaterial(sheetKey);
            if (mat == null) return null;

            float life = duration > 0 ? duration : info.defaultDuration;
            bool loop = info.isLooping && duration > info.defaultDuration * 1.25f;
            float particleLife = loop ? info.defaultDuration : life;

            var go = new GameObject("PixelFX_" + sheetKey);
            go.transform.position = position;
            if (ground) {
                go.transform.rotation = Quaternion.Euler(90, 0, 0);
            }

            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = loop;
            main.duration = particleLife;
            main.startLifetime = particleLife;
            main.startSpeed = 0;
            main.startSize = scale;
            main.startColor = tint;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = false;

            var em = ps.emission;
            em.rateOverTime = 0;
            em.SetBursts(new[] { new ParticleSystem.Burst(0, 1) });

            var shape = ps.shape;
            shape.enabled = false;

            var tex = ps.textureSheetAnimation;
            tex.enabled = true;
            tex.numTilesX = info.tilesX;
            tex.numTilesY = info.tilesY;
            tex.animation = ParticleSystemAnimationType.WholeSheet;
            tex.cycleCount = 1;
            float maxFrameRatio = Mathf.Clamp01((float)(info.totalFrames - 0.01f) / Mathf.Max(1, info.tilesX * info.tilesY));
            tex.frameOverTime = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 0, 1, maxFrameRatio));

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = mat;
            renderer.renderMode = ground ? ParticleSystemRenderMode.HorizontalBillboard : (faceCamera ? ParticleSystemRenderMode.Billboard : ParticleSystemRenderMode.VerticalBillboard);

            ps.Play();
            UnityEngine.Object.Destroy(go, life + 0.1f);
            return go;
        }

        /// <summary>
        /// Attach a flipbook to a parent transform (e.g. hero's hand, foot, or target chest).
        /// </summary>
        public static GameObject AttachFlipbook(string sheetKey, Transform parent, Vector3 localOffset, Color tint, float scale = 1.2f, bool loop = true, float duration = 2f) {
            if (parent == null || !s_Sheets.TryGetValue(sheetKey, out var info)) return null;

            var mat = GetMaterial(sheetKey);
            if (mat == null) return null;

            float life = duration > 0 ? duration : info.defaultDuration;
            float particleLife = loop ? info.defaultDuration : life;

            var go = new GameObject("PixelFX_" + sheetKey);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localOffset;
            go.transform.localRotation = Quaternion.identity;

            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = loop;
            main.duration = particleLife;
            main.startLifetime = particleLife;
            main.startSpeed = 0;
            main.startSize = scale;
            main.startColor = tint;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.playOnAwake = false;

            var em = ps.emission;
            em.rateOverTime = 0;
            em.SetBursts(new[] { new ParticleSystem.Burst(0, 1) });

            var shape = ps.shape;
            shape.enabled = false;

            var tex = ps.textureSheetAnimation;
            tex.enabled = true;
            tex.numTilesX = info.tilesX;
            tex.numTilesY = info.tilesY;
            tex.animation = ParticleSystemAnimationType.WholeSheet;
            tex.cycleCount = 1;
            float maxFrameRatio = Mathf.Clamp01((float)(info.totalFrames - 0.01f) / Mathf.Max(1, info.tilesX * info.tilesY));
            tex.frameOverTime = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 0, 1, maxFrameRatio));

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = mat;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            ps.Play();
            if (!loop || (duration > 0 && duration < 900f)) UnityEngine.Object.Destroy(go, life + 0.1f);
            return go;
        }

        // --- Character-specific helper effects ---

        /// <summary>Sasuke Chidori charge anticipation in hand</summary>
        public static GameObject PlayChidoriCharge(Transform hand, Color color) {
            return AttachFlipbook("charge-up", hand, Vector3.zero, color, 1.4f, loop: true, duration: 1.5f);
        }

        /// <summary>Sasuke Chidori electric discharge burst at impact point</summary>
        public static void PlayChidoriBurst(Vector3 pos, Color color, float size = 2f) {
            SpawnFlipbook("chain-lightning", pos + Vector3.up * 0.8f, color, size, 0.45f);
            SpawnFlipbook("plasma-explosion", pos + Vector3.up * 0.6f, color, size * 1.3f, 0.5f);
        }

        /// <summary>Sasuke Chidori Nagashi 360 electric shockwave</summary>
        public static void PlayNagashiBurst(Vector3 actorPos, Color color, float radius = 3.5f) {
            SpawnFlipbook("thunderclap", actorPos + Vector3.up * 0.6f, color, radius * 1.8f, 0.65f);
            SpawnFlipbook("plasma-explosion", actorPos + Vector3.up * 0.7f, color, radius * 1.4f, 0.55f);
        }

        /// <summary>Sasuke Kirin lightning strike from heavens</summary>
        public static void PlayKirinStrike(Vector3 targetPos, Color color) {
            SpawnFlipbook("lightning-strike", targetPos + Vector3.up * 3.5f, Color.white, 7.5f, 0.95f);
            SpawnFlipbook("thunderclap", targetPos + Vector3.up * 0.5f, color, 4.5f, 0.75f);
            SpawnFlipbook("dark-explosion", targetPos + Vector3.up * 0.8f, color, 5.0f, 1.0f);
        }

        /// <summary>Sasuke Fireball flame sphere explosion and scorched ground ring</summary>
        public static void PlayFireballBurst(Vector3 pos, Color color, float scale = 2.5f) {
            SpawnFlipbook("fire-ring", pos + Vector3.up * 0.15f, color, scale * 1.4f, 0.95f, ground: true);
            SpawnFlipbook("big-explosion", pos + Vector3.up * 0.8f, new Color(1f, 0.6f, 0.2f), scale * 1.2f, 0.9f);
        }

        /// <summary>Sasuke Amaterasu black/violet inside-out fire & dark burst</summary>
        public static void PlayAmaterasu(Vector3 pos, float duration = 2.5f) {
            Color violetBlack = new Color(0.55f, 0.20f, 0.95f, 1f);
            SpawnFlipbook("dark-explosion", pos + Vector3.up * 0.8f, violetBlack, 2.5f, 0.9f);
            SpawnFlipbook("shadow-flames", pos + Vector3.up * 0.5f, Color.white, 2.2f, duration, faceCamera: true, ground: false);
        }

        /// <summary>Sword slashes for Sasuke and basic combat combos</summary>
        public static void PlaySwordSlash(Vector3 pos, Vector3 forward, Color color, int combo) {
            string sheet = combo >= 3 ? "double-slash" : "sword-slash";
            float scale = combo >= 3 ? 2.6f : 2.1f;
            var go = SpawnFlipbook(sheet, pos + Vector3.up * 0.95f + forward * 0.85f, color, scale, 0.28f);
            if (go != null && forward.sqrMagnitude > 0.01f) {
                go.transform.rotation = Quaternion.LookRotation(forward);
            }
        }

        /// <summary>Naruto Rasengan charge anticipation in hand</summary>
        public static GameObject PlayRasenganCharge(Transform hand, Color color) {
            return AttachFlipbook("spell-charge", hand, Vector3.zero, color, 1.3f, loop: true, duration: 1.5f);
        }

        /// <summary>Naruto Rasengan energy disc impact</summary>
        public static void PlayRasenganImpact(Vector3 pos, Color color, float size = 2.2f) {
            SpawnFlipbook("energy-disc", pos + Vector3.up * 0.7f, color, size, 0.4f);
            SpawnFlipbook("plasma-explosion", pos + Vector3.up * 0.7f, color, size * 1.2f, 0.6f);
        }

        /// <summary>Naruto Rasenshuriken wind disc & vacuum storm explosion</summary>
        public static void PlayRasenshurikenDisc(Vector3 pos, Color color, float size = 2.8f) {
            SpawnFlipbook("tornado", pos + Vector3.up * 0.9f, color, size * 1.5f, 0.8f);
            SpawnFlipbook("energy-disc", pos + Vector3.up * 0.8f, Color.white, size * 1.2f, 0.5f);
            SpawnFlipbook("plasma-explosion", pos + Vector3.up * 0.7f, color, size * 1.6f, 0.7f);
        }

        /// <summary>Naruto Chakra Nova massive omnidirectional shockwave</summary>
        public static void PlayChakraNova(Vector3 pos, Color color) {
            SpawnFlipbook("big-explosion", pos + Vector3.up * 1.2f, color, 6.0f, 1.2f);
            SpawnFlipbook("tornado", pos + Vector3.up * 1.0f, Color.white, 5.5f, 0.9f);
            SpawnFlipbook("plasma-explosion", pos + Vector3.up * 0.8f, color, 5.0f, 0.8f);
        }

        /// <summary>Naruto Shadow Clone puff smoke</summary>
        public static void PlayCloneSmoke(Vector3 pos) {
            SpawnFlipbook("smoke-bomb", pos + Vector3.up * 0.75f, new Color(0.95f, 0.95f, 1f, 0.9f), 2.2f, 0.85f);
        }

        /// <summary>Reze Bomb explosion with fireball and ground shock</summary>
        public static void PlayRezeBomb(Vector3 pos, float scale = 2.8f) {
            SpawnFlipbook("grenade", pos + Vector3.up * 0.5f, Color.white, scale * 0.8f, 0.7f);
            SpawnFlipbook("big-explosion", pos + Vector3.up * 1.0f, new Color(1f, 0.75f, 0.35f, 1f), scale, 1.1f);
        }

        /// <summary>Reze Grand Explosion nuclear-scale devastation</summary>
        public static void PlayGrandExplosion(Vector3 pos, Color color) {
            SpawnFlipbook("big-explosion", pos + Vector3.up * 1.5f, new Color(1f, 0.7f, 0.2f), 7.5f, 1.3f);
            SpawnFlipbook("plasma-explosion", pos + Vector3.up * 1.0f, color, 6.0f, 0.9f);
        }

        /// <summary>Reze Rocket launch plume and thruster exhaust</summary>
        public static void PlayRocketTrail(Vector3 pos, Vector3 forward, Color tint) {
            var go = SpawnFlipbook("jetpack", pos + Vector3.up * 0.8f, tint, 1.8f, 0.45f);
            if (go != null && forward.sqrMagnitude > 0.01f) {
                go.transform.rotation = Quaternion.LookRotation(forward);
            }
        }

        /// <summary>UI pop for critical hits</summary>
        public static void PlayCritNumber(Vector3 pos, float scale = 1.5f) {
            SpawnFlipbook("crit-number", pos + Vector3.up * 1.6f, Color.white, scale, 0.55f);
        }
    }
}
