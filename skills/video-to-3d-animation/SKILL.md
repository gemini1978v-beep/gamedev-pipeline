---
name: video-to-3d-animation
description: Transfer 3D character animations 1-to-1 from gameplay reference videos onto Mixamo/Tripo rigs in Blender 5.2/5.3 (and export-ready for Unity) using OpenCV frame extraction, world-space delta-rotation math, 2-bone Foot/Arm IK, PCHIP keyframing, rigid Weapon_R / forearm shield attachment, and a strict multi-angle Visual QA loop. Use when recreating an idle, hit-react, or attack animation from a video clip onto a 3D rigged character.
---

# Video-to-3D Animation Pipeline (Blender 5.2/5.3 → Unity)

Проверенный пайплайн переноса боевых анимаций (`Idle`, `Hit`, `Attack`) 1-в-1 с геймплейного видео-референса на Mixamo/Tripo-риги (`mixamorig:*` + корневая `Weapon_R`) в Blender 5.2/5.3 с последующей сдачей в Unity. Все формулы и шаблоны совместимы с **`BLENDER_MCP_SAFE_MODE`** (без `lambda`, `exec`, `eval`, `bpy_extras`).

---

## 1. Подготовка и разбор видео-референса (Video → Keyframe Blueprint)

### Извлечение кадров (OpenCV + PIL, а не прямое чтение `.mp4`)
- Не полагайся на прямое чтение `.mp4` моделью (часть клиентов отдаёт его как `application/octet-stream`, а записи Bandicam/OBS часто идут в 100–120 fps с дублирующимися кадрами).
- Прогоняй видео в **2 прохода** через `cv2` + `PIL`:
  1. **Профиль движения (`diff`)**: посчитай покадровую разницу `mean(|frame[i] - frame[i-1]|)` и найди точное активное окно `[f_start .. f_end]` (где `diff > 0.5`), отбросив статичную паузу до/после клипа.
  2. **Обзорный лист (24–30 тайлов)** по всему файлу (сетка `4×6` или `5×6`, ширина тайла `288–384 px`) → затем **плотный лист `5×6` (30 тайлов)** строго по активному окну `[f_start .. f_end]`.
- На каждом тайле плотного листа сразу печатай штамп времени и целевой кадр Blender:
  `F{idx:03d} +{dt:.2f}s (f{dt*target_fps:.1f}@{target_fps})` (для 24 fps: `1.25s = 30f`, `1.61s = 38f`).

### Выделение тайминга, фаз и зеркалирования
- Определи **зеркальность рук** на видео относительно твоего рига: в референсе рыцаря меч мог быть в ближней левой руке, а щит в правой, тогда как у Mixamo-гоблина `Weapon_R` в правой, а щит на `LeftForeArm` → зеркаль оси `X` и знак `Yaw/Roll` сразу на этапе Blueprint.
- Фиксируй **асимметричный игровой тайминг** (именно он даёт «вес»):
  - **Hit (stagger, ~30f @ 24 fps):** `f1` Idle → `f3` резкий ударный импульс (2 кадра!) → `f6` быстрое складывание вперёд → `f10` нижняя точка приседа → `f15` болезненная задержка в полуприседе (**hold 5–6 кадров**) → `f20–25` подъём корпуса с запаздыванием головы → `f30` точный Idle.
  - **Attack (slash, ~38f @ 24 fps):** `f1` Stance → `f4–11` разгон и высокий замах (10 кадров) → `f11–14` **взрывной удар за 3 кадра** → `f14–17` пронос до упора (3 кадра) → `f17–23` **тяжёлая фиксация follow-through (6 кадров)** → `f29–38` возврат в стойку (15 кадров).

### Формат Keyframe Blueprint (таблица по ключевым кадрам)
Перед написанием кода сведи видео в компактную таблицу в **мировых координатах рига** (`-Y` вперёд, `+X` лево персонажа, `-X` право, `+Z` вверх, стопы на `Z = 0`):

