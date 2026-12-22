---
name: tripo-mixamo-character-craft
description: Battle-tested playbook for turning Tripo AI 3D characters and weapons into game-ready animated assets in Blender 5.3 for Unity (Mixamo 65-bone rigs, face/ear weight cleanup, IK-locked zero-slide feet, anatomical cylindrical weapon grip with zero clipping, Blender MCP Safe Mode patterns, and Codex ImageGen turnaround bridge). Use for any Tripo character, Mixamo rig animation, weapon attachment, or multi-view character turnaround task.
license: MIT
metadata:
  author: user-learned-playbook
  version: "2.0.0"
---

# Tripo + Mixamo Character Craft (Blender 5.3 → Unity)

Proven, verified techniques for assembling, fixing, rigging, gripping weapons, and animating Tripo AI characters in Blender 5.3 (including under `BLENDER_MCP_SAFE_MODE`).

## 1. 3-View Turnarounds via Codex Desktop (`codex queue`)

When built-in image generation quota is tight, delegate GPT ImageGen directly to Codex Desktop in the shared project folder:

```powershell
codex queue --thread "<UUID-or-exact-name>" --message "<prompt>" --resume
```

- **Always 3 orthographic projections + physical realism:** Every character and every prop/equipment piece MUST have all 3 strict orthographic views (`01_front.png`, `02_left.png`, `03_back.png`) with grounded, natural real-world physics and materials (realistic material thickness, gravity, leather creases/stitching, forged iron wear, believable weight and seating — never stylized/plastic).
- **Anchor-first workflow:** Generate `01_front.png` first → inspect visually via `read_file` → then queue `03_back.png` and `02_left.png` referencing `01_front.png` as the strict height/pose/material anchor.
- **Tripo-ready checklist:**
  - 1:1 square PNG, pure `#FFFFFF` background, zero floor shadows (clean light neutral gray floor haze via PIL threshold `min(R,G,B) >= 220` and `max-min <= 14` if needed).
  - Vertical alignment spread across all 3 views `< 1.0%`.
  - Open-palm 45° A-pose (palms forward in front, dorsal backs in back, narrow thumb-side edge with palm forward in `02_left`), strict 90° flat profile with zero peeking far limbs.
  - Weapons and quivers generated separately as isolated vertical props (`01_front`, `02_left` edge-on blade profile, `03_back`).

## 2. Tripo Studio Generation Rules (Smart Mesh Quads, De-lighting, Polygon Budgets & Segmentation)

- **Topology — ALWAYS use Smart Mesh (Quads), NEVER raw high-poly triangle soup:** Quad edge loops deform cleanly around shoulders, elbows, knees, fingers, and cloth lapels without "torn latex" artifacts, and are vastly faster to clean up and rig in Blender/Mixamo.
- **Texture Generation — ALWAYS enable `Remove Lighting` (`Удалить освещение` = ON) + PBR:** Baked directional shadows in `BaseColor` ruin dynamic lighting in Blender and Unity (leaving permanently black faces/shoulders). Always generate clean delighted Albedo + full **PBR maps** (`BaseColor`, `Normal`, `Roughness`, `Metallic`). Use **4K** in Tripo (or `8K` only as an archival source, downscaled to `2K` for heroes and `1K` for creeps in-engine).
- **Polygon Budgets for Isometric / Dota-2 / Tower Defense Games (remember: `1 quad = 2 triangles` in Unity/Unreal!):**
  - **Hero / Boss:** `15,000 – 25,000` quads (up to `30k` master mesh + LOD1 `~12–15k` tris for gameplay; `50k` quads = `~100k` tris is overkill for real-time crowds).
  - **Tower / Elite:** `4,000 – 8,000` quads.
  - **Creeps / Wave Mobs:** `1,500 – 3,500` quads.
- **Part Segmentation (`Делить`) Warning:** Tripo's Part Segmentation **converts quads back into triangles** and frequently leaves seam holes or irregular patches on asymmetrical armor/body transitions.
  - **NEVER segment the character body in Tripo.** Generate weapons, shields, quivers, and projectiles as **separate Tripo files**.
  - Import the character as a single clean **Smart Mesh (Quads)** into Blender — clean quad edge loops already trace pauldrons, buckles, bracers, and lapels, making separation/rigid-weighting in Blender clean with zero holes and zero quad loss.
  - Only if modular swapping requires Tripo segmentation, follow the strict order: `Segment (Balanced, Merge body into 1 piece) → Retopo back to Quads → Texture (Remove Lighting ON) → PBR`.
- **Mixamo Auto-Rig & Orientation:** Tripo's Mixamo Auto-Rig produces a 65-bone `mixamorig:*` hierarchy (including all 5 fingers per hand). Always check orientation & scale first: `1 unit = 1 m`, feet on `Z = 0`, facing `−Y` in Blender (becomes `+Z` in Unity). Any Retopo must be run **before** rigging (retopology destroys the rig).

## 3. Mandatory Tripo Weight Cleanup (Head/Ears, Rigid Armor, Armholes & Skirt Tassets)

Tripo auto-skinning leaks `Spine2`/`Shoulder` onto the face/ears, `Arm` weights onto rigid steel chestplates and shoulder straps, `Head` weights onto high shoulders, and `Hips` weights onto thigh tasset hems. Fix ALL four zones cleanly on every armored character:

