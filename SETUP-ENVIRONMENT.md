# Среда разработки: Blender, плагины, MCP, Python и Unity CLI

Эталонный проверенный стек для 3D-разработки на **Unity URP + Blender + Tripo AI** с участием ИИ-агентов (Claude Code, Codex, Antigravity, Cursor).

---

## 1. Blender и расширения

| Компонент | Рекомендуемая версия | Откуда брать | Как установить |
|---|---|---|---|
| **Blender** | **5.3.1** *(минимум **5.2 LTS**)* | https://www.blender.org/download/ или Steam | Скиллы `blender-* v2.1.1` и `character-animation` рассчитаны на API Blender 5.2+/5.3 (Action Slots / Channelbags, новый Principled BSDF). Версия 4.x несовместима с частью скриптов. |
| **MCP for Blender** | актуальный `main` | https://github.com/ahujasid/blender-mcp *(или плагин `blender-pipeline` в Antigravity)* | Сервер: `uvx blender-mcp` (или локальный venv, если антивирус на Windows блокирует `uvx`). Аддон: `Edit → Preferences → Add-ons → ▾ → Install from Disk` → `addon.py` (`blender_mcp.py`) → включить `Interface: Blender MCP`. В 3D-окне: `N → BlenderMCP → Connect` (порт `9876`). |
| **Tripo3D Blender Bridge** | **v1.1.0+** | https://www.tripo3d.ai/blog/tripo-dcc-bridge-for-blender и ЛК Tripo Studio → DCC Bridge | `Edit → Preferences → Add-ons → ▾ → Install from Disk` → включить `Tripo Bridge`. Прямая отправка Smart Mesh Quad + 4K PBR в Blender. |
| **Motion2MixamoRig** | **v0.1.8+** | https://github.com/MaxLiu22/Motion2MixamoRig | `Edit → Preferences → Get Extensions → ▾ → Install from Disk` (архив `.zip`). Перенос движений с видео на Mixamo-риг. |
| **QRemeshify** | **v1.1.0+** | https://github.com/ksami/QRemeshify | `Edit → Preferences → Get Extensions → ▾ → Install from Disk`. Авто-ретопология в чистые квады. |
| **RetopoFlow 4** *(опц.)* | **v4.1.6+** | https://docs.retopoflow.com / Blender Extensions | Ручная ретопология поверх хай-поли/Tripo. |

### Важное правило работы с Blender MCP
- Для живых сессий рекомендуется переменная среды `BLENDER_MCP_SAFE_MODE=1` (защищает от небезопасных вызовов, но запрещает `lambda`, `getattr`, `exec` и внешние библиотеки).
- Тяжёлые скрипты, математику контактов (`SciPy`/`BVHTree`), массовый рендер и FBX-экспорт запускайте **отдельным фоновым процессом** на сохранённой копии (`save_as_mainfile(copy=True)`):
  ```powershell
  & "<путь_к_blender.exe>" -b --factory-startup --python-exit-code 1 -P script.py
  ```

---

## 2. Python, `uv` и Git LFS

- **Git + Git LFS:** https://git-scm.com/download/win (`git lfs install` обязателен для `.fbx`, `.blend`, `.png`, `.jpg`).
- **Python 3.13+:** https://www.python.org/downloads/ (отметить `Add python.exe to PATH`).
- **`uv` (запуск MCP-серверов):** `winget install --id=astral-sh.uv -e`.
- **Библиотеки Python** (для QA-скриптов и анализа видео):
  ```powershell
  python -m pip install -U numpy scipy pillow opencv-python
  ```
- Внутри Blender 5.3 уже встроен `Python 3.13` + `numpy`. Если скриптам контактов (`character-animation`) нужен `scipy` прямо внутри Blender:
  ```powershell
  & "<папка_Blender>\5.3\python\bin\python.exe" -m pip install scipy pillow
  ```

---

## 3. Unity 6 URP, Unity CLI и MCP

| Компонент | Версия | Установка / назначение |
|---|---|---|
| **Unity 6** | **6000.6+** (URP `17.6+`) | Unity Hub → Unity 6 URP. |
| **Unity CLI** | **1.3.0+** | Официальный CLI Unity (`unity --version`). Управляет открытым редактором без перезапусков. |
| **`com.unity.pipeline`** | **0.9.1-exp.1+** | Установка в проект: `unity pipeline install --project-path <путь>`. Даёт агенту `unity --json cmd script eval_file`, Play Mode, NavMesh-проверки и скриншоты. |
| **Официальные скиллы Unity (`using-unity`)** | 33 скилла Unity 6 | Плагин `unity` в маркетплейсе агента (если поддерживается). |
| **Tripo3D Unity Bridge** *(опц.)* | из Tripo Studio → DCC Bridge | Прямой импорт из Tripo Studio в Unity. |