| Frame | Фаза | Hips world `(x,y,z)` | Hips `(P,R,Y)°` | Spine sum `(P,R,Y)°` | Head `(P,R,Y)°` | HandL world / Elbow hint / Shield roll° | HandR world / Elbow hint | Weapon `(tip_dir, up_dir)` | Feet / Knee |
|---|---|---|---|---|---|---|---|---|---|
| `1` | Stance (`Idle2` f1) | `(0, -0.015, 0.432)` | `(8, 2, -20)` | `(12, 2, -16)` | `(-10, -2, +34)` | `(0.10,-0.25,0.56)` / `(0.28,-0.05,0.43)` / `-5°` | `(-0.21,-0.09,0.42)` / `(-0.32,0.14,0.49)` | `(-0.03,-1,0.04)` / `(-0.15,0,1)` | L fwd `+12°`, R back `-28°` |
| `11` | Peak Windup | `(-0.032, 0.036, 0.440)` | `(0, -3, -44)` | `(-2, -5, -28)` | `(+4, +4, +68)` | `(0.05,-0.25,0.56)` / `(0.24,-0.10,0.43)` / `-14°` | `(-0.25,0.10,0.84)` / `(-0.35,0.10,0.68)` | `(-0.38,0.35,0.85)` / `(0,-1,0.35)` | locked `Z=0` |
| `14` | Mid-Slash Impact | `(0.015, -0.056, 0.402)` | `(14, 3, +10)` | `(18, 4, +22)` | `(-14, -3, -28)` | `(0.30,-0.03,0.46)` / `(0.30,0.16,0.44)` / `+8°` | `(-0.02,-0.33,0.54)` / `(-0.22,-0.18,0.58)` | `(0.42,-0.88,-0.20)` / `(0.65,0.35,0.68)` | locked `Z=0` |
| `17` | Follow-Through | `(0.028, -0.062, 0.394)` | `(16, 4, +26)` | `(20, 5, +32)` | `(-16, -4, -52)` | `(0.25,0.14,0.50)` / `(0.26,0.24,0.52)` / `+26°` | `(0.12,-0.23,0.36)` / `(-0.06,-0.25,0.46)` | `(0.76,-0.58,-0.28)` / `(0.45,0.60,0.65)` | locked `Z=0` |
| `38` | Recovery = `f1` | `== f1` | `== f1` | `== f1` | `== f1` | `== f1` | `== f1` | `== f1` | `== f1` |

---

## 2. Точный перевод 2D-поз в 3D-кости (Blueprint → Blender 5.3)

### Знаки мировых поворотов (правило правой руки, персонаж смотрит в `-Y`)
- **`+X` (Pitch)**: наклон **вперёд** (`+Z → -Y`), `-X` — откидывание назад.
- **`+Y` (Roll)**: наклон верха **влево** (`+Z → +X`), `-Y` — вправо.
- **`+Z` (Yaw)**: разворот переда **влево** (`-Y → +X`), `-Z` — вправо.
- Сборка мирового дельта-кватерниона: `Q_z @ Q_y @ Q_x`.

### Главная формула: World-Space Delta → Local Pose Quaternion
Никогда не используй `pb.matrix.to_quaternion()` как `W0` напрямую (в нём уже зашита rest-ориентация `R[n]`). Работай строго в **world-space delta относительно Rest Pose**:

```python
# Один раз с рига (A = arm.matrix_world):
R[n] = (A @ bone.matrix_local).to_quaternion()          # rest orientation in world
H[n] = A @ bone.head_local                               # rest head in world

# Снятие базовой позы (например, Idle frame 1):
mw = A @ pb.matrix
W0[n] = mw.to_quaternion() @ R[n].inverted()             # Identity в rest-позе!
L0[n] = (W0[par].inverted() if par else Q()) @ W0[n]

# Обратный перевод вычисленной мировой дельты w в локальный кватернион PoseBone:
L_pb[n] = R[n].inverted() @ pw.inverted() @ w @ R[n]
loc_pb["Hips"] = R["Hips"].inverted() @ (hip_world_pos - H["Hips"])
```

