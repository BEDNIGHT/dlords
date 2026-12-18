# dlords

2D top-down action RPG — **максимально точная 2D-реконструкция Dungeon Lords (2005)** на Unity.

## Цель и эталон

Не «ремейк в духе», а воспроизведение механик оригинала: базовые и
производные характеристики, ADV-очки, дерево навыков, профессии через
гильдии, требования и штрафы экипировки, прочность, четыре школы магии,
взлом замков, fast travel, кооператив.

Эталон механик — ТЗ **[`docs/Dungeon Lords.docx`](docs/Dungeon%20Lords.docx)**;
правила работы с источниками — [docs/README.md](docs/README.md).

Текущее состояние кода (что уже есть в версиях ниже): персонаж исследует
мир, сражается, собирает лут и общается с NPC; персонаж — система:
раса, пол, «предрасположенности» (affinity), дающие бонусы к статам и
открывающие дальнейшее развитие, инвентарь, экипировка и золото.

## Реализованные системы

- **Персонажи** — `Character` (имя, здоровье, статы, инвентарь, экипировка);
  игрок — `PlayerCharacter` (раса `PlayerRace`, пол `Gender`, набор affinites).
- **Развитие персонажа** — `CharacterAffinity`: ScriptableObject «предрасположенности»
  с бонусами (сила / ловкость / выносливость) и цепочкой разблокировок.
- **Бой** — ближняя атака с направлением и проверкой препятствий; `Combat` +
  `PlayerCombatController` + `TargetDetector`; `EnemyAI` (дистанция атаки,
  кулдауны, поиск цели).
- **Лут** — `LootTable` / `LootEntry` (ScriptableObjects), `LootSpawner`,
  предметы в мире (`WorldItem` + префаб), спавнер `WorldItemSpawner`.
- **Инвентарь и экипировка** — инвентарь на персонажа (не глобальный), золото,
  много-слотовая экипировка (оружие, вторая рука, шлем, нагрудник, ...),
  типы предметов: оружие / броня / расходники / квестовые / разное,
  `InventoryFilter`, действия предметов (`ItemAction`).
- **Диалоги** — древовидные: узлы (`DialogueNode`), выбор (`DialogueChoice`),
  условия (`DialogueCondition`) и действия (`DialogueAction`),
  UI выбора и очередь сообщений (`DialogueMessageUI`).
- **Интеракция** — единая система `IInteractable` / `Interactable`:
  игрок взаимодействует с ближайшей целью (сундук, предмет, NPC)
  одним действием (`PlayerInteractor`).
- **Ввод** — новое Input System, маппинг в `Input/GameInput.inputactions`
  (обёртка `GameInput`).

## Техника

- Unity **6.4.11f1**, URP 2D, C#.
- Внешних зависимостей нет — все пакеты из реестра Unity
  (версии зафиксированы в `Packages/packages-lock.json`).
- Сцены: `Village` (основная), `SampleScene` (тестовая).

## Документация (docs/)

- **`docs/Dungeon Lords.docx`** — основное ТЗ: игра целиком (меню,
  создание персонажа, характеристики, навыки, профессии, инвентарь,
  экипировка, взлом, бой, магия, развитие, интерфейс, исследование, кооп).
- **`docs/разбор-механик-Dungeon-Lords.md`** — разбор механик оригинала:
  философия систем, что переносится 1:1, план разработки.
- **`docs/articles/`** — статья «Dungeon Lords: первый взгляд» (HTML + скриншоты).
- **`docs/research/`** — данные реверс-инжиниринга из клиента оригинала
  (2026-12-18): 956 предметов, 43 класса, 58 навыков, структуры данных,
  формат сейвов/текстов/Granny, карты мира, CSV-таблицы в `docs/research/data/`.
- Приоритет источников и уровни достоверности — [docs/README.md](docs/README.md).

## Версии

| Версия | Папка | Содержание | Релиз |
|---|---|---|---|
| v0.1 | `demo_v0.1/` | Каркас: персонажи, бой, инвентарь, предметы, деревня | [v0.1](releases/tag/v0.1) |
| v0.2 | `demo_v0.2/` | Система диалогов, много-слотовая экипировка, HUD | [v0.2](releases/tag/v0.2) |
| v0.2.5 | `demo_v0.2.5/` | UI сообщений диалогов | [v0.2.5](releases/tag/v0.2.5) |
| v0.3 | `demo_v0.3/` | Ядро персонажа + affinity, реворк боя, лут, золото | [v0.3](releases/tag/v0.3) |
| v0.4 | `demo_v0.4/` | Input System и единая система интеракции | [v0.4](releases/tag/v0.4) |

Детальный changelog — в описании каждого релиза.

## Структура

```
Assets/
├── Scripts/
│   ├── Characters/   # Character, PlayerCharacter, статы, HP, affinity, движение
│   ├── Combat/       # Combat, EnemyAI, TargetDetector, DamageInfo
│   ├── Dialogue/     # менеджер, узлы, выбор, условия, действия, UI
│   ├── Interaction/  # IInteractable, Interactable, PlayerInteractor
│   ├── Input/        # GameInput (Input System)
│   ├── Inventory/    # Inventory, Equipment, InventoryFilter
│   ├── Items/        # типы предметов, слоты, ItemAction, ItemInstance
│   ├── Loot/         # LootTable, LootSpawner, LootResult
│   ├── UI/           # HUD, окна инвентаря
│   ├── World/        # Chest, WorldItem, NPC, спавнеры
│   └── Managers/     # GameManager
├── Data/             # данные диалогов (ScriptableObjects)
├── Items/            # предметы (оружие/броня/...)
├── Prefabs/          # префабы (UI, WorldItem)
├── Scenes/           # Village, SampleScene
└── Input/            # GameInput.inputactions
```

## Открытие проекта

См. `START.txt` в каждой папке версии: Unity Hub → Install Editor 6.4.11f1
→ Add project.

## Конвенция

- В репозитории и архивах — канон **без кэша Unity** (`Library/`, `Logs/`,
  `UserSettings/` — не коммитятся, Unity пересоздаст их при первом открытии;
  см. `/.gitignore`).
- Новая версия = новая папка `demo_vX` + коммит + релиз с архивом и changelog.
