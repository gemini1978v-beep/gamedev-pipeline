# Боковые дороги и шахты

Состояние сцены в Docs/25-StoneRoad.md. Сверь Art/Refs/SideRoads/after0.jpg и Art/Refs/MapMines/mine4.jpg, mine5.jpg. В Unity корень D:/_UNITY/Evil/Evil. Все команды ниже выполняй по одной из него. Перед изменениями проверь сцену и сделай резервную копию с ресурсами. В готовой сцене выполняй только контроль.

## Восстановление в Edit Mode

1. Убедись, что уже есть Level/Ground с MeshCollider, мост, Worn Pavers, Forest, Short Grass, Ground Cover, Wildflowers, Roadside Details/FallenTrunk. Основная дорога и её Sandstone.mat остаются. При отсутствии слоёв сначала восстанови их по основному навыку.
2. Изменения ресурсов пишутся сразу. Проверь, что исходные Tools/StoneRoad и Assets/Prototypes/TdPrototype/StoneRoad на месте, включая TrailDust.shader. Команды возвращают JSON. Проверяй оба поля success и результат.

```powershell
unity --json cmd script eval_file --file (Resolve-Path Tools/StoneRoad/Branches.cs).Path
unity --json cmd script eval_file --file (Resolve-Path Tools/StoneRoad/Verge.cs).Path
unity --json cmd script eval_file --file (Resolve-Path Tools/StoneRoad/PlaceMines.cs).Path
```

3. Branches создаёт Level/Side Trails. Две оси XZ от (7,20) до (-24,35) и от (24,21) до (37,4). Скругляй линию по длине пути, строй поперечники, чередуй ряды, сужай край и уменьшай видимость последних плит. Вторая часть сетки даёт грунтовую полосу с прозрачными краями на 6 мм выше основания. Два материала, без коллайдера. Эталон 60,79 м суммарно, 264 камня, 159 пучков, 15 906 треугольников. При первом проходе переносятся четыре дерева вместе с BodyBlock, повторно moved=0 нормально. При изменении карты заново подбери просветы. Не отключай коллизии.
4. Verge отодвигает бревно и группы растений, сохраняет копии сеток в StoneRoad/Verge. Не разрывай грани, учитывай диапазоны индексов связанных треугольников. При первой сборке изменено 112 групп в 20 сетках. Повторный запуск пропускает копии. При переносе трассы сначала восстанови исходные слои. Согласуй массивы точек в Branches, Verge и CheckBranches.
5. PlaceMines использует Assets/Prefabs/Env. Слева res-mine-2 и res-mine-3, справа res-stone-quarry и res-mine-1. Поверни входы к подходам с учётом смещения от центра модели. Оставь действующие res-gold-mine и MineSpawner без изменений. Коллайдеры привязаны к префабам. Если меняешь точки входов, обнови также CheckMines. Дополнительных спавнеров нет.
6. Осмотри обе развилки, конец дороги, входы и стыки с грунтом. Проверь, что в консоли нет ошибок. Сохрани проверенную сцену. Если нужны 16 объектов, восстанови [окружение](../../koe-battlefield/SKILL.md) и повтори проверку.

## Проверка в Play Mode

TdNavigation строит доступные области при OnEnable. После изменения препятствий войди в Play Mode заново. Не прерывай пользовательскую игру для простого осмотра.

```powershell
unity --json cmd script eval_file --file (Resolve-Path .agents/skills/unity-stone-road/scripts/check.cs).Path
unity --json cmd script eval_file --file (Resolve-Path Tools/StoneRoad/CheckBranches.cs).Path
unity --json cmd script eval_file --file (Resolve-Path Tools/StoneRoad/CheckMines.cs).Path
```

Ожидай три PathComplete через мост, две полные ветки без FAIL и пять PathComplete от (-12,0,-14) к точкам перед входами. Расстояние в конце подхода около 0,03 м на исходной сцене. В пересечениях шахты допустимы Ground и она сама. Если PathPartial, найди первый проблемный отрезок, осмотри BodyBlock и повёрнутые BoxCollider. Меняй размещение, сохраняя препятствия. Успешное построение пути само по себе не проверяет клики или бой.
