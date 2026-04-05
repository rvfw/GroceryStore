# Grocery Store Api документация

![Диаграмма архитектуры](GroceryStore-Api-Architecture.jpg)

## Эндпоинты

### Stores Controller
- POST /stores - создаёт новый магазин  
- GET /stores/{id} - возвращает информацию о конкретном магазине  
- PATCH /stores/{id} - обновляет данные магазина  
- POST /stores/{id}/groups - добавляет отдел в магазин  
- GET /stores/{id}/groups - получает список отделов магазина  
- POST /stores/{id}/inventory - создаёт новую позицию инвентаря (товар в магазине)  
- GET /stores/{id}/inventory - получает список позиций инвентаря магазина  
- GET /stores/{id}/inventory/{product_id} - получает конкретную позицию инвентаря магазина  
- PATCH /stores/{id}/inventory/{product_id} - обновляет информацию (цена, отдел) для конкретного товара в этом магазине

### Statistics Controller
- POST /stores/{id}/daily/loss - регистрирует списание (потерю) товара за день  
- POST /stores/{id}/daily/sales - регистрирует продажи за день  
- POST /stores/{id}/daily/receipts - регистрирует поступление товаров за день  
- GET /stores/{id}/statistics - возвращает агрегированную статистику по магазину 
- - ?from=2026-02-10&to=2026-02-16 - период анализа (по умолчанию: последний месяц)
- - ?product_id=83 - фильтр по конкретному товару
- - ?department_id=97 - фильтр по отделу (группе)
- - ?category_id=105 - фильтр по категории
- - ?producer_id=113 - фильтр по производителю

### Products Controller
- POST /products — создаёт новый товар в каталоге  
- GET /products — возвращает список всех товаров
- - ?category_id=105 - фильтр по категории
- - ?producer_id=113 - фильтр по производителю  
- GET /products/{id} — получает детали конкретного товара  
- POST /categories — добавляет новую категорию  
- GET /categories — получает список всех категорий  
- POST /producers — добавляет нового производителя/бренд  
- GET /producers — получает список всех производителей  
- POST /grades — добавляет новый сорт качества  
- GET /grades — получает список всех сортов  