- **In-place vs Root Motion:** для боевых клипов Unity держи `Hips` в пределах стойки (`|dx|, |dy| ≤ 0.08 м`), а обе стопы фиксируй на земле через 2-костный IK.

### Жёсткая привязка корневой кости оружия (`Weapon_R`) и наведение клинка
В Tripo/Mixamo-ригах `Weapon_R` часто является **корневой костью (`parent = None`)**.
1. Сними константную матрицу смещения один раз из `Idle` кадр 1:
   `REL_WEAPON = M_rh0.inverted() @ M_wr0`, `M_wr_rest_inv = (A @ arm.data.bones["Weapon_R"].matrix_local).inverted()`.
2. На каждом кадре вычисли **фактическую** мировую матрицу кисти (обязательно с `@ R["RightHand"]`!):
   ```python
   M_rh = Matrix.Translation(pos["RightHand"]) @ (W_["RightHand"] @ R["RightHand"]).to_matrix().to_4x4()
   M_wr_basis = M_wr_rest_inv @ (M_rh @ REL_WEAPON)
   L_pb["Weapon_R"] = M_wr_basis.to_quaternion()
   loc_pb["Weapon_R"] = M_wr_basis.to_translation()
   ```
3. **Наведение меча без подбора углов Эйлера:** сними в `Idle` к. 1 оси клинка в системе `RightHand` (`SWORD_TIP_IN_RH`, `SWORD_UP_IN_RH`), затем на каждом ключевом кадре задавай мировые векторы `(tip_dir, up_dir)`:
   ```python
   M_rh_rot = (frame_m(tip_dir, up_dir) @ frame_m(SWORD_TIP_IN_RH, SWORD_UP_IN_RH).transposed()).to_quaternion()
   W_hand = M_rh_rot @ R["RightHand"].inverted()
   ```

### Перенос щита со спины на `mixamorig:LeftForeArm` без новых костей
В Blender привязка `parent_type = 'BONE'` крепит объект к **хвосту (`tail`)** кости, а не к `head`:
```python
bone_tail_m = A @ lfa_pb.matrix @ Matrix.Translation((0.0, lfa_pb.length, 0.0))
shield.parent = arm
shield.parent_type = 'BONE'
shield.parent_bone = "mixamorig:LeftForeArm"
shield.matrix_parent_inverse = bone_tail_m.inverted() @ target_shield_world_m
shield.location = (0.0, 0.0, 0.0)
shield.rotation_euler = (0.0, 0.0, 0.0)
```
Скелет остаётся с исходными 66 костями и без правок импортируется в Unity Humanoid Avatar.

### 2-костный IK ног, 2-костный IK рук и скручивание предплечья
- **Ноги (Foot-Lock IK):** цель — `ank = toe_target - foot_world_q @ (H[ToeBase] - H[Foot])`. Вектор колена (`hint`) направляй вдоль направления носка `foot_fwd` (при глубоком приседе добавляй разведение `±X`), чтобы колени не сходились внутрь и стопы не проваливались ниже `Z = 0`.
- **Руки (World-Space Arm IK):** **всегда** решай руки через мировые координаты кисти `hand_pos` и локтя `el_hint` (а не FK-прибавками на `Spine2`!). Распределяй **60% скручивания кисти на `ForeArm`**:
  ```python
  ax_fo = (t - e).normalized()
  dq = hq @ wf.inverted()
  tw = 2.0 * math.atan2(Vector((dq.x, dq.y, dq.z)).dot(ax_fo), dq.w)
  tw = (tw + math.pi) % (2.0 * math.pi) - math.pi
  W_[fo] = Quaternion(ax_fo, tw * 0.6) @ wf
  W_[ha] = hq
  ```

