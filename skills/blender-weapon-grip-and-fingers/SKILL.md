---
name: blender-weapon-grip-and-fingers
description: First-try engineering playbook for gripping any polearm, halberd, spear, sword, or staff cleanly in a Mixamo-rigged hand or armored gauntlet in Blender 5.3 with zero clipping, smooth back-plate deformation, anatomical thumb wrap, and zero-slip Weapon_R animation locking. Use before placing any weapon into a character's hand or posing fingers around a shaft/hilt.
license: MIT
metadata:
  author: user-learned-playbook
  version: "1.0.0"
---

# Blender Weapon Grip & Finger Wrapping Playbook (First-Try Zero-Clip)

Battle-tested step-by-step algorithm distilled from fitting gauntleted and bare Mixamo hands around shafts/hilts in Blender 5.3 (`BLENDER_MCP_SAFE_MODE` compatible). Following these 8 rules in order produces a clean, tight, 0-clip cylindrical grip on the **first run** without trial-and-error.

---

## Step 0 — Rigidify Armored Hands FIRST (Before Fitting Fingers!)

If the character wears **plate gauntlets** (separate steel dorsal plate + articulated steel finger lames over a soft chainmail/leather under-glove):
1. **Fix armor weights BEFORE fitting the grip!** Auto-rigged (Mixamo) finger weights bleed across neighboring fingers (`Middle` onto `Index`, `Ring` onto `Pinky`) and smear onto the steel dorsal plate and wrist cuff — this artificially shrinks/warps fingers during fitting and later causes clipping or torn steel once rigidified.
2. Assign **100% rigid `1.0` single-bone weights** to:
   - Each steel finger lame island → closest finger phalanx segment (`Thumb1..3`, `Index1..3`, `Middle1..3`, `Ring1..3`, `Pinky1..3`) by island centroid distance. **Watch out for Mixamo's stubby `Pinky2/3` bones (~7–8 mm):** verify pinky distal tip caps aren't closer to `Ring3` — constrain each finger lame to its own finger family (via original Mixamo group majority or lateral Y/Z finger bands) so the pinky tip cap always stays `1.0 Pinky3`!
   - Steel dorsal hand plate → `1.0 Hand`.
   - Steel vambrace + wrist cuff → `1.0 ForeArm`.
3. Pin soft under-glove vertices within `11 mm` of the rigid steel dorsal plate to `1.0 Hand` and run 4–5 Laplacian passes on the remaining finger/thumb webs.

---

## Step 1 — Recenter Weapon Origin & Parent to `Weapon_R` (`use_deform = False`)

1. Measure the weapon's shaft centerline `(scx, scy)` across the grip height and minimum `Z` (`zmin`).
2. Bake mesh vertices via `weapon.data.transform(M_bake)` so:
   - Shaft centerline runs cleanly along local `(0, 0, Z)`,
   - Bottom butt cap rests at exact local `Z = 0.000`,
   - Blade faces forward (`−Y`, or slightly canted `10–15°` outward for front-view silhouette readability),
   - `weapon.scale == (1, 1, 1)`.
3. Create root bone `Weapon_R` (`head=(0,0,0), tail=(0,0.15,0), parent=None, use_deform=False`) and parent `weapon` to `Weapon_R` (`parent_type='BONE'`).

---

## Step 2 — Pose Arm & Build a TRUE Right-Handed Hand Basis (`det = +1`)

**CRITICAL TRAP (180° Wrist Flip):** Never flip a single column of a 3×3 rotation matrix with `if p.x < 0: p = -p` — that creates a left-handed reflection (`det = -1`) and `to_quaternion()` flips the hand 180° upside down!

Use the mathematically guaranteed **right-handed (`det = +1`) anatomical basis `B = [k_up, d_fwd, p_in]`**:
- **Right hand:**
  - `k_up = (Index1.head - Pinky1.head).normalized()` (axis across knuckles, parallel to weapon shaft!)
  - `d_raw = (Middle1.head - Hand.head).normalized()` (wrist → fingers)
  - `p_in = k_up.cross(d_raw).normalized()` (inward palm normal: `(+Z) × (−Y) = (+X)` toward torso!)
  - `d_fwd = p_in.cross(k_up).normalized()` (orthonormalized finger direction)
  - `B_rest = Matrix((k_up, d_fwd, p_in)).transposed()` → assert `B_rest.determinant() > 0.99`.
  - Store `M_h_offset = B_rest.inverted() @ R_hand_rest_world`.
- **Left hand:**
  - Mirror palm normal: `p_in = d_raw.cross(k_up).normalized()` (points `−X` inward toward torso), `d_fwd = k_up.cross(p_in).normalized()`, `B = Matrix((d_fwd, k_up, p_in)).transposed()` (`det = +1`).

