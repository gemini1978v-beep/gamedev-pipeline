# Боевой персонаж: от модели Tripo до боя в Unity

Проверено 12.11.2026 на фермере с вилами и мечнике. Повторять по шагам; отступать — только если шаг не сработал.

## Что Виталий хочет видеть (требования, не обсуждать заново)
- Оружие **в кулаке**, пальцы сжаты; при ходьбе оружие сбоку, не проходит сквозь тело. Руки разведены — не режут живот.
- Ходьба как у мечника. Удар — выпад/удар **вперёд**, оружие смотрит по линии удара.
- Враг ниже героя: макушка на уровне **плеча** героя (не карлик).
- Полоска здоровья над головой у всех (герой — зелёная, враг — красная). Селянин падает с **3 ударов**.
- Нокаут вместо смерти (убийств нет): падает тем же клипом, что и все; тело и оружие **не проваливаются в пол**, тело **не висит в воздухе** и **не дрожит**. Оружие выпадает из рук и ложится на землю по физике.
- Тела не проходят друг сквозь друга. ЛКМ по земле — идти, ЛКМ по врагу — подойти и бить, пока не упадёт.
- Камера Dota: перспектива (не ортография!), наклон 55°, поворот 45°, герой в центре, колесо — зум.

## 1. Модель (Tripo Studio, по подписке; API платный — не используем)
- Rig → экспорт **FBX**, пресет **Mixamo** (кости `mixamorig:`), Exportar Esqueleto — вкл, Número de Animações — 0. Оружие — отдельной моделью FBX без скелета.
- Положить в `Models/Inbox/mob-<имя>/`, `Models/Inbox/prop-<оружие>/`.

## 2. Импорт в Unity
- Копия в `Assets/Models/Mobs/<Имя>/mob-<имя>.fbx`, текстура `<имя>_basecolor.jpg`, материал URP/Lit `<имя>_mat.mat` (материалы из FBX не импортировать). Оружие — `Assets/Models/Props/<Оружие>/`, normal map как NormalMap.
- Импорт: Humanoid, Create From This Model. Проверить `avatar.isValid && isHuman`.
- Корень персонажа — пустой объект; модель ребёнком. Масштаб корня — по росту (см. требования).
- **Проверка направления:** после подключения клипов в Play правая нога должна быть справа от корня (`Dot(RightUpperLeg − LeftUpperLeg, root.right) > 0`). Если нет — повернуть модель на 180°. Клипы UAL2 и Mixamo могут требовать разного — проверять на тех, что подключены.

## 3. Клипы (Mixamo — лучшее качество)
- Скачивание без рук: Mixamo открыт во встроенном браузере, Виталий залогинен. Через JS на странице (`localStorage.access_token`, заголовки `Authorization: Bearer …`, `X-Api-Key: mixamo2`): `GET /api/v1/characters/primary` → `GET /api/v1/products?query=…&type=Motion` → `GET /api/v1/products/<id>?character_id=…` (gms_hash) → `POST /api/v1/animations/export` (format fbx7_2019, skin false, fps 30, inplace для ходьбы) → опрос `GET /api/v1/characters/<cid>/monitor` до `completed` и **проверить, что job_result — это нужный клип** (монитор отдаёт прошлый результат). Ссылка живёт 5 мин — сразу `curl` в `Models/Inbox/anims/mixamo-<имя>/`.
- Импорт клипа: Humanoid, Root Rotation/Y/XZ — Bake Into Pose, Based Upon Original (у падения тоже Y в позу — иначе тело зависает в воздухе). Ходьба/стойка — loop.
- Набор: стойка `Sword And Shield Idle`, ходьба `Quaternius Walk.anim` (как у героя), удар — подобрать (фермер: `Standing Torch Melee Attack Stab` — выпад), нокаут `Falling Back Death` (общий для всех).
- Клипы «с факелом» держат предмет в **левой** руке → включить **Mirror** в импорте. Превью редактора (AnimationMode) зеркало не учитывает — позу проверять только в Play через `anim.Play(state,0,t); anim.Update(0)`.
- Controller: Idle ⇄ Walk по `WalkSpeed` (0.1), Any→Attack по trigger `Attack` (тег состояния **Attack**), Attack→Idle по exit time, Any→Dead по bool `Dead`.

## 4. Оружие в кулаке (скрипты на объекте с Animator)
- `HandGrip` — сжимает пальцы правой руки.
- `WeaponGrip.weapon` = держатель-пустышка (ребёнок корня, не кости). Внутри — модель оружия: ось оружия (к острию/зубьям) = +Y держателя, точка хвата в начале координат (вилы — 0,42 длины от конца черенка).
- `ArmSpread` — разводит руки (`rightSpread` ~20°), `rightWristTwist` (фермер −70°) — оружие при ходьбе сбоку зубьями вверх; `attackAim = 1` — в ударе кисть доворачивается, оружие смотрит вперёд. На тегe Attack разведение и поворот кисти выключаются.

## 5. Бой (скрипты на корне)
- `Health` (team 0 — свои, 1 — враги; max), `HealthBar`, `BodyBlock` (радиус ~0,45), `DropOnKnockout` (враг — `removeAfter` 3 с; герою щит в `extra`, не убирать), `KnockoutGround` (подъём тела над полом: только растёт и плавно; BakeMesh(useScale) + TRS без масштаба — иначе висит в воздухе), CapsuleCollider для клика.
- Враг: `EnemyMelee` — `hitMoment` = время максимального вылета руки в ударе (искать в Play), `attackDelay` = длина клипа + 0,4, `corpseTime` 3.
- Герой: `HeroClickMove` + `SwordAttack` (`damage` 20, `reach` 1,6, `TryAttack()`); в Dead добавить состояние нокаута в его controller.

## 6. Проверка (до слов «готово»)
- Крупный план в Play (Scene view `LookAt` на персонажа, size ~1), спереди и сбоку: ходьба, пик удара, конец падения. Общий план не годится.
- В Unity eval: без `using`, полные имена типов; `??` с компонентами не использовать (Unity fake null) — `TryGetComponent`. После recompile/Play ждать перезагрузку домена (`unity --json cmd scene list_open` в цикле).
- После шага — коммит в Unity-репозитории (без ProjectSettings), строка в `Docs/12`.

## Где лежит пример
Сцена `Assets/Prototypes/SwordsmanWalkLab/SwordsmanWalkLab.unity`: `Swordsman` (герой) и `Farmer` (враг). Скрипты — `Assets/Scripts/Gameplay/` и `Assets/Scripts/Showcase/` (прототип; позже разнести по папкам).
