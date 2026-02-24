# Timescale Data API

API для загрузки и анализа timescale данных из CSV файлов.

## Возможности

- **Загрузка CSV файлов** с валидацией данных
- **Автоматический расчет** интегральных показателей
- **Фильтрация результатов** по различным параметрам
- **Хранение данных** в PostgreSQL
- **Интерактивная документация** через Swagger UI

## Требования

- .NET 8.0 SDK
- PostgreSQL
- Swagger

## Установка и запуск

1. Клонирование репозитория
```
git clone https://github.com/yourusername/TimescaleApp_.git
cd TimescaleApp_
```
2. Установка зависимостей
```
dotnet restore
```
3. Применение миграций
```
dotnet ef database update
```
4. Запуск приложения
Для запуска режима разработки:
```
$env:ASPNETCORE_ENVIRONMENT="Development"; dotnet run
```
Запуск
```
dotnet run
```