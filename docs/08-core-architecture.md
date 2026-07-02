# Архитектура ядра (опорная схема)

Как устроены данные и классы `Capita.Core`. Это актуальная модель (заменяет прежние наброски с `RegionState`/`WorldRegion`).

## Два принципа

1. **Контент vs мир на дату.**
   - **Глобальный контент** — «что вообще бывает»: товары, постройки. Общий для всех сценариев; новые товары/постройки со временем гейтятся технологиями.
   - **Сценарий** — «конкретный мир на дату»: регионы (границы, население, кто чем владеет), страны. Своё для каждого сценария.

2. **Имя = рантайм; суффикс `Def` — только там, где есть И контент, И состояние.** Не плодим тройки. Сейчас у всех сущностей — по одному классу (регион цельный, без `Def`).

## Раскладка данных
```
data/
├─ products/    *.json      # контент: товары
├─ buildings/   *.json      # контент: постройки
├─ config.json              # глобальные константы (capacity_scale)
├─ locales/     *.json      # переводы (products/buildings/regions .{en,ru})
└─ scenarios/
   └─ 2015/
      ├─ scenario.json      # globals: start_date, starting_stock_days
      ├─ regions/  *.json    # ВЕСЬ регион одним файлом (гео + состояние + контроль)
      └─ countries/ *.json   # страна (id; позже казна/правительство)
```
**Нет `data/regions/`** — регион целиком в сценарии, свой для каждой эпохи.

## Классы (`Capita.Core/Model`)

**Контент (неизменяемый):**
| класс | что |
|---|---|
| `Product` | товар: `Id, Tier, StartPrice, HouseholdDemandWeight, Storable, Depletable` |
| `Building` | постройка (1 линия/тик): `Id, Inputs, Outputs, WorkersPerUnit` |
| `Config` | `CapacityScale` |

**Состояние (= сейв):**
| класс | что |
|---|---|
| `Region` | цельный: `Id, CropSuitability, Population, LaborForce, Deposits, Buildings, Control` |
| `Country` | `Id, Markets` (productId → `Market`); позже казна/правительство |
| `Market` | `ProductId, Price, Stock, Supply, Demand` |
| `Scenario` | `Id, StartDate, StartingStockDays` |
| `World` | контент (`Products, Buildings`) + состояние (`Regions, Countries`) + `CapacityScale, Rng, TickCount` |

Вспомогательное: `IHasId` (общий `Id` для загрузки в словари).

## Владение и точки (карта)
- Владение живёт в **`Region.Control`**: `countryId → доля 0..1` (Σ = 1). MVP: `{ "rus": 1.0 }`.
- Страна регионами напрямую не владеет — «регионы страны» = те, где у неё `Control > 0`.
- Экономика региона делится по доле: страна получает `доля × выпуск/население`.
- **Точки (Фаза 2, карта):** появятся отдельные гео-объекты `Point` (позиция, соседи, владелец), расставляемые в редакторе карты. Тогда `Control`-доля станет **производной** от контролируемых точек, а сейчас задаётся вручную. Точки нужны для войны/фронтов/отрисовки; экономике достаточно доли.

## Загрузка и сборка
```
Config    config  = DataLoader.LoadConfig();
Scenario  scen    = DataLoader.LoadScenario("2015");
var world = new World(
    config, scen,
    DataLoader.LoadProducts(),          // контент
    DataLoader.LoadBuildings(),         // контент
    DataLoader.LoadRegions("2015"),     // регионы сценария (цельные)
    DataLoader.LoadCountries("2015"),   // страны сценария
    seed);                              // сид — рантайм, не данные
```
`World` при сборке строит нац. рынки каждой страны (цена = `start_price`, склад = `starting_stock_days × суточный выпуск` с учётом доли контроля).

## Тик (позже)
Логика тика — в `Systems/*` (`ProductionSystem` и т.д.), оркестратор — `Simulation.Tick(world)` → `world.AdvanceTick()`. Порядок §9 (`01-economy`). Пока отложено — сначала карта.

## Правила именования (чтобы не путаться)
- Рантайм-сущность — простое имя: `Region`, `Country`, `Market`, `World`.
- Контент без рантайм-двойника — простое имя: `Product`, `Building`.
- `*Def` — только если у сущности есть отдельный неизменяемый контент И меняемое состояние (сейчас таких нет).
- Никаких `*State` / `World*` префиксов.
