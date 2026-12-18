# Универсальный промпт для установки всех скиллов и настройки среды

Скопируй текст ниже целиком и отправь своему ИИ-агенту (Claude Code, Codex, Antigravity или Cursor) в корне своего проекта. При необходимости в первой строке укажи название, жанр и визуальный стиль своего проекта.

---

```text
Настрой в моём проекте Unity + Blender полный рабочий стек: проверь и обнови версии инструментов/плагинов, установи все авторские и открытые ИИ-скиллы для 3D-персонажей (Tripo → Blender → риг/анимация → Unity), окружения Unity URP и геймплея, и проведи аудит противоречий с моим проектом и моим текущим ИИ.

Мой проект: [укажи название, жанр и стиль, например: Disciples — тёмное/жёсткое фэнтези, Unity URP + Blender].

Действуй осторожно: мой существующий код, сцены, ассеты, настройки Blender/Unity и текущие правила ИИ не удаляй и не перезаписывай без подтверждения.

### Шаг 1. Проинспектируй текущую среду (только чтение)
1. Проверь корень проекта, `git status` (если есть Git), версию Unity (`ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`), наличие Unity CLI (`unity --version`) и пакета `com.unity.pipeline`.
2. Проверь установленный Blender (`blender --version`) и его аддоны/расширения (`%APPDATA%\Blender Foundation\Blender\<ver>\`).
3. Проверь Python (`python --version`), `uv`, Git LFS и пакеты `numpy`, `scipy`, `PIL`, `cv2`.
4. Определи мой формат ИИ-агента (`.agents/skills/` + `AGENTS.md`, `.claude/skills/` + `CLAUDE.md`, `.cursor/rules/`) и проверь все уже установленные скиллы, плагины и MCP-серверы.

### Шаг 2. Сверь среду с эталоном из публичного репозитория `gamedev-pipeline`
Клонируй во временную папку публичный репозиторий:
`git clone --depth 1 https://github.com/gemini1978v-beep/gamedev-pipeline.git tmp_gdp`

Прочитай `tmp_gdp/SETUP-ENVIRONMENT.md` и сверь мою машину со всеми версиями и плагинами:
- **Blender 5.3.1** (минимум 5.2 LTS — нужно для API Blender 5.x: Action Slots / Channelbags)
- **Blender MCP** (`https://github.com/ahujasid/blender-mcp` или плагин `blender-pipeline`, `BLENDER_MCP_SAFE_MODE=1`)
- **Tripo3D Blender Bridge** (`https://www.tripo3d.ai/blog/tripo-dcc-bridge-for-blender`)
- **Motion2MixamoRig** (`https://github.com/MaxLiu22/Motion2MixamoRig`)
- **QRemeshify** (`https://github.com/ksami/QRemeshify`) и опционально **RetopoFlow 4** (`https://docs.retopoflow.com`)
- **Python 3.13+** + `uv` + `numpy`, `scipy`, `pillow`, `opencv-python`
- **Unity CLI 1.3.0+** + пакет `com.unity.pipeline` + официальный плагин `using-unity` (если доступен)

Если чего-то не хватает или версия устарела (например, Blender 4.x вместо 5.3.1, не стоят нужные Python-пакеты или MCP) — предложи точный список, что доставить/обновить. То, что безопасно ставится командами (`pip`, `unity pipeline install`) — спроси подтверждение и доставь; для программ/аддонов дай точные ссылки и шаги.

### Шаг 3. Установи все скиллы в `.agents/skills/` проекта
1. **Все 24 авторских скилла из `tmp_gdp/skills/`** (копируй целиком со всеми `scripts/` и `references/`):
   - Общий пайплайн (10): `pipeline`, `art-concept-prompts`, `3d-tripo-model`, `3d-blender-touchup`, `unity-model-import`, `unity-animation-clips`, `unity-weapon-in-hand`, `unity-camera-control`, `unity-melee-combat`, `unity-workflow`.
   - 3D-персонажи, кожа Tripo, риг, хват оружия и анимации (6): `character-animation`, `tripo-mixamo-character-craft`, `blender-weapon-grip-and-fingers`, `video-to-3d-animation`, `koe-tripo-skin`, `blender-game-animation`.
   - Окружение Unity URP (8): `unity-meadow-understory`, `unity-forest-canopies`, `unity-river-banks`, `unity-stone-road` (с `references/branches.md`), `unity-short-grass`, `unity-wildflowers`, `unity-roadside-props`, `koe-battlefield`.

