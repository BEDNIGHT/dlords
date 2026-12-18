# Исследование: реверс-инжиниринг и инструменты вокруг Dungeon Lords

Дата: 2026-12-18. Метод: анализ исходников 3 репозиториев сообщества (C/C++, TS).
Все данные ниже извлечены из кода и сохранены в `data/` (CSV) — это реальные значения
из игрового клиента, а не гадание. Уровень достоверности: 🟢 (проверено по исходникам RE).

## Репозитории-источники

| Репозиторий | Язык | Что это | Ссылка |
|---|---|---|---|
| `2010Bronks/DLSE_RE` | C++ (MSVC) | Реверс-инжиниринг Steam Edition: SDK по структурам клиента, хуки, полный парсер формата Granny (модели/текстуры), список карт мира | https://github.com/2010Bronks/DLSE_RE |
| `stolenlan/dlse` | C | Редактор сейвов Collector's Edition (v1.4/v1.5): полные таблицы оффсетов сейва, структура блока предметов | https://github.com/stolenlan/dlse |
| `BSoD38/dlords-translator` | TypeScript/Vue | Веб-инструмент перевода текстов игры: декодированный формат текстовых файлов игры (DLText) | https://github.com/BSoD38/dlords-translator |

## Главные находки

1. **Движок игры — «DEEP6».** В клиенте жёстко заданы лимиты мира: 1024 событий,
   512 триггеров, 280 boundary-зон, 128 special-объектов, 255 switchей, 256 ловушек,
   256 monster-записей, 240 монстров в мире, 1216 моделей предметов, 2072 индекс модели.
   (Константы DEEP6 в `SDK/dlords_sdk.hpp`.)
2. **Модель данных игрока, монстра, NPC, предмета и лута извлечена полностью**
   (байтовые оффсеты, размеры структур см. `data-model.md`).
3. **956 ID предметов с именами** (`data/eitemid.csv`): оружие, броня, ключи,
   квестовые предметы, зелья, **заговоры как предметы** (FIREBALL, ICEBALL, … SNEAK),
   29 материалов Cataal, волосы/модели.
4. **43 класса** в 3 тирах + комбинированные (`data/eclasstype.csv`),
   **58 навыков** в 6 группах (`data/eskilltype.csv`), **40 карты геральдики**
   (18 слотов у игрока, `data/eheraldyid.csv`), **16 статусов**
   (`data/estatusslot.csv`), **8 рас**, **6 сопротивлений** (×2: естественное/усиленное).
5. **Система редкости предметов** (Diablo-стиль): Default/Trash/Common/Green/Blue/Violet
   × модификаторы («Imbued», «Empowered», «Enchanted», «Exceptional», «Superior»,
   «Brilliant», «Radiant», «Dazziling», «Supreme», «Blessed», «Devout», «Divine»,
   «Elite») + до 5 модификаций (mod_type/mod_value) — `data/eir_type.csv`, `data/eim_type.csv`.
6. **Монстры = полные шаблоны** (340 байт): 6 статов, 6 сопротивлений, level→HP-ролл,
   attack/parry/shield ratings, gore-тип, AI-вероятности (spell, steal, block, strafe,
   backstep, flight, jump), actionIds 1–145, 16 кандидатов предмета/атаки,
   resourceCapacities[6] (пулы магии по школам), **кубички встреч** (packRollCount/Range/Base),
   **цепочки встреч** (chainThreshold, nextMonsterId + 50% alternate),
   2 treasure-таблицы, xpReward, звук (D6MONSND.DAT).
7. **Лут = treasure tables**: 200 байт = 10 записей {dropType (кубик 1/2 или список),
   chance, params}; у монстров и NPC по 2 таблицы + проценты дропа NPC
   (base/extra/drop_rate_bonus) и `max_drop_items`.
8. **Инвентарь игрока**: 6 страниц × 20 слотов + 14 слотов на персонаже
   (шлем, чарм, наплечники, броня, пояс, штаны, ботинки, перчатки, банд,
   кольцо1, кольцо2, оружие, щит, ranged).
9. **Мир**: 28 локаций с внутренними именами карт (`world-maps.md`), BSP-тайлы
   (bspXTile/bspZTile/bspLeafId), объекты 332 байта, пропсы 64 байта,
   **сади** (dl_mount_t), **мировое время** (дни/часы/минуты).
