# Safar — TravelAgency

Онлайн-турагентство на .NET 10: каталог туров с поиском и фильтрами, онлайн-бронирование,
документы к поездке (PDF-ваучеры, загрузка паспорта и билетов), отзывы и панель управления для сотрудников.

Решение состоит из REST API, веб-интерфейса, API-шлюза и фонового воркера уведомлений.

## Возможности

**Для туристов**
- каталог с поиском по названию и стране, фильтрами по цене, датам и числу мест, сортировкой и пагинацией;
- регистрация и вход; бронирование на несколько мест с проверкой свободных мест и лимитом 20 мест на бронь;
- личный кабинет «Мои брони»: предстоящие, завершённые и отменённые поездки;
- бесплатная отмена до начала тура (места возвращаются в продажу);
- PDF-ваучер формируется автоматически после бронирования; можно загрузить скан паспорта, авиабилет или договор (PDF/JPG/PNG до 10 МБ);
- отзывы с оценкой 1–5 — только после подтверждённой брони, один отзыв на тур.

**Для сотрудников** (роли `Agent` и `Admin`)
- дашборд: выручка, бронирования по статусам, лидеры продаж, новые заявки;
- бронирования: поиск, фильтр по статусу, подтверждение и отмена;
- туры: создание, редактирование, публикация и снятие с продажи;
- пользователи (только `Admin`): смена роли с немедленным отзывом сессии.

## Архитектура

```
src/
  TravelAgency.Domain                  сущности и правила (Tour, Booking, Review, User, StoredDocument), Result/Error
  TravelAgency.Application             сценарии (сервисы), контракты, интерфейсы репозиториев и внешних сервисов
  TravelAgency.Infrastructure          EF Core (SQL Server), Redis-кеш, JWT, PBKDF2, хранилище файлов, QuestPDF, MassTransit
  TravelAgency.Api                     REST API v1 (контроллеры, авторизация, rate limiting, OpenAPI/Scalar, метрики)
  TravelAgency.Web                     веб-интерфейс на Razor Pages; общается с API только по HTTP
  TravelAgency.Gateway                 YARP: /api/** → API (с лимитом запросов), остальное → веб-интерфейс
  TravelAgency.Notifications.Worker    потребитель событий BookingCreated / BookingCancelled из RabbitMQ
tests/
  TravelAgency.UnitTests               домен, сервисы приложения, JWT, хеширование паролей, хранилище, кеш
  TravelAgency.IntegrationTests        API целиком через WebApplicationFactory + сквозные тесты веб-интерфейса
```

Зависимости направлены внутрь: `Api → Application/Infrastructure → Domain`; `Application` не знает про EF Core.

Ключевые решения:
- **Аутентификация.** API выдаёт JWT (30 минут) и refresh-токен (хранится в БД только как SHA-256, ротируется при обновлении).
  Веб-интерфейс хранит токены в зашифрованной HttpOnly-cookie и сам обновляет access-токен перед истечением.
- **Права.** Клиент видит и меняет только свои брони и документы (чужие → 404). Роль при регистрации всегда `Customer`.
- **Согласованность.** Места в туре резервируются в одной транзакции с бронью; `RowVersion` защищает от одновременной продажи последних мест (конфликт → 409).
- **Кеш.** Каталог кешируется в Redis; любое изменение тура или мест сбрасывает кеш через «поколение» ключей. Без Redis используется кеш в памяти.
- **События.** Бронирование публикует событие в RabbitMQ; ошибка брокера не ломает уже сохранённую бронь (только пишется в лог).

## Быстрый старт

Нужен [.NET SDK 10](https://dotnet.microsoft.com/download) (версия закреплена в `global.json`).

### Вариант 1. Без Docker (SQL Server LocalDB)

Подходит для Windows с установленным LocalDB (идёт вместе с Visual Studio). RabbitMQ и Redis не нужны:
профиль `local-no-docker` включает транспорт сообщений в памяти и кеш в памяти.

```powershell
dotnet run --project src/TravelAgency.Api --launch-profile local-no-docker
```

```powershell
dotnet run --project src/TravelAgency.Web
```

При первом запуске API применит миграции и заполнит базу демо-данными (12 туров и три аккаунта).

### Вариант 2. Инфраструктура в Docker, приложение локально

```powershell
docker compose up -d
```

```powershell
dotnet run --project src/TravelAgency.Api
```

```powershell
dotnet run --project src/TravelAgency.Web
```

По желанию — шлюз и воркер уведомлений:

```powershell
dotnet run --project src/TravelAgency.Gateway
```

```powershell
dotnet run --project src/TravelAgency.Notifications.Worker
```

### Вариант 3. Всё в Docker

```powershell
docker compose --profile app up -d --build
```

### Адреса

| Что | Адрес |
| --- | --- |
| Веб-интерфейс | http://localhost:5100 |
| API + документация Scalar (Development) | http://localhost:5020/scalar |
| Шлюз (сайт и API за одним адресом) | http://localhost:5046 |
| RabbitMQ Management | http://localhost:15672 (admin / admin) |
| Grafana | http://localhost:3000 (admin / admin) |
| Prometheus | http://localhost:9090 |

### Демо-аккаунты (только Development)

| Роль | Email | Пароль |
| --- | --- | --- |
| Клиент | customer@travelagency.local | Customer12345 |
| Агент | agent@travelagency.local | Agent12345 |
| Администратор | admin@travelagency.local | Admin12345 |

На странице входа в режиме разработки есть кнопки быстрого входа под этими учётками.

## Конфигурация

Секреты не хранятся в `appsettings.json`. Для разработки они лежат в `appsettings.Development.json`,
в остальных окружениях задаются переменными окружения или user-secrets:

| Ключ | Назначение |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | строка подключения к SQL Server |
| `ConnectionStrings__Redis` | Redis; пусто — кеш в памяти процесса |
| `JwtSettings__SecretKey` | ключ подписи JWT, не короче 32 символов |
| `Messaging__Transport` | `RabbitMq` (по умолчанию) или `InMemory` |
| `Messaging__Host`, `Messaging__Username`, `Messaging__Password` | подключение к RabbitMQ |
| `Database__MigrateOnStartup`, `Database__SeedDemoData` | миграции и демо-данные при старте |
| `Observability__LokiUrl` | отправка логов в Loki; пусто — отключено |
| `Api__BaseUrl` (Web) | адрес API для веб-интерфейса |

## Тесты

```powershell
dotnet test TravelAgency.slnx
```

- **Модульные** — правила домена (резервирование мест, статусы брони, отмена, рейтинг), сервисы приложения
  с заглушками репозиториев, JWT, PBKDF2, защита хранилища от выхода за пределы каталога, сериализация кеша.
- **Интеграционные** — API целиком (маршруты, авторизация, валидация, коды ответов) поверх EF InMemory
  и сквозные сценарии веб-интерфейса: вход, регистрация, бронирование, права доступа к панели управления, создание тура.

CI (`.github/workflows/ci.yml`) собирает решение с `-warnaserror`, запускает тесты и собирает Docker-образы всех сервисов.

## Миграции

```powershell
dotnet ef migrations add <Name> -p src/TravelAgency.Infrastructure -s src/TravelAgency.Api
```

API применяет миграции при старте, если `Database:MigrateOnStartup = true` (включено в Development).
