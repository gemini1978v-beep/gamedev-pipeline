# gamedev-pipeline

Навыки (skills) для ИИ-ассистентов (Claude Code, Codex), по которым они проводят инди-игру через весь пайплайн: **концепт-арт → 3D в Tripo → Unity**. Каждое правило здесь проверено на живом проекте. Ошибки, на которые мы уже потратили время, записаны в разделах «Ловушки».

## Состав

| Навык | Этап |
|---|---|
| `pipeline` | карта: какие навыки вызывать по порядку для новой задачи |
| `art-concept-prompts` | промпты концептов и turnaround под 3D, проверка картинок |
| `3d-tripo-model` | модель в Tripo, ретопология, риг Mixamo, экспорт |
| `3d-blender-touchup` | доводка в Blender (только по просьбе) |
| `unity-workflow` | работа с редактором Unity через ИИ, проверка крупным планом, git |
| `unity-model-import` | FBX → Humanoid, материал, рост, разворот |
| `unity-animation-clips` | клипы Mixamo: скачивание, импорт, зеркало, Animator |
| `unity-weapon-in-hand` | оружие в кулаке + скрипты |
| `unity-melee-combat` | здоровье, удар, нокаут, тела + скрипты |
| `unity-camera-control` | камера и управление как в Dota + скрипты |

## Установка (Claude Code)

```
/plugin marketplace add gemini1978v-beep/gamedev-pipeline
/plugin install gamedev-pipeline@gamedev-pipeline
```

Или в `.claude/settings.json` проекта:

```json
{
  "extraKnownMarketplaces": {
    "gamedev-pipeline": { "source": { "source": "github", "repo": "gemini1978v-beep/gamedev-pipeline" } }
  },
  "enabledPlugins": { "gamedev-pipeline@gamedev-pipeline": true }
}
```

Codex и другие ассистенты могут читать `skills/<навык>/SKILL.md` напрямую.

## Как навыки улучшаются

1. Работаем по навыку.
2. Если что-то не сработало, дописываем одну строку в «Ловушки» этого навыка (или исправляем шаг).
3. Делаем коммит в этот репозиторий.

Здесь хранятся только общие знания. Стиль, числа и вкусы конкретной игры живут в её репозитории (`.claude/skills/` проекта).

## Лицензия

MIT