**Natural Arm Pronation Split:**
- Aim `Arm` and `ForeArm` to the guard stance, then split the axial roll needed to align `k_up` with the weapon shaft axis: **20–25% on `Arm` + 75–80% on `ForeArm`**.
- Align `Hand` to `B_tgt @ M_h_offset` and verify `wrist_local_deg <= 20°`.

---

## Step 3 — Measure True Rest-Pose Hand Geometry & Seat Shaft in the `(u, v)` Pocket

**CRITICAL TRAP:** Never curl the fingers first and then search for a spot for the shaft — rest-pose fingers are already curved ~20–30°, so pre-curling closes the fist and kicks the shaft outside in front of the fingertips!

Always seat the shaft **with fingers in REST POSE** first:
1. Measure dominant vertex bounds `(u along p_in, v along d_fwd, dz along k_up)` relative to `Middle1.head` for `Hand` (palm) and all 15 finger bone groups.
2. **Seat the shaft directly in the palm-finger pocket:**
   - **Slender polearm shafts (`R ≈ 17 mm`, pre-curved armored gauntlets):** `u_shaft ≈ +31..+34 mm`, `v_shaft ≈ +9..+14 mm` from `Middle1.head`.
   - **True Clenched-Fist Sword / Hammer Grip (splayed bare hands, `~24 mm` ergonomic hilt):** seat the hilt **deep in the palm saddle BEHIND the base knuckles (`v_shaft ≈ −14 mm` behind `Middle1.head`, `u_shaft ≈ +25..+30 mm`)** + add **`+12°` natural pronation around `k_tgt`**! This sends the base knuckles (`*1`) **forward past the front edge of the handle**, allowing `a1` (`+35..+56°`), `a2` (`+44..+60°`), and `a3` (`+30..+77°`) to wrap **ALL THE WAY ACROSS the inner (`+u`) face of the handle right into the palm**, while bringing `Thumb1.head` close enough for the **Thumb to cross all the way over the handle cleanly above `Index` (`z = Index_z + 15 mm`)**! (If the hilt is sculpted bulky >32 mm or has a rectangular side bump, gently taper only the grip cylinder `z ∈ [pommel..guard]` to `~24 mm` first.)
   - **De-splay fanned bare A-pose fingers BEFORE curling:** bare Tripo/Mixamo A-pose hands splay the 4 fingers into a wide fan; compute each finger's lateral spread angle in the `(d_act, k_act)` plane and adduct `~75–78%` around `p_act` so all 4 fingers curl parallel into a tight fist.
3. **Level the 4 Knuckles Parallel to the Shaft BEFORE Curling:**
   - Measure `closest_point_on_mesh` signed distance from `Index1`, `Middle1`, `Ring1`, `Pinky1` to the shaft at rest.
   - Human hands naturally tilt ~5–7° across the knuckles (`Ring1`/`Pinky1` sit ~4–5 mm closer to a vertical pole than `Index1`).
   - Rotate `Hand` by **`~−5°..−7°` around `d_fwd`** so all 4 knuckles sit equidistant (`~2–5 mm`) from the shaft — eliminates the classic bug where `Ring`/`Pinky` collide early and straighten out while `Index` curls cleanly!

---

## Step 4 — Rotate Fingers Around WORLD Knuckle Axis `k_tgt` (Never Guess Local Axes!)

**CRITICAL TRAP:** Local finger bone axes vary wildly between Mixamo rigs (`+X` on some, `+Z` on others, and `Pinky3` often has a 90° twisted bone roll!).
- **Solution:** ALWAYS curl fingers in world space around **`k_tgt`** (`+k_tgt` for Right Hand, `−k_tgt` for Left Hand) converted per-bone to local pose quaternion via:
  ```python
  R_local = (parent_w3 @ rest_rel3).inverted() @ (Matrix.Rotation(rad, 3, k_tgt) @ cur_w3)
  ```
- This automatically handles arbitrary Mixamo bone rolls (including twisted `Pinky3`) with zero per-rig axis guessing.

---

## Step 5 — Exact Surface Signed Distance (`closest_point_on_mesh`) + Joint `(p1, p2, p3)` Wrap

Never approximate octagonal, hexagonal, or leather-wrapped shafts as circles — use Blender's exact surface query:
```python
pl = weapon.matrix_world.inverted() @ vert_world
ok, loc, nrm, _ = weapon.closest_point_on_mesh(pl)
signed_dist = (pl - loc).dot(nrm)   # < 0 = inside shaft, +0.3..+1.5mm = snug kiss
```

