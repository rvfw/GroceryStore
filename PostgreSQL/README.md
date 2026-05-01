# Grocery Store PostgreSQL документация
## Общее

- [Структура таблиц](#Структура-таблиц)
	- [products](#products)
	- [categories](#categories)
	- [grades](#grades)
	- [producers](#producers)
	- [stock_items](#stock_items)
	- [stores](#stores)
	- [groups](#groups)
    - [daily_sales](#daily_sales)
	- [daily_loss](#daily_loss)
	- [daily_receipts](#daily_receipts)
- [Связи](#Связи)


![Диаграмма](Db_diagram.jpeg)

## Структура таблиц

### products

| Имя        | Тип          | Настройки                                      | Описание                           |
|-------------|---------------|------------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор товара |
| **title** | TEXT | not null, max 255 | Название товара ("Макароны Makfa рожки гладкие") |
| **image_url** | TEXT | null, max 500 | URL-адрес изображения товара. ("https://example.com/twix.jpg", "/images/kitkat.jpg") |
| **category_id** | INTEGER | not null | Категория товара |
| **producer_id** | INTEGER | not null | Производитель товара |
| **grade_id** | INTEGER | null | Сорт товара |
| **weight_g** | INTEGER | null, check > 0 | Вес товара в граммах |
| **volume_ml** | INTEGER | null, check >= 0 | Объем товара в миллилитрах | 


### categories

| Имя        | Тип          | Настройки                                         | Описание                           |
|-------------|---------------|----------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор категории товаров |
| **title** | TEXT | not null | Название категории товаров ("Молоко", "Хлебобулочные изделия", "Фрукты и овощи") | 


### grades

| Имя        | Тип          | Настройки                                        | Описание                           |
|-------------|---------------|-------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор сорта товара |
| **title** | TEXT | not null | Название сорта товара ("Высший сорт", "Первый сорт", "Экстра") | 


### producers

| Имя        | Тип          | Настройки                                         | Описание                           |
|-------------|---------------|------------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор производителя |
| **title** | TEXT | not null | Название производителя ("ООО Молочный завод №1", "ОАО Хлебопекарня", "ИП Кузнецов И. И.") | 


### stock_items

| Имя        | Тип          | Настройки                                   | Описание                           |
|-------------|---------------|------------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор записи о товаре на складе |
| **store_id** | INTEGER | not null | Магазин, где находится товар |
| **product_id** | INTEGER | not null | Товар, связанный с этой записью |
| **group_id** | INTEGER | null | Отдел |
| **cost** | DECIMAL(18,2) | not null, check >= 0 | Стоимость одной единицы товара на складе |
| **count** | INTEGER | not null, check >= 0 | Количество единиц товара, доступных на складе |

### stores

| Имя        | Тип          | Настройки                                       | Описание                           |
|-------------|---------------|-------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор магазина |
| **title** | TEXT | not null, max 255 | Название магазина ("Главный магазин", "Филиал №1", "Магазин у дома") |
| **address** | TEXT | not null, max 500 | Адрес магазина ("г. Москва, ул. Ленина, д. 10", "г. Санкт-Петербург, пр. Невский, д. 25") |
| **inn** | TEXT | not null, max 20, unique | ИНН магазина (идентификационный номер налогоплательщика) (7701234567, 781234567890) |
| **phone** | TEXT | null, max 20 | Телефон магазина |


### groups

| Имя        | Тип          | Настройки                                         | Описание                           |
|-------------|---------------|------------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор группы/отдела магазина |
| **store_id** | INTEGER | not null | Магазин, которому принадлежит группа |
| **title** | TEXT | not null, max 255 | Название группы/отдела магазина (кондитерский, гастроном, бакалея) | 


### daily_sales

| Имя        | Тип          | Настройки                                        | Описание                           |
|-------------|---------------|-----------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор записи о продаже |
| **store_id** | INTEGER | not null | Магазин, в котором была совершена продажа |
| **product_id** | INTEGER | not null | Товар, который был продан |
| **group_id** | INTEGER | null | Отдел, в котором была зафиксирована продажа |
| **date** | DATE | not null | Дата, когда была совершена продажа (2023-01-15, 2023-02-20) |
| **quantity** | INTEGER | not null | Количество единиц товара, проданных в этот день |
| **unit_cost** | DECIMAL(18,2) | not null | Себестоимость одной единицы товара |
| **unit_price** | DECIMAL(18,2) | not null | Цена продажи одной единицы товара |


### daily_loss

| Имя        | Тип          | Настройки                                     | Описание                           |
|-------------|---------------|-----------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор записи о потере товара |
| **store_id** | INTEGER | not null | Магазин, в котором зафиксирована потеря |
| **product_id** | INTEGER | not null | Идентификатор товара, по которому зафиксирована потеря |
| **group_id** | INTEGER | null | Отдел, в котором была зафиксирована потеря |
| **date** | DATE | not null | Дата, когда была зафиксирована потеря (2023-01-15, 2023-02-20) |
| **quantity** | INTEGER | not null | Количество единиц товара, которые были потеряны |
| **unit_cost** | DECIMAL(18,2) | not null | Себестоимость одной единицы товара на момент потери | 


### daily_receipts

| Имя        | Тип          | Настройки                       | Описание                           |
|-------------|---------------|-------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор записи о поступлении товара |
| **store_id** | INTEGER | not null | Магазин, в который поступил товар |
| **product_id** | INTEGER | not null | Идентификатор товара, который поступил на склад |
| **group_id** | INTEGER | null | Отдел, в который было зафиксировано поступление |
| **date** | DATE | not null | Дата, когда товар поступил на склад (2023-01-15, 2023-02-20) |
| **quantity** | INTEGER | not null | Количество единиц товара, поступивших на склад |
| **cost** | DECIMAL(18,2) | not null | Стоимость всех единиц товара при поступлении | 


## Связи

- **stores to groups**: one_to_many
- **categories to products**: one_to_many
- **producers to products**: one_to_many
- **grades to products**: one_to_many
- **stores to stock_items**: one_to_many
- **products to stock_items**: one_to_many
- **groups to stock_items**: one_to_many
- **stores to daily_sales**: one_to_many
- **products to daily_sales**: one_to_many
- **groups to daily_sales**: one_to_many (nullable)
- **products to daily_loss**: one_to_many
- **groups to daily_loss**: one_to_many (nullable)
- **products to daily_receipts**: one_to_many
- **groups to daily_receipts**: one_to_many (nullable)

## Индексы

| Таблица | Колонки | Тип |
|---------|---------|-----|
| stores | inn | unique |
| stores | title | GIN (pg_trgm) |
| groups | store_id | обычный |
| groups | title | GIN (pg_trgm) |
| products | category_id | обычный |
| products | producer_id | обычный |
| products | grade_id | обычный |
| products | title | GIN (pg_trgm) |
| categories | title | GIN (pg_trgm) |
| producers | title | GIN (pg_trgm) |
| grades | title | GIN (pg_trgm) |
| stock_items | store_id | обычный |
| stock_items | product_id | обычный |
| stock_items | {store_id, product_id} | unique |
| daily_sales | {store_id, date} | составной |
| daily_sales | {product_id, date} | составной |
| daily_loss | {store_id, date} | составной |
| daily_receipts | {store_id, date} | составной |

## Ограничения

| Таблица | Имя | Условие |
|---------|-----|---------|
| products | CK_Products_WeightG_Positive | weight_g > 0 |
| products | CK_Products_VolumeMl_Positive | volume_ml >= 0 |
| stock_items | CK_StockItems_Cost_Positive | cost >= 0 |
| stock_items | CK_StockItems_Count_Positive | count >= 0 |

## Поведение при удалении (ON DELETE)

| Дочерняя таблица | Родительская таблица | Поведение |
|------------------|---------------------|-----------|
| groups | stores | Cascade |
| products | categories | Restrict |
| products | producers | Restrict |
| products | grades | SetNull |
| stock_items | groups | SetNull |
| daily_sales | stores | Restrict |
| daily_sales | products | Restrict |
| daily_loss | products | Restrict |
| daily_receipts | products | Restrict |
