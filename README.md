# EduFlowHub

Backend для платформы онлайн-обучения. Преподаватели создают курсы и
загружают материалы, студенты записываются на курсы и скачивают файлы.

## Стек

* ASP.NET Core 10 (Web API)

* Entity Framework Core 10 + PostgreSQL

* JWT-аутентификация, BCrypt для паролей

* FluentValidation

* Serilog

* Docker + docker-compose

## Структура

```
src/
  EduFlowHub.Api             контроллеры, middleware, Program.cs
  EduFlowHub.Application     сервисы, DTO, валидаторы, абстракции
  EduFlowHub.Domain          сущности, value objects, интерфейсы репозиториев
  EduFlowHub.Infrastracture  EF Core, репозитории, хранилище файлов, JWT
```

Зависимости направлены внутрь: Api → Application → Domain.
Infrastracture реализует интерфейсы из Domain и Application.

## Запуск

### Вариант 1 — Docker (рекомендуется)

Поднимает базу и API одной командой. Ничего кроме Docker устанавливать
не нужно.

```bash
docker compose up --build
```

Первый запуск занимает несколько минут: скачиваются базовые образы
(.NET SDK, ASP.NET Runtime, PostgreSQL) и собирается проект.

Когда в логах появится `Now listening on: http://[::]:8080`, откройте:

* Swagger — <http://localhost:8080/swagger>

Миграции применяются автоматически при старте.

Чтобы остановить:

```bash
docker compose down
```

Данные при этом сохраняются — и база, и загруженные файлы лежат в
именованных томах. Полная очистка (включая тома):

```bash
docker compose down -v
```

### Вариант 2 — локально

Нужны .NET SDK 10 и PostgreSQL.

**1. Создайте базу.** Подключитесь к серверу PostgreSQL и выполните:

```sql
CREATE USER "EduFlowHub" WITH PASSWORD 'learning981';
CREATE DATABASE "EduFlowHub" OWNER "EduFlowHub";
```

Если возникает `permission denied for schema public` (PostgreSQL 15+),
подключитесь уже к базе `EduFlowHub` и выполните:

```sql
GRANT ALL ON SCHEMA public TO "EduFlowHub";
ALTER SCHEMA public OWNER TO "EduFlowHub";
```

**2. Примените миграции:**

```bash
dotnet ef database update \
  --project src/EduFlowHub.Infrastracture \
  --startup-project src/EduFlowHub.Api
```

```bash
dotnet tool install --global dotnet-ef --version 9.0.0
```

**3. Запустите:**

```bash
dotnet run --project src/EduFlowHub.Api
```

Swagger — <http://localhost:5253/swagger>

Строку подключения при необходимости поправьте в
`src/EduFlowHub.Api/appsettings.json`.

## Тестовые пользователи

| Email                      | Пароль     | Роль    |
| -------------------------- | ---------- | ------- |
| <admin@eduflowhub.local>   | admin123   | ADMIN   |
| <teacher@eduflowhub.local> | teacher123 | TEACHER |
| <student@eduflowhub.local> | student123 | STUDENT |

Пароли в базе хранятся в виде BCrypt-хеша.

Администратора нельзя создать через регистрацию — роль `ADMIN`
нельзя назначить самому себе. Первого админа заводят вручную:

```sql
INSERT INTO users ("UserName", "Email", "Password", "Role")
VALUES ('admin', 'admin@eduflowhub.local', '<bcrypt-хеш>', 'ADMIN');
```

Либо зарегистрируйте обычного пользователя и смените ему роль:

```sql
UPDATE users SET "Role" = 'ADMIN' WHERE "Email" = 'admin@eduflowhub.local';
```

## Работа с API

### Аутентификация

Регистрация (доступны роли STUDENT и TEACHER):

```
POST /api/auth/register
{
  "userName": "ivan",
  "email": "ivan@example.com",
  "password": "secret123",
  "role": "TEACHER"
}
```

Вход:

```
POST /api/auth/login
{
  "email": "ivan@example.com",
  "password": "secret123"
}
```

Ответ содержит `token`. Передавайте его в заголовке:

```
Authorization: Bearer <token>
```

В Swagger нажмите кнопку **Authorize** и вставьте токен **без** слова
`Bearer` — схема подставит префикс сама.

### Эндпоинты

**Курсы**

| Метод  | Путь                                | Кто может             |
| ------ | ----------------------------------- | --------------------- |
| GET    | `/api/courses`                      | все                   |
| GET    | `/api/courses/{id}`                 | все                   |
| POST   | `/api/courses`                      | ADMIN, TEACHER        |
| PUT    | `/api/courses/{id}`                 | ADMIN, автор          |
| DELETE | `/api/courses/{id}`                 | ADMIN, автор          |
| POST   | `/api/courses/{id}/enroll/{userId}` | сам студент или ADMIN |

Список курсов поддерживает фильтрацию и пагинацию:

```
GET /api/courses?category=DEVELOPMENT&authorId=2&page=1&pageSize=20
```