**Rules for a uniform, realistic 4-finger fist (zero clipping, smooth gauntlet back):**
1. **Keep base knuckles (`*1`, MCP) gentle (`−3° .. +4°`):**
   - NEVER extend `*1` backward (`−15°..−20°`) — on gauntlets that causes inner chainmail to poke through the back steel plate!
   - NEVER over-curl `*1` (`> 20°`) — that rams `*2` straight into the shaft and forces `*2` to straighten out awkwardly.
2. **Jointly solve `*2` (PIP) and `*3` (DIP) per finger:**
   - Scan `a2` in `[-4°..+52°]` (step `4°`), and for each valid `a2` (where `v1 + v2` has `0` clips), **binary-search `a3`** in `[-6°..+58°]` (7 iterations → `0.5°` accuracy!) checking **`v1 + v2 + v3` simultaneously** for `clips == 0` and `min_sd >= +0.4 mm`.
   - Pick the `(a2, a3)` maximizing **`1.4 * a2 + 1.1 * a3`** (deepest, cleanest wrap around the front & inner face of the shaft).

---

## Step 6 — Route the Thumb Around the `+u` Inner Face (Never Cut a Chord!)

**CRITICAL TRAP:** `Thumb1.head` sits far behind the shaft near the wrist (`v_rel ≈ −45..−52 mm`, `u_rel ≈ −22 mm`). Aiming `Thumb2`/`Thumb3` directly toward the front of the shaft cuts a straight chord **right through the middle of the wood**!

**Guaranteed Zero-Clip 3-Waypoint Thumb Routing (Right Hand, relative to shaft center in `(u along p_in, v along d_fwd)`):**
1. **Height:** `z_thumb = Index2.head.z + 15 mm` (sits snugly right above the curled `Index` finger).
2. **`Thumb1`:** Aim strongly **inward (`+p_in`)** past the back-inner corner: `(+55 mm, −44 mm, z_thumb + 2 mm)`.
3. **`Thumb2`:** Sweep **inward-and-forward** clearly outside the inner face (`+u > R_shaft + 10 mm`): `(+36 mm, −10 mm, z_thumb + 3 mm)`.
4. **`Thumb3`:** Sweep **forward along the inner face** hugging the leather wrap: `(+28 mm, +26 mm, z_thumb − 4 mm)`.
5. **Snug Binary-Search Pull:** Probe `±3°` around `k_tgt` on `Thumb2` (checking `vt2 + vt3`) and `Thumb3` (checking `vt3`) to detect which direction decreases `signed_dist`, then binary-search until `min_sd ≈ +0.8..+1.0 mm` (`clips == 0`).

---

## Step 7 — Zero-Slip Hand-to-Weapon Lock for Animations

Once the grip passes `TOTAL CLIPPED VERTS == 0`:
1. Record exact relative hand matrix: `M_rhand_rel_weap = weapon.matrix_world.inverted() @ (arm.matrix_world @ pb_rhand.matrix)`.
2. Save all 15 right finger local quaternions (`right_finger_quats`).
3. In any animation where the weapon moves or sways (`Idle`, `Attack`, `Hit`):
   - Compute `M_weap(f)` first (e.g., pivoted at grounded butt cap `Z = 0`),
   - Target hand matrix `M_rhand_f = M_weap(f) @ M_rhand_rel_weap`,
   - Solve `RightArm → RightForeArm` via **analytic 2-bone law-of-cosines IK** to hit `M_rhand_f.translation`, set `RightHand` rotation to `M_rhand_f.to_3x3()`, and restore `right_finger_quats` → **`0.000 mm` grip slip across every single frame!**

---

## Отпускание оружия и опора пальцами

С момента отпускания отключай зависимость оружия от кисти. Сохраняй горизонтальные координаты центра при свободном падении. Для контакта с полом решай ориентацию кисти и каждый палец отдельно. [Порядок расчёта](../character-animation/references/combat-motion.md), раздел 5. При повторной привязке проверь отсутствие скачка.

## Step 8 — Mandatory 4-Angle Macro Visual QA (`look`)

Never trust numbers alone! Place a temporary empty at the grip center (`_Tmp_Grip_Focus`) and call:
```json
{ "mode": "angles", "shading": "material", "target": ["_Tmp_Grip_Focus"], "distance": 0.24, "views": ["front", "right", "left", "top"] }
```
Verify visually across all 4 tiles:
- **Front:** All 4 fingers wrap uniformly in parallel around the shaft; thumb tip peeks cleanly around the opposite side.
- **Inner (`right`):** Palm kisses the back of the shaft; thumb hugs the inner face cleanly with zero air gap or poke-through.
- **Back (`left`):** Smooth dorsal hand/gauntlet plate (no inner mesh poking through), aligned knuckles.
- **Top (`top`):** Clean 360° ring around the shaft cross-section with **zero penetration**.
- **Inner-Palm Close-Up (`[0.85, -0.55, -0.05]`, `distance=0.24`):** Mandatory for swords/hammers! Immediately reveals whether all 4 fingertips truly cross the inner handle face into the palm and whether the thumb crosses all the way over above `Index`.
Delete `_Tmp_Grip_Focus` before saving.

