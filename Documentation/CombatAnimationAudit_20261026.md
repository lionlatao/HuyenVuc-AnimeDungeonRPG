# Combat animation audit — 26/10/2026

Scope: read-only inspection of the current character/skill source, current FBX files and saved animation inventory. Unity was not run for this audit. This is an implementation guide and a list of starting values for visual review, not a claim of finished animation quality.

## Confirmed causes of stiff or mismatched actions

1. **The useful sword animations are present but not loaded.** `RigMotion.Initialize` loads UAL1; `EnableThrowSet` loads only UAL2 names containing `Throw`. `HeroSkillRuntime.Basic` consequently uses `Punch_Jab` / `Punch_Cross` even for Sasuke. UAL2 contains three sword attacks plus recovery clips.
2. **There is no `Kick_Fwd` in either imported animation FBX.** The third basic action falls back to `Punch_Jab`, while `HeroCombatPose` forces a right-leg kick. The legs and upper-body base animation therefore disagree. Prefer an available hook or an explicitly authored full-body finisher; Sasuke can use the actual sword C action.
3. **The visual clip is stretched over the entire skill, independent of release.** The majority of catalog entries use the same `Spell_Simple_Shoot` clip. A native throwing release is around the first third of `OverhandThrow`, but catalog/gameplay releases can happen around the middle of the whole action. Visible release and projectile emission cannot line up reliably with uniform playback.
4. **The three clocks can disagree.** The retarget sampler, procedural pose and runtime skill each advance separately. Private basic-attack hitstop pauses the hit window while the pose and sampler can still advance. A shared action time and shared freeze condition are needed.
5. **The hand targeting is not a two-bone IK solve.** The current elbow target is `shoulder + direction * reach * .5 + side * bend`. The subsequent two independent rotations do not enforce the limb lengths or place the hand at the desired contact point. This is particularly visible for charged palms and two-hand seals.
6. **Binary pose switches and abrupt overlay removal cause snapping.** Several poses change on `age < windup`; `End` turns all procedural posing off with no fade. Smooth windup, contact and recovery weights should be based on the same runtime timeline.
7. **One grouping covers visibly different skills.** Rasengan, Chidori and Rocket share a palm target; several transformations, hand seals and area attacks share another target. These actions need different arm placement, torso rotation and recovery, even if they reuse generic clips.
8. **FBX attachment scale needs protection.** Sasuke's measured hand scale is roughly 28 and is non-uniform. The sword has already been moved to actor-space world-following. Indra's bow still uses `SetParent(hand, false)` at this audit baseline and inherits that scale. Charged effects use `SetParent(hand, true)` initially, which preserves initial scale but can still inherit subsequent non-uniform rotation/shear.
9. **Animated body translation is omitted.** Retargeting transfers world rotations and does a foot-height correction, but does not transfer native pelvis movement. Small visual-only weight shifts can help; do not apply native translation directly to the controller-owned actor.

## Clips confirmed in the current assets

Durations below agree between `Documentation/AnimationAudit.txt` and current FBX animation-stack stop times. FBX source uses generic rigs; neither file has a humanoid avatar.

| File | Clip | Duration | Suggested use |
|---|---|---:|---|
| UAL1 | Punch_Jab | 0.8667 s | Left-hand first punch |
| UAL1 | Punch_Cross | 1.0000 s | Right-hand punch; starting reference for palm thrust |
| UAL1 | Sword_Attack | 1.5333 s | Fallback slash if UAL2 combat set is unavailable |
| UAL1 | Sword_Idle | 1.6667 s | Sasuke sword-ready stance |
| UAL1 | Spell_Simple_Enter | 0.5333 s | Settle into casting / hand seal |
| UAL1 | Spell_Simple_Idle_Loop | 2.1000 s | Hold a charge or seal |
| UAL1 | Spell_Simple_Shoot | 0.5000 s | Release overlay, not the complete action for every spell |
| UAL1 | Spell_Simple_Exit | 0.4333 s | Cast recovery |
| UAL1 | Roll | 1.4667 s | Existing dodge, retimed to the movement duration |
| UAL2 | Melee_Hook | 0.4667 s | Distinct unarmed finisher |
| UAL2 | Melee_Hook_Rec | 0.6000 s | Hook recovery |
| UAL2 | OverhandThrow | 1.3333 s | Reze bomb throws and Naruto Rasenshuriken |
| UAL2 | Sword_Regular_A | 0.4333 s | Sasuke basic 1 |
| UAL2 | Sword_Regular_A_Rec | 0.9667 s | Recovery / transition for A |
| UAL2 | Sword_Regular_B | 0.5333 s | Sasuke basic 2 |
| UAL2 | Sword_Regular_B_Rec | 1.0333 s | Recovery / transition for B |
| UAL2 | Sword_Regular_C | 2.0000 s | Sasuke basic 3; preserve strike and retime its long recovery |
| UAL2 | Sword_Dash | 1.5667 s | ShadowStep / sword dash reference |
| UAL2 | Sword_Block | 1.2333 s | Guard stance reference |
| UAL2 | Shield_Dash | 1.1000 s | Body-driven Rocket rush reference |
| UAL2 | Slide_Start / Slide_Loop / Slide_Exit | 0.8333 / 2.0000 / 0.5000 s | Optional low rush reference, not required for this pass |
| UAL2 | NinjaJump_Start / NinjaJump_Idle_Loop / NinjaJump_Land | 0.9667 / 2.0000 / 1.2667 s | Available for a future jump polish pass |