---

## 4. Внешние публичные паки скиллов (дополнение к этому репозиторию)

1. **`EL4CTEO/blender-skills`** (v2.1.1+, MIT): https://github.com/EL4CTEO/blender-skills.git
   Рекомендуемые 16 модулей из `skills/`:
   `blender-core`, `blender-scene-setup`, `blender-asset-qa`, `blender-retopology-uv`, `blender-pbr-materials`, `blender-texture-baking`, `blender-character-rigging`, `blender-facial-shapekeys`, `blender-clothing`, `blender-animation`, `blender-game-optimization`, `blender-export-pipelines`, `blender-environment-kits`, `blender-lighting-lookdev`, `blender-camera-framing`, `blender-weather-fx`.

2. **`gamedev-skills/awesome-gamedev-agent-skills`**: https://github.com/gamedev-skills/awesome-gamedev-agent-skills.git
   Выбирать точечно под Unity (не тащить Godot/Roblox/Unreal/Phaser):
   - Дисциплины: `game-visuals`, `shader-programming`, `level-design`, `camera-systems`, `game-feel`, `game-ai`, `ai-behavior-trees-utility-ai`, `dialogue-systems`, `save-systems`, `game-ui-ux`, `audio-design`, `performance-optimization`.
   - Жанр: `rpg` и/или `tower-defense` (со скриптом баланса волн `td_curve_check.py`).
   - Unity: `unity-csharp-scripting`, `unity-scriptableobjects`, `unity-animation`, `unity-navmesh`, `unity-physics`, `unity-input-system`, `unity-build-pipeline`.

---

## 5. Аудит противоречий и иерархия приоритетов

При установке в конкретный проект ИИ-агент должен проверить и зафиксировать в `AGENTS.md` / `CLAUDE.md` следующие правила разрешения конфликтов:

1. **Стиль и арт-направление проекта всегда главнее.** В части скиллов (`koe-*`, `art-concept-prompts`) примеры написаны под мультяшный стиль; для реалистичного или тёмного фэнтези (например, в духе Disciples) палитру, освещение, камеру и текстуры брать из стиля своего проекта, а из скиллов — только технические формулы, шейдерные приёмы и QA-проверки.
2. **Хардкодные пути и имена сцен не запускать вслепую.** В скиллах окружения (`unity-*`, `koe-battlefield`) и персонажей (`character-animation`, `koe-tripo-skin`) встречаются пути исходного проекта (`TdPrototype`, `Evil_Studio.blend`). Использовать их как референс и шаблон, адаптируя пути, слои и материалы под свой проект и всегда делая бэкап сцены перед запуском генераторов.
3. **Не смешивать два MCP-сервера на один редактор:**
   - В Unity — один активный канал: официальный Unity CLI (`com.unity.pipeline`) **или** сторонний MCP (не держать два конкурирующих моста одновременно).
   - В Blender — к порту `9876` подключается один MCP-сервер (`ahujasid/blender-mcp` или `blender-pipeline`).
4. **Иерархия перекрывающихся скиллов:**
   - **3D-персонажи, кожа Tripo, риг, хват оружия, экспорт анимаций в Unity:** `character-animation` + `tripo-mixamo-character-craft` + `blender-weapon-grip-and-fingers` + `koe-tripo-skin` (главный боевой пайплайн), `video-to-3d-animation` (перенос с видео), `blender-animation` + `blender-export-pipelines` (базовый API Blender 5.3 и `check_export.py`).
   - **API Unity 6:** если установлен официальный плагин `using-unity`, он имеет приоритет над общими `skills/unity/*` из сторонних сборок.
   - **Лес (`unity-forest-canopies`):** использовать современный раздел про деревья из Tripo и трипланарный шейдер, архивный раздел про круглые кроны пропускать.
5. **Сохранение существующих правил пользователя:** перед записью любых правил проверить уже существующие `AGENTS.md` / `CLAUDE.md` / `.agents/skills/` / `.claude/skills/` и не затирать авторские настройки без подтверждения.
