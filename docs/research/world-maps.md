# Мировая карта и структуры мира (из DLSE_RE)

Источник: `2010Bronks/DLSE_RE` → `SDK/dlords_sdk.hpp` (таблица `gSpokes`),
`Data/WorldTime.hpp`.

## Локации (28 spokes) → внутренние имена карт

| ID | Локация | Внутренние имена карт |
|---|---|---|
| 4 | Arindale_Dojo | DOJO02 |
| 5 | Arindale_Inn | INN21 |
| 6 | Arindale_Tower | TOWER22 |
| 7 | Arindale_Temple | TEMPLE05 |
| 8 | Arindale_Armory | WEAPON05 |
| 9 | Arindale_Hall | GUILDDUNGEON30 |
| 10 | Arindale_Apothecary | APOTHECARY07 |
| 11 | Inside_Vartugg | VARTUGGFORTRESS17 |
| 12 | Galdryns_Chamber | GALDRYNSCHAMBER18 |
| 14 | Inside_Palace | INTERIOR_MANOREND |
| 15 | Fargrove_Theatre | DLTOWNMANORA30INV |
| 16 | Inside_Palace | INTERIOR_MANORINV |
| 34 | Cam_Test | CAMTESTA01 |
| 35 | Unk | DUNGC180AT512 |
| 36 | Fargrove_Theatre | DLTOWNMANORA30, INTERIOR_JAIL04 |
| 37 | Inside_Palace | DLTOWNMANORB08 |
| 38 | Inside_Crypt | CRYPT32 |
| 39 | Moongate_Fargrove | — |
| 40 | Fargrove_Center | INTERIOR_INN23, DLTOWNMAIN72, INTERIOR_WEAPONSHOP11, INTERIOR_HOUSEA02, INTERIOR_DOJO06, INTERIOR_MAGE16, INTERIOR_AGUSTUS08 |
| 41 | Fargrove_Church | DLTOWNCHURCH32, INTERIOR_TEMPLE12, INTERIOR_APOTHECARY04 |
| 42 | Inside_Palace | INTERIOR_MANOR66 |
| 43 | Fargrove_Slums | DLTOWNTHIEF11, INTERIOR_CURIO10, MANSION20 |
| 44 | Inside_Sewer | DLTOWNSEWER129 |
| 45 | Inside_ShadowRuins | DLSHADOWRUINSB97, SHADOWREALMV0_1 … SHADOWREALMV0_12 |
| 46 | Inside_Iryntabl | MAZEA17, SWAMPINTERIOR_SOUTH_ONLY14 |
| 47 | Inside_NagaTemple | MOORS79, NAGA_CHAMBER_FINAL26 |
| 48 | Inside_TombOfSouls | TOMB20 |
| 49 | Inside_Ulm | OLDKEEP79 |
| 50 | The_End | DUNGC193, KHADSCHAMBER34 |

**Выводы для мира:**
- Два города: **Arindale** (7 локаций: dojo, inn, tower, temple, armory, hall, apothecary)
  и **Fargrove** (theatre, center, church, slums, moongate + sewer, crypt).
- Квестовые точки: Vartugg (fortress), Galdryns Chamber, Palace (manor ×4),
  Shadow Ruins (**12 уровней подземелья** SHADOWREALMV0_1..12), Iryntabl,
  Naga Temple, Tomb of Souls, Ulm, The End.
- Карта = BSP-дерево: объект несёт `bspXTile/bspZTile` (тайлы сетки) и `bspLeafId`.
- Мировое время: `days/hours/minutes` (WorldTime::Set/Get) — есть дневной цикл.
- Лимиты DEEP6: 1024 событий, 512 триггеров, 280 boundary-зон, 128 specials,
  255 switchей, 256 ловушек, 240 монстров в мире.

## Типы объектов мира

- `EObjtype`: BSP, MISSILE, WHEEL, PROP, ATTACH, MONSTER, ITEM
- `dl_object_t` (332 байта) — см. `data-model.md`
- `dl_prop_t` (64 байта) — декор: name, modelNum/modelNum2, soundId
