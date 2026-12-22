---
name: cascadeur-animation
description: Production playbook for driving Cascadeur 2025+ via cascadeur-mcp and Python (csc), animating Mixamo/Tripo characters with weapons using AutoPosing, AutoPhysics, Fulcrum Points, Animation Unbaking, and clean FBX round-tripping with Blender 5.3 and Unity 6. Use whenever animating, cleaning mocap, posing weapons, or exporting clips through Cascadeur.
---

# Cascadeur Animation Pipeline (Blender 5.3 <-> Cascadeur 2025.3 -> Unity 6)

> **When to skip Cascadeur and stay Blender-first:** For standard Mixamo animation sets (`Idle`, `Walk`, `Attack`, `Death_Back`) layered onto an approved Blender `GripPose`, prefer the **Blender-first analytical retargeting pipeline** in `tripo-mixamo-character-craft` (§14) — it avoids 1-axis elbow hinge spiral knots, AutoPhysics hovering, and FBX round-trip drift, while keeping exact `0.00000°` prop/boot/loop locks. Use Cascadeur primarily for custom hand-authored physics motion, raw mocap cleanup, or poses where no Mixamo source fits.

## 1. MCP Session Startup & Safety Rules (`cascadeur-mcp`)

1. Start the bridge inside Cascadeur via **Commands -> Start Antigravity MCP Bridge** (or **Window -> Python Console**: `exec(open(r"D:\Tools\cascadeur-mcp-setup\start_bridge.py").read())`).
2. Before any edit, call `cascadeur_status`, `cascadeur_capabilities`, and `cascadeur_get_state`. Verify the active scene tab, playback bounds, and license flags (`export_available`, `pro_features_available`).
3. Call `cascadeur_rig_summary` and `cascadeur_list_tracks`; always target controls by returned object IDs or exact unique names.
4. **Checkpoint first:** save a `.casc` checkpoint with `cascadeur_save_scene` before running AutoPhysics, unbaking, contact cleaning, or retargeting.
5. **Hard MCP limits & forbidden shortcuts:**
   - **Never** call `RenderToFile.play_to_video_file` (crashes Cascadeur). Capture PNG previews with `cascadeur_capture_viewport` in `View` mode instead.
   - **Never** rely on `DataSourceManager.save_scene_as` (can silently leave original file unchanged). Use `cascadeur_save_scene` (`view.save(path)`).
   - Playback range does **not** allocate frames; scripts writing keys at new frames must call `model_editor.fit_animation_size_by_layers()`.
   - Menu actions (`cascadeur_run_action`) report *dispatched*, not *completed*; toggles (`autoposing_toggle`, `physics_preview_toggle`, `physics_freeze_toggle`) must never be spammed blindly.

## 2. Mixamo / Tripo Import & Quick Rigging

- **Blender -> Cascadeur FBX (Tripo/Mixamo Pre-Rig Skinning Checklist — MANDATORY):**
  - Apply transforms (`Ctrl+A -> All Transforms`), export **Selected Objects**, **Only Deform Bones**, disable **Add Leaf Bones**, `mesh_smooth_type='FACE'`.
  - **Clear broken custom split normals** (`customdata_custom_splitnormals_clear()` + `use_smooth=True`) to eliminate blocky faceted shading on flexed arms.
  - **Locally subdivide coarse joint zones** (`bmesh.ops.subdivide_edges`, `cuts=1, use_grid_fill=True, smooth=0.0, quad_corner_type='INNER_VERT'`, triangulate >4-gons -> `0` n-gons): forearms, wrists, hands, fingers, elbows, knees, ankles (4x density, UVs & sculpt preserved).
  - **Clean dorsal palm & cross-finger weight bleed:** remove `Index1..Pinky1` bleed below MCP knuckle arc (`smoothstep(0.76, 1.04, s_local)` with smooth thumb guard `smoothstep(0.55, 0.05, w_th)`) so clenching a fist NEVER rips vertical furrows across the back of the hand.
  - **KEEP ALL LONG BONE SHAFTS 100% RIGID (CRITICAL!):** Never stretch `Hand` weight up the forearm (`t=0.30..0.98` bends the forearm into a rubber banana whenever the wrist flexes!), and tighten Mixamo's loose `Leg -> Foot` shin bleed (`8+ cm` default!). Keep ~88–91% of every long bone (`Arm`, `ForeArm`, `UpLeg`, `Leg`) strictly rigid (`1.0`), with crisp anatomical joint hinge belts (`~1.6–2.1 cm` at elbows, wrists, knees, ankles), 3 gentle Laplacian passes ONLY inside the hinge belt, normalize + cap at 4 bones/vert (Unity LBS). Always verify in Blender with **honest LBS (`use_deform_preserve_volume = False`)** on both bent-wrist and deep-knee-crouch stress tests!
  - **Updating a skinned mesh in Cascadeur:** `cascadeur_import_fbx(mode="model")` FAILS on skinned armature+mesh FBX files. Always import updated skinned FBX via `cascadeur_new_scene` + `cascadeur_import_fbx(mode="scene")` -> Quick Rigging Tool -> re-apply saved master grip preset.