1. **Head, Helmet Cheekguards, Chin & Ears — Topological BFS + 360° Geodesic Harmonic Neck (NEVER a flat Z cut!):**
   - On squat/short-necked armored characters, leather shoulder straps and upper deltoids often rise HIGHER (`Z ≈ 0.80`) than the overhanging chin (`Z ≈ 0.74`) and helmet cheekguards (`Z ≈ 0.77`). A naive `Z >= const` cut glues the top of the shoulders to `Head = 1.0`, ripping spikes under the ears and stretching the rear deltoid on head turns.
   - **Protocol:**
     a. Probe Z air gaps per `|X|` slice between chin/cheekguards/ears and shoulder straps.
     b. Discover `TRUE_HEAD` via **topological mesh-edge BFS** seeded at the upper skull/helmet (`Z >= 0.81`) and bounded by the measured air gaps → assign rigid **`mixamorig:Head = 1.0`**.
     c. Build a **6–7 ring geodesic neck band** (`neck_zone_set`) around the full 360° boundary of `TRUE_HEAD` (front, sides, AND back of neck!) and run **24 harmonic Laplacian passes** between pinned `Head = 1.0` and `Spine1 = 1.0` (blending through `Neck`) — mathematically eliminates every `Spine1=1.0 ↔ Head=1.0` needle/spike.
     d. **Strip ALL `Head` and `Neck` weights (`0.0`)** from every vertex outside `TRUE_HEAD ∪ neck_zone_set` on the shoulders, straps, and upper back.
2. **Rigid Steel Cuirass, Thick Leather Corset & Shoulder Straps:**
   - Pin the front steel chestplate, thick leather corset, side ribs below the armpit (up to the measured torso-vs-arm air gap), and top shoulder straps to **`mixamorig:Spine1 = 1.0`**, and keep **`Spine2 = (0°, 0°, 0°)`** in animations (carry torso twist in `Hips` + `Shoulder`/`Arm` so metal/thick leather never bends like rubber).
   - Smooth ONLY the bare deltoid/armpit skin outside the rigid strap boundary (`6–10` Laplacian passes, strictly excluding `Head`/`Neck` and rigid strap vertices).
3. **Thigh Tasset Flaps & Center Loincloth (NEVER Touch A-Pose Hands!):**
   - **CRITICAL TRAP:** In A-pose rest pose, the **hands hang at the exact same `Z` height (`0.34–0.46 m`) as the thigh tassets!** Always bound tasset scripts with BOTH `|X| <= thigh_outer_max` (e.g. `0.185`) AND an explicit skip for any vertex carrying `Shoulder/Arm/ForeArm/Hand` vertex groups!
   - Give the lower half of each outer thigh tasset high own-side **`UpLeg` weight (`0.94–0.96`)** tapering smoothly to `Hips = 1.0` at the belt bottom — so the flap rides WITH the thigh and the bare thigh never pokes through the bottom hem.
   - Separate hanging front/rear center loincloth tails by `Y` onto `Hips` and strip all cross-leg weights (`LeftUpLeg` on right leg and vice versa) + smooth topologically so nothing stretches under the skirt.
4. **Mandatory Edge-Stretch & Live Vision QA:**
   - Run an evaluated edge-stretch/crush scan (`ratio > 1.75x` or `< 0.55x`) across peak animation frames (`Attack` wind-up & impact, `Hit` peak, `Death` final) AND visually inspect macro close-ups of chin/ear/neck, both armpits/shoulder straps, tasset hems, knees, and back shield via `look(mode="angles"|"frames"|"viewport", shading="material")`.

## 4. Blender 5.3 Procedural Animation & Safe Mode Rules

- **Never guess local Euler axes on rolled Mixamo bones.** Convert world-space rotations directly into local pose quaternions:
  `R_local = M_rest_world.inverted() @ R_world @ M_rest_world`
- **Natural arm pronation (no palms-up "shrug"):** Split pronation cleanly across upper arm (~20–25°) and forearm (~52–62°) to avoid candy-wrapper wrist pinching.
- **`BLENDER_MCP_SAFE_MODE` compatibility:**
  - Do NOT import `bpy_extras` (`anim_utils`) or use `lambda` / dynamic callable parameters.
  - Access Blender 5.3 F-curves natively via `act.layers → strips → channelbags → fcurves`, setting `BEZIER` + `AUTO_CLAMPED` handles.
  - Apply mesh scale cleanly without `bpy.ops` via `obj.data.transform(Matrix.Diagonal((sx, sy, sz, 1.0)))` then reset `obj.scale = (1, 1, 1)`.
- **Seamless game loops:** Key periodic waves from frame `1` to `N+1` (e.g. `1..91` for a 90-frame 30 fps loop, `scene.frame_end = 90`) and assert frame `1` vs `N+1` max bone delta `< 0.01°`.

## 5. Zero-Slide Foot Locking (Temporary 2-Bone IK Bake)

Pure FK legs slide in X/Y whenever hips shift or breathe. Lock feet to concrete without dirtying the export skeleton:

1. Record exact rest-pose world matrices of `LeftFoot` and `RightFoot`; create temporary target empties at those matrices and knee pole empties straight in front (`−Y`).
2. Add temporary 2-bone `IK` constraints (`chain_count = 2`, `use_rotation = False`) on `LeftLeg`/`RightLeg` + world-space `COPY_ROTATION` on `LeftFoot`/`RightFoot`.
3. Auto-calibrate each leg's `pole_angle` by scanning degrees and minimizing **`abs(UpLeg_twistY_deg) * 2.0 + knee_pos.y * 40.0`** (requiring `knee_pos.y <= +0.010`) — NEVER minimize `knee_pos.y` alone, which can pick an angle that axially twists `UpLeg` by `±85–97°`, caving in knees and twisting the skirt!
4. Evaluate frames `1..N+1`, extract each leg bone's solved local basis quaternion (`rest_rel.inv() @ parent_pb.matrix.inv() @ pb.matrix`, enforcing `q.dot(prev_q) >= 0` continuity).
5. Remove all temporary constraints and empties, then keyframe the baked quaternions (`frame N+1 = frame 1`).
6. Verify across all frames: max foot head/tail drift `< 0.1 mm`, rotation drift `0.000°`, and `abs(UpLeg_twistY) <= 18°`.

## 6. Anatomical Weapon Grip (Cylindrical Power Grip, Zero Clipping)

Keep weapons as **separate mesh objects** (`scale = (1, 1, 1)` applied) parented directly to the hand bone for Unity compatibility:

