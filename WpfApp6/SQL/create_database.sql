-- Создание базы данных
CREATE DATABASE "PhoneCatalogDB"
    WITH 
    OWNER = postgres
    ENCODING = 'UTF8'
    CONNECTION LIMIT = -1;

-- Подключение к базе данных
\c "PhoneCatalogDB"

-- Создание таблицы Компания
CREATE TABLE "Компания" (
    "Id" SERIAL PRIMARY KEY,
    "Title" VARCHAR(100) NOT NULL,
    "CEO" VARCHAR(100),
    "Capital" DECIMAL(15, 2)
);

-- Создание таблицы Телефон
CREATE TABLE "Телефон" (
    "Id" SERIAL PRIMARY KEY,
    "Title" VARCHAR(100) NOT NULL,
    "CompanyId" INTEGER NOT NULL,
    "Price" DECIMAL(10, 2) NOT NULL,
    
    CONSTRAINT fk_company
        FOREIGN KEY ("CompanyId") 
        REFERENCES "Компания" ("Id")
        ON DELETE CASCADE
);

-- Добавление тестовых данных в таблицу Компания
INSERT INTO "Компания" ("Title", "CEO", "Capital") VALUES
('Apple', 'Тим Кук', 2500000000000.00),
('Samsung', 'Ким Хён-сок', 350000000000.00),
('Xiaomi', 'Лэй Цзюнь', 80000000000.00),
('Google', 'Сундар Пичаи', 1800000000000.00),
('OnePlus', 'Пит Лау', 15000000000.00);

-- Добавление тестовых данных в таблицу Телефон
INSERT INTO "Телефон" ("Title", "CompanyId", "Price") VALUES
('iPhone 14 Pro', 1, 129999.00),
('iPhone 13', 1, 79999.00),
('Samsung Galaxy S23 Ultra', 2, 119999.00),
('Samsung Galaxy A54', 2, 34999.00),
('Xiaomi 13 Pro', 3, 79999.00),
('Xiaomi Redmi Note 12', 3, 24999.00),
('Google Pixel 7 Pro', 4, 89999.00),
('OnePlus 11', 5, 59999.00);

-- Проверка данных
SELECT 
    t."Id",
    t."Title" as "Название телефона",
    c."Title" as "Производитель",
    t."Price" as "Цена",
    c."CEO" as "Генеральный директор",
    c."Capital" as "Капитализация"
FROM "Телефон" t
JOIN "Компания" c ON t."CompanyId" = c."Id"
ORDER BY t."Price" DESC;