Параметры: `category` (DEVELOPMENT, DESIGN, MARKETING), `authorId`,
`page` (с 1), `pageSize` (максимум 100).

**Материалы**

| Метод  | Путь                                              | Кто может                          |
| ------ | ------------------------------------------------- | ---------------------------------- |
| POST   | `/api/courses/{courseId}/materials`               | ADMIN, TEACHER                     |
| GET    | `/api/courses/{courseId}/materials`               | ADMIN, TEACHER, записанный студент |
| GET    | `/api/courses/{courseId}/materials/{id}`          | то же                              |
| GET    | `/api/courses/{courseId}/materials/{id}/download` | ADMIN, TEACHER, записанный студент |
| GET    | `/api/courses/{courseId}/materials/export`        | ADMIN, TEACHER                     |
| DELETE | `/api/courses/{courseId}/materials/{id}`          | ADMIN, TEACHER                     |

Загрузка файла — `multipart/form-data` с полями `title`,
`orderNumber` и `file`. Поддерживаются `.pdf`, `.jpg`, `.jpeg`,
`.png`, `.webp`, `.doc`, `.docx`. Максимальный размер — 40 МБ.

`orderNumber` должен быть уникален в пределах курса.

**Пользователи**

| Метод  | Путь                        | Кто может                  |
| ------ | --------------------------- | -------------------------- |
| GET    | `/api/users`                | ADMIN                      |
| GET    | `/api/users/{id}`           | ADMIN или сам пользователь |
| POST   | `/api/users`                | ADMIN                      |
| PATCH  | `/api/users/{id}/role`      | ADMIN                      |
| DELETE | `/api/users/{id}`           | ADMIN                      |
| GET    | `/api/users/{id}/courses`   | ADMIN или сам пользователь |
| POST   | `/api/auth/change-password` | авторизованный             |

## Коды ответов

| Код | Когда                                                     |
| --- | --------------------------------------------------------- |
| 200 | Успех                                                     |
| 201 | Создано                                                   |
| 204 | Успех без тела (удаление)                                 |
| 400 | Ошибка валидации или нарушение бизнес-правила             |
| 401 | Не передан токен или он недействителен                    |
| 403 | Прав на ресурс нет                                        |
| 404 | Ресурс не найден                                          |
| 409 | Нарушено ограничение уникальности (например, email занят) |
| 410 | Метаданные есть, файла на диске нет                       |
| 413 | Файл больше лимита                                        |
| 415 | Формат файла не поддержан                                 |

Ошибки возвращаются в формате `application/problem+json`:

```json
{
  "title": "Bad Request",
  "status": 400,
  "detail": "One or more validation errors occurred",
  "instance": "/api/auth/register",
  "errors": {
    "Email": ["Email format is invalid"]
  }
}
```

## Хранение файлов

Файлы не хранятся в базе — там только метаданные. Сами файлы лежат на
диске, в томе `assets-volume` (в контейнере `/app/storage`).

```
БД:    StorageKey = "courses/7/a3f9c1...e4.pdf"
Диск:  /app/storage/courses/7/a3f9c1...e4.pdf
```

На диске файл называется по GUID, а исходное имя хранится отдельно в
поле `FileName`. Это исключает коллизии (два файла `Лекция.pdf`) и
защищает от path traversal через имя файла.


## Логирование

Serilog пишет в консоль. Каждый HTTP-запрос логируется одной строкой:

```
[14:23:11 INF] HTTP GET /api/courses responded 200 in 12.4ms
```

Операции над данными логируются через декораторы поверх репозиториев
и сервисов — сама бизнес-логика про логирование не знает.

Пароли и содержимое файлов в логи не попадают. Email маскируется:
`i***@example.com`.

Уровень для декораторов можно поднять точечно в `appsettings.json`:

```json
"Serilog": {
  "MinimumLevel": {
    "Override": {
      "EduFlowHub.Infrastracture.Logging": "Debug"
    }
  }
}
```

## Переменные окружения

Для запуска в контейнере:

| Переменная                             | Значение                         |
| -------------------------------------- | -------------------------------- |
| `ConnectionStrings__DefaultConnection` | строка подключения к PostgreSQL  |
| `Jwt__Key`                             | ключ подписи, минимум 32 символа |
| `Jwt__Issuer`                          | издатель токена                  |
| `Jwt__Audience`                        | получатель токена                |
| `Jwt__ExpiresMinutes`                  | срок жизни токена в минутах      |
| `Storage__RootPath`                    | путь к папке с файлами           |
| `ASPNETCORE_HTTP_PORTS`                | порт приложения                  |

Двойное подчёркивание — разделитель вложенности в конфигурации .NET.

## Миграции

Создать новую миграцию:

```bash
dotnet ef migrations add <Имя> \
  --project src/EduFlowHub.Infrastracture \
  --startup-project src/EduFlowHub.Api
```

Применить:

```bash
dotnet ef database update \
  --project src/EduFlowHub.Infrastracture \
  --startup-project src/EduFlowHub.Api
```