`Sword_Idle` does not contain `Loop`. The current looping-name heuristic will clamp it at the last frame unless it is added explicitly or the sampling API accepts a looping flag.

## Source-curve contact estimates

These estimates were derived without Unity by parsing FBX animation curves, linearly interpolating key values, evaluating an XYZ-Euler skeleton hierarchy, and sampling the hand relative to the pelvis at 120 subdivisions of each clip. They are useful initial contact anchors, but Unity import interpolation and the retargeted character proportions must be checked in rendered multi-phase samples.

| Clip | Measured feature | Starting normalized contact |
|---|---|---:|
| Sword_Regular_A | Right-hand speed peak around 0.56–0.58 | 0.56 |
| Sword_Regular_B | Right-hand speed peak around 0.48–0.50 | 0.49 |
| Sword_Regular_C | Right-hand speed peak around 0.30–0.33 | 0.325 |
| Sword_Attack | Right-hand speed / extension around 0.24–0.26 | 0.25 |
| OverhandThrow | Hand high point around 0.25, forward extension/release around 0.28 | 0.28 |
| Sword_Dash | Right-hand motion / extension around 0.20 | 0.20 |
| Melee_Hook | Hand sweep peak around 0.53–0.57 | 0.55 |
| Punch_Cross | Forward extension around 0.267, acceleration earlier | 0.25–0.27 |

`Punch_Jab` is a left-hand action; the right-hand probe is not its contact marker. Do not use its right-hand maximum as a jab release time.

A practical timeline remap is to map `[0, windup]` onto clip `[0, contact]`, map the active window onto the immediate follow-through, and map recovery onto the remaining clip or a separate recovery clip. This keeps emission / melee contact at the designed windup instead of changing gameplay costs and damage to compensate for visual timing.

## Mechanic-specific pose direction

- **Rasengan:** gather a spinning core in a cupped palm, hold it behind the leading shoulder during preparation, then drive the palm forward with the opposite arm counterbalancing. Avoid using an open throw gesture.
- **Shadow clones / Sage / Kurama:** two-hand seal and planted stance, with a short release and gradual return. The three can differ in body emphasis without requiring three new animation assets.
- **Rasenshuriken / Reze Bomb:** use `OverhandThrow` and release from the hand at contact; distinguish an overhead chakra disk from a compact thrown bomb through their preparation poses and effects.
- **Chidori:** low forward lean, charge hand held back, then a direct extended-hand thrust. Shared source punch can be retimed, but it needs a different hand target and weight shift from Rasengan.
- **Nagashi:** compact stance, arms opening slightly as lightning leaves the body.
- **Kirin:** lift one arm upward before the lightning release; recovery settles back down.
- **Fireball:** hand seal near mouth followed by a mouth-forward release. A hand-origin projectile contradicts that visual action.
- **Amaterasu:** one hand near the face/eye, short focused release toward the target.
- **Susanoo:** planted guard / two-hand release with the form appearing around the actor, not scaling from a bone.
- **Indra's Arrow:** bow hold with left arm extended and right arm drawing back. `OverhandThrow` is a poor visual match even if its timeline is retimed; use an authored draw/release overlay on a stable casting base.
- **Rocket:** body propulsion, torso forward and arms trailing, then braced recovery. It should not look like a charged palm jab.
- **ChainBomb / BombRain:** repeated release pulses within the active window rather than one long throw pose frozen across all emitted bombs.
- **BloodRecovery / BombForm / GrandExplosion:** distinct inward recovery / transformation / expanding detonation poses, rather than one shared generic hand cast.

## Verification priorities

Render windup, contact, active follow-through and recovery for every skill, front and side where limb overlap is ambiguous. Verify native sword A/B/C are actually loaded; verify the third unarmed basic no longer combines a jab source with a kick overlay. Confirm hand VFX and bow/sword dimensions are stable during rotation. Check pause, hitstop, interrupt and cancel against the shared action clock, and check the same cast several times for pose drift or orphaned effects.

This audit does not establish animation quality or exact contact positions in Unity; those conclusions require the runtime review owned by the parent task.


## Giá trị đã chỉnh sau kiểm tra runtime

Các giá trị contact từ phân tích FBX ở trên là điểm bắt đầu dựa trên tốc độ bàn tay, không phải cấu hình cuối. Sau đo trực tiếp đường lưỡi kiếm trong Unity (`SwordContactAudit.txt`), cấu hình dùng A=0.52, B=0.45 và C=0.10; C chỉ dùng nhịp đầu đến 0.24 của clip. Vùng trúng quét cả lưỡi kiếm cùng bước tiếp cận ngắn; hash mỗi đòn ngăn nhận damage lặp. Bản cuối đã vượt kiểm tra runtime và render 21 kỹ năng/9 đòn combo.