### Кривые, интерполяция, швы и API Blender 5.2/5.3
- **Живой вес без перелётов:** используй **PCHIP (монотонный кубический Эрмит)** между ключевыми позами с запеканием **каждого кадра** (24 или 30 fps) + непрерывность полусферы кватернионов (`if prev_q[n].dot(q) < 0: q = -q`). При ключевании каждого кадра нет паразитного овершута Bezier-ручек и гарантирован 1-в-1 экспорт в Unity (F-кривые при необходимости переводятся в `LINEAR` или `AUTO_CLAMPED` на `cb.fcurves`).
- **Бесшовный цикл (`Idle2` 1..73) и стык (`Attack2` ↔ `Idle2` = `0.000000`):** для дыхания и покачивания используй только функции, строго равные `0` при `th = 0` и `th = 2*pi`:
  `s1 = sin(th)`, `s2 = 0.5 * sin(2*th)`, `c1 = 0.5 * (1 - cos(th))` — **никогда** не используй `sin(th - phi)` без вычитания `sin(-phi)`.
- **Blender 5.2/5.3 API:**
  - Чтение F-кривых только через `act.layers -> strips -> channelbags -> fcurves` (не `act.fcurves`).
  - Не обращайся к удалённому `act.id_root` и устаревшему `mat.use_nodes`.
  - После `bpy.data.libraries.load` обязательно привязывай слот: `if hasattr(arm.animation_data, "action_slot") and len(act.slots) > 0: arm.animation_data.action_slot = act.slots[0]`.
  - Рендер-движок: `'BLENDER_EEVEE'` (не `BLENDER_EEVEE_NEXT`).
- **`BLENDER_MCP_SAFE_MODE`:** никаких `lambda`, `exec()`, `eval()`, `bpy_extras` — только именованные `def`-функции и стандартные `bpy`, `mathutils`, `math`, `numpy`, `json`.

---

## 3. Цикл сверки «Исходное видео ↔️ Наш 3D-рендер» (Visual QA Loop)

1. **Итерация на копии (не в живой сцене):**
   - Сохрани `bpy.ops.wm.save_as_mainfile(filepath=work_copy, copy=True)`.
   - Гоняй скрипт в headless-режиме: `blender.exe -b --factory-startup work_copy.blend -P build.py` (~15–20 сек вместе с рендером 24 кадров).
2. **Рендер контрольных листов («глаза»):**
   - Ставь **1 камеру точно под игровым углом видео** (`iso`: `(-1.35, -1.30, 0.92)` → `(0, -0.08, 0.45)`, `lens=48`) для прямой сверки силуэта и дуги оружия, плюс **`front`** и **`side`** для ловли клиппинга (древко/бедро, щит/лицо, колчан/уши).
   - Разрешение `384×384`, `BLENDER_EEVEE`, `taa_render_samples = 12–16`, временный пол `Z = 0` (видна тень и отрыв стоп!) и временное солнце.
   - Склей `PIL`-ом в контактный лист (2–3 строки ракурсов × 8–9 ключевых кадров) и открой через `read_file` **рядом** с `ref_dense.png` + 2–3 крупных одиночных кадра пиков (`f10`, `f14`, `f17`).
3. **Автоматический числовой гейт (до переноса в живой Blender):**
   - `mesh_min_z` по всем кадрам в пределах `[-0.0005, +0.0005]` м (стопы не тонут и не летают).
   - `weapon_min_z > 0.08` м (оружие не режет пол).
   - `weapon_lock_err < 0.0001` м (оружие не отрывается от кисти).
   - `loop_seam < 0.0001` и `seam_vs_idle < 0.0001`.
   - `ik_warnings == {}` (нет перерастяжения ног и рук).
4. **Перенос в живой Blender:**
   - Сделай `copy=True` бэкап открытой сцены, подключи проверенный Action через `bpy.data.libraries.load(..., link=False)`, привяжи `action_slot`, вызови `bpy.ops.ed.undo_push(message=...)`, сними живой вьюпорт (`blender_see_viewport`) на стартовом и пиковом кадре, верни ползунок на кадр `1`. Исходный `.blend` не перезаписывай без команды пользователя.

---

## 4. Реальные ловушки и фиксы из этой сессии (Pitfalls)

