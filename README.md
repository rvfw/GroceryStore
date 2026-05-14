# GroceryStore

## Цель
Разработать программную систему, предназначенную для директора продовольственного магазина. Такая система должна обеспечивать хранение сведений о магазине, об имеющихся в нем товарах, отделах и продажах. Каждый отдел специализирован на продажу определенного вида товаров (кондитерский, гастроном, бакалея и т. д.). Товары характеризуются ценой и сортом. По каждому товару задается количество проданных единиц и оставшееся наличие.

## Функции
- Управление информацией о магазине
- Управление отделами магазина
- Управление категориями товаров
- Управление сортами
- Управление товарами
- Управление производителями
- Изменение количества товаров в магазине (поступление, продажа, порча)
- Добавление продаж товара
- Получение товаров по фильтрам и сортировке (категория, отдел, цена, наличие, продажи, производитель)
- Получение статистики продаж, потерь, поступления и наличия товаров

## Документация
[PostgreSQL](PostgreSQL/README.md)  
[Api](GroceryStoreApi/README.md)  
[WebClient](WebClient/README.md)

## Архитектура
**Сервер**  
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-10-512BD4?logo=.net) ![C#](https://img.shields.io/badge/C%23-12-239120?logo=c-sharp)

**Клиент**  
![React](https://img.shields.io/badge/React-19-61DAFB?logo=react) ![TypeScript](https://img.shields.io/badge/TypeScript-5-3178C6?logo=typescript) ![Vite](https://img.shields.io/badge/Vite-8-646CFF?logo=vite) ![MUI](https://img.shields.io/badge/MUI-9-007FFF?logo=mui)

**Базы данных**  
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql) ![Redis](https://img.shields.io/badge/Redis-Cache-DC382D?logo=redis)

**Инфраструктура:**  
![Docker](https://img.shields.io/badge/Docker-Containers-2496ED?logo=docker) ![Nginx](https://img.shields.io/badge/Nginx-Proxy-009639?logo=nginx) ![Linux](https://img.shields.io/badge/Linux-OS-FCC624?logo=linux)

**Тестирование & DevOps:**  
![xUnit](https://img.shields.io/badge/xUnit-Testing-5C2D91?logo=xunit) ![GitHub Actions](https://img.shields.io/badge/GitHub_Actions-CI/CD-2088FF?logo=github-actions)
