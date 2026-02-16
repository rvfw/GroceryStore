# Grocery Store Db Diagram documentation
## Summary

- [Database Type](#database-type)
- [Table Structure](#table-structure)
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
- [Relationships](#relationships)
- [Database Diagram](#database-diagram)


![Diagram](Db_diagram.jpeg)

## Database type

- **Database system:** PostgreSQL
## Table structure

### products

| Имя        | Тип          | Настройки                                      | Описание                           |
|-------------|---------------|------------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор товара |
| **title** | TEXT | null | Название товара ("Макароны Makfa рожки гладкие") |
| **image_url** | TEXT | null | URL-адрес изображения товара. ("https://example.com/twix.jpg", "/images/kitkat.jpg") |
| **group** | INTEGER | not null | Отдел |
| **category** | INTEGER | not null | Категория товара |
| **producer** | INTEGER | not null | Производитель товара |
| **weigth_g** | REAL | null | Вес товара в граммах |
| **volume_ml** | REAL | null | Объем товара в миллилитрах |
| **grade** | INTEGER | null | Сорт товара | 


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
| **store** | INTEGER | not null | Магазин, где находится товар |
| **product** | INTEGER | not null | Товар, связанный с этой записью |
| **cost** | MONEY | not null | Стоимость одной единицы товара на складе |
| **count** | INTEGER | not null | Количество единиц товара, доступных на складе | 

### stores

| Имя        | Тип          | Настройки                                       | Описание                           |
|-------------|---------------|-------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор магазина |
| **title** | TEXT | not null | Название магазина ("Главный магазин", "Филиал №1", "Магазин у дома") |
| **address** | TEXT | not null | Адрес магазина ("г. Москва, ул. Ленина, д. 10", "г. Санкт-Петербург, пр. Невский, д. 25") |
| **inn** | TEXT | not null | ИНН магазина (идентификационный номер налогоплательщика) (7701234567, 781234567890) |
| **phone** | TEXT | null | Телефон магазина |


### groups

| Имя        | Тип          | Настройки                                         | Описание                           |
|-------------|---------------|------------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор группы/отдела магазина |
| **title** | TEXT | not null | Название группы/отдела магазина (кондитерский, гастроном, бакалея) | 


### daily_sales

| Имя        | Тип          | Настройки                                        | Описание                           |
|-------------|---------------|-----------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор записи о продаже |
| **product** | INTEGER | not null | Товар, который был продан |
| **date** | DATE | not null | Дата, когда была совершена продажа (2023-01-15, 2023-02-20) |
| **quantity** | INTEGER | not null | Количество единиц товара, проданных в этот день |
| **income** | MONEY | not null | Общая выручка от продажи товара за день |


### daily_loss

| Имя        | Тип          | Настройки                                     | Описание                           |
|-------------|---------------|-----------------------------------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор записи о потере товара |
| **product** | INTEGER | not null | Идентификатор товара, по которому зафиксирована потеря |
| **date** | INTEGER | not null | Дата, когда была зафиксирована потеря (2023-01-15, 2023-02-20) |
| **quantity** | INTEGER | not null | Количество единиц товара, которые были потеряны | 


### daily_receipts

| Имя        | Тип          | Настройки                       | Описание                           |
|-------------|---------------|-------------------------------|--------------------------------|
| **id** | INTEGER | 🔑 PK, not null, unique, autoincrement | Уникальный идентификатор записи о поступлении товара |
| **product** | INTEGER | not null | Идентификатор товара, который поступил на склад |
| **date** | DATE | not null | Дата, когда товар поступил на склад (2023-01-15, 2023-02-20) |
| **quantity** | INTEGER | not null | Количество единиц товара, поступивших на склад |
| **cost** | MONEY | not null | Стоимость всех единиц товара при поступлении | 


## Relationships

- **products to groups**: one_to_many
- **categories to products**: many_to_one
- **products to producers**: one_to_one
- **products to grades**: one_to_many
- **stock_items to products**: many_to_one
- **daily_sales to stock_items**: one_to_many
- **stores to stock_items**: many_to_one
- **daily_loss to stock_items**: one_to_many
- **daily_receipts to stock_items**: one_to_many

## Database Diagram

```mermaid
GroceryStoreDbDiagram
	products ||--o{ groups : references
	categories }o--|| products : references
	products ||--|| producers : references
	products ||--o{ grades : references
	stock_items }o--|| products : references
	daily_sales ||--o{ stock_items : references
	stores }o--|| stock_items : references
	daily_loss ||--o{ stock_items : references
	daily_receipts ||--o{ stock_items : references

	products {
		INTEGER id
		TEXT title
		TEXT image_url
		INTEGER group
		INTEGER category
		INTEGER producer
		REAL weigth_g
		REAL volume_ml
		INTEGER grade
	}

	categories {
		INTEGER id
		TEXT title
	}

	grades {
		INTEGER id
		TEXT title
	}

	producers {
		INTEGER id
		TEXT title
	}

	stock_items {
		INTEGER id
		INTEGER store_id
		INTEGER product
		MONEY cost
		INTEGER count
	}

	daily_sales {
		INTEGER id
		INTEGER product
		DATE date
		INTEGER quantity
		MONEY income
	}

	stores {
		INTEGER id
		TEXT title
		TEXT address
		TEXT inn
		TEXT phone
	}

	groups {
		INTEGER id
		TEXT title
	}

	daily_loss {
		INTEGER id
		INTEGER product
		INTEGER date
		INTEGER quantity
	}

	daily_receipts {
		INTEGER id
		INTEGER product
		DATE date
		INTEGER quantity
		MONEY cost
	}
```