```python
bone_tail_mat = (arm.matrix_world @ pb_hand.matrix) @ Matrix.Translation((0.0, pb_hand.bone.length, 0.0))
weapon.parent = arm
weapon.parent_type = 'BONE'
weapon.parent_bone = "mixamorig:RightHand"
weapon.matrix_parent_inverse = bone_tail_mat.inverted()
weapon.matrix_basis = weapon_world_matrix
```

**Grip fitting protocol:**
1. **Align hand to clean weapon angle first** (slight ulnar wrist deviation, forearm clear of hip/clothing so butt end has generous air gap).
2. **Curl 4 fingers (`Index`–`Pinky`)** into a uniform cylinder matched to the shaft diameter (~`48–54°` MCP, `74–76°` PIP, `46–50°` DIP for a ~2.9 cm shaft on a ~1 m character).
3. **Fit shaft centerline to the 4-finger tunnel** (`Pinky → Index`), then grid-search small perpendicular offsets against the evaluated deformed palm+4-finger mesh (excluding thumb verts) to minimize penetration inside shaft radius.
4. **Power Grip Thumb Lock (critical anatomy):**
   - Route `Thumb1 → Thumb2 → Thumb3` via world-space bone aiming **OVER THE TOP of the wooden shaft** toward the **INNER (fingertip/palm) side** — NEVER backward onto the outer knuckles.
   - The fleshy thumb pad must kiss the top of the shaft (`min_r ≈ shaft_radius`, `0` clipping vertices) and press down across the dorsal surface of the curled **Index and Middle fingers**.
5. **Mandatory Macro QA:** Place a temporary Empty at the grip center, inspect via `look(distance=0.22, mode="angles")` from 4 angles (inner palm, front, outer knuckles, top), verify `0` thumb/finger clipping verts, then delete the temporary Empty.

## 7. Weapon Regrip, Toss & Over-the-Top Throw Animations (Anatomical FK + `Weapon_R`)

- **Dedicated `Weapon_R` Root Bone (`use_deform = False`):** Whenever a weapon detaches from the hand (toss-regrip, draw from quiver, throw), parent the weapon to a root `Weapon_R` bone instead of `RightHand`. Bake `Weapon_R` in every clip (`Idle`, `Throw`, etc.) and export FBX with `use_armature_deform_only=False`. In Unity Humanoid, `Weapon_R` animates 1:1 with zero extra code; fire an `Animation Event` on the Release Frame to hide the hand mesh and spawn the real projectile prefab along the straight aim vector.
- **Pure Anatomical FK for Throwing Arms (NEVER 2-Bone IK + `COPY_ROTATION` on Hand):** Forcing `RightHand` to world-match a spear via IK causes severe wrist breaking (`90–155°`), candy-wrapper wrist twist (`>140°`), and elbow pole flips. Instead, author throwing arms in **local-Euler FK** within strict human joint limits:
  - `RightForeArm`: strict 1-axis hinge (`X = 0°`, flexion `Z` strictly negative `-15°..-95°`) + pronation/supination on `Y` (`-45°..+85°`).
  - `RightHand`: **zero wrist twist (`Y = 0°`)**, bend strictly `≤ 30°`.
  - Verify programmatically across all frames (`max_wrist <= 32°`, `max_wTwist <= 10°`).
- **Full-Hand Locked Fist for Regrip & Throw:** Never push a spear out onto the fingertips to avoid clipping during world-locked rotation. Instead, lock the spear deeply inside the closed 5-finger cylindrical tunnel (`rel_overhand_locked = rel_underhand @ T_flip`, `0.0` finger open during catch → wind-up → acceleration), then optimize anatomical FK arm angles so the **palm stays underneath (`palm_normal.z >= 0.70`)** on catch & withdrawal while the spear tip aims strictly horizontal toward the enemy (`-Y`), snapping fingers open on the exact Release Frame.
- **Separate Animation Storage:** Always keep muted `CLIP_*` NLA tracks in `<Char>.blend` AND export standalone per-clip Unity FBX files + `<Char>_Anims.blend` into `Animations/<Char>/`.

## 8. Hollow Quivers & Multi-Weapon Assembly (Tripo + Blender)

- **Generate the Quiver EMPTY in Tripo, Populate with Native 3D Weapons in Blender:** Never ask GPT/Tripo to generate 4–5 spears baked inside a quiver — AI produces uneven spear lengths and merged blobs. Instead, generate a **100% empty hollow leather quiver** in 3 orthographic views (with thick rolled collar, X-lacing, forged buckles, and 2 stitched rear belt loops, NO loose hanging straps), then duplicate the character's already-finished 3D spear (`scale = 1.0`, shared mesh `data`) into a tight 5-spear pentagon cluster (`R = 27.5 mm`, `min center-to-center >= 34 mm`, subtle `2–3.5°` outward lean, varied axial twists) parented to the quiver.
- **Back-Strap Alignment:** Parent the quiver to `mixamorig:Spine1` (mid-back) so both top and bottom belt loops stay glued to the torso during forward/backward bending. Match the exact diagonal strap angle (e.g., `-42°`) and sink the loops slightly into the strap (`0` air gap). Because baked FBX animations override local prop transforms in Unity Play Mode, **always adjust quiver placement in Blender and re-export the FBX** rather than only tweaking it in Unity.

## 9. Blender 5.3 → Unity 6 URP Export & Showcase Rules

