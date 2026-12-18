# Модель данных клиента (из DLSE_RE, Steam Edition)

Источник: `2010Bronks/DLSE_RE` → `DLords_DLL/src/`. Структуры извлечены из SDK-заголовков
(поле `offset` — байтовый оффсет от начала структуры; размеры подтверждены static_assert).

## Игрок — `dl_player_t` (SDK/Game/Player.hpp)

Поля с оффсетами (ключевые):

| Оффсет | Поле | Комментарий |
|---|---|---|
| 0 | szName[32] | имя |
| 40 | isFemale | пол |
| 42 | iRaceID | ERaceType (8 рас) |
| 46 | iClassID | EClassType (43 класса) |
| 67 | stats[6] | stat_t = {left, right} — базовый/бонус по 6 статам |
| 91/95 | Health / Mana | stat_bar_t {base, current?} |
| ~110 | iDexterity3/4 | (скорость/ловкость-производные) |
| 134 | iDodgeParryChance | stat_bar |
| 137 | iArmor | |
| 139 | iAttackSpeed16 | |
| 146 | iCritChance | |
| 148 | iReputation | репутация! |
| 152–165 | iStatFromItem1..8 | бонусы статов от экипировки (8 типов) |
| 174 | iDefense | |
| 176 | resists[6] | EResistType: Magic, Fire, Petrify, Poison, Ice, Gas — stat_t {base, bonus} |
| 187 | iMoney | золото |
| 191 | iExpPoints / iExpPoints2 | 2 пула EXP (16/32 битный level рядом) |
| 199 | iSkillPoints | ADV-очки |
| 203 | iBonusPoints | |
| 207/209 | iLevel16 / iLevel32 | уровень |
| 233–239 | iKills, iDeaths, iPvpKills | статистика |
| 273 | skills[58] | skill_t = {level, xp} (8 байт на навык) |
| 273+58*8 | heraldy[18] | 18 карт геральдики |
| 2142 | inventory | dl_player_items_t: 6 страниц × 20 слотов + on_player[14] + other[275] |

Размер всей структуры ~47806 байт (0xBABE).

**Слоты на персонаже (on_player, 14):** шлем, чарм, наплечники, броня, пояс, штаны,
ботинки, перчатки, банд, кольцо1, кольцо2, оружие, щит, ranged.
**Страницы инвентаря (6):** оружие / броня / украшения / зелья-скроллы / ключи-квесты / хлам.

## Монстр — `dl_monster_t` (SDK/Game/Entity.hpp, 340 байт)

Источник данных: D6MONS.DAT.

| Поле | Комментарий |
|---|---|
| name[22] | имя (21 + NUL) |
| creatureType | 16 типов, 0..15 |
| npcProfileId | профиль D6NPC |
| sex / raceBodyProfile | пол; тело/раса 0..15 |
| alignment | 0 = зло, 50 = нейтрально, 100 = добро |
| objectWeight | вес для отбрасывания |
| moveSpeed | базовая скорость, **масштабируется сложностью** |
| strength/intellect/dexterity/agility/vitality/honor | 6 статов |
| proMagic/proFire/proPetrify/proPoison/proIce/proGas | 6 сопротивлений |
| level / hpRollRange / hpBase | level = число ро́ллов HP! |
| attackRating / parryRating / shieldRating | боевые рейтинги |
| goreEffectType | 0 кровь, 1 кость, 2 слизь |
| primarySpecialId / secondarySpecialId | spell/action ID **1–145** |
| primarySpecialRange / secondarySpecialRange | 0 = 32768 |
| footprintRadius | радиус коллизии (0 = из модели) |
| xpReward | |
| requiredTargetQFlag | QFlag игрока (условие на цели) |
| treasureTableId / treasureTableId2 | 2 лут-таблицы (dl_trtable_t) |
| modelId / modelAuxB2 / modelAuxB4 | модель + 2 селектора вариантов текстур |
| candidates[16] | {selectionGroup, chance, itemOrAttackId} — выбор атаки/предмета |
| resourceCapacities[6] | **пулы ресурсов магии** (стартовые/макс. по школам) |
| actionIds[16] | spell/action 0 = пусто, 1–145 |
| normalFightEnabled | 0/1 — обычный ближний бой |
| spellChance / jumpPounceChance / primarySpecialChance / secondarySpecialChance / stealChance / blockChance / strafeChance / backstepChance / flightStateBias | **вероятности AI-поведений** (int8) |
| actionDelay | задержка между действиями |
| flags | битовые флаги поведения |
| packRollCount / packRollRange / packBase | **кубик размера группы**: count × dRange + base |
| chainThreshold | порог продолжения цепочки встречи |
| nextMonsterId / alternateNextMonsterId | следующая запись D6MONS.DAT (50% на alternate) |
| monsterSoundProfileId | D6MONSND.DAT |

**Формула HP (частично подтверждена):** hpBase + level ро́ллов по hpRollRange.
Комментарий автора RE: `air = 10 + 2 * vitality` (возможно, высота/всплеск).