10. **Формат текстов игры декодирован** (DLText: magic + пары (id, offset) + строки
    win-1252) — любой текстовый .dat можно распаковать в полный дамп
    (`text-and-assets.md`).
11. **Формат Granny** (контейнер моделей/анимаций/текстур) — полная реализация
    парсера в DLSE_RE (`SDK/Granny/grannyformat.hpp`, ~5.6k строк): ключ к извлечению
    оригинальных моделей и текстур для нашего проекта.
12. **Сейвы v1.4/v1.5**: полные таблицы оффсетов (статы, производные, 12 сопротивлений,
    36 навыков, золото, EXP, ADV, kills/deaths, блок предметов 5100 байт, позиция XYZ)
    — `save-format.md` + `data/hex-relative-positions.csv`.

## Что это даёт для нашего проекта (маппинг на ТЗ)

| ТЗ-система | Что теперь известно 🟢 |
|---|---|
| Статы | 6 базовых (STR/INT/DEX/AGI/VIT/HON) + производные (Life, Strike, Damage, Parry, Influence, DodgeParryChance) + iArmor, iAttackSpeed, iCritChance, iReputation, iDefense; iStatFromItem1..8 (бонусы от экипировки) |
| Навыки | точный список 58, 6 групп (Weaponry/Defense/Magic/Theif/General/Diabolic), skill_t = {level, xp} |
| Классы | 43, 3 тира + комбо; у игрока race (8) + class (43) + gender |
| Геральдика | 18 активных слотов, 40 карт (включая 18 «knave») |
| Предметы | 956 ID; поля: type/subtype, model, spellId, durability, price, dmg1-3, armor, rarity + 5 модов, statusEffect, magicStrike/Charge, skillType, duration, count |
| Лут | treasure tables (10 записей × 2 на сущность), кубики встреч, цепочки, autoLoot у NPC |
| Магия | 4 школы (Arcane, Crystal, Nether, Rune) + страница NetherKatals; spell_data_t {type, name, levelNeed}; заговоры = предметы; resourceCapacities[6] |
| Статусы | 16 слотов ( Petrify/Fear/Charm/Invisibility — по 2 версии A/B) |
| Мир | 28 локаций, BSP, объекты/пропсы, сади, время, лимиты DEEP6 |
| NPC | профиль (D6NPC), торговля (db tables, sell_price_multiplier, max_items), диалоги (dialogueState, perPlayerState[8], queue flags[8]), экипировка NPC (8 слотов) |

## Чего НЕТ (нужно извлечь из файлов игры)

Конкретные ЧИСЛА: статы монстров, цены, содержимое loot-таблиц, описания предметов,
тексты квестов/диалогов — они лежат в бинарных файлах клиента:
`D6MONS.DAT`, `D6ITEM.DAT`, `D6NPC.*`, `D6MONSND.DAT`, `.GRN` (модели/текстуры),
текстовые .dat (DLText). Структуры и форматы теперь известны; следующий шаг —
парсер этих файлов (Granny-парсер уже готов в DLSE_RE, формат сейвов/предметов — в dlse).

## Файлы данных

- `data/eitemid.csv` — 956 предметов (id, имя)
- `data/eclasstype.csv` — 43 класса
- `data/eskilltype.csv` — 58 навыков
- `data/eskillgroup.csv`, `data/estattype.csv`, `data/eracetype.csv`, `data/eresisttype.csv`
- `data/eheraldyid.csv` — 40 карт геральдики
- `data/eif_type.csv` — 19 функциональных типов предметов
- `data/eim_type.csv` — 20 типов модификаций
- `data/eir_type.csv` — редкости
- `data/estatusslot.csv` — 16 статусов
- `data/espellbookpages.csv` — страницы гримуара
- `data/eguipages.csv` / `data/eguitexs.csv` — UI-страницы и текстуры интерфейса
- `data/edroptype.csv`, `data/eobjtype.csv`
- `data/hex-relative-positions.csv` — оффсеты сейвов v1.4/v1.5 (из dlse)

## Правовая заметка

Исходники — реверс-инжиниринг коммерческой игры (© Deep Six, 2005). Данные используются
для личной реконструкции; оригинальные ассеты (модели/текстуры) защищены авторским
правом — публикация ремейка с оригинальными ассетами нежелательна.