2. **16 базовых скиллов Blender 5.x (v2.1.1+)** из `https://github.com/EL4CTEO/blender-skills.git` (через `git clone --depth 1 --filter=blob:none --sparse`):
   `blender-core`, `blender-scene-setup`, `blender-asset-qa`, `blender-retopology-uv`, `blender-pbr-materials`, `blender-texture-baking`, `blender-character-rigging`, `blender-facial-shapekeys`, `blender-clothing`, `blender-animation`, `blender-game-optimization`, `blender-export-pipelines`, `blender-environment-kits`, `blender-lighting-lookdev`, `blender-camera-framing`, `blender-weather-fx`.

3. **20 скиллов под Unity / геймплей / визуал** из `https://github.com/gamedev-skills/awesome-gamedev-agent-skills.git` (через `--sparse`, НЕ ставить Godot/Unreal/Roblox/Phaser/Three.js):
   - `skills/disciplines/`: `game-visuals`, `shader-programming`, `level-design`, `camera-systems`, `game-feel`, `game-ai`, `ai-behavior-trees-utility-ai`, `dialogue-systems`, `save-systems`, `game-ui-ux`, `audio-design`, `performance-optimization`.
   - `skills/genres/`: `rpg` (и при необходимости `tower-defense`).
   - `skills/unity/`: `unity-csharp-scripting`, `unity-scriptableobjects`, `unity-animation`, `unity-navmesh`, `unity-physics`, `unity-input-system`, `unity-build-pipeline`.

Удали все временные папки клонов после копирования.

### Шаг 4. Проведи аудит противоречий и зафиксируй приоритеты
Сверься с разделом 5 в `SETUP-ENVIRONMENT.md` и проверь реальные конфликты в моём проекте:
1. **Стиль:** мой проект имеет свой визуальный стиль (жёсткое/тёмное фэнтези и своя камера) — зафиксируй, что мультяшные примеры из `koe-*` и `art-concept-prompts` не переопределяют стиль моего проекта; из них берутся только технические рецепты, шейдерные приёмы и QA.
2. **Пути и сцены:** скрипты из `koe-*` и `unity-*` содержат пути исходного проекта (`TdPrototype`, `Evil_Studio.blend`) — запрети запускать их вслепую, использовать только как шаблон с адаптацией под сцены моего проекта и обязательным бэкапом.
3. **Версии и MCP:** проверь совместимость моей версии Blender (≥5.2), отсутствие двух конкурирующих MCP-серверов одновременно (Unity: `com.unity.pipeline` vs Coplay; Blender: один клиент на порт `9876`), и правило `BLENDER_MCP_SAFE_MODE=1` vs фоновый `blender -b --factory-startup -P`.
4. **Перекрытие скиллов:** пропиши чёткую иерархию (`character-animation` + `tripo-mixamo-character-craft` + `blender-weapon-grip-and-fingers` + `koe-tripo-skin` как главный пайплайн 3D-персонажей; официальный `using-unity` старше общих Unity-скиллов; в `unity-forest-canopies` использовать раздел Tripo, а не архивные круглые кроны).
5. **Мои текущие правила и скиллы:** если у меня уже были свои скиллы/правила — не затирай их, выведи таблицу противоречий «Что конфликтует → Как разрешено».

### Шаг 5. Подключи под мой ИИ, проверь и отчитайся
1. Подключи `.agents/skills/` под формат моего агента (для Claude Code — симлинк/junction или локальная копия в `.claude/skills/`, локальные симлинки внеси в `.git/info/exclude`).
2. Обнови/создай `AGENTS.md` (и/или `CLAUDE.md`) с индексом всех скиллов и таблицей приоритетов под мой проект.
3. Проверь запуск `python .agents/skills/blender-core/scripts/run_in_blender.py --help` и проверь `git status`.
4. Выведи чёткий отчёт:
   - Версии установленных программ/аддонов (что ок, что нужно обновить/доставить + точные ссылки).
   - Таблица найденных противоречий и как они разрешены.
   - Итоговое количество и список всех подключённых скиллов по группам.
```
