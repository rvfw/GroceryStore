# Grocery Store WebClient

Клиентская часть системы директора продовольственного магазина.

## Стек
![React](https://img.shields.io/badge/React-19-61DAFB?logo=react) ![TypeScript](https://img.shields.io/badge/TypeScript-5-3178C6?logo=typescript) ![Vite](https://img.shields.io/badge/Vite-8-646CFF?logo=vite) ![MUI](https://img.shields.io/badge/MUI-9-007FFF?logo=mui)

## Запуск
1. Установить зависимости:
   `npm install`
2. Запустить dev-сервер:
   `npm run dev`
3. Production-сборка:
   `npm run build`

## Конфигурация API
По умолчанию клиент обращается к:
`http://localhost:5000/api/v1`

Можно переопределить через `.env`:
`VITE_API_BASE_URL=http://localhost:5000/api/v1`

## Возможности
- Работа с магазинами и выбор активного магазина.
- Управление отделами и инвентарем магазина.
- Каталог товаров, категорий, производителей и сортов.
- Операции: продажи, списания, поступления.
- Статистика по периоду и фильтрам.
- Списки лидеров по прибыле и убыточных товаров.
