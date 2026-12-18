# Мечник v3

08.11.2026. Виталий принял вариант C с исходным рубящим ударом Mixamo сверху вниз. На этом варианте продолжать работу.

- **Сцена Unity** — `Assets/Prototypes/SwordsmanWalkLab/SwordsmanWalkLab.unity` в `D:/_UNITY/Evil/Evil`. В сцене один герой `Swordsman C` на тестовой площадке с перспективной камерой Dota (CameraFollow; с 12.11 — не ортография). Во вкладке Game в Play Mode ЛКМ по земле задаёт точку движения, ПКМ или пробел запускают удар.
- **Клипы** — ходьба `Quaternius Walk.anim`, зацикленная стойка `Sword And Shield Idle` из `Mixamo Sword And Shield Idle.fbx`, удар `Sword And Shield Downward Slash` из `Mixamo Downward Slash.fbx`, длительность около 1,5 с. Контроллер `Quaternius Walk and Mixamo Slash.controller` начинает со стойки. `HeroClickMove` передаёт `WalkSpeed`, а Animator по этому параметру переключается между Idle и Walk. Удар доступен из обоих состояний. Ассеты лежат рядом со сценой.
- **Импорт принятого удара** — Humanoid, зацикливание выключено, Root Transform Rotation и Position Y/XZ запечены в позу, Based Upon Original. Apply Root Motion на C выключен. Внутри позы сохраняются исходные шаги и поворот корпуса.
- **Подстройка ходьбы C** — `CoatSpring.armSpread = 20`, `armForward = 12`. На состоянии с тегом `Attack` эта поправка плавно отключается. `HandGrip` сжимает пальцы, `WeaponGrip` держит меч в руке.
- **Отклонённый подход** — скрипт принудительно выравнивал корпус и кисть и фиксировал обе стопы. Это деформировало ноги при движении таза. Скрипт снят со сцены и убран из проекта. Предыдущий клип `Mixamo Stable Sword Outward Slash.fbx` хранится рядом для сравнения.
- **Проверено** — исходный Downward Slash на риге мечника Виталий оценил положительно. В Play Mode технически проверены ходьба до заданной точки, переход в Mixamo Idle при остановке и возврат в Idle после удара с места. Сцена находится в Unity-репозитории, отдельно от папки с документацией и старых ZIP-экспортов.
