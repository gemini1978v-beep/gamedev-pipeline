---
name: unity-meadow-understory
description: Покраска поляны (Meadow.shader), двусторонняя листва авторских дубов (HandmadeOak) и запекание подлеска (папоротники, прибрежные пучки, широколистные) в Unity URP для Kind of Evil. Используй после полной пересборки TdPrototype или штатной перегенерации травы.
---

# Окружение Unity · Поляны, дубы и подлесок

Закрепляет утверждённый базовый слой поляны и подлеска (коммит `8dd0889`, заметка [Docs/23-Meadow.md](../../../Docs/23-Meadow.md), сравнения `Art/Refs/Meadow-Dec18/Meadow.html`). Вместе с [кронами](../unity-forest-canopies/SKILL.md), [дорогой](../unity-stone-road/SKILL.md), [декором обочин](../unity-roadside-props/SKILL.md), [низкой травой](../unity-short-grass/SKILL.md), [цветами](../unity-wildflowers/SKILL.md) и [рекой](../unity-river-banks/SKILL.md) закрывает все 7 слоёв окружения `TdPrototype`.

## Диагностика без правок

Из корня Unity (`D:/_UNITY/Evil/Evil`) проверь состояние сцены и базового слоя:

```powershell
$m = (Resolve-Path '.agents/skills/unity-meadow-understory/scripts').Path
unity --json cmd scene list_open
unity --json cmd script eval_file --file "$m/check.cs"
```

Эталон `data.result.result`: `issues=[]`, `meadowShader="Kind of Evil/Meadow"`, `oakShader="Kind of Evil/Painted Canopy"`, `coverTris=121087`, `coverColliders=0`.

## Восстановление после пересборки TdPrototype

1. Проверь наличие `Assets/Prototypes/TdPrototype/ForestPaint/Meadow.shader`, `PaintedCanopy.shader`, `BirchBrush.png`, `OakBrush.png`, материалов `Generated/ground-baked_mat.mat` и `HandmadeOak/Oak-Handmade-Leaves.mat`, а также `Tools/Meadow/ApplyMaterials.cs.txt` и `Tools/Meadow/BakeCover.cs.txt`.
2. Сохрани резервные копии сцены и `Generated/ground-cover.asset` вне `Assets/`.
3. В Edit Mode выполни по очереди (скрипты работают через `eval_file` вне `Assets/`):

```powershell
unity --json cmd script eval_file --file (Resolve-Path 'Tools/Meadow/ApplyMaterials.cs.txt').Path
unity --json cmd script eval_file --file (Resolve-Path 'Tools/Meadow/BakeCover.cs.txt').Path
unity --json cmd script eval_file --file "$m/check.cs"
```

- `ApplyMaterials.cs.txt` назначает `Kind of Evil/Meadow` на `ground-baked_mat.mat` и `Kind of Evil/Painted Canopy` (`HANDMADE_CROWN`, `_ALPHATEST_ON`, `enableInstancing=true`, `renderQueue=2450`) на 12 авторских дубов `Oak-Handmade-Leaves.mat`.
- `BakeCover.cs.txt` сохраняет исходные вершины `ground-cover.asset` и перезаписывает свою добавку от первой вершины с `UV.x = 0` (322 папоротника, 55 пучков у воды, 122 группы цветов и широколистных растений, 107 участков, `121 087` треугольников, `0` коллайдеров). Безопасен для повторного запуска.

## Полный порядок пересборки всех 7 слоёв окружения

После запуска `Kind of Evil → Build TD Prototype` восстанавливай слои строго в этой последовательности (каждый следующий учитывает предыдущие):
1. **Поляна и подлесок** (`unity-meadow-understory`)
2. **Кроны берёз и дубов** (`unity-forest-canopies`)
3. **Старая каменная дорога** (`unity-stone-road`)
4. **Декор обочин** (`unity-roadside-props`)
5. **Низкая трава** (`unity-short-grass`)
6. **Полевые цветы и кустики** (`unity-wildflowers`)
7. **Река и берега** (`unity-river-banks`, запускается последней)
8. Проверка 3 маршрутов в Play Mode (`unity-stone-road/scripts/check.cs` → три `PathComplete`) и сохранение сцены.