- **Pre-bend straight Mixamo arms before rigging:** Mixamo T-pose arms are collinear, causing inverted elbow hinges. In Cascadeur **Joint Mode**, slightly bend elbows/knees before running Quick Rigging Tool.
- **Quick Rigging Tool -> Humanoid mapping:**
  - `pelvis` <- `mixamorig:Hips`
  - `stomach` <- `mixamorig:Spine`
  - `chest` <- `mixamorig:Spine2`
  - `neck` / `head` <- `mixamorig:Neck` / `mixamorig:Head`
  - `clavicle_r`, `arm_r`, `forearm_r`, `hand_r` <- `RightShoulder`, `RightArm`, `RightForeArm`, `RightHand`
  - `thigh_r`, `calf_r`, `foot_r`, `toe_r` <- `RightUpLeg`, `RightLeg`, `RightFoot`, `RightToeBase`
- Fill every **blue (required)** joint, enable **Create mirror objects**, click **Add rig elements**, inspect one side, then click **Generate rig**.
- **CRITICAL — Clean A-Pose immediately after `Generate rig`:** AutoPosing alters frame 0 into a standing pose that twists palms-forward Mixamo forearms/wrists.
  - Fix on existing scene: `Box controller mode` -> select all Box -> **Commands -> Go to T-pose** (or via Python: `import commands.go_to_default_pose as gtdp; gtdp.run(scene)`).
  - Prevent on future rigs: **Settings -> Rigging tool -> disable `Update autoposing`**.
  - **NEVER twist shoulders/arms/wrists to chase a misplaced weapon!** Always seat the weapon into the untouched A-pose palm first, then curl only the fingers.

## 3. Posing, Weapons & Two-Handed Constraints

- **Blocking:** Block strong key poses with `STEP` interpolation using **AutoPosing** for fast drafts, then switch to **Point Controller Mode** (or disable *Update autoposing* in Settings -> Rigging tool) for precision refinement. Never pose solver-owned joints directly when Point/Box controllers exist.
- **UI Map Traps (Cascadeur 2026 — verified on live screenshots):**
  - **Rig Mode** = large **`V` icon directly under `Help`** (also 7th icon in the top-left viewport mode dropdown). The white human bust icon under `Timeline` (`x ≈ 322`) is **`Ghost outlined mode`** — NOT Rig Mode!
  - **Top-Left Viewport Mode Menu (left of camera icon — exact 7 icons left-to-right):** (1) Easel = `View mode` (`S`), (2) 3-dot fork = `AutoPosing mode`, (3) 3-dot triangle = `Point controller mode` (points + elbow `Limb Direction` pole), (4) Wireframe cube = `Box controller mode`, (5) Bone with arrow = `Joint mode`, (6) Solid cube = `Mesh mode`, (7) `V` with dots = `Rig mode`. *(The empty square `□` on the top main toolbar is **Two Viewports (`Shift+Space`)**, NOT Box Mode!)*
  - **Top-Right Toolbar:** hand icon with 5 dots toggles Fingers in AutoPosing.
  - **Bottom Timeline & Interpolation Bar:** blue key with red `x` = create/delete key (`F` / `Alt+F`). Expanded interpolation icons: blue arc = `Bezier`, orange arc `v` = `Low-amplitude Bezier`, **green arc `c` = `Bezier clamped`**, diagonal = `Linear`, step = `Step`, purple `IN` = `Inbetweening`.
  - **Timeline Selection, Tracks, Trajectories & Key Moving (Verified 2026 Shortcuts):**
    - Select a frame interval on Timeline: **LMB + Drag** (double-click does NOT select timeline intervals; double-click selects bone hierarchies in the viewport).
    - Expand individual body tracks (`Head`, `Arms`, `Torso`, `Pelvis`, `Legs`, `Fingers`): click **`+`** on `+ Scene` -> `+ Standard_model` -> `+ Arms` / `+ Legs` / `+ Fingers` (columns expand horizontally left-to-right; drag timeline top border up and `Tracks` right divider right).
    - Show & pin weapon/hand trajectory: select controller + LMB-drag frame interval on Timeline; press **`Y`** (`Show fixed set of trajectories`) to pin/unpin.
    - Move a single keyframe **without** rippling downstream keys: **MMB-drag** (or **`Shift + MMB-drag`** to duplicate). Pressing `-` / `+` ripples all downstream keys on selected tracks and can shorten the clip / drop the loop-closing key!
    - Hide / Unhide viewport objects: **`V`** = Hide selected, **`Shift + V`** = Hide unselected, **`Alt + V`** = Unhide all.
    - Why pink **`M` (`Mixed`)** blocks switching to `Bezier clamped`: collapsed parent track contains mixed IK/FK or mixed interpolation — often caused by a hidden leftover `Reference video` plane (`MeshObject(0)`). Delete `MeshObject(0)` and its layer cleanly via isolated `scene.modify` (`me.delete_objects` + `le.delete_layer`) or expand tracks before setting `Bezier clamped`.
  - **Snap-Back Trap:** editing a pose on an empty timeline frame (no blue key bar) snaps back on mouse release! Always edit on a keyframe or press **`F`** first.
  - **Manual finger tweaking:** switch viewport to **Box controller mode**, toggle **`G` -> `L` (`Local mode`)**, press **`E` (Rotate)** (never `W` Translate or `R` Scale!). Green ring = roll around bone axis; red/blue rings = lift/bend joint. If an **AUTOPOSING** popup asks *"Pose in the current frame is different... preserve current pose?"*, click **Yes**.
