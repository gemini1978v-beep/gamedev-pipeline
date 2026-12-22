# Бронированный гоблин с тесаком и щитом (`05_GoblinArmored`)

## Итоговый утверждённый набор (23.12.2026 — Blender-first Mixamo, без Cascadeur)
- **Коллекция в `Evil_Studio.blend`:** `05_GoblinArmored` (`GoblinArmored_Armature`, `GoblinArmored_Matte`, `GoblinArmored_Sword`, `GoblinArmored_Shield`; рост `1.000 m`, 4K матовый PBR, ремни и кожаная ручка на изнанке щита `Shield_L`, жёсткий хват тесака `Weapon_R` и щита).
- **Чистка весов обеих рук (`fix_arm_spine2_weights.py`):** вычищена утечка `Spine2` (до `65–73%` на внутреннем бицепсе от A-позы Mixamo!) на **1 378 вершинах** (`RightArm` / `LeftArm`, до 4 костей на вершину, грудь и броня не тронуты). Растянутые рёбра (`> 1.6×`) упали по всем клипам: `GripPose 160→64`, `Attack f15 556→353`, `Attack f19 414→241`, `Walk f0 219→85`.
- **Общие настройки студии:** `30 FPS`, `scene.sync_mode = 'FRAME_DROP'`, `use_preview_range = False`, `save_version = 0`, единый Blender 5.3 Action Slot **`OBSlot`** (`name='Slot'`, `name_display='Slot'`), на всех клипах включён `use_frame_range = True`. Автосинхронизация `Start/End` во вьюпорте: `Models/GoblinArmored/scripts/auto_action_range.py`.

## Таблица утверждённых клипов (`30 FPS`)
| Action | Кадры | Цикл | Старт `f0` | Исходник Mixamo | Резервная копия `.blend` | Ключевые метрики и особенности |
|---|---|---|---|---|---|---|
| `GoblinArmored_GripPose` | `0..0` | `False` | эталон | — | в `Evil_Studio.blend` | Единая боевая стойка и хваты `Weapon_R` / `Shield_L` |
| `GoblinArmored_Idle_Mixamo` | `0..152` | `True` | `GripPose` (`0.00000°`) | `Sword_And_Shield_Idle.fbx` | `scripts/idle_mixamo.blend` | Растянут **`2×`** (`5.07 с`), петля `0.00000°`, `boot_bend=0°`, `BVH=0/0/0/0/0` |
| `GoblinArmored_Attack_Mixamo` (`v12`) | `0..42` | `False` | `GripPose` (`0.00000°`) | `Sword_And_Shield_Slash.fbx` | `scripts/attack_mixamo.blend` | Диагональный замах с паузой `f13..f15`, рубящий удар кромкой `f19` (отклонение лезвия `9°`, локоть `13°`, пик `66 см/кадр`), пронос `f21`, левая стопа `0.00 мм` скольжения, щит вертикально противовесом, `BVH=0` |
| `GoblinArmored_Walk_Mixamo` | `0..32` | `True` | контакт левой пятки (`f0 == f32`) | `Sword_And_Shield_Walk.fbx` | `scripts/walk_mixamo.blend` | **Скорость в Unity: `0.525 м/с`** (иначе ноги поедут!). Строго прямо в `-Y`, симметрия L/R, перекат пятка→стопа→носок (`minZ=0.20 мм`, скольжение `≤0.03 мм/кадр`), таз `15°` / грудь `18°` в противофазе, щит наклон `≤2.4°`, локти `0°`, `BVH=0` |
| `GoblinArmored_Death_Back_Mixamo` (`v6`) | `0..69` | `False` | `GripPose` (`0.00000°`) | `Sword_And_Shield_Death_Back.fbx` | `scripts/death_back_mixamo.blend` | Без рывка `f57→f58`, неподвижен с `f59..f69`, умбон щита вверх `+Z`, правая нога прямая, сапоги `ToeBase=0.0001°`, **правая рука в естественной супинации** (`dorsal Z = -0.97` на полу, ладонь и пальцы вверх, меч плашмя `1.3 мм`, `RightShoulder 18.9°/17.3°`, `RightArm 50.2°/29.0°`, расслабленный сгиб локтя `39°`, кисть `11.7°/8.6°`), `BVH=0` |

## Полезные скрипты (`Models/GoblinArmored/scripts/`)
- Сборка клипов (headless): `build_idle_mixamo.py`, `build_attack_mixamo.py`, `build_walk_mixamo.py`, `build_death_back_mixamo.py`
- Чистка весов рук: `fix_arm_spine2_weights.py`
- QA-рендеры и склейка (системный Python + `PIL`): `stitch_manifest.py`, `render_idle_mixamo_qa.py`, `render_attack_mixamo_qa.py`, `render_walk_mixamo_qa.py`, `render_death_back_mixamo_qa.py`, `audit_death_back_mixamo.py`
- Утилита Blender UI: `auto_action_range.py`
- Финальные QA-листы: `Models/GoblinArmored/QA/{Idle_Mixamo,Attack_Mixamo,Walk_Mixamo,Death_Back_Mixamo}/`

## Ключевые уроки, перенесённые в общий скилл `tripo-mixamo-character-craft` (§14)
1. **Yaw Mixamo `+54.4°`:** все `Sword_And_Shield_*.fbx` повёрнуты на `-54.4°` в XY — обязательно компенсировать вокруг `+Z`.
2. **Утечка `Spine2` на бицепсах (`65–73%`):** чистить на обеих руках до анимации (`fix_arm_spine2_weights.py`).
3. **Честный LBS + ключица:** клэмпить осевую скрутку `ForeArm` через `split_swing_twist` (`±25–30°`) и обязательно поднимать `RightShoulder`/`LeftShoulder` (`~18–25°` + доля ротации) при отведении руки `>50°`.
4. **Ортонормированная 2-костная IK ног** `(bone_dir, ft_fwd × +Z)` — колени строго над носками без выворота.
5. **Смерть на спине:** правая рука — только в **супинации** (тыл кисти на полу, ладонь вверх), с расслабленным сгибом локтя `35–40°` и нейтральной кистью `≤12°` (никогда не пронация и не жёсткая прямая «палка»).
6. **Blender 5.3 Action Slot:** создавать с `name='Slot'` (получается `OBSlot`), а не `name='OBSlot'` (иначе `OBOBSlot`).
7. **Экономия токенов Claude Code (`opus-5.6-high`):** чистая сессия на каждый новый клип, `--strict-mcp-config` только с `blender`, короткий 1-страничный бриф `06_*.md`, лимит 2 круга рендера, живой монитор `Docs/ClaudeHandoff/watch_claude.py`.
