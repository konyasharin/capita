# Каталог товаров (видение игры)

Полный справочник товаров для проектирования. **Это видение, а не список MVP** — в первые JSON-файлы возьмём только помеченные ✅ (см. `03-roadmap.md`). Остальное добавляется данными по мере роста механик.

## Схема и принципы

```jsonc
// data/products/steel.json
{
  "id": "steel",                   // машинное имя + основа ключей перевода
  "tier": "intermediate",          // raw | intermediate | final | service — тег структуры, НЕ правило потребления
  "category": "metals",
  "start_price": 50,               // якорь цены в локальной валюте на старте игры (не фикс)
  "household_demand_weight": 0.05, // базовое предпочтение населения (0 ≠ запрет покупки)
  "storable": true,                // услуги/электричество = false (произвели = потребили)
  "depletable": false              // сырьё из недр (нефть, руды) = true → истощается со временем
}
```

- **Имени в данных нет.** `id` — это и ключ перевода: `products.<id>.name`, `products.<id>.desc`. Тексты RU/EN — в `data/locales/`, не в `Capita.Core`. Headless печатает `id`.
- **`tier`** — положение в цепочке, не «кто покупает». Покупателя задаёт `household_demand_weight` + цена.
- **`depletable`** — особая механика сырья из недр (Фаза 2+, через модификатор). Агро-сырьё (зерно, хлопок) возобновляемо → `false`.
- **`storable: false`** у услуг и электричества — их `supply` за тик = только произведённое сейчас.
- Военные товары — **Фаза 3** (бэклог, файлами пока не делаем). Услуги в MVP — один агрегат `services`; в видении расписаны для будущего расщепления.

Колонка «вход» = из чего делается (рецепт). Сырьё (raw) добывается из региона, входов нет.

---

## 1. Сырьё — агро (raw, возобновляемое)

| # | id | вход | MVP |
|---|---|---|---|
| 1 | `grain` | земля | ✅ |
| 2 | `rice` | земля | |
| 3 | `corn` | земля | |
| 4 | `vegetables` | земля | |
| 5 | `fruit` | земля | |
| 6 | `livestock` | `animal_feed` | |
| 7 | `poultry` | `animal_feed` | |
| 8 | `fish` | промысел | |
| 9 | `raw_milk` | `livestock` | |
| 10 | `sugar_crops` | земля | |
| 11 | `coffee_beans` | земля | |
| 12 | `cocoa` | земля | |
| 13 | `tea_leaves` | земля | |
| 14 | `tobacco` | земля | |
| 15 | `cotton` | земля | ✅ |
| 16 | `wool` | `livestock` | |
| 17 | `natural_rubber` | земля | |
| 18 | `timber` | лес | |

## 2. Сырьё — недра (raw, истощаемое, `depletable: true`)

| # | id | примечание | MVP |
|---|---|---|---|
| 19 | `coal` | уголь | ✅ |
| 20 | `oil` | сырая нефть | ✅ |
| 21 | `gas` | природный газ | |
| 22 | `iron_ore` | железная руда | ✅ |
| 23 | `copper_ore` | медная руда | |
| 24 | `bauxite` | сырьё для алюминия | |
| 25 | `gold_ore` | золотая руда | |
| 26 | `rare_earths` | редкозёмы (электроника) | |
| 27 | `uranium_ore` | урановая руда (АЭС/оружие) | |
| 28 | `lithium_ore` | литий (батареи) | |
| 29 | `nickel_ore` | никель | |
| 30 | `phosphate` | для удобрений | |
| 31 | `limestone` | для цемента | |
| 32 | `silica_sand` | для стекла/чипов | |
| 33 | `salt` | химия/пищёвка | |
| 34 | `sulfur` | химия | |

## 3. Энергоносители (intermediate)

| # | id | вход | MVP |
|---|---|---|---|
| 35 | `electricity` | `coal`/`gas`/`oil`/`uranium` · `storable:false` | ✅ |
| 36 | `fuel` | `oil` (бензин/дизель) | |
| 37 | `jet_fuel` | `oil` | |
| 38 | `coke` | `coal` (для металлургии; опц. глубина) | |