1. **Двойное применение rest-поворота (`W0 = pb.matrix.to_quaternion()` без `@ R[n].inverted()`):**
   - *Симптом:* на кадре 1 шов `0.79`, `Weapon_R` улетал на `0.51 м`, IK ног вылетал в overreach на всех кадрах.
   - *Фикс:* `W0[n] = mw.to_quaternion() @ R[n].inverted()`, а при сборке `M_rh` для `Weapon_R` умножать обратно: `(W_["RightHand"] @ R["RightHand"])`.
2. **FK-руки «самолётом» и «куриное крыло» при наклоне корпуса (`Hit2` v1):**
   - *Симптом:* при `+50°` наклоне спины левая рука ушла горизонтально вбок, а правый локоть задрался назад к колчану.
   - *Фикс:* перевели обе руки на **2-костный мировой IK** с точками целей у бёдер/коленей + 60% твиста в предплечье.
3. **Суммарный перенаклон корпуса + головы (`16° + 50° + 30° = 96°`):**
   - *Симптом:* в изометрии гоблин смотрел макушкой в пол, лицо исчезло, уши ушли в плечи.
   - *Фикс:* ограничили суммарный наклон `Hips+Spine` до `38–42°` и `Neck+Head` до `16–20°` — поза осталась тяжёлой, но лицо и брови отлично читаются в игре.
4. **Локальный клиппинг оружия/щита на пиковых кадрах:**
   - *Симптом:* на `side_10` древко копья касалось правого бедра; на `front_14` верхний край щита подходил вплотную к левой щеке.
   - *Фикс:* сдвиг цели кисти на `2.5–4 см` наружу/вниз (`handR_d.x -= 0.025`, `handL_pos.z -= 0.06` на кадре удара) + повторная проверка глазами.
5. **Сдвиг фазы `sin(th - 0.5)` сломал стык `Idle2 ↔ Attack2` (`0.0058`):**
   - *Фикс:* замена на строго нулевые на границах гармоники `sin(th)`, `0.5*sin(2*th)`, `0.5*(1 - cos(th))` → шов ровно `0.000000`.
6. **Ошибки Blender 5.2+ API и сокета MCP:**
   - `Action.id_root` отсутствует, `Material.use_nodes` deprecated, `BLENDER_EEVEE_NEXT` заменён на `BLENDER_EEVEE`, протокол Blender Lab MCP (`127.0.0.1:9876`) требует нулевой байт `\0` в конце JSON.

---

## 5. Минимальный рабочий шаблон (Safe-Mode Ready)

### 5.1. Нарезка видео-референса (`extract_ref.py`)

```python
import cv2
import numpy as np
from PIL import Image, ImageDraw
from pathlib import Path

def extract_dense_sheet(video_path, out_png, target_fps=24.0, diff_thresh=0.5, cols=5, rows=6):
    cap = cv2.VideoCapture(str(video_path))
    fps = cap.get(cv2.CAP_PROP_FPS) or 30.0
    frames = []
    while True:
        ok, fr = cap.read()
        if not ok:
            break
        frames.append(fr)
    cap.release()

    diffs = [0.0]
    for i in range(1, len(frames)):
        diffs.append(float(np.mean(np.abs(frames[i].astype(np.float32) - frames[i - 1].astype(np.float32)))))
    active = [i for i, d in enumerate(diffs) if d > diff_thresh]
    f0 = max(0, active[0] - 4) if active else 0
    f1 = min(len(frames) - 1, active[-1] + 2) if active else len(frames) - 1

    idxs = np.linspace(f0, f1, cols * rows, dtype=int)
    h, w = frames[0].shape[:2]
    tw, th = 288, int(288 * h / w)
    sheet = Image.new("RGB", (cols * tw, rows * th), (15, 15, 15))
    draw = ImageDraw.Draw(sheet)
    t0 = f0 / fps
    for k, idx in enumerate(idxs):
        im = Image.fromarray(cv2.cvtColor(frames[idx], cv2.COLOR_BGR2RGB)).resize((tw, th), Image.Resampling.LANCZOS)
        r, c = divmod(k, cols)
        sheet.paste(im, (c * tw, r * th))
        dt = idx / fps - t0
        draw.rectangle([c * tw + 2, r * th + 2, c * tw + 215, r * th + 20], fill=(0, 0, 0))
        draw.text((c * tw + 6, r * th + 5), f"F{idx:03d} +{dt:.2f}s (f{dt * target_fps:.1f}@{int(target_fps)})", fill=(255, 230, 80))
    sheet.save(out_png)
    print(f"Active [{f0}..{f1}] dur={(f1 - f0) / fps:.2f}s = {(f1 - f0) / fps * target_fps:.1f}f@{int(target_fps)}")
```

