BEGIN;

TRUNCATE TABLE
    daily_sales,
    daily_loss,
    daily_receipts,
    stock_batches,
    stock_items,
    groups,
    products,
    categories,
    producers,
    grades,
    stores
RESTART IDENTITY CASCADE;

-- Stores
INSERT INTO stores (title, address, inn, phone, warehouse_volume_ml) VALUES
    ('Главный магазин', 'г. Самара, ул. Ленина, д. 10', '6311111111', '+79270000001', 50000),
    ('Филиал №1', 'г. Самара, ул. Молодогвардейская, д. 88', '6311111112', '+79270000002', 35000);

-- Departments (groups)
INSERT INTO groups (store_id, title) VALUES
    (1, 'Молочный отдел'),
    (1, 'Бакалея'),
    (1, 'Кондитерский отдел'),
    (2, 'Молочный отдел'),
    (2, 'Бакалея');

-- Dictionaries
INSERT INTO categories (title) VALUES
    ('Молочные продукты'),
    ('Бакалея'),
    ('Кондитерские изделия');

INSERT INTO producers (title) VALUES
    ('ООО Молзавод Самара'),
    ('Makfa'),
    ('Mars');

INSERT INTO grades (title) VALUES
    ('Высший сорт'),
    ('Первый сорт');

-- Products
INSERT INTO products (title, image_url, category_id, producer_id, grade_id, weight_g, volume_ml, shelf_life_days) VALUES
    ('Молоко 3.2%', 'https://placehold.co/200x200?text=Milk', 1, 1, 1, NULL, 1000, 10), -- id=1
    ('Кефир 2.5%', 'https://placehold.co/200x200?text=Kefir', 1, 1, 1, NULL, 930, 7), -- id=2
    ('Макароны Makfa перья', 'https://placehold.co/200x200?text=Pasta', 2, 2, 2, 450, NULL, 365), -- id=3
    ('Рис длиннозерный', 'https://placehold.co/200x200?text=Rice', 2, 2, 2, 900, NULL, 365), -- id=4
    ('Шоколадный батончик', 'https://placehold.co/200x200?text=Choco', 3, 3, NULL, 50, NULL, 180), -- id=5
    ('Печенье овсяное', 'https://placehold.co/200x200?text=Cookies', 3, 3, NULL, 300, NULL, 120); -- id=6

-- Stock items
INSERT INTO stock_items (store_id, product_id, group_id, cost, count) VALUES
    (1, 1, 1, 68.00, 120),
    (1, 2, 1, 74.50, 80),
    (1, 3, 2, 56.20, 150),
    (1, 4, 2, 102.00, 70),
    (1, 5, 3, 39.90, 200),
    (1, 6, 3, 81.00, 60),
    (2, 1, 4, 69.00, 90),
    (2, 3, 5, 57.00, 110),
    (2, 5, NULL, 40.50, 75);

-- Stock batches
INSERT INTO stock_batches (store_id, product_id, group_id, received_date, expires_on, quantity, unit_cost) VALUES
    (1, 1, 1, DATE '2026-04-19', DATE '2026-04-29', 120, 68.00),
    (1, 2, 1, DATE '2026-04-19', DATE '2026-04-26', 80, 74.50),
    (1, 3, 2, DATE '2026-04-19', DATE '2027-04-19', 150, 56.20),
    (1, 4, 2, DATE '2026-04-19', DATE '2027-04-19', 70, 102.00),
    (1, 5, 3, DATE '2026-04-20', DATE '2026-10-17', 200, 39.90),
    (1, 6, 3, DATE '2026-04-20', DATE '2026-08-18', 60, 81.00),
    (2, 1, 4, DATE '2026-04-20', DATE '2026-04-30', 90, 69.00),
    (2, 3, 5, DATE '2026-04-20', DATE '2027-04-20', 110, 57.00),
    (2, 5, NULL, DATE '2026-04-21', DATE '2026-10-18', 75, 40.50);

-- Daily sales (prepared for top/anti-top checks)
-- Profit by item (store 1, April period):
-- p1: 12*(94.9-68)=322.8
-- p2: 8*(103-74.5)=228
-- p3: (20+5)*(79.9-56.2)=592.5
-- p4: 6*(118-102)=96
-- p5: 30*(59.9-39.9)=600  <-- top by profit
-- p6: 4*(79-81)=-8        <-- anti-top by profit
INSERT INTO daily_sales (store_id, product_id, group_id, date, quantity, unit_cost, unit_price) VALUES
    (1, 1, 1, DATE '2026-04-20', 12, 68.00, 94.90),
    (1, 2, 1, DATE '2026-04-20', 8, 74.50, 103.00),
    (1, 3, 2, DATE '2026-04-21', 20, 56.20, 79.90),
    (1, 3, 2, DATE '2026-04-23', 5, 56.20, 79.90),
    (1, 4, 2, DATE '2026-04-22', 6, 102.00, 118.00),
    (1, 5, 3, DATE '2026-04-22', 30, 39.90, 59.90),
    (1, 6, 3, DATE '2026-04-22', 4, 81.00, 79.00),
    (2, 1, 4, DATE '2026-04-21', 10, 69.00, 96.90),
    (2, 3, 5, DATE '2026-04-22', 15, 57.00, 82.00);

-- Daily loss
INSERT INTO daily_loss (store_id, product_id, group_id, date, quantity, unit_cost) VALUES
    (1, 1, 1, DATE '2026-04-21', 2, 68.00),
    (1, 6, 3, DATE '2026-04-22', 3, 81.00),
    (2, 5, NULL, DATE '2026-04-22', 1, 40.50);

-- Daily receipts
INSERT INTO daily_receipts (store_id, product_id, group_id, date, quantity, cost) VALUES
    (1, 1, 1, DATE '2026-04-19', 40, 2560.00),
    (1, 3, 2, DATE '2026-04-19', 60, 3360.00),
    (1, 5, 3, DATE '2026-04-20', 100, 3990.00),
    (2, 1, 4, DATE '2026-04-20', 30, 2070.00),
    (2, 5, NULL, DATE '2026-04-21', 40, 1620.00);

COMMIT;