- **AutoPosing Controllers — `R` vs `Shift+Z` & Pinning Strategy:**
  - **`R` (`Fix / Unfix`)** = red square frame; pins point rigidly in world space. Use on **ankles + outer toes** for grounded `Idle` stances. **NEVER press `R` on mid-chain joints** (elbows, knees, chest, shoulders) — causes severe pose distortion!
  - **`Shift + Z` (`Switch lock`)** = toggles AI Active (`Blue`) <-> Inactive (`Green`) on current keyframe (`Alt+Shift+Z` on interval). Activate (`Blue`) **Head/Torso Direction** so the body does not spin when moving arms; keep **elbows, knees, chest, shoulders GREEN** so AutoPosing solves natural anatomy (`Shift+Z` back to green if bumped).
- **Arm Posing, Elbow Hinge & The 50/50 Anatomy Split (CRITICAL!):**
  - **Why `ForeArm_Box` will not twist around its green ring:** Quick Rigging Tool (`Hinge Logic = Auto`) creates elbows as strict 1-axis hinges (like real anatomy).
  - **Box Mode single-click trap:** rotating `RightArm_Box` (shoulder) with a **single click** leaves `RightHand` frozen in world space -> wrings the wrist into a candy-wrapper! Always **double-click `RightArm_Box`** (selects shoulder + elbow + hand + fingers + weapon) -> `E` (Rotate), then **double-click `RightForeArm_Box`** -> `E` (Bend).
  - **Point Mode `Limb Direction` trap:** single Point Controllers (including elbow `LimbDir` behind the back) have **NO rotation** — pressing `E` does nothing! Always press **`W` (Translate)** and drag the `LimbDir` point!
  - **The 50/50 Anatomy Split (Palms-Forward A-Pose -> Back-of-Hand-Forward Weapon Stance, ~140° total):** NEVER put all 140° into **only the wrist** (candy-wrapper pinch) AND never put all 140° into **only the shoulder** (back deltoid pinch + elbow facing forward). Split **~50/50**: ~65° internal shoulder rotation (elbow `LimbDir` pointing **outward-backward**, NOT forward!) + ~65° wrist pronation (+ ~15–20° ulnar tilt for diagonal blade). Always verify from **3 angles**: front silhouette, **back of shoulder/elbow**, and wrist close-up!
  - **Mirror Tool (`Mirror tool` top menu):** mirrors **ONTO the selected side** (to mirror Left Arm -> Right Arm without breaking weapon fingers, select ONLY the 3 boxes on the **RIGHT arm**, NOT fingers/weapon!). Set `Mirror plane -> YZ` (character facing `+Z`), `Keep pelvis position -> OFF` (local), click `Mirror on current frame`. Press `Z` immediately if it flips the wrong way.
