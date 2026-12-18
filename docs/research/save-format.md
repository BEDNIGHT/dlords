# Формат сейвов (из stolenlan/dlse, Collector's Edition)

Источник: `stolenlan/dlse` (C, без зависимостей). Полная таблица оффсетов —
`data/hex-relative-positions.csv` (взята из репо как есть). Все оффсеты — **int16 LE**,
`Loc` = от начала блока персонажа, `EOF-X` = от конца файла сейва.

## Версии сейва

- **v1.4** (классический) — размер блока персонажа ≈ 31813 байт до имени
- **v1.5 (CE)** — блок ≈ 33463 байт; `Version` = 150
- Два набора персонажей в одном файле: Set #1 (начало) и Set #2 (оффсет 89375 от начала)

## Ключевые поля персонажа (v1.5)

| Поле | Loc (от начала блока) | EOF-X |
|---|---|---|
| Character Name | 0 (имя, строка) | 33463 |
| Strength 1/2 (base/bonus) | 59/61 | 33404/33402 |
| Intelligence 1/2 | 63/65 | 33400/33398 |
| Dexterity 1/2 | 67/69 | 33396/33394 |
| Agility 1/2 | 71/73 | 33392/33390 |
| Vitality 1/2 | 75/77 | 33388/33386 |
| Honor 1/2 | 79/81 | 33384/33382 |
| Life 1/2 | 83/85 | 33380/33378 |
| Strike | 87 | 33376 |
| Parry | 91 | 33372 |
| Influence | 95 | 33368 |
| (v1.4 только) Damage | 99 | 31714 |
| Protection from Magic (Natural/Enhanced) | 137/139 | 33326/33324 |
| Protection from Fire (N/E) | 141/143 | 33322/33320 |
| Protection from Petrification (N/E) | 145/147 | 33318/33316 |
| Protection from Poison (N/E) | 149/151 | 33314/33312 |
| Protection from Ice (N/E) | 153/155 | 33310/33308 |
| Protection from Gas (N/E) | 157/159 | 33306/33304 |
| Gold | 161 | 33302 |
| Experience Points | 165 | 33298 |
| Advancement Points (ADV) | 169 | 33294 |
| Kills / Deaths | 215/219 | 33248/33244 |
| Skills (36 записей × 8 байт, см. ниже) | 239–575 | 33224–32888 |
| Items-Start / Items-End | 2108 / 7208 | 31355 / 26255 |
| Position X / Y / Z | 33064 / 33068 / 33072 | 399 / 395 / 391 |

**Структура:** 6 статов (base+bonus) → производные (Life, Strike, Parry, Influence,
[v1.4: Damage]) → 12 сопротивлений (6 типов × Natural/Enhanced) → Gold/EXP/ADV →
Kills/Deaths → 36 навыков → блок предметов → позиция.

## Навыки в сейве (36 записей по 8 байт)

| Код | Название (по группам) |
|---|---|
| WLW WMW WHW | Weaponry: Light / Medium / Heavy Weapon |
| WLP WHP | Weaponry: Light / Heavy Polearm |
| WLD WMD | Weaponry: Light / Medium Dual Wield |
| WTW | Weaponry: Throwing Weapon |
| WAr | Weaponry: Archery |
| DPa | Defense: Parry |
| DLA DMA DHA | Defense: Light / Medium / Heavy Armor |
| DLS DMS DHS | Defense: Light / Medium / Heavy Shield |
| GAt GSc GBa GRe | General: Athletics, Scout, Bargain, Repair |
| MAM | Magic: Arcane Magic |
| MCM | Magic: Celestial Magic |
| MNM | Magic: Nether Magic |
| MRM | Magic: Rune Magic |
| MMW | Magic: Magic Weapons |
| MId | Magic: Identify Items |
| MSc | Magic: Magic Scribe |
| MCh | Magic: Magic Channel |
| MAl | Magic: Alchemy |
| TPL TIn TDT TSn TSt | Thief: Pick Locks, Inspect, Disarm Trap, Sneak, Steal |
| DIW DCB DCS DHE DSp DDL DNI DBa DIr | Diabolic: Inflict Wounds, Crushing Blow, Critical Strike, Hawkeye, Spellfire, Drain Life, Ninjutsu, Backstab, Iron Will |

(9+7+4+9+5+9 = 43 записи в CSV; в сейве 36 полей 8 байт — часть Diabolic-навыков
расположена не подряд: DNI=239, DIr=407, DBa=463.)

## Блок предметов

- v1.5: от **EOF-31355** до **EOF-26255** = **5100 байт**
- Запись предмета: `item_data { name[22], cat[22], data[240] }` = **284 байта**
  (первый int в `data` — ID предмета; `cat` — категория)
- Точное количество/выравнивание записей в блоке автором dlse не подтверждено
  (5100 не кратно 284)

## Steam Edition (из WORKING NOTES в dlse.h)

- Оружие начинается за **2134** байта до конца имени последнего персонажа
- **20 слотов**, шаг **48 байт** между слотами и между категориями
- Броня: **+3094** от первого символа имени
- Украшения: **+4054**
- Зелья/скроллы: **+5014**
- Ключи/квесты: **+5974**
- Хлам: **+6934**

(Совпадает с моделью инвентаря клиента: 6 страниц × 20 слотов.)

## Как использовать

1. Сейв = эталонная модель данных персонажа: сверять структуру нашего
   `PlayerCharacter`/сейва (статы base/bonus, 12 resistances, 36+ навыков, gold/exp/adv).
2. Можно парсить сейвы CE для проверки реализации и как «debug-редактор».
3. `cat`/`data[240]` предмета — источник конкретных значений предметов,
   если есть сейв с полным инвентарём.
