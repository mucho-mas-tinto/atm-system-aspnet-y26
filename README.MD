# ATM System

## Основная идея

Проект представляет собой систему банкомата (ATM), реализованную в виде двух взаимодействующих приложений:
1. **ATM.System** — серверная часть (Web API на ASP.NET Core), отвечающая за бизнес-логику управления аккаунтами, сессиями и операциями. Данные хранятся в PostgreSQL. Архитектура следует принципам Clean Architecture с разделением на слои:
    - **Domain** — доменные модели (`Account`, `Operation`, `Session`, value objects `Money`, `PinCode`, `AccountNumber`)
    - **Application** — сервисы (`AccountService`, `SessionService`), контракты операций и абстракции репозиториев
    - **Infrastructure.Persistence** — реализация репозиториев на Npgsql, миграции через FluentMigrator
    - **Presentation.Http** — REST-контроллеры (`SessionController`, `AccountController`)

2. **ATM.Cli** — консольный клиент (CLI), который общается с серверным API через HTTP (Refit). Построен на библиотеке Spectre.Console.Cli и также разделён на слои:
    - **Application** — сервисы `UserService`, `AdminService`, управление текущей сессией (`CurrentSession`)
    - **Infrastructure** — HTTP-клиенты к серверному API (Refit)
    - **Presentation** — команды и обработчики CLI

### Основной сценарий работы

- **Администратор** авторизуется паролем, создаёт банковские аккаунты (номер + пин-код).
- **Пользователь** авторизуется номером аккаунта и пин-кодом, после чего может: проверять баланс, пополнять счёт, снимать средства и просматривать историю операций с пагинацией.

Все операции защищены сессиями: для каждого входа создаётся сессия (UUID), которая передаётся в последующие запросы.

---

## Как запустить

### Предварительные требования

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (или актуальная версия, совместимая с проектом)
- [Docker](https://www.docker.com/) и Docker Compose

### 1. Запуск базы данных

В папке проекта `docker` (где лежит `docker-compose.yml`):

```bash
docker compose up -d
```
Это поднимет PostgreSQL на порту 5444 с параметрами:


| Параметр | Значение|
| - | - |
| Host| localhost|
| Port| 5444|
| User| postgres|
| Password| postgres|

### 2. Запуск серверного приложения (Web API)
```bash
cd ATM.System.WebApplication
dotnet run
```
При старте автоматически применяются миграции (RunMigrations), создаются таблицы accounts, sessions, operations.

Swagger UI будет доступен по адресу:


http://localhost:5189/swagger

Пароль админа, хранящийся в `appsettings.json` главного проекта серверной стороны, должен состоять из 11 символов; по умолчанию имеет значение (`12345678910`).

#### Команды консольного клиента #
Команды администратора

| Команда | Описание| Пример|
| - | - | - |
|admin login <password> | Авторизация администратора| admin login MySecret1234|
| admin create-account <account-number> <pin-code>| Создание нового аккаунта (номер и пин — по 6 символов)| admin create-account 000001 123456|

Команды пользователя

| Команда | Описание|Пример|
| - | - |-|
| user login <account-number> <pin-code>| Авторизация пользователя| user login 000001 123456|
| user balance| Проверка текущего баланса|user balance|
| user deposit <amount>| Пополнение счёта|user deposit 5000|
| user withdraw <amount>| Снятие средств| user withdraw 1500|
| user history --page-size <N> [--cursor <id>]| Просмотр истории операций с пагинацией| user history --page-size 10|
| exit | Выход | exit |

#### Пример сценария использования #
```bash

# 1. Войти как администратор
> admin login MySecret1234
Success!

# 2. Создать аккаунт
> admin create-account 000001 123456
Success! Created account with id 1

# 3. Войти как пользователь
> user login 000001 123456
Success!

# 4. Проверить баланс
> user balance
Balance: 0!

# 5. Пополнить счёт
> user deposit 10000
Success!

# 6. Снять средства
> user withdraw 3000
Success!

# 7. Проверить баланс
> user balance
Balance: 7000!

# 8. Посмотреть историю операций
> user history --page-size 5
┌─────────────────────┬──────────┬────────┐
│ Created at          │ Type     │ Amount │
├─────────────────────┼──────────┼────────┤
│ 2025-01-15 12:00:00 │ Withdraw │ 3000   │
│ 2025-01-15 11:55:00 │ Deposit  │ 10000  │
└─────────────────────┴──────────┴────────┘
End of history.

# 9. Выход
> exit
```

### REST API эндпоинты
|Метод	|URL	|Описание|
|-|-|-|
|POST	|/api/session/admin	|Получение админ-сессии|
|POST	|/api/session/admin/create-account|	Создание аккаунта|
|POST	|/api/session/user	|Получение пользовательской сессии|
|GET	|/api/session/user/account/check-balance	|Проверка баланса|
|POST	|/api/session/user/account/deposit|	Пополнение|
|POST	|/api/session/user/account/withdraw	|Снятие|
|GET	|/api/session/user/account/get-operation-history|	История операций|


### Тестирование
```bash

cd ATM.System.Tests
dotnet test
```
Тесты покрывают основные сценарии: пополнение, снятие, попытка снятия при недостаточном балансе. Используется Moq для мокирования репозиториев.