- **Combat Arm Arcs & Off-Hand Counterbalance (Battle-Tested Rules):**
  - **Right-Arm `FK` Windup Wrap Fix (SLERP Mid-Key):** On large windups (`0 -> peak`), pure `FK` can wrap `25+ cm` behind the back, while switching `Arm_R`/`Hand_R` to `IK` flips the sword tip downward into the floor. Keep **BOTH `Arm_R` and `Hand_R` in `IkFk.FK + CLAMPED_BEZIER`** and insert **one shortest-path SLERP mid-windup key** (`RightArm_Box`, `RightForeArm_Box`, `RightHand_Box`). Note Cascadeur track ownership: `RightArm_Box`/`LeftArm_Box` belong to track **`Torso`**, `ForeArm` to `Arm_R`/`Arm_L`, `Hand` to `Hand_R`/`Hand_L`!
  - **Off-Hand (`Arm_L`/`Hand_L`) 5-Key Wide-Arc Counterbalance (Vitaly's Approved Pattern):** Never animate the off-hand as a stiff straight-line forward/back piston and never cram extra keys on every strike frame. Use **minimal sparse keys (`0 -> mid-windup -> peak-windup -> follow-through-back -> end`, e.g. `[0, 9, 17, 35, 40]` in a 40f slash)** in `CLAMPED_BEZIER` with **NO key at the slash peak** so the arm flows naturally through a **3D semicircular arc**:
    1. *Peak windup (`f17`):* arm forward-and-down at chest/waist level, soft moderate elbow bend (**`~35°–45°`** — never `75°+` sharp fold under LBS!), elbow `LimbDir` strictly **outward-back-down** (never pointing up — prevents mantis elbow flip!), wrist naturally pronated **downward-inward (`~55°–65°`)** with relaxed open fingers.
    2. *Slash impact (`f19..f24`):* as the torso twists into the slash, the free arm opens **wide outward to the side** (`~40 cm` lateral reach on a 1 m rig, `~36°` elbow bend) as an athletic counterbalance.
    3. *Follow-through (`f35`):* sweeps smoothly **backward behind the hip** while straightening to `~18°–20°`, then settles cleanly back into `Idle` (`f40 = f0`).
- **Ground-Glued Flat Toes Rule (CRITICAL — All 4 Foot Points!):**
  - Foot & toe sole orientation is governed by **ALL FOUR controllers**: `Foot_MainPoint`, `ToeBase_MainPoint`, `ToeBase_DirectionPoint`, AND **`ToeBase_AdditionalPoint`**.
  - Default AutoPosing and Video Mocap often leave `ToeBase_DirectionPoint` and `ToeBase_AdditionalPoint` pitched `+10°..+25°` upward — creating a floating shadow gap under the big & middle toes even on frame `0`!
  - On **every grounded keyframe** (including `f0` and the loop-end key!), set **BOTH** `ToeBase_DirectionPoint.Y` and `ToeBase_AdditionalPoint.Y` flush with `ToeBase_MainPoint.Y` (e.g., on a 1.0 m barefoot rig: `Foot_MainPoint.Y ≈ 8.76 cm`, `ToeBase_MainPoint.Y ≈ 0.90 cm`, `ToeBase_DirectionPoint.Y ≈ 0.75 cm`, `ToeBase_AdditionalPoint.Y ≈ 0.95 cm`).
  - **Dependency Cycle Trap:** NEVER mix `Foot_MainPoint` and `Foot_Box` in one `cascadeur_set_pose` call (`Cycle in data dependency graph`).
  - **Pelvis-Leg Step Sync Trap:** Moving a stepping leg key (`Leg_L`/`Leg_R`) earlier without moving `Pelvis` causes a 1-frame foot snap whenever hip-to-ankle distance exceeds `L_thigh + L_shin` — always shift `Pelvis` together with the stepping leg!
- **World Hybrid Production Workflow (NotebookLM verified):**
  - **Locomotion (`Walk`/`Run`):** Mixamo -> Cascadeur `Fulcrum Motion Cleaning` -> `Animation Unbaking` -> paste master weapon grip in `Local Mode` -> `AutoPhysics` 3-cycle loop.
  - **Combat (`Attack`) & Stylized `Idle`:** author directly in Cascadeur (`AutoPosing` + `CLAMPED_BEZIER` on body tracks + `LINEAR` on `Fingers_L`/`Fingers_R` + `Create cycle` on `0..(N-1)` when key `N` duplicates key `0` + `AutoPhysics` & `Secondary Motion`).

### 3.1 Gripping a Sword, Spear, or Polearm Cleanly (Blender 5.3 + Cascadeur 2026 Playbook)

**RULE #0 — ALWAYS START FROM THE APPROVED MASTER GRIP PRESET!**
Never invent finger angles or handle placement from scratch on a Mixamo rig. Load **[references/mixamo_right_hand_sword_grip_preset.json](references/mixamo_right_hand_sword_grip_preset.json)** (extracted from Vitaly's approved `Goblin_Base_Grip_FINAL.casc`) first, then make only tiny per-character tweaks!

#### Master Dimensionless Handle Seat (works for ANY character height!)
In palm orthonormal basis centered at `Middle1` (`e_k = norm(Index1 - Pinky1)`, `e_n = palm front normal +Z`, `e_p = wrist -> fingertips`; let `W = |Index1 - Pinky1|` = palm width):
- **Handle centerline seat:** `k = -0.14 * W`, **`p = -0.43 * W`** (deep in the palm hollow & thumb-index web!), **`n = +0.32 * W`** (flush into palm flesh, zero air gap!).
- **Handle axis in palm basis `(k, p, n)`:** **`[+0.999, +0.029, -0.035]`** (99.9% parallel to the knuckle line `e_k`!).
- **Ergonomic handle diameter:** **`~0.53 * W`** (`~3.5–3.8 cm` on a `1.0 m` character).

#### Master Right-Hand Bone Preset Table (Cascadeur Local Quaternions `WXYZ` & A-Pose Deltas)

| Bone (`mixamorig:RightHand...`) | Global Pos on 1m Goblin (cm) | Local Quat `WXYZ` (`cascadeur_set_pose` `space="local"`) | Local Euler `XYZ` (°) | Δ from A-Pose `XYZ` (°) | Δ Total (°) |
|---|---|---|---|---|---|
| `Thumb1_Box` | `[-36.83, 52.73, -2.23]` | `[0.85536, -0.03830, 0.42705, -0.29072]` | `[-26.4, 45.1, -48.7]` | `[-22.1, -64.8, 12.4]` | `66.8°` |
| `Thumb2_Box` | `[-39.14, 52.11, -0.51]` | `[0.80867, 0.11427, 0.51754, 0.25522]` | `[45.7, 51.1, 57.8]` | `[-15.1, -4.5, 3.8]` | `16.1°` |
| `Thumb3_Box` | `[-40.61, 51.74, 2.86]` | `[0.82379, -0.44476, 0.04210, -0.34898]` | `[-51.8, -13.9, -39.1]` | `[-51.8, -13.9, -39.1]` | `69.1°` |
| `Index1_Box` | `[-42.93, 47.36, -1.20]` | `[0.74723, 0.43010, 0.30169, -0.40700]` | `[41.6, 53.2, -35.6]` | `[63.8, 69.8, -14.6]` | `98.5°` |
| `Index2_Box` | `[-42.89, 48.19, 1.72]` | `[0.71660, 0.56118, 0.32610, -0.25537]` | `[76.1, 48.9, 0.0]` | `[59.2, 1.1, 3.5]` | `59.2°` |
| `Index3_Box` | `[-42.13, 50.26, 1.65]` | `[0.89746, 0.44109, 0.00000, 0.00000]` | `[52.3, 0.0, 0.0]` | `[52.3, 0.0, 0.0]` | `52.3°` |
| `Middle1_Box` | `[-40.78, 45.42, -1.52]` | `[0.74019, 0.40589, 0.29949, -0.44461]` | `[34.3, 53.5, -44.3]` | `[-12.6, 66.9, -96.8]` | `106.9°` |
| `Middle2_Box` | `[-41.27, 46.02, 1.77]` | `[0.75779, 0.59385, 0.23951, -0.12542]` | `[77.9, 30.8, 6.3]` | `[61.1, -4.5, 18.6]` | `64.5°` |
| `Middle3_Box` | `[-39.62, 48.63, 2.55]` | `[0.84980, 0.52710, 0.00000, 0.00000]` | `[63.6, 0.0, 0.0]` | `[63.6, 0.0, 0.0]` | `63.6°` |
| `Ring1_Box` | `[-39.10, 44.25, -1.81]` | `[0.70992, 0.51937, 0.24191, -0.40956]` | `[57.5, 50.3, -31.1]` | `[13.1, 55.7, -83.3]` | `103.2°` |
| `Ring2_Box` | `[-39.29, 45.05, 1.39]` | `[0.80834, 0.52202, 0.25198, -0.10291]` | `[67.5, 31.0, 6.5]` | `[49.1, 0.8, 21.0]` | `53.0°` |
| `Ring3_Box` | `[-37.79, 47.40, 2.27]` | `[0.85003, 0.52643, -0.01717, 0.00501]` | `[63.6, -2.0, -0.5]` | `[63.6, -2.0, -0.5]` | `63.6°` |
| `Pinky1_Box` | `[-37.07, 43.80, -2.00]` | `[0.69128, 0.26432, -0.19705, -0.64300]` | `[38.3, 3.9, -84.5]` | `[29.1, -19.6, -96.8]` | `96.6°` |
| `Pinky2_Box` | `[-36.92, 44.41, 0.70]` | `[0.85982, -0.05091, 0.08747, -0.50047]` | `[-10.1, 5.7, -60.9]` | `[-3.2, -5.7, -52.9]` | `53.4°` |
| `Pinky3_Box` | `[-35.91, 46.22, 1.36]` | `[0.88721, 0.00000, 0.00000, -0.46137]` | `[0.0, 0.0, -55.0]` | `[0.0, 0.0, -55.0]` | `55.0°` |

> **Key anatomical signature of this master grip:** All 4 fingers curl smoothly **`~100° / ~58° / ~58°`** (`*1 / *2 / *3`) because the handle sits deep at `p = -0.43 * W`; `Thumb1` pronates cleanly (`~-65°` local Y) so the thumb pad locks flat over Index/Middle with the nail facing outward and **zero air gap** behind the thumb-index web!

Follow this exact sequence so every new character grips a weapon with **zero clipping and zero air gaps** on the first pass:

1. **Measure Reference Proportions & Export Clean Unparented Weapon FBX:**
   - Measure blade length, width, guard, and handle proportions against the character's 2D reference in pixels — never guess.
   - **Cascadeur `Add FBX model` rule:** `cascadeur_import_fbx(mode="model")` FAILS if the weapon mesh still has an Armature modifier or skeleton parent. Always duplicate the weapon mesh in Blender, strip parent/modifiers/vertex groups, export clean mesh-only FBX (`axis_forward='-Z', axis_up='Y', bake_space_transform=False, embed_textures=True`), then parent it to `Weapon_R` in Cascadeur.
2. **Seat the Handle DEEP in the Palm Hollow & Thumb-Index Web Space (BEFORE posing fingers!):**
   - **Root cause of air gaps & clipping:** placing the handle near the knuckle line (`p ≈ 0`) leaves a huge see-through hole in the thumb-index web space and blocks the 1st phalanges (`*1`) from bending past ~30°.
   - Measure the real palm surface height map in Blender in the palm orthonormal frame `(e_k = pinky->index, e_p = wrist->tips, e_n = palm front normal)`.
   - Seat the handle centerline **deep in the distal palmar crease & thumb-index web** (`p ≈ -0.43 * W` above `Middle1` toward the wrist; `n ≈ +0.32 * W` flush into palm hollow, `0.0–0.5 mm` contact!). Align handle axis **99.9% parallel to `e_k`** (`[+0.999, +0.029, -0.035]`) with ergonomic handle diameter `~0.53 * W`.
3. **Pose All 5 Fingers From the Master Preset + Real-Skin `BVHTree` Polish:**
   - **First apply the 15 `local_rotation` quaternions** from `references/mixamo_right_hand_sword_grip_preset.json` (giving `~100° / ~58° / ~58°` smooth curls on all 4 fingers and the natural outward-nail thumb lock: `Thumb1` pronated `~-65°`, `Thumb2` near straight `~16°`, `Thumb3` locked `~69°` cleanly over `Index`/`Middle`).
   - Never use raw Euler `rotation_delta_degrees` on Mixamo fingers and never guess finger thickness with uniform cylinders. If a new character has different finger thickness, polish individual phalanges via `Blender BVHTree.FromPolygons` on real evaluated skin (`p3_signed_dist ∈ [-0.5 mm .. +0.4 mm]`, ignoring root web `u < 0.28` on `*1`) and apply the exact resulting `local_rotation` quaternions via `cascadeur_set_pose(space="local", rotation_quaternion_wxyz=...)`.
4. **Fine-Tune Handle Thickness Without Touching Fingers (Fast Polish Trick):**
   - If the fingers and thumb look natural but small gaps remain around a thin shaft/handle, **do NOT re-break the hand pose**: read the weapon's exact `global_position` + `global_rotation_quaternion_wxyz` in Cascadeur, radially thicken **only the grip zone** in Blender (`smoothstep` blend to pommel and guard, leaving guard & blade 100% untouched), export a clean mesh FBX, import via `mode="model"`, parent to `Weapon_R`, hide the old mesh, and apply the **exact same global transform** via `cascadeur_set_pose`.
5. **Mandatory 4-Angle Visual QA (Never Approve Without These 2 Ruthless Angles!):**
   - **Angle 1 — Back / Thumb-Index Web:** look from behind the hand into the web space toward the guard (instantly exposes any see-through air tunnel).
   - **Angle 2 — Pommel / Shaft Axis View:** look straight down the handle axis from the pommel end (instantly exposes air gaps under the thumb, palm, or 1st phalanges).
   - **Angle 3 — Top-Front Closeup:** inspect thumb nail orientation, pad lock over Index/Middle, and absence of twisting.
   - **Angle 4 — Front / Guard Side Closeup:** verify zero clipping through handle wrap and clean A-pose wrist/forearm.
6. **Before Animating (`Idle` / `Walk` / `Attack`) — Zero-Slip `Full FK` Weapon Lock:**
   - Set **`Apply Type = 2` (`Full FK`)** via `cascadeur_set_properties` on `Weapon_MainPoint_r`, `Weapon_DirectionPoint_r`, and `Weapon_AdditionalPoint_r` at frame `0` (and repeat on every added keyframe since `Apply Type` is `DataMode.Animation` — verified `0.000 mm` slip on keys, `< 1 mm` mid-interval!).
   - When the weapon mesh is skinned directly to `Weapon_R` with handle center at `Weapon_R = (0,0,0)` (clean v2/v3 Blender export), apply `Weapon_Box_r` local pos `[1.9437, 8.2634, 0.8612]`, local quat `[0.480192, 0.031843, 0.700644, -0.526782]` (`Weapon_Box_r_v2_clean_skinned` in preset JSON).
   - Always **double-click** the right wrist sphere in `AutoPosing` / `Point` mode so hand and weapon controllers move together.
- **Adding a weapon (sword, halberd, spear) in Rig Mode:**
  1. In Rig Mode: **File -> Import FBX/DAE -> Add Model**. If unrigged, add main joint at handle/blade junction (`Commands -> Add joints`), parent mesh to joint, add tip joint, scale via Transform.
  2. In Animation Mode: select `Rig Info` + weapon joints -> **Commands -> Rig info -> Add joints**.
  3. In Quick Rigging Tool (uncheck *replace existing elements*), drop weapon joints into the weapon slot, generate, then shift the weapon's Prototype Rigid Body toward the handle so the Center of Mass feels real.
  4. In AutoPosing mode (2024.1+): **double-click** hand main point to move hand + weapon together; **right-click** any point to set rotation pivot.
- **Second hand constraint (two-handed weapons):**
  1. In Point Controller Mode, select the weapon **Triangle** (`sword 01 triangle`) in Outliner, Shift-select the off-hand's Point Controllers -> **Commands -> Constrain -> Points**.
  2. Enable **Apply on selected interval**, select the grip frames/intervals, and activate **Object Properties -> Constraint** (red outline = active).
  3. **Conflict-free interpolation:** set the weapon track to **FK** (follows primary hand) and the constrained off-hand arm track to **IK** (or **Step**).

## 4. Eliminating Foot Sliding: Fulcrum Points, Unbaking & AutoPhysics

- **Visualize Fulcrums:** Enable **Show All Fulcrum Points** (green circle = surface fulcrum, blue = contact, square = pin).
- **Why feet slide or squats turn into jumps:** AutoPhysics treats any interval with *zero* fulcrum points as airborne ballistic motion. If feet drift more than *Max speed* per frame, they stop registering as fulcrums.
  - **Fix:** Copy and paste exact grounded foot positions across the entire stance interval (or run **Fulcrum Motion Cleaning** on selected intervals). Disable noisy extra fulcrums via **Object Properties -> Fulcrum point -> Not Fulcrum**.
- **Mocap / Baked clip cleanup (Animation Unbaking):** Run the three toolbar tools in order (or `unbake_animation` / `View.Animation unbaking`):
  1. **Auto Interpolation Keys** (places keys at fulcrum changes & jump apexes).
  2. **Adjust Keys and Interpolations** (sets intervals & IK/FK types; tune *Interpolation difference*).
  3. **Auto Unlock** (converts to sparse AutoPosing with minimal locked blue controllers).
- **Phone Video Mocap (`View.MocapTool`) — Verified End-to-End Playbook (Cascadeur 2026.2+):**
  1. **Convert 60 FPS phone video to exact 30 FPS first:** Cascadeur's `LOAD VIDEO` refuses mismatched FPS (`Video FPS does not match scene FPS(30)`). Convert with `ffmpeg` (`-r 30 -c:v libx264 -pix_fmt yuv420p`) and extract into a clean empty `_mocap_frames` folder (`File -> Import -> Reference video`: upper `Choose...` = `Source` video, lower `Choose...` = empty frames folder).
  2. **Launch Video Mocap directly via action ID:** Select frames `0..(N-1)` across all character tracks and run `app.get_action_manager().call_action("View.MocapTool")` (on narrow windows its icon hides behind `>>`; note the person-with-dots icon right of the hand icon is `AutoPosing: Additional points`, NOT Mocap!). Always save a `*_RAW.casc` checkpoint right after Mocap finishes.
  3. **Re-seat Weapon immediately after Mocap (Why the sword "falls out"):** Mocap moves `RightHand` across all frames while `Weapon_Box_r` keeps a stale A-pose local offset (while `Fingers_R` keep their master grip). Fix in 1 script: write master `Weapon_Box_r` `Local Position` + `Local Rotation` across all frames + `upd.run_update({loc_pos_id, loc_rot_id}, f)`.
  4. **CRITICAL — True FK Interval Lock after `Animation Unbaking`:** `Animation Unbaking` reverts `Weapon_R` **intervals** (`sec.interval.common.ik_fk`) back to `IkFk.IK`, causing `±2–5 cm` weapon drift between keys even when `Apply Type = 2`! Always set **BOTH** `sec.key.common.ik_fk = csc.layers.layer.IkFk.FK` AND `sec.interval.common.ik_fk = csc.layers.layer.IkFk.FK` (with `Interpolation.LINEAR`) via `me.layers_editor().set_section(sec, f, lid)` on `Weapon_R`, `Fingers_R`, and `Fingers_L` — verified `< 0.005 mm` slip on every interpolated frame even after `AutoPhysics Snap`!
  - **CRITICAL — Never mix `Arm_R = FK` with `Hand_R = IK` on arm swings/returns:** If `Arm_R` interpolates in `FK` while `Hand_R` interpolates in `IK` (pink timeline bar), the hand drags in a straight world line across the chest and folds the elbow forward into a broken "chicken wing"! Set **BOTH `Arm_R` AND `Hand_R`** to `IkFk.FK` + `CLAMPED_BEZIER` so the arm swings cleanly around the shoulder joint without any elbow inversion.
  5. **Single-camera mocap polish:** Single cameras do not track wrist pronation/flexion or finger curls and can pass the hand too close to a stylized big head. After `Fulcrum Motion Cleaning` (`View.FixFoot`) + `Animation Unbaking` (~15–20 clean keys):
     - Hide the video plane cleanly via `me.layers_editor().set_visible_for_layer(False, mesh_lid)` (do NOT mix `delete_objects` with `upd.run_update` in the same `modify_update` transaction!).
     - Trim dead air by selecting ONLY rig controllers (`Point`, `Box`, `Limb Direction` — never `Basic` `mixamorig:Rig(0)`) -> `Copier.Copy interval` -> `Copier.Paste interval` at frame `0` -> remove trailing keys -> `fit_animation_size_by_layers()`.
     - Cock `RightHand_Box` wrist on windup/impact/recovery keys so the blade leads the cut, keep overhead arcs strictly inside `<= 0.88 * (L_upper + L_lower)` from `RightArm` so the clavicle/shoulder stays in its socket, and curl off-hand fingers into a relaxed semi-fist.
     - Run `AutoPhysics` (`physics_preview_toggle` -> check green fulcrum circles under feet -> `physics_snap` -> `physics_preview_toggle` OFF) and verify 6-angle Visual QA including back-of-shoulder!
- **Proportional Retiming / Speeding Up a Clip (Native Cascadeur Method — Zero Extra Keys!):**
  - **NEVER** time-remap and bake every frame in Blender to speed up a slow animation — it destroys sparse keys and makes combat feel choppy.
  - Compress proportionally **natively inside Cascadeur** by deleting evenly spaced in-between frames **strictly back-to-front** (`ls = scene.get_layers_selector()`, `ls.set_full_selection_by_parts(all_lids, f, f)`, `scene.set_current_frame(f)`, `app.get_action_manager().call_action('Timeline.Remove frames')`). Keeps exact `CLAMPED_BEZIER` curves and adds **zero extra keys** (e.g. `60 -> 40` frames = `1.5x` faster crisp `1.33s` melee attack).
- **AutoPhysics & Balance:** Keep the ground projection of **Center of Mass** between active fulcrum points during grounded poses. Enable **Fixed interpolation** before applying physics filters, then **Snap** to commit (filter by filter or all at once).

## 5. Export to Blender & Unity 6

- **Root Motion (optional):** In Rig Mode, select root joint + pelvis Prototype Rigid Body -> **Main Actions -> Root constraint -> Add** -> **Generate rig**. Configure *Follow on Y axis*, *Follow rotation*, and *Root position offset*.
- **To Blender 5.3:**
  - If Rest/Model Pose is missing: Box Controller Mode -> **Commands -> Go to T-pose**, then Joint Mode -> select full hierarchy -> **Commands -> Transform -> Set Model Pose** (or **File -> Fix scene**).
  - Export **Binary FBX** (set *Type fbx ascii* -> **Binary**; never GLB/GLTF to Blender). Use **Cascadeur Bridge** N-panel in Blender for 1-click transfer (or direct Action swap when rest-pose `max_diff < 1e-4`, binding `arm.animation_data.action_slot = act.slots[0]` in Blender 5.3).
  - **Real-Time Playback Speed Fix (CRITICAL!):** On dense master meshes (`30–55k` faces), Blender's default `scene.sync_mode = 'NONE'` (`Play Every Frame`) makes 30 FPS clips look like 2–3x slow motion in Material Preview. Always set **`scene.sync_mode = 'FRAME_DROP'`** and `scene.render.fps = 30` right after import!
  - **Mandatory 4-Angle Visual QA Gate (NEVER present an animation without checking ALL 4!):**
    1. **Front** (overall silhouette, weapon arc, hand/torso balance).
    2. **Pure Left/Right Profile** (catches inverted elbows, zombie forward reach, and inner-elbow LBS creases invisible from the front!).
    3. **Back / Back-3/4** (catches shoulder/deltoid pinch and wrist twist).
    4. **Low Ground-Level Close-up of BOTH Feet & Toes** (catches lifted toe tips and floating shadows — check `f0` too, never assume `f0` is clean!).
    Sample both **keyframes AND mid-intervals** (every 4–5 frames), and verify `sword_slip < 0.5 mm` and `loop_diff` (`f0 vs fEnd`).
- **To Unity 6:**
  - Keep the character mesh+rig FBX from Blender, and export **Animation only (bones without mesh)** from Cascadeur to keep clips tiny.
  - In Unity Rig tab: set **Humanoid** (or Generic) + **Avatar Definition -> Copy From Other Avatar** pointing to your character Avatar.

## 6. Cascadeur Python API (`csc`) Rules

- Read via viewers (`scene.behaviour_viewer()`, `scene.data_viewer()` — British spelling `behaviour`!); write via editors (`model_editor`, `data_editor`, `behavior_editor`, `layer_editor`, `update_editor`).
- **Mandatory transaction wrapper:** Wrap mutations in `scene.modify_update(label, lambda me, up, upd: ...)` (3 arguments!). For parenting a mesh to a joint while preserving world transform & scale, use `set_parent_mod` directly on `scene`:
  ```python
  import common.hierarchy as ch
  ch.set_parent_mod(scene, [child_id], parent_id)
  ```
- **Hiding an object cleanly:** resolve lowercase `"visibility"` (`0`) and `"selectable"` (`False`) via `bv.get_behaviour_data(bid, name)` (wrapped in `try/except`) and call `model_editor.data_editor().set_data_value(did, val)`.
- **Moving a parented mesh to exact world coords:** `cascadeur_set_pose(frame=0, transforms=[{"object": name, "space": "global", "position": [...], "rotation_quaternion_wxyz": [...]}])` updates `Transform` directly without manual matrix math.
- Use `cascadeur_inspect_api(root="csc", path=...)` before writing any script; after editing external scripts in `resources\scripts\python\commands`, run **Commands -> Reload scripts**.
- **API Gotchas:** `csc.math.Rotation.to_quaternion()` exposes callable methods `q.w(), q.x(), q.y(), q.z()` (NOT attributes); `DataMode.Static` channels are read via `dv.get_data_value(did)` (no frame argument).
- **MCP Bridge & Scripting Gotchas:**
  - **Never run `cascadeur_export_fbx` in parallel with `cascadeur_save_scene`** (a ~20s save blocks bridge heartbeat); always run heavy save/export calls sequentially.
  - `cascadeur_capture_viewport` requires an **existing parent directory inside the workspace**.
  - `scene.selector().select(ids)` starts its own Undo session — call it directly, **NEVER** inside `scene.modify(...)` or `scene.modify_update(...)`.
  - Never loop `am.call_action('Copier.Copy')` across multiple frames inside a single script — Cascadeur does not re-evaluate the UI between `set_current_frame` calls inside one synchronous script.
  - Permanently delete leftover reference video planes (`MeshObject(0)` + its layer) in an isolated `scene.modify` (`me.delete_objects` + `le.delete_layer`) — never mix `delete_objects` with `upd.run_update` in one `modify_update` block.
