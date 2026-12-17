---
name: unity-animation-clips
description: Подобрать, скачать (Mixamo) и подключить клипы анимации к Humanoid-персонажу в Unity — стойка, ходьба, удар, нокаут; настройки импорта, зеркало, Animator Controller, проверка. Используй, когда персонажу нужны движения.
---

# Клипы анимации

## Выбор
- Лучшее качество — **Mixamo**. Ищи клип по превью: удар вперёд — смотри всю фазу от замаха до возврата.
- Базовый набор: стойка, ходьба (на месте), удар, нокаут (одинаковый у всех персонажей — `Falling Back Death`).
- Для персонажа с предметом в одной руке хороши наборы «с факелом» (`Standing Torch …`): выпад `Standing Torch Melee Attack Stab`.

## Скачивание из Mixamo без рук
Mixamo открыт во встроенном браузере, пользователь залогинен (проверь `localStorage.access_token`). JS на странице, заголовки `Authorization: Bearer <token>`, `X-Api-Key: mixamo2`:
1. `GET /api/v1/characters/primary` → id персонажа.
2. `GET /api/v1/products?page=1&limit=10&type=Motion&query=<название>` → id клипа.
3. `GET /api/v1/products/<id>?similar=0&character_id=<cid>` → `details.gms_hash`.
4. `POST /api/v1/animations/export` с `{character_id, gms_hash:[{model-id, mirror:false, trim, overdrive:0, params: значения params через запятую, arm-space, inplace}], preferences:{format:"fbx7_2019", skin:"false", fps:"30", reducekf:"0"}, product_name, type:"Motion"}`.
5. Опрос `GET /api/v1/characters/<cid>/monitor` до `completed`; **проверь, что `job_result` — нужный клип** (монитор отдаёт прошлый).
6. Ссылка живёт 5 минут — сразу `curl -o` в `Models/Inbox/anims/mixamo-<имя>/`. Скачивание — с согласия пользователя.

## Импорт клипа
- Humanoid, Create From This Model; в clipAnimations: Root Rotation, Y, XZ — **Bake Into Pose**, Based Upon Original. Ходьба и стойка — Loop.
- **Падение:** высоту тоже в позу (`lockRootHeightY = true`), иначе тело падает, но остаётся в воздухе (root motion выключен).
- Клип держит предмет не в той руке → **Mirror** в импорте.

## Animator Controller
- Параметры: float `WalkSpeed`, trigger `Attack`, bool `Dead`.
- Idle ⇄ Walk по `WalkSpeed` > / < 0.1; Any State → Attack (тег состояния **Attack**, без перехода в себя); Attack → Idle по exit time; Any State → Dead.

## Проверка
- Превью редактора (`AnimationMode.SampleAnimationClip`) **не учитывает Mirror** — позу смотреть в Play: `anim.Play(state,0,t); anim.Update(0)`.
- Момент удара (`hitMoment`) — время максимального вылета руки вперёд: перебрать t в Play, мерить `Dot(hand − root, root.forward)`.

## Ловушки

- Если клип дорабатывался в Blender, проверь момент попадания рабочей части оружия, остановку стоп, контакт с полом и щитом после импорта. Для коррекции используй [порядок Blender](../3d-blender-touchup/references/combat-motion.md). Гуманоидный ретаргетинг и сжатие могут изменить позу. Для дополнительных костей проверь наличие кривых после экспорта.
- Клипы UAL2 и Mixamo на одной модели требовали разного разворота модели.
- Принудительная фиксация стоп скриптом деформирует ноги — лучше другой клип.