### 5.2. Каркас генератора и верификатора в Blender 5.2/5.3 (`build_anim_template.py`)

```python
import bpy, math, json
import numpy as np
from mathutils import Vector, Quaternion, Matrix

P = "mixamorig:"

def bone_short(name):
    return name[len(P):] if name.startswith(P) else name

def bone_full(short):
    return short if short == "Weapon_R" else (P + short)

def ax(axis, deg):
    return Quaternion(axis, math.radians(deg))

def eul_w(deg_xyz):
    return ax((0, 0, 1), deg_xyz[2]) @ ax((0, 1, 0), deg_xyz[1]) @ ax((1, 0, 0), deg_xyz[0])

def frame_m(d, p):
    d = d.normalized()
    p = (p - d * p.dot(d)).normalized()
    return Matrix((d, p, d.cross(p))).transposed()

def align_q(d0, p0, d1, p1):
    return (frame_m(d1, p1) @ frame_m(d0, p0).transposed()).to_quaternion()

def pchip(xs, ys, x):
    n = len(xs)
    if x <= xs[0]: return ys[0]
    if x >= xs[-1]: return ys[-1]
    h = [xs[i + 1] - xs[i] for i in range(n - 1)]
    d = [(ys[i + 1] - ys[i]) / h[i] for i in range(n - 1)]
    m = [0.0] * n
    for i in range(1, n - 1):
        if d[i - 1] * d[i] > 0.0:
            a = 2.0 * h[i] + h[i - 1]
            b = h[i] + 2.0 * h[i - 1]
            m[i] = (a + b) / (a / d[i - 1] + b / d[i])
    i = 0
    for j in range(n - 1):
        if xs[j] <= x:
            i = j
    t = (x - xs[i]) / h[i]
    return ((2 * t**3 - 3 * t * t + 1) * ys[i] + (t**3 - 2 * t * t + t) * h[i] * m[i]
            + (-2 * t**3 + 3 * t * t) * ys[i + 1] + (t**3 - t * t) * h[i] * m[i + 1])

def solve_ik_2bone(a, l1, l2, tgt, hint):
    dv = tgt - a
    d = dv.length
    max_d = (l1 + l2) * 0.996
    min_d = abs(l1 - l2) + 0.01
    over = d - max_d
    d = max(min_d, min(max_d, d))
    u = dv.normalized()
    pl = hint - a
    pl = pl - u * pl.dot(u)
    if pl.length < 1e-6:
        pl = Vector((0.0, -1.0, 0.0))
    pl.normalize()
    ca = max(-1.0, min(1.0, (l1 * l1 + d * d - l2 * l2) / (2.0 * l1 * d)))
    sa = math.sqrt(max(0.0, 1.0 - ca * ca))
    return a + u * (l1 * ca) + pl * (l1 * sa), a + u * d, pl, over

def sample_rig_and_idle(arm, idle_act_name):
    sc = bpy.context.scene
    A = arm.matrix_world.copy()
    bs = arm.data.bones
    R, H, PAR, ORDER = {}, {}, {}, []
    for b in bs:
        sn = bone_short(b.name)
        ORDER.append(sn)
        R[sn] = (A @ b.matrix_local).to_quaternion()
        H[sn] = A @ b.head_local
        PAR[sn] = bone_short(b.parent.name) if b.parent else None

    act0 = bpy.data.actions[idle_act_name]
    arm.animation_data.action = act0
    if hasattr(arm.animation_data, "action_slot") and len(act0.slots) > 0:
        arm.animation_data.action_slot = act0.slots[0]
    sc.frame_set(1)
    bpy.context.view_layer.update()

    W0, L0, P0 = {}, {}, {}
    for n in ORDER:
        mw = A @ arm.pose.bones[bone_full(n)].matrix
        W0[n] = mw.to_quaternion() @ R[n].inverted()  # World DELTA from rest!
        P0[n] = mw.to_translation()
    for n in ORDER:
        pw = W0[PAR[n]] if PAR[n] else Quaternion()
        L0[n] = pw.inverted() @ W0[n]

    rel_weapon = None
    wr_rest_inv = None
    if "Weapon_R" in arm.data.bones:
        m_rh = A @ arm.pose.bones[P + "RightHand"].matrix
        m_wr = A @ arm.pose.bones["Weapon_R"].matrix
        rel_weapon = m_rh.inverted() @ m_wr
        wr_rest_inv = (A @ arm.data.bones["Weapon_R"].matrix_local).inverted()
    return A, R, H, PAR, ORDER, W0, L0, P0, rel_weapon, wr_rest_inv

def get_fcurves_5x(act):
    out = {}
    for layer in act.layers:
        for strip in layer.strips:
            for cb in strip.channelbags:
                for fc in cb.fcurves:
                    out[(fc.data_path, fc.array_index)] = fc
    return out

def verify_action(arm, body_obj, weapon_obj, act, length, rel_weapon):
    sc = bpy.context.scene
    A = arm.matrix_world
    arm.animation_data.action = act
    if hasattr(arm.animation_data, "action_slot") and len(act.slots) > 0:
        arm.animation_data.action_slot = act.slots[0]
    mesh_zs, weap_zs, w_errs = [], [], []
    prev_h = h_first = h_last = None
    max_step = 0.0
    for f in range(1, length + 1):
        sc.frame_set(f)
        bpy.context.view_layer.update()
        deps = bpy.context.evaluated_depsgraph_get()
        eb = body_obj.evaluated_get(deps)
        co = np.empty(len(eb.data.vertices) * 3, dtype=np.float32)
        eb.data.vertices.foreach_get("co", co)
        mw = np.array(eb.matrix_world)
        mesh_zs.append(float((co.reshape(-1, 3) @ mw[2, :3] + mw[2, 3]).min()))
        if weapon_obj is not None:
            ew = weapon_obj.evaluated_get(deps)
            wco = np.empty(len(ew.data.vertices) * 3, dtype=np.float32)
            ew.data.vertices.foreach_get("co", wco)
            wmw = np.array(ew.matrix_world)
            weap_zs.append(float((wco.reshape(-1, 3) @ wmw[2, :3] + wmw[2, 3]).min()))
        if rel_weapon is not None:
            m_rh = A @ arm.pose.bones[P + "RightHand"].matrix
            m_wr = A @ arm.pose.bones["Weapon_R"].matrix
            w_errs.append(float(((m_rh.inverted() @ m_wr).to_translation() - rel_weapon.to_translation()).length))
        heads = np.array([b.head[:] for b in arm.pose.bones])
        if prev_h is not None:
            max_step = max(max_step, float(np.abs(heads - prev_h).max()))
        prev_h = heads
        if f == 1: h_first = heads
        if f == length: h_last = heads
    return {
        "mesh_min_z": [round(min(mesh_zs), 4), round(max(mesh_zs), 4)],
        "weapon_min_z": round(min(weap_zs), 4) if weap_zs else None,
        "weapon_lock_err": round(max(w_errs), 6) if w_errs else None,
        "max_joint_step": round(max_step, 4),
        "loop_seam": round(float(np.abs(h_first - h_last).max()), 6),
    }
```

---

## Установка в новой сессии Antigravity
- Если этот файл скинули прямо в чат: сохрани его как `~/.gemini/config/skills/video-to-3d-animation/SKILL.md` (глобально) или `<workspace>/.agents/skills/video-to-3d-animation/SKILL.md` (внутри проекта **Kind of Evil**), после чего применяй весь пайплайн целиком.
