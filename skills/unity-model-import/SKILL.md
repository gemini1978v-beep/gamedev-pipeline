---
name: unity-model-import
description: Импорт FBX-модели (из Tripo и т.п.) в Unity — папки, текстуры, материал URP, Humanoid-аватар для персонажа, рост, разворот, корневой объект. Используй для новых персонажей, оружия и предметов.
---

# Импорт модели в Unity

## Папки и материал
- Персонаж: `Assets/Models/Mobs/<Имя>/mob-<имя>.fbx`; предмет: `Assets/Models/Props/<Имя>/prop-<имя>.fbx`.
- Текстуры из `.fbm` переименовать: `<имя>_basecolor.jpg`, `<имя>_normal.jpg` (тип NormalMap).
- Материал URP/Lit `<имя>_mat.mat` (BaseMap, BumpMap, Smoothness ~0.2); в FBX `materialImportMode = None`, материал назначить рендерерам.

## Персонаж
- `animationType = Human`, `avatarSetup = CreateFromThisModel`. Проверка: `avatar.isValid && avatar.isHuman`.
- Иерархия: пустой **корень** (на нём логика, коллайдер, скрипты боя) → модель ребёнком (на ней Animator, `applyRootMotion = false`).
- **Рост:** масштаб корня по эталону (например, враг — макушка на уровне плеча героя: `scale = плечоГероя / верхМодели`).
- **Разворот:** после подключения клипов в Play проверь `Dot(RightUpperLeg − LeftUpperLeg, root.right) > 0`. Если меньше — модель стоит задом: повернуть ребёнка-модель на 180°. Разные библиотеки клипов могут требовать разного — проверять на подключённых.

## Ловушки
- Модель Tripo бывает ~1 м ростом — сверь с героем до работы с анимацией.