## 4. Материалы — металлы (intermediate)

| # | id | вход | MVP |
|---|---|---|---|
| 39 | `steel` | `iron_ore` + `coal` | ✅ |
| 40 | `aluminum` | `bauxite` + `electricity` | |
| 41 | `copper` | `copper_ore` + `electricity` | |
| 42 | `gold` | `gold_ore` (резервы/ювелирка/электроника) | |
| 43 | `nickel` | `nickel_ore` | |
| 44 | `lithium` | `lithium_ore` | |

## 5. Материалы — химия (intermediate)

| # | id | вход | MVP |
|---|---|---|---|
| 45 | `chemicals` | `gas`/`oil` | |
| 46 | `plastics` | `oil` | ✅ |
| 47 | `synthetic_rubber` | `oil` | |
| 48 | `fertilizer` | `phosphate` + `chemicals` (↑ урожай) | |
| 49 | `pharmaceuticals` | `chemicals` (лекарства) | |
| 50 | `explosives` | `chemicals` (горнодело/военка) | |
| 51 | `paint` | `chemicals` | |

## 6. Материалы — стройка и прочее (intermediate)

| # | id | вход | MVP |
|---|---|---|---|
| 52 | `cement` | `limestone` | |
| 53 | `concrete` | `cement` | |
| 54 | `glass` | `silica_sand` + `electricity` | |
| 55 | `lumber` | `timber` (пиломатериалы) | |
| 56 | `paper` | `timber` | |
| 57 | `fabric` | `cotton`/`wool` (текстиль) | ✅ |
| 58 | `leather` | `livestock` (кожа) | |
| 59 | `ceramics` | `silica_sand` | |
| 60 | `construction_materials` | `steel` + `cement` + `lumber` (для стройки) | |

## 7. Компоненты и части (intermediate)

| # | id | вход | MVP |
|---|---|---|---|
| 61 | `processors` | `silica_sand` + `rare_earths` + `electricity` (чипы) | |
| 62 | `electronic_components` | `copper` + `plastics` + `processors` | |
| 63 | `batteries` | `lithium` + `chemicals` | |
| 64 | `displays` | `glass` + `electronic_components` | |
| 65 | `sensors` | `electronic_components` | |
| 66 | `engines` | `steel` + `machine_parts` | |
| 67 | `electric_motors` | `copper` + `steel` | |
| 68 | `machine_parts` | `steel` + `aluminum` | |
| 69 | `cables` | `copper` + `plastics` | |
| 70 | `pipes` | `steel` | |

## 8. Машины и капитал (final/капитал — покупают фирмы)

| # | id | вход | MVP |
|---|---|---|---|
| 71 | `machines` | `steel` + `machine_parts` + `engines` (★ капитал для стройки) | ✅ |
| 72 | `agricultural_machinery` | `steel` + `engines` (тракторы) | |
| 73 | `mining_equipment` | `steel` + `engines` | |
| 74 | `construction_equipment` | `steel` + `engines` | |
| 75 | `robots` | `electronic_components` + `electric_motors` + `machine_parts` | |
| 76 | `tools` | `steel` | |

## 9. Транспорт (final)

| # | id | вход | MVP |
|---|---|---|---|
| 77 | `automobiles` | `steel` + `plastics` + `processors` + `engines` | ✅ |
| 78 | `trucks` | `steel` + `engines` | |
| 79 | `trains` | `steel` + `electric_motors` | |
| 80 | `ships` | `steel` + `engines` | |
| 81 | `aircraft` | `aluminum` + `processors` + `engines` (гражд.) | |
| 82 | `motorcycles` | `steel` + `engines` | |

## 10. Электроника и бытовая техника (final)

| # | id | вход | MVP |
|---|---|---|---|
| 83 | `consumer_electronics` | `processors` + `plastics` + `displays` | |
| 84 | `computers` | `processors` + `electronic_components` + `displays` | |
| 85 | `smartphones` | `processors` + `displays` + `batteries` | |
| 86 | `home_appliances` | `steel` + `electric_motors` + `electronic_components` | |

## 11. Еда и переработка агро (final)

В MVP — один агрегат `food`. В видении расщепляется:

| # | id | вход | MVP |
|---|---|---|---|
| 87 | `food` | агрегат (позже → ниже) | ✅ |
| 88 | `flour` | `grain` | |
| 89 | `bread` | `flour` | |
| 90 | `meat` | `livestock`/`poultry` | |
| 91 | `dairy` | `raw_milk` | |
| 92 | `processed_food` | `vegetables`/`meat`/`grain` | |
| 93 | `sugar` | `sugar_crops` | |
| 94 | `beverages` | `sugar` | |
| 95 | `alcohol` | `grain`/`fruit` | |
| 96 | `coffee` | `coffee_beans` | |
| 97 | `chocolate` | `cocoa` + `sugar` | |
| 98 | `cigarettes` | `tobacco` | |
| 99 | `animal_feed` | `corn`/`grain` | |

## 12. Потребительские товары (final)

| # | id | вход | MVP |
|---|---|---|---|
| 100 | `clothes` | `fabric` | ✅ |
| 101 | `footwear` | `leather`/`fabric` | |
| 102 | `furniture` | `lumber` + `fabric` | |
| 103 | `toys` | `plastics` | |
| 104 | `jewelry` | `gold` | |
| 105 | `cosmetics` | `chemicals` | |
| 106 | `books` | `paper` | |
| 107 | `household_goods` | `plastics` + `steel` | |

## 13. Военные (Фаза 3 — бэклог, файлами не делаем)

| # | id | вход |
|---|---|---|
| 108 | `small_arms` | `steel` + `machine_parts` |
| 109 | `ammunition` | `steel` + `explosives` |
| 110 | `artillery` | `steel` + `machines` |
| 111 | `armored_vehicles` | `steel` + `engines` + `electronic_components` |
| 112 | `military_aircraft` | `aluminum` + `processors` + `engines` |
| 113 | `helicopters` | `aluminum` + `engines` |
| 114 | `warships` | `steel` + `engines` + `electronic_components` |
| 115 | `submarines` | `steel` + `electronic_components` |
| 116 | `drones` | `processors` + `plastics` + `batteries` |
| 117 | `missiles` | `processors` + `explosives` + `aluminum` |
| 118 | `military_electronics` | `processors` + `sensors` (радары) |
| 119 | `nuclear_weapons` | `uranium` + `electronic_components` |

## 14. Услуги (service, `storable: false`)

В MVP — один агрегат `services`. В видении расщепляется (каждая получает свой эффект):

| # | id | эффект/роль | MVP |
|---|---|---|---|
| 120 | `services` | агрегат | ✅ |
| 121 | `retail` | торговля | |
| 122 | `finance` | банки/кредит | |
| 123 | `insurance` | страхование | |
| 124 | `healthcare` | ↑ население/здоровье | |
| 125 | `education` | ↑ R&D/квалификация | |
| 126 | `logistics` | транспортные услуги | |
| 127 | `telecom` | связь | |
| 128 | `software_it` | IT | |
| 129 | `media` | медиа/развлечения | |
| 130 | `hospitality` | туризм/общепит | |
| 131 | `legal` | юр. услуги | |
| 132 | `real_estate` | недвижимость | |
| 133 | `utilities` | вода/ЖКХ | |
| 134 | `research` | гос/частное R&D | |

---

## MVP-подмножество (✅ выше) — ~13 товаров

`iron_ore` · `coal` · `oil` · `grain` · `cotton` → `electricity` · `steel` · `fabric` · `plastics` → `food` · `clothes` · `automobiles` · `machines` + `services`

Замкнутая цепочка (сырьё → энергия → сталь → авто/машины) + потребление (еда/одежда/услуги). Этого хватит, чтобы тик дал осмысленные числа.

## Особые механики (через данные/хуки, не спец-код)

- **Истощение** (`depletable`): нефть/руды убывают → растёт себестоимость добычи. Фаза 2+.
- **Климат/земля**: урожай агро-сырья колеблется. Фаза 2+.
- **Удешевление от прогресса**: электроника дешевеет с ростом adoption технологий (`01-economy.md §7`).
- **Замещение**: дорогой товар → переключение на заменитель (эластичности). Фаза 1+.
