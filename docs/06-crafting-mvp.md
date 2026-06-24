# Цепочки крафта — MVP

Производственные цепочки для MVP-набора (13 товаров + `services`). Иконки — из [game-icons.net](https://game-icons.net) (единый стиль, CC BY 3.0).

**Три набора** (один источник, разная отделка):
- [`assets/icons/products/`](../assets/icons/products) — **для игры**: SVG, `currentColor`, прозрачный фон → перекрашиваются в Godot через `modulate`.
- [`assets/icons/products/preview/`](../assets/icons/products/preview) — SVG-плашки: белый глиф на цветном фоне (цвет = tier).
- [`assets/icons/products/png/`](../assets/icons/products/png) — **PNG тех же плашек (48px), их показываем ниже**. Картинки вставлены markdown-синтаксисом `![]()` — его VS Code-превью рисует (сырой `<img>` с относительным путём оно не грузит).

> Цепочки здесь **упрощены до MVP-товаров**: входы, которых нет в MVP (`processors`, `engines`, `fertilizer`…), опущены. Полные цепочки — в [`05-goods.md`](./05-goods.md).

Цвет плашки = tier: 🟤 сырьё · 🔵 промежуточные · 🟢 конечные · 🟣 услуги.

---

## Легенда (14 иконок)

| иконка | id | RU / EN | tier |
|:---:|---|---|---|
| ![](../assets/icons/products/png/iron_ore.png) | `iron_ore` | Железная руда / Iron Ore | raw |
| ![](../assets/icons/products/png/coal.png) | `coal` | Уголь / Coal | raw |
| ![](../assets/icons/products/png/oil.png) | `oil` | Нефть / Oil | raw |
| ![](../assets/icons/products/png/grain.png) | `grain` | Зерно / Grain | raw |
| ![](../assets/icons/products/png/cotton.png) | `cotton` | Хлопок / Cotton | raw |
| ![](../assets/icons/products/png/electricity.png) | `electricity` | Электричество / Electricity | intermediate |
| ![](../assets/icons/products/png/steel.png) | `steel` | Сталь / Steel | intermediate |
| ![](../assets/icons/products/png/plastics.png) | `plastics` | Пластик / Plastics | intermediate |
| ![](../assets/icons/products/png/fabric.png) | `fabric` | Ткань / Fabric | intermediate |
| ![](../assets/icons/products/png/food.png) | `food` | Еда / Food | final |
| ![](../assets/icons/products/png/clothes.png) | `clothes` | Одежда / Clothes | final |
| ![](../assets/icons/products/png/automobiles.png) | `automobiles` | Автомобили / Automobiles | final |
| ![](../assets/icons/products/png/machines.png) | `machines` | Машины / Machines | final |
| ![](../assets/icons/products/png/services.png) | `services` | Услуги / Services | service |

---

## Схемы цепочек

### ⚡ Энергетика
![](../assets/icons/products/png/coal.png) Уголь&nbsp; **+** &nbsp;![](../assets/icons/products/png/oil.png) Нефть&nbsp; **➜** &nbsp;![](../assets/icons/products/png/electricity.png) **Электричество**

### 🏭 Металлургия
![](../assets/icons/products/png/iron_ore.png) Руда&nbsp; **+** &nbsp;![](../assets/icons/products/png/coal.png) Уголь&nbsp; **+** &nbsp;![](../assets/icons/products/png/electricity.png) Энергия&nbsp; **➜** &nbsp;![](../assets/icons/products/png/steel.png) **Сталь**

### 🛢️ Нефтехимия
![](../assets/icons/products/png/oil.png) Нефть&nbsp; **➜** &nbsp;![](../assets/icons/products/png/plastics.png) **Пластик**

### 👕 Текстиль
![](../assets/icons/products/png/cotton.png) Хлопок&nbsp; **➜** &nbsp;![](../assets/icons/products/png/fabric.png) Ткань&nbsp; **➜** &nbsp;![](../assets/icons/products/png/clothes.png) **Одежда**

### 🍞 Продовольствие
![](../assets/icons/products/png/grain.png) Зерно&nbsp; **➜** &nbsp;![](../assets/icons/products/png/food.png) **Еда**

### 🚗 Конечная сборка
![](../assets/icons/products/png/steel.png) Сталь&nbsp; **+** &nbsp;![](../assets/icons/products/png/plastics.png) Пластик&nbsp; **+** &nbsp;![](../assets/icons/products/png/electricity.png) Энергия&nbsp; **➜** &nbsp;![](../assets/icons/products/png/automobiles.png) **Автомобили**

![](../assets/icons/products/png/steel.png) Сталь&nbsp; **+** &nbsp;![](../assets/icons/products/png/electricity.png) Энергия&nbsp; **➜** &nbsp;![](../assets/icons/products/png/machines.png) **Машины**

### 🤝 Услуги
![](../assets/icons/products/png/services.png) труд&nbsp; **➜** &nbsp;![](../assets/icons/products/png/services.png) **Услуги**

(услуги производятся в основном из труда, без материальных входов; `storable: false`)

---

## Полная карта зависимостей MVP

Структурный обзор (mermaid — рисуется на GitHub; в VS Code нужен плагин Mermaid):

```mermaid
graph LR
  iron_ore[Руда] --> steel[Сталь]
  coal[Уголь] --> steel
  coal --> electricity[Энергия]
  oil[Нефть] --> electricity
  oil --> plastics[Пластик]
  electricity --> steel
  electricity --> automobiles[Авто]
  electricity --> machines[Машины]
  steel --> automobiles
  plastics --> automobiles
  steel --> machines
  cotton[Хлопок] --> fabric[Ткань]
  fabric --> clothes[Одежда]
  grain[Зерно] --> food[Еда]

  classDef raw fill:#5b4636,stroke:#000,color:#fff;
  classDef inter fill:#3a5a78,stroke:#000,color:#fff;
  classDef final fill:#3d6b3d,stroke:#000,color:#fff;
  class iron_ore,coal,oil,grain,cotton raw;
  class electricity,steel,plastics,fabric inter;
  class automobiles,machines,food,clothes final;
```

Три «дерева»: **тяжёлая промышленность** (руда/уголь/нефть → энергия/сталь/пластик → авто/машины), **текстиль** (хлопок → ткань → одежда), **еда** (зерно → еда). Энергия — общий узел, питающий промышленность.

---

## Соответствие иконок (game-icons.net)

Будешь искать ещё иконки в том же стиле — бери у тех же авторов (**delapouite**, **lorc**).

| id | иконка game-icons | автор |
|---|---|---|
| `iron_ore` | stone-pile | delapouite |
| `coal` | coal-pile | delapouite |
| `oil` | oil-pump | delapouite |
| `grain` | grain-bundle | delapouite |
| `cotton` | cotton-flower | delapouite |
| `electricity` | power-lightning | lorc |
| `steel` | metal-bar | lorc |
| `plastics` | water-bottle | delapouite |
| `fabric` | rolled-cloth | delapouite |
| `food` | hot-meal | delapouite |
| `clothes` | t-shirt | delapouite |
| `automobiles` | city-car | delapouite |
| `machines` | gears | lorc |
| `services` | shaking-hands | delapouite |

**Атрибуция (обязательна по CC BY 3.0):** иконки [game-icons.net](https://game-icons.net), авторы Delapouite & Lorc, лицензия [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/). Добавь это в титры/`about` игры.