- **Export Synced Character + NLA Clips in One FBX for Generic + `Weapon_R`:** When exporting `Armature` + `Mesh` with `Weapon_R`, unmute `CLIP_*` NLA tracks and export a single `Goblin_Spear.fbx` with `bake_anim=True, bake_anim_use_nla_strips=True, use_armature_deform_only=False, add_leaf_bones=False, path_mode='COPY', embed_textures=True`. Mixing a `bake_anim=False` character FBX with separate `ARMATURE`-only Generic clip FBXs can introduce a `-90° X` root orientation mismatch in Unity Play Mode.
- **URP Material Cleanup:** Always `ExtractTextures` + `ExtractAsset` for materials, force `TextureImporterType.NormalMap` on every `*normal*` / `*bump*` texture, and clear Tripo's uncalibrated metallic/roughness slots on organic skin (`_Metallic = 0.0`, `_Smoothness = 0.25`) so skin doesn't render as wet black-spotted plastic.
- **Unity 6 Input & Colliders:** Wrap any `UnityEngine.Input` calls in `#if ENABLE_LEGACY_INPUT_MANAGER` (Unity 6 defaults to the New Input System and throws on legacy `Input.GetKeyDown`, aborting `Update()`). On flat primitive targets (`Cylinder`), replace Unity's default bulging `CapsuleCollider` with a `MeshCollider` so thrown spears embed cleanly into the wood face instead of hovering in front of it.
- **Autonomous Codex Polling:** When queueing multi-view generation via `codex queue`, instruct Codex to write a `.done` marker file upon completion and use the `schedule` tool to auto-check, inspect visually, and pixel-align (`0.00%` height spread, pure `#FFFFFF` background) without asking the user.

## 10. Melee Combat, Back-Shield Clearance & Self-Contained Blender Delivery

- **Удар.** Применяй [порядок для двуногого героя](../character-animation/references/combat-motion.md), раздел 4. Вариант с прямыми ногами — пример GoblinSword. При шаге меняй опорную ногу, разрешай перекат задней пятки и сохраняй хват до отпускания.
- **Hit Recoil Clearance with Back Shield/Quiver:** Because `Hips + Spine + Spine1` already arch back ~35° on hit impact, keep `Neck`/`Head` slightly tucked/level (avoid extra backward pitch + yaw that drives the ear into the shield rim) and fling the weapon arm **outward & slightly forward-up** rather than behind the torso — guarantees zero ear or elbow clipping with back equipment.
- **Live Blender Reload & Framing:** Headless `blender.exe -b` saves do NOT refresh the user's open Blender window. Always reload via `execute_blender_code(bpy.ops.wm.open_mainfile(...))` and in a second call (since `bpy.context.screen` is `None` in the same call after `open_mainfile`) frame the `VIEW_3D` space in `MATERIAL` shading directly on the edited zone, then confirm with `look(mode="viewport")`.
- **Self-Contained Blender Release Package for Yaroslav (`Deliverables/<Char>_For_Yaroslav.rar` — NO Unity!):**
  1. Delete all temporary `Preview_*` objects (floors/lights), sync muted `CLIP_*` NLA tracks for all 4 clips, and run `bpy.ops.file.pack_all()` so 100% of PBR textures live inside `<Char>.blend`.
  2. Export synced `<Char>.fbx` (all NLA clips, `FBX_SCALE_ALL`, `-Z / Y`, `use_armature_deform_only=False`, `add_leaf_bones=False`, `path_mode='COPY'`, `embed_textures=True`) + 4 standalone `Animations/<Char>_*.fbx` + standalone `Textures/` + `README_Yaroslav.txt`.
  3. Pack strictly as Blender-only (`Deliverables/<Char>_For_Yaroslav.rar`, **zero `.unitypackage` or Unity project files**) via `Rar.exe a -r -m5` and integrity-test with `Rar.exe t`. Yaroslav imports the self-contained package into Unity himself.

## 11. Падение на колени и грудь

Для новой работы используй [руководство по падению](../character-animation/references/combat-motion.md), раздел 5, и [проверку](../character-animation/references/contact-qa.md). Сначала собери финальные опоры. Измеряй грудь, голову, оба колена, носки, свободную ладонь, отдельные пальцы, гарду и остриё. При щите сверяй обод и наплечник на каждом кадре. Сохраняй жёсткость обуви, контролируй скольжение по материальной точке подошвы. Ускоряй падение корпуса до контакта, затем заверши движение ног.

[Актуальный тифлинг](../character-animation/references/tiefling-v4.md) использует 70 кадров. Для другого рига заново подбери угол головы, направление сгибания фаланг, длительность и точки опоры.

### Историческая схема GoblinSword

Следующий блок относится только к старому гоблину с другой обувью и свободными руками.

Исходный клип GoblinSword_Death, 1–100 при 24 FPS. При точном воспроизведении его проверяй по исходному ригу.

### 11.1 Structure & Timing Blueprint (`1..100`, 24 FPS)
1. **Phase 1 — Kneel Collapse (`f1..f50`):**
   - **Seamless start:** Frame 1 MUST match `Idle f1` 1:1 (including exact cylindrical weapon grip).
   - **Immovable Toe Hinge (NO sliding boots!):** The front toe edge of both boots stays **glued to `Z = 0`** (`drift < 0.2 mm`) as a physical hinge. Heels lift over the toes (`LeftToeBase` / `RightToeBase`), and knees travel forward by the **full shin length** (`~19.5 / 20.0 cm`) so shins lie nearly horizontal and both knees land on `Z = 0` directly ahead of the toes.
   - **Accelerating kneel drop (Newtonian inverted-pendulum physics!):** Integrate the true rigid-body falling ODE $\ddot{\theta} = \alpha \sin(\min(\theta, \pi/2))$ (from $\theta_0 \approx 10^\circ, \omega_0 \approx 0.12$ to $90^\circ$ at `f46` via binary search on $\alpha$, clamping $\sin$ at $\pi/2$ so it stays strictly monotonic). Both speed AND acceleration grow smoothly on EVERY frame right into a sharp **`VECTOR`** impact at `f46` (zero dead freeze, zero ease-out cushion!), followed by a heavy impact thud (`f46..f50`).
   - **Lifeless hanging arms (`f15 → f46..f50`):** Once the weapon drops, both arms lose all fighting tension and hang **vertically straight down under gravity** alongside the thighs/knees by `f46..f50` (fingertips hovering `1–4 cm` clear above `Z = 0`, zero floor clipping).
   - **Head straight forward (`f1..f50`):** Keep the head level and staring straight forward while collapsing onto the knees.
