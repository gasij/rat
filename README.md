# RAT Project

Проект состоит из трех компонентов:
- **Server** - сервер, принимающий подключения
- **Client** - клиент (бот), подключающийся к серверу
- **Manager** - менеджер для управления ботами

## Требования

- .NET 8.0 SDK или выше
- Windows (для открытия ссылок через браузер)

## Сборка проекта

### Способ 1: Через Visual Studio
1. Откройте `RAT.sln` в Visual Studio
2. Нажмите `Ctrl+Shift+B` или выберите Build → Build Solution

### Способ 2: Через командную строку

```bash
dotnet build RAT.sln
```

Или соберите каждый проект отдельно:

```bash
dotnet build src/Server/Server.csproj
dotnet build src/Client/Client.csproj
dotnet build src/Manager/Manager.csproj
```

## Запуск проекта

### Шаг 1: Запустите сервер
```bash
cd src/Server
dotnet run
```
Или запустите скомпилированный exe:
```bash
dotnet run --project src/Server/Server.csproj
```

Сервер запустится на порту **1748** и будет ожидать подключения.

### Шаг 2: Запустите клиент(ов)
В отдельном окне терминала:
```bash
cd src/Client
dotnet run
```

Можно запустить несколько экземпляров клиента для тестирования.

### Шаг 3: Запустите менеджер
В отдельном окне терминала:
```bash
cd src/Manager
dotnet run
```

## Использование менеджера

После подключения менеджера к серверу доступны команды:

- `refresh` - обновить список ботов
- `list` - показать список подключенных ботов
- `connect <ID>` - подключиться к боту по ID (например: `connect 1234567`)
- `link <URL>` - открыть ссылку на подключенном боте (например: `link google.com` или `link https://youtube.com`)
- `exit` - выход из менеджера

### Пример работы:

```
> refresh
[Сервер] (количество ботов)

> list
[Сервер] 1234567 > Бот
[Сервер] 7654321 > Бот

> connect 1234567
[Сервер] Successful

> link youtube.com
Команда отправлена: открыть youtube.com
[Сервер] Link load
```

## Структура проекта

```
rat/
├── RAT.sln                 # Solution файл
├── src/
│   ├── Server/             # Сервер
│   │   ├── Program.cs
│   │   ├── ClientObject.cs
│   │   └── Server.csproj
│   ├── Client/             # Клиент (бот)
│   │   ├── Program.cs
│   │   └── Client.csproj
│   └── Manager/            # Менеджер
│       ├── Program.cs
│       └── Manager.csproj
└── README.md
```

## Примечания

- Сервер должен быть запущен первым
- Клиент автоматически переподключается при потере соединения
- ID клиента сохраняется в файле `client_id.txt` в папке клиента
- По умолчанию все компоненты подключаются к `127.0.0.1:1748`

