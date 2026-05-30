# Grocery Store API

![Диаграмма архитектуры](GroceryStore-Api-Architecture.jpg)

Базовый префикс всех эндпоинтов: `/api/v1`.

## Stores Controller
- `GET /stores` - получить список магазинов.
- `POST /stores` - создать магазин.
- `GET /stores/{id}` - получить магазин по id.
- `PATCH /stores/{id}` - обновить магазин.
  - `warehouseVolumeMl` - вместимость склада магазина в миллилитрах.

- `GET /stores/{id}/groups` - получить отделы магазина.
- `POST /stores/{id}/groups` - создать отдел.

- `GET /stores/{id}/inventory` - получить инвентарь магазина.
- `POST /stores/{id}/inventory` - добавить позицию в инвентарь.
- `GET /stores/{storeId}/inventory/{productId}` - получить позицию инвентаря по товару.
- `PATCH /stores/{storeId}/inventory/{productId}` - обновить позицию инвентаря.

## Products Controller
- `GET /products` - получить товары.
  - `categoryId` - фильтр по категории.
  - `producerId` - фильтр по производителю.
  - `query` - поиск по названию товара.
  - `limit` - ограничение количества результатов.
- `GET /products/{id}` - получить товар по id.
- `POST /products` - создать товар.
  - `shelfLifeDays` - срок годности товара в днях.

- `GET /products/categories` - получить категории.
  - `query` - поиск по названию.
  - `limit` - ограничение количества результатов.
- `POST /products/categories` - создать категорию.

- `GET /products/producers` - получить производителей.
  - `query` - поиск по названию.
  - `limit` - ограничение количества результатов.
- `POST /products/producers` - создать производителя.

- `GET /products/grades` - получить сорта.
  - `query` - поиск по названию.
  - `limit` - ограничение количества результатов.
- `POST /products/grades` - создать сорт.

## Operations Controller
- `POST /stores/{storeId}/daily/sales` - зарегистрировать продажу.
- `POST /stores/{storeId}/daily/loss` - зарегистрировать списание.
- `POST /stores/{storeId}/daily/receipts` - зарегистрировать поступление.
- `POST /stores/{storeId}/daily/expired-losses` - автоматически списать просроченные товары.
- `GET /stores/{storeId}/automatic-orders` - получить оптимальный план автоматического заказа.
  - `as_of` - дата расчета.
  - `analysis_days` - окно анализа продаж.
  - `coverage_days` - горизонт покрытия запасом.

- `GET /stores/{storeId}/statistics` - получить агрегированную статистику.
  - `from`, `to` - период анализа (по умолчанию последний месяц).
  - `product_id` - фильтр по товару.
  - `group_id` - фильтр по отделу.
  - `category_id` - фильтр по категории.
  - `producer_id` - фильтр по производителю.

- `GET /stores/{storeId}/statistics/top-products` - получить топ/анти-топ товаров по прибыли.
  - `from`, `to` - период анализа.
  - `group_id` - фильтр по отделу.
  - `category_id` - фильтр по категории.
  - `producer_id` - фильтр по производителю.
  - `desc` - `true` для топа, `false` для анти-топа.
  - `count` - количество позиций.