2. **Weapon Release & 90° Vertical Drop (`f1..f32`):**
   - **Cylindrical grip wrap (`f1`):** Never over-bend base knuckles (`*1 > 60°`) — that balls fingers *above* the handle. Keep `*1` straighter (`10–22°`) so the proximal phalanx drops past the outer side of the hilt, `*2` (`52–56°`) wraps *under* the bottom, `*3` (`38–42°`) locks the inner side, and `Thumb1..3` extends cleanly along the **opposite (inner)** side toward the crossguard (never folded `140°` into the palm).
   - **Early hand release (`f1 → f18`):** Unclench all 5 fingers smoothly into a **straight flat palm** (`-8° / -10° / -5°` to counter Tripo's sculpted rest-pose curl — NEVER `-30°` backward hyperextension!) so the hand is already open before the weapon slips free.
   - **Strictly vertical 90° gravity drop (`f15 → f23`):** A heavy blade released from a limp hand falls **straight down (`dX = 0.0, dY = 0.0`, parallel to the body)** with `u²` gravity acceleration until the bottom edge hits `Z = 0.15 cm` (`VECTOR` impact handle at `f23`).
   - **Tip flat ONLY AFTER touching the ground (`f23 → f28`):** Roll the blade flat onto its side right in place (`dX = 0, dY = 0`), add a tiny `0.6 cm` metallic settle bounce (`f30`), then hold motionless (`f32..f100`) with both crossguard and sharp blade tip resting on `Z = 0.15 cm`.
3. **Phase 2 — Gravity Fall from Knees to Ground (`f50..f75..f100`):**
   - **Knees glued forever (`f50..f100`):** Once knees touch the ground, **NEVER let them lift or slide ("diving" artifact)** during forward hip rotation! Lock `0.5 * (LeftLeg.head + RightLeg.head)` to the exact `f50` `(Y, Z)` on every single frame `f50..f75` (`dY = 0.00 cm, dZ <= 0.05 cm`) using dense `Hips.location` keys so Bezier interpolation cannot bow the knees upward.
   - **Accelerating free-fall curve (`f50 → f73` — Newtonian inverted-pendulum ODE!):** Integrate $\ddot{\theta} = \alpha \sin(\min(\theta, \pi/2))$ from $\theta_0 \approx 14^\circ, \omega_0 \approx 0.35$ to $90^\circ$ at `f73` (`VECTOR` impact handle). Unlike power curves (`u^3.5` freezes then snaps; `u^1.85` has concave velocity), true pendulum physics produces **strictly monotonically increasing speed AND acceleration on every single frame** (`1.5 → 2.1 → 2.9 → 3.8 → 5.0 → 6.4 → 7.5 → 8.7 → 9.3 %/frame`)!
   - **Impact-driven head turn (`f71 → f75`):** Keep `Head` and `Neck` **100% straight forward (`0.0°` turn)** throughout `f50..f70`. Begin turning the head sideways onto the cheek **ONLY at `f71`** right as the face/helmet impacts the floor (`f71: 5% → f72: 45% → f73: 88% → f75: 100%`).
   - **Dead settle & motionless hold (`f75..f100`):** Subtle `0.9 cm` impact settle at `f74`, completely lying motionless on the ground by **`f75`** through `f100`.
4. **Final Grounded Pose Checklist (`f75..f100`):**
   - **Wide relaxed A-pose arms (FLAT GROUNDED PALMS & ELBOWS — NEVER hovering or balancing on one finger!):**
     - Sweep both arms back/outward around **world `Z`** (`~35–40°` toward feet) — pure Z-rotation preserves every vertical height to `0.00 cm`.
     - **Pronate forearm (75%) + upper arm (25%)** until BOTH palms are **100% flat horizontal facing DOWN (`|Index1.z - Pinky1.z| < 0.5 cm`, `Thumb.y < Pinky.y`)** — NEVER leave palms vertical edge-on balancing on just the thumb tip!
     - **Anatomical Elbows (NEVER invert/hyperextend into a reverse `V`!):** When lying face-down with palms flat on the floor, the elbow joint (`ForeArm.head`) MUST point **UP/BACK (`+Z / +Y`)**, sitting cleanly on a smooth descending slope from shoulder → elbow → wrist (`sh.z > el.z > wr.z`, e.g., `12 → 7 → 2.5 cm`) with gentle **forward flexion** toward the head (`-Y`) — NEVER push the elbow lower than the shoulder→wrist line!
     - **Every extremity MUST rest directly on the floor (`Z ≈ +0.10..+0.30 cm`, ZERO hovering gap!):** Drop `ForeArm` so BOTH **palms** kiss `Z ≈ +0.15..+0.25 cm`, level the wrist horizontally, and **individually curl ALL 10 fingertips (`*1` 65% + `*2` 35% downward) until every single fingertip touches `Z ≈ +0.10..+0.28 cm`** — NEVER leave fingers hovering `1+ cm` in the air!
   - **Mandatory Zero-Gap Dead Grounding (`+0.10..+0.30 cm` on ALL contacts, zero penetration):** Chest pectorals (pitch `Spine` slightly down if chest hovers above belly), belly/hips, **both knees** (drop `UpLeg` slightly if knees hover), both feet/boots, both elbows, both palms, **all 10 curled fingertips**, cheek/head (`+0.15..+0.35 cm`), and weapon (`0.15 cm`).
   - **Back-equipment & ear clearance:** Lower ear visible above floor, upper ear `0` vertices intersecting back shield/quiver (`Spine2 = (0, 0, 0)` always; shift back shield `~5 cm` lower along `Spine1` if needed).
   - Направления сгиба проверь на каждой кисти пробным малым поворотом. Их определяют локальные оси фаланг.
   - **Workflow Hygiene:** Use a temporary checkered `Preview_Ground_Z0` plane at `Z = 0` for visual contact verification during authoring, and **always delete all `Preview_*` objects** before final save and FBX export.

## 12. Idle Animation Catalog (Reusable Presets)

### Variant A — Standing Polearm Guard Idle (`1..100`, 24 FPS, Straight-Leg Lateral Sway + Gaze Scan)
Battle-tested on **`Knight3_Idle`** — ideal for armored guards, halberdiers, pikemen, and heavy infantry holding a grounded polearm:
1. **Straight-Leg 4-Bar Linkage Sway (NO knee squat/bounce!):**
   - Never drop `Hips.z` during standing guard idles if the user wants straight dignified legs — even `-8 mm` causes visible knee bend under 2-bone IK.
   - Instead, shift `Hips` laterally (`dx = ±2.0 cm * sin(2πu)`) and solve exact `(dz, pelvis_roll_Y)` via 12-step coordinate descent so BOTH hip-to-ankle distances stay strictly equal to rest straight leg length (`max knee bend <= 0.35°`, `foot drift <= 0.002 mm`)!
   - Layer gentle upper-body lateral counter-sway (`Spine` + `Spine1` `±1.1..1.3° Y` lagging 5% behind hips) and level head stabilization (`Head` roll `-1.2° Y`) + 2 slow calm breaths (`Spine/Spine1` pitch `±1.2° X`, `Shoulders ±1.2..1.4° Y`).
2. **Slow Alert Gaze Scan (`left → center → right → center` over 100 frames):**
   - Piecewise smoothstep curve `gaze(u)` in `[-1, +1]`: `f1..f6` center → `f7..f22` turn left (`+17.5°`: `Neck +6° + Head +11.5°`) → `f23..f30` observant hold → `f31..f46` return center → `f47..f56` center hold → `f57..f72` turn right (`-17.5°`) → `f73..f80` hold → `f81..f95` return center → `f96..f101` settle (`f101 == f1` to `0.0000°`).
   - Add subtle upper-torso yaw follow-through (`Spine +0.9°`, `Spine1 +1.5°`, `Spine2 +0.6°`, lagging 4 frames) and slight chin lift (`-1.2° X`) during side glances.
3. **Grounded Polearm Sway + Zero-Slip Analytic 2-Bone Arm IK:**
   - Pivot `Weapon_R` around the exact grounded butt tip `(shaft_x, shaft_y, 0.000)` by `±2.6° Y` (side-to-side sway synced with body weight shift) + `±0.5° X` (breath) → **`0.000 mm` butt drift on `Z = 0`**.
   - Lock the gripping hand via `M_rhand_f = M_weap_f @ M_rhand_rel_weap` and solve `RightArm → RightForeArm` with analytic 2-bone law-of-cosines IK + saved 15 zero-clip finger quaternions → **`0.000 mm` grip slip**.
4. **Lowered Relaxed Off-Hand:**
   - Bring the free arm down naturally alongside the hip (`~14°` clear of hip armor/tasset, `~18°` gentle elbow bend, soft relaxed fingers `10–22°`) with breathing & lateral sway phase lag (`8–14%`).
5. **Weapon Grip & Finger Authoring:** Always follow the dedicated **`blender-weapon-grip-and-fingers`** skill before building any weapon-holding animation.

## 13. Rigid Multi-Island Plate Armor Weight Cleanup Protocol (When Textures/Metal Tear)

Whenever posing a hand-crafted or multi-part armored character (like `Knight3`) causes jagged metallic shards, stretched textures, or inner cloth/chainmail poking through steel plates:
1. **Diagnose via Evaluated Edge-Stretch Scan:** Pose the joint (e.g., bent elbow / curled fist / turned head) and scan all mesh edges for `L_pose / L_rest > 1.6` or `< 0.55`. Print the worst edges' vertex groups — Mixamo auto-skinning routinely smears `Arm` + `Hand` + `Thumb1` + `Pinky1` across rigid steel vambraces (producing `30–50×` torn metal shards!), bleeds neighboring fingers onto steel finger plates, and leaks `Shoulder` onto helmets and separate hair meshes!
2. **Decompose Mesh into Topological Islands (BFS over Mesh Edges):** Hand-crafted armor plates are almost always clean disconnected islands (`Knight` has 154 islands).
3. **Assign 100% Uniform Rigid Weights to EVERY Steel Plate Island (BOTH Left & Right sides!):**
   - **Single-bone rigid plates (`1.0` across 100% of island verts):** Helmet (`1.0 Head`), Gorget (`1.0 Spine2`), Vambraces + Brass Trims + Wrist Cuffs (`1.0 ForeArm`), Gauntlet Dorsal Plates (`1.0 Hand`), Lower Pauldron Lames (`1.0 Arm`), Shin Greaves & Straps (`1.0 Leg`), Thigh Cuisses (`1.0 UpLeg`), Waist Belt/Buckle/Pouch (`1.0 Hips`).
   - **Articulated steel finger lames:** Assign each small finger plate island rigidly (`1.0`) to the single closest finger phalanx bone segment (`Thumb1..3`, `Index1..3`, ..., `Pinky1..3`) measured from the island's rest centroid.
   - **Hinge armor guards (uniform rigid split across the ENTIRE island — ZERO internal gradient so metal stays solid while bisecting the joint angle!):** Elbow Cops/Couters (`0.50 Arm + 0.50 ForeArm`), Top Pauldron Cap (`0.55 Shoulder + 0.45 Arm`), Knee Poleyns (`0.45 UpLeg + 0.55 Leg`).
4. **Clean Soft Under-Layers & Hair:**
   - **Soft Gambeson Sleeves:** Strip all `Hand`/`Finger` leaks, re-skin analytically along `Shoulder → Arm → ForeArm` with `±4.5 cm` smoothstep bands at elbow & shoulder, and run **8 topological Laplacian passes**.
   - **Soft Chainmail Under-Gloves:** Pin dorsal vertices within `11 mm` of the rigid steel gauntlet back plate to `1.0 Hand` (prevents poke-through), strip cross-finger leaks, and run **5 Laplacian passes** on non-pinned finger/thumb webs.
   - **Face/Neck & Separate Hair Mesh (`Knight_2`):** Strip ALL `Shoulder`/`Spine2` leaks from hair and face! Keep hair & face above jaw (`Z >= 1.215`) at `100% Head`, with a clean `Spine2 ↔ Neck ↔ Head` neck band below and `80/20 Head/Neck` on lowest dangling hair tips.
5. **Re-Verify:** Confirm `0` stretched edges on all rigid metal plates, re-polish finger clearance (`0` clips) since rigid steel fingers keep full thickness, and inspect macro `look` renders from the exact stress angle.

## 14. Blender-First Mixamo Retargeting Pipeline (`Idle`, `Walk`, `Attack`, `Death_Back`)

Battle-tested on **`05_GoblinArmored`** (Blender 5.3 + raw Mixamo `Sword_And_Shield_*` FBXs, zero Cascadeur dependency). Follow this section whenever building a full humanoid combat animation set on top of an approved Blender `GripPose`.

### 14.1 When to Use Blender-First Over Cascadeur
- For standard Mixamo clips (`Idle`, `Walk`, `Attack`, `Death_Back`) layered onto an approved Blender `GripPose`, **Blender-first analytical delta-retargeting** beats Cascadeur: zero 1-axis elbow hinge spiral creases, zero AutoPhysics floating surprises, deterministic Python scripts, and exact `0.00000°` start/loop/prop/boot locks.
- Reserve Cascadeur for custom hand-authored physics motion or raw mocap cleanup where Mixamo has no suitable source clip.

### 14.2 Mixamo Yaw-Alignment Check (`+54.4°` XY Offset Trap)
- **CRITICAL:** Raw Mixamo `Sword_And_Shield_*.fbx` clips are rotated **`-54.4°` in XY** (`s_fwd ≈ (-0.813, -0.583, 0.0)` vs Blender character forward `-Y = (0, -1, 0)`).
- Always inspect `s_fwd` on every imported Mixamo FBX first and rotate Mixamo world deltas by **`yaw_align` (e.g. `+54.4°`) around `+Z`** BEFORE layering onto `GripPose`. This immediately yields **`91–98%` edge-first slash alignment** and straight `-Y` walking without manual swing hacks.

### 14.3 Unified `GripPose` Anchor & Rigid Equipment Locks
- **Unified Start:** `Idle`, `Attack`, and `Death` MUST start at exact **`<Char>_GripPose`** (`0.00000°`, matching `Idle f0`).
- **Cyclic `Walk` Exception:** An In-Place walk loop starts on heel-contact (`f0 == fN`, `0.00000°`, smooth tangent wrap) so there is no mid-cycle hitch; Unity transitions `Idle ↔ Walk` via a short Animator crossfade. **Always compute and record the exact Unity movement speed** (e.g. **`0.525 m/s`** for 1 m `GoblinArmored` at `30 FPS`, `0..32`) so stance feet never slide in-game!
- **Rigid Armored Boots:** Lock `LeftToeBase` and `RightToeBase` rigidly to `Foot` (`0.0000°` sole bend on ALL frames). Pivot foot roll cleanly around exact rear-heel / front-toe `Z = 0` contact points (`boot_minZ ≈ 0.0..0.3 mm`).
- **Rigid Weapon & Shield Grips:** Lock `Weapon_R` + right fingers rigidly to `RightHand`; lock `Shield_L` + `LeftHand` + left fingers rigidly to `LeftForeArm` (`0.00000°` slip on every frame).

### 14.4 Mandatory `Spine2` A-Pose Biceps Weight Bleed Cleanup
- **Hidden Mixamo A-Pose Trap:** Mixamo auto-skinning in A-pose routinely bleeds **`Spine2` up to `65–73%`** onto inner-biceps vertices all the way down to `t = 0.8` near the elbow! When raising arms overhead (`Attack` windup) or laying an arm out on the floor (`Death_Back`), `Spine2` pulls the inner biceps back toward the ribcage like a taut rubber web.
- **Diagnostic:** Scan `Arm`-owned vertices (`Arm >= 0.25`) bucketed along `t ∈ [0.0..1.0]` of `RightArm`/`LeftArm` and print average & max `Spine2` weight.
- **Fix (reproducible script, e.g. `fix_arm_spine2_weights.py`):** Smoothly strip false `Spine2`/`Spine1` bleed on true arm cylinder vertices (`t >= 0.25..0.30` tapering cleanly to `0`, preserving chest/armor/straps), transfer into `RightArm`/`LeftArm` symmetrically, normalize, and cap at **`≤ 4` bones/vertex** for Unity. Re-verify stretched edges (`> 1.6×`) drop across **every** clip (`GripPose 160→64`, `Attack f15 556→353`, `Walk 219→85`).

### 14.5 Honest LBS Elbow & Shoulder De-Pinching (`split_swing_twist` + Clavicle Rhythm)
- Always audit mesh skinning under honest LBS (`use_deform_preserve_volume = False`).
- **Forearm Twist Clamp:** `GripPose` already carries `~73°` twist on `RightForeArm`; adding raw Mixamo `+97.5°` hits `~171°` → severe candy-wrapper knot. Decompose forearm delta via `split_swing_twist` around local `Y`, clamp axial twist to **`±25..30°`**, and transfer **`~35%`** of excess smoothly into `Arm` + `Shoulder`.
- **Scapulo-Humeral Rhythm (Clavicle Engagement):** Whenever abducting/raising an arm `> 50°` (overhead slash or lying dead on back), **NEVER leave `RightShoulder`/`LeftShoulder` frozen (`~4°`)!** Elevate the clavicle **`~18–25°`** and share **`~12–18°`** of axial roll so `Arm` stays under `~50°` swing / `~30°` twist instead of `84°+` in one joint.

### 14.6 Orthonormal 2-Bone Leg IK (Zero Bow-Legs / Corkscrew Knees)
- Never compute knee pole from `Hips`-rotated `grip_p[l] - grip_p[u]` — torso yaw (`~55°`) rotates a nearly-vertical vector sideways, bowing/corkscrewing both knees!
- Always build an **orthonormal frame `(bone_dir, ft_fwd × +Z)`** with `pole = perp(ft_fwd, e)` so kneecaps track strictly over toes along `-Y`, giving `0.00 mm` foot slide and straight knees across lunge/walk/recovery.

### 14.7 Per-Clip Artistic & Technical Checklists
1. **`Idle` (`0..152`, `30 FPS`, `cyclic=True`):**
   - Check real-time speed: raw Mixamo breathing/sway often looks twitchy on stylized 1 m characters — stretch `2×` (`TIME_SCALE = 2.0`) if needed, linearly close loop drift (`f0 == fN`, `0.00000°`), lock feet via orthonormal 2-bone IK.
2. **`Attack` (`0..42`, `30 FPS`, `cyclic=False`, Dota 2 Top-Down Readable):**
   - Trim extreme Mixamo over-reach past peak impact (`0..18` source + impact settle + springy recovery back to exact `GripPose`).
   - **Silhouette & Rhythm (`slow → fast → settle → recover`):** diagonal back-up-right coiled windup with brief anticipation hold (`f13..f15`, NEVER a vertical "traffic-cop" arm straight over the helmet!), fast diagonal top-right → bottom-left **edge-first** slash (`f19` impact, blade yaw diff `< 10°`, right elbow softly bent `~13°` for power — NOT hyper-straight), juicy follow-through (`f21`), and crisp return.
   - **Shield:** keep tight, vertical (`tilt ≤ 10°`), acting as a natural left-back counterbalance at impact — NEVER flopping wide left on windup.
3. **`Walk` (`0..32`, `30 FPS`, `cyclic=True`, In-Place):**
   - Straight `-Y` tracking (zero duck-foot flare or rightward drift), symmetrical L/R stride, clean heel → flat → toe roll (`minZ ≈ 0.20 mm`, slide `≤ 0.03 mm/frame`).
   - Grounded weight: `Hips` bob `~30 mm` vertical / `~34 mm` lateral, counter-rotating `Hips` (`~15°`) vs `Spine2` (`~18°`), steady forward gaze (`< 2°`), vertical shield (`tilt < 3°`), `0°` elbow twist.
4. **`Death_Back` (`0..69`, `30 FPS`, `cyclic=False`, Lying on Back):**
   - Start at exact `GripPose`, smooth fall with **zero `f57→f58` snap** (`shield` settles smoothly `9 → 3 → 4 → 1 mm`), completely motionless `f59..f69`.
   - Straight natural legs lying side-by-side (rigid boots, `ToeBase = 0.0000°`), shield **boss (`умбон`) facing straight UP (`+Z`)** with rim touching `Z = 0`, ear-lift so ears clear the floor.
   - **CRITICAL Right Arm Anatomy When Lying on Back:**
     - **NEVER pronated** (knuckles/bracer up, palm down) — forces inward shoulder twist!
     - **NEVER stretched plank-straight or hyperextended** (`-13°` backward elbow kink)!
     - Roll outward into **natural anatomical supination** (`dorsal Z ≈ -0.97` resting on `Z = 0`, palm & curled fingers UP `+Z`, weapon flat on `Z = 0` at `~0.5–1.5 mm`), elevate **`RightShoulder` (`~19°/17°`)**, add a **relaxed `~35–40°` anatomical elbow bend** angled gently out-and-upward (clear of ear), and keep **`RightHand` neutral (`≤ 12°`, zero sideways kink)**.
   - **Mandatory Close-Ups:** eye-level low floor shots (`LOW side R/L`, `LOW rear-side`) proving **zero floating**, head-to-armpit macro (`VitalyCU`), and shield-hidden left-elbow macro!

### 14.8 Blender 5.3 Action Slots, Headless QA & Token-Lean Claude Code Workflow
- **Blender 5.3 Action Slot Trap:** Always create slots with **`act.slots.new(id_type='OBJECT', name='Slot')`** — Blender auto-prepends `'OB'` to yield identifier `'OBSlot'` (`name_display='Slot'`). Passing `name='OBSlot'` creates `'OBOBSlot'`, which mismatches other actions and silently freezes the armature pose when switching clips!
- **Per-Action Frame Ranges:** Always set `act.use_frame_range = True`, `act.frame_start`, `act.frame_end`, `act.use_cyclic`, plus `scene.render.fps = 30`, `scene.sync_mode = 'FRAME_DROP'`, `scene.use_preview_range = False`, and `prefs.filepaths.save_version = 0` (no `.blend1` bloat on MEGA). Use a session `depsgraph_update_post` helper (`auto_action_range.py`) to auto-sync scene `Start/End` whenever the user switches actions in `Action Editor`.
- **Headless EEVEE QA + System PIL:** Build, audit (`BVHTree = 0/0/0/0/0` across `sh_torso`, `sh_head`, `sh_larm`, `sw_body`, `sw_sh`), and render contact sheets via headless `blender.exe -b` strictly on `D:` (zero files on `C:`, never `look`). Stitch PNGs via system `python stitch_manifest.py` (bundled Blender Python lacks `PIL`). Inspect **only** the 2 stitched PNGs (`main` + `cu`), then load verified keys into live Blender GUI via Safe Mode without overwriting the master `.blend` until user approval.
- **Token-Lean Claude Code Orchestration (`opus-5.6-high`):**
  - Start a **fresh clean session per clip** (`--session-id <uuid> --model claude-opus-5-6 --effort high --autocompact 120000`) and pass **`--strict-mcp-config`** with ONLY the needed `blender` MCP (strips unused `unity`/`cascadeur`/`docs` schemas from every turn).
  - Resume the hot 1-hour cache ONLY for tiny 1-parameter follow-up tweaks on the same script; reset to a fresh session for new clips or after `> 40` turns.
  - Maintain a compact ~45-line current state brief (`Docs/ClaudeHandoff/06_*.md`) so the worker never rereads stale reports/skills, cap render-review cycles at **2**, and watch live progress + model/effort/token counters in Windows Terminal via `watch_claude.py`.