---

## Step 9 — True Clenched-Fist Sword / Hammer Grip (Bare Splayed Hands — Verified on Tiefling)

When a character holds a **sword, cleaver, axe, or hammer in a bare, splayed A-pose hand** (where the fist must look **100% tightly clenched** from the inner-palm angle, NOT merely resting on fingertips):

1. **Match Grip Diameter to the Real Closed-Fist Tunnel FIRST:**
   - Measure the character's closed-fist tunnel (`Middle1..3` curled `48°/78°/58°`). On a `1.0 m` stylized hero (`Middle` length `~93 mm`, flesh radius `~11–14 mm`), the real ergonomic clenched-fist handle diameter is **`20–24 mm`** (`~2.0–2.4%` of character height; never `35–45 mm` chunky Tripo cubes!).
   - Before posing fingers, smoothly taper **ONLY the grip cylinder** (`z ∈ [pommel_top .. guard_bottom]` via cosine bell blend) down to **`~20–24 mm`** (tucking any flat side bump/tag flush), leaving pommel, crossguard, and blade 100% untouched.
   - **Bonus — Extending Sword Blade Length Without Breaking the Grip (`+30%`):** Use a C0 piecewise-linear Z-map: `1.00×` on grip + crossguard (preserves the fist 100%), main stretch (`~1.7×`) on plain mid-blade, gentle stretch (`~1.2×`) on bolted patches and tip so bolts stay round and texture stays sharp.
2. **Send the Knuckles Forward — Seat the Hilt in the PALM SADDLE (`v = −14 mm` BEHIND `Middle1.head`):**
   - **Why naive grips look open:** placing the hilt at `v = 0..+12 mm` leaves base knuckles (`*1`) *beside* the handle, forcing `a1 ≈ 0°` so fingertips barely peek around the front edge while the inner handle stays exposed.
   - Add **`+12°` natural hand pronation** around `k_tgt` (keeps wrist natural `≤ 32°`), then seat the hilt **`v_hilt = −14 mm` behind `Middle1.head`** (strictly perpendicular to `s_z` so `z_grip` stays locked `≥ 35 mm` below the crossguard and above the pommel!).
   - This puts all 4 base knuckles **`14–20 mm` FORWARD past the front of the handle** AND brings `Thumb1.head` **`14 mm` closer** so the thumb easily reaches all the way across!
3. **Adduct Fanned Fingers (`~78%`) + Score by Inner-Face Tip Reach (`tip_local.y`):**
   - De-splay fanned A-pose fingers (`~78%` around `p_act`) before curling.
   - On soft organic bare skin, allow tiny realistic flesh press **`sd >= −0.8 mm`** (zero visible clipping, removes artificial air gaps).
   - Scan `a1 ∈ [42°..74°]`, `a2 ∈ [36°..76°]`, binary-search `a3 ∈ [0°..72°]` (capping total curl `a1+a2+a3 ≤ 178°`), and **maximize `tip_local.y * 3000 + tip_local.x * 1200`** (for `tip_local.x > 0`, camera-facing inner face) — forcing ALL 4 fingers (`Index`, `Middle`, `Ring`, `Pinky`) to wrap **all the way across the inner handle face straight into the red palm**!
4. **Cross-Over Thumb Lock Cleanly Above `Index` (No Outward Wing Kick!):**
   - Never run blind outward `snug_thumb` on `Thumb1` (which kicks the thumb out into mid-air like a wing).
   - Place the thumb in exact sword-local `(x_cam, y_back, z)` millimeters at **`z = Index_z + 15 mm`** (cleanly above `Index` so thumb never intersects `Index` mesh!): aim `Thumb1 → (22+dx, +2, z)`, `Thumb2 → (22+dx, −30, z+4)`, `Thumb3 → (10+dx, −54, z+1)`, scanning `dx` in `2 mm` steps until `sd >= −0.5 mm`.
5. **Verify with Inner-Palm Close-Up (`[0.85, -0.55, -0.05]`, `distance=0.24`):**
   - Confirm visually that all 4 fingertips cross the handle cleanly into the palm and the thumb crosses all the way left over the upper grip band above `Index`.