## NPC — `dl_npc_t` (SDK/Game/Entity.hpp, 1664 байта)

| Поле | Комментарий |
|---|---|
| name[24] | |
| npc_mon_id | связь с D6MONS.DAT |
| behaviorFlags | флаги поведения |
| gold | золото у NPC |
| db_primary_table_id / db_secondary_table_id | **таблицы магазина** (D6ITEM) |
| db_max_items | максимум в магазине |
| base_drop_percent / extra_drop_percent | дроп при убийстве/взаимодействии |
| drop_rate_bonus | бонус к шансу дропа |
| max_drop_items | лимит выпавших предметов |
| pSellPrice | цены продаж |
| sell_price_multiplier | множитель цен |
| treasure_table_id_1/2 | лут-таблицы NPC |
| autoLootFlag | автоподбор |
| dialogueQueueFlags[8] / perPlayerState[8] / dialogueState | **состояние диалогов** (до 8 игроков) |
| scaleNear / scaleFar | масштаб модели (близко/далеко) |
| visitorCount | счётчик визитов |
| equip_slot_1..8 | **NPC носит экипировку** |

## Предметы — `dl_item_t` / `dl_item_info_t` (SDK/Game/Net.hpp)

`dl_item_t` (инстанс):
`itemIdx` (→ EItemId), `flags`, `durability`, `count`, `maxCooldown`, `curCooldown`,
`rarity` {type, mod}, `mod_type[5]` (EIM_Type) + `mod_value[5]`.

`dl_item_info_t` (шаблон, D6ITEM.DAT):
`name[32]`, `curType` (EIF_Type, 19 типов) + `subType`, `model_num`, `spellId`,
`durability`, `price`, `skillType`, `flags`, `duration`, `magicStrikeType`,
`magicChargeType`, `iArmor`, `dmg1..dmg3`, `statusEffectType`,
`iStatFromItem1..8` (бонусы статов), `iParry`, `iStrike`, `rarity` + `mod_type[5]/mod_value[5]`.

**Торговля/лут:** `dl_trtable_t` = 200 байт = 10 записей
`{dropType (1–2 = RollDice, 3 = ChooseItemFromTreasureList), chance, params}`.

## Магия — `spell_data_t` (Data/Magic.hpp)

`spellId`, `type` (школа), `name[32]`, `levelNeed` — минимум уровня.
Страницы гримуара: General, Arcane, Crystal, Nether, Rune, **NetherKatals** (6).
Заговоры также существуют как предметы (EItemId: FIREBALL, ICEBALL, LIGHTNING_BOLT,
SLEEP, BERSERK, CONFUSION, SUMMON_*, POISON, DRAIN_LIFE, RESURRECTION, …).

## Лимиты мира (DEEP6, SDK/dlords_sdk.hpp)

```
MAX_EVENTDECL=1024  MAX_TRIGGERS=512  MAX_BOUNDAREAS=280  MAX_SPECIALS=128
MAX_SWITCHES=255    MAX_TRAPS=256     MAX_MONRECS=256     MAX_MONSTER=240
ITEMMDL_NUMOF=1216  DAKGRANNY_MAX_ITEMMODELS=1240  DAKGRANNY_MAX_MODEL_INDEX=2072
GrannyMaxSPUBones=160
```

## Подписи ключевых функций (Events/Game)

- `AwardExp` — начисление опыта (хук точки)
- `ReqLoot(takerId, monId, itemId)` — запрос лута; itemId=-1 → весь
- `HitMsg(attacker, victim, amount, reason)` — урон с причиной
- `FallDam` — урон от падения
- `PCGold`, `DropItem` — золото игрока, выпадение предмета

## Мир

- `dl_object_t` (332 байта): pos/rot, **bspXTile/bspZTile/bspLeafId** (BSP-сетка!),
  bspObjId, animNum, corpseEffectId, size/mins/maxs, pAttaches[16]
- `dl_prop_t` (64 байта): name[22], modelNum/modelNum2, soundId
- `dl_mount_t` (18 байт): **сади** (entId, isMounted) — в игре есть верховая езда
- `dl_entity_t` (рабочая сущность): inventory[10], inv_loot[6],
  statusEffectDuration[16] (EStatusSlot), все статы, attackRating/parryRating/
  shieldRating/iDefense, actionDelay, xpReward, velImpulse,
  mountFlags/riderId/mountId, corpseFadeDelay/Duration
- `dl_entity_flags`: RAISE_SHIELD, HURT_FROM_FALL, HURT_FROM_ENEMY, GHOST
- Мировое время: `WorldTime::Set/Get(days, hours, minutes)`

## UI

Страницы: Equip, Magic, Stats, Quests, Map, Menu (6).
Текстуры интерфейса (40, EGUITexs): ActionBar, Inventory, Spellbook, ClassSkill,
CreatePage, CharMap, ShopPage, TalkLexicon, LootBag, Minimap, QuestLog, QuestPopup,
DisarmTrap, Heraldry, LoadSave, MoonBridge, …
