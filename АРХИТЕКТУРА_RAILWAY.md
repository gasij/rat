# 🏗️ Архитектура: Railway + Windows

## 📍 Ваша архитектура:
- **Сервер** → Railway (в интернете)
- **Менеджер** → Ваш Windows компьютер
- **Клиент** → Другой компьютер (другая сеть)

---

## 🚂 Шаг 1: Развертывание сервера на Railway

### 1.1 Подготовьте репозиторий

1. Создайте GitHub репозиторий (если еще нет)
2. Загрузите код:
   ```bash
   git init
   git add .
   git commit -m "Initial commit"
   git remote add origin <your-repo-url>
   git push -u origin main
   ```

### 1.2 Настройте Railway

1. Зайдите на https://railway.app
2. Войдите через GitHub
3. **New Project** → **Deploy from GitHub repo**
4. Выберите ваш репозиторий

### 1.3 Настройте деплой

В настройках проекта:

**Settings → Service:**

- **Root Directory:** `src/Server`
- **Build Command:** `dotnet restore && dotnet build -c Release`
- **Start Command:** `dotnet run --no-build --configuration Release`

**Settings → Networking:**

- Добавьте порты:
  - **TCP 1748** (публичный)
  - **UDP 1749** (публичный)

### 1.4 Получите URL/IP

Railway даст вам:
- **Публичный URL:** `your-app.up.railway.app`
- **Публичный IP:** (показывается в настройках)

**Запишите эти данные!** Они понадобятся для клиента и менеджера.

---

## 💻 Шаг 2: Настройка менеджера на вашем компьютере

### 2.1 Создайте файл конфигурации

Создайте файл `src/Manager/server_config.txt`:

```
your-app.up.railway.app
```

Или используйте IP адрес Railway (если есть).

### 2.2 Запустите менеджер

```powershell
cd D:\rat
dotnet run --project src/Manager/Manager.csproj
```

Вы увидите:
```
=== Менеджер RAT ===
Подключение к серверу your-app.up.railway.app:1748...
Подключено к серверу!
```

---

## 🖥️ Шаг 3: Настройка клиента на другом компьютере

### 3.1 Скопируйте папку Client

Скопируйте всю папку `src/Client` на другой компьютер.

### 3.2 Создайте файл конфигурации

На другом компьютере создайте файл `src/Client/server_config.txt`:

```
your-app.up.railway.app
```

Или используйте IP адрес Railway.

### 3.3 Запустите клиент

```powershell
cd путь\к\Client
dotnet run --project Client.csproj
```

Вы увидите:
```
Поиск сервера в сети...
Сервер найден автоматически: your-app.up.railway.app
ID клиента: 5234567
Подключение к серверу: your-app.up.railway.app:1748
Подключение...
Подключено к серверу!
```

---

## ✅ Проверка работы

### На сервере (Railway):

В логах Railway вы должны увидеть:
```
 >> Получение публичного IP адреса...
 >> Публичный IP адрес: <railway-ip>
 >> Сервер обнаружения запущен на порту 1749
 >> Старт сервера.
 >> Ожидание подключений.
 >> Менеджер подключен.
 >> Бот подключен.
```

### В менеджере (ваш компьютер):

```
> refresh
[Сервер] 1
[Сервер] 5234567

> list
[Сервер] 5234567 > Бот

> connect 5234567
[Сервер] Successful

> link youtube.com
Команда отправлена: открыть youtube.com
[Сервер] Link load
```

---

## 🔧 Настройка Railway для TCP/UDP

### Важно для Railway:

Railway по умолчанию работает с HTTP/HTTPS. Для TCP/UDP нужно:

#### Вариант 1: Использовать Public Networking (если доступно)

1. В настройках проекта → **Networking**
2. Включите **Public Networking**
3. Railway назначит публичный IP

#### Вариант 2: Использовать Railway TCP Proxy

Railway может предоставить TCP прокси для вашего сервиса.

#### Вариант 3: Использовать домен Railway

1. В настройках → **Domains**
2. Добавьте домен (Railway предоставит бесплатный)
3. Используйте домен для подключения

---

## 📝 Альтернатива: Если Railway не поддерживает TCP напрямую

### Используйте Railway + Nginx reverse proxy

Или используйте другой сервис:

1. **Fly.io** - поддерживает TCP/UDP
2. **Render.com** - для веб-сервисов
3. **DigitalOcean App Platform** - платный, но надежный

### Или используйте Oracle Cloud Free Tier

Это бесплатный VPS, который точно работает с TCP/UDP.

---

## 🎯 Полная схема работы

```
┌─────────────────┐
│   Railway       │
│   (Сервер)      │◄────┐
│   :1748         │     │
└─────────────────┘     │
                        │
         ┌──────────────┴──────────────┐
         │                             │
         │                             │
┌────────▼──────┐            ┌────────▼──────┐
│  Ваш ПК       │            │  Другой ПК   │
│  (Менеджер)   │            │  (Клиент)    │
│               │            │              │
│  Управляет    │            │  Подключается│
│  ботами       │            │  к серверу   │
└───────────────┘            └──────────────┘
```

---

## ⚠️ Важные моменты

### Для Railway:

1. **Проверьте что TCP порты доступны:**
   - Railway может ограничивать TCP подключения
   - Используйте HTTP/HTTPS если возможно

2. **Мониторинг:**
   - Следите за использованием кредитов ($5 бесплатно)
   - Проверяйте логи в Railway dashboard

3. **Автоматический перезапуск:**
   - Railway автоматически перезапускает при сбоях

### Для менеджера:

- Менеджер работает на вашем компьютере
- Подключается к Railway серверу
- Может управлять всеми клиентами

### Для клиента:

- Клиент на другом компьютере
- Автоматически находит Railway сервер
- Подключается через интернет

---

## 🚀 Быстрая настройка

### 1. Railway:

```bash
# Загрузите код на GitHub
git push

# В Railway: Deploy from GitHub
# Root: src/Server
# Build: dotnet restore && dotnet build -c Release
# Start: dotnet run --no-build --configuration Release
```

### 2. Ваш компьютер (менеджер):

```powershell
# Создайте src/Manager/server_config.txt
# Запишите: your-app.up.railway.app

# Запустите
dotnet run --project src/Manager/Manager.csproj
```

### 3. Другой компьютер (клиент):

```powershell
# Создайте src/Client/server_config.txt
# Запишите: your-app.up.railway.app

# Запустите
dotnet run --project src/Client/Client.csproj
```

---

## 💡 Альтернатива: Если Railway не работает с TCP

Используйте **Oracle Cloud Free Tier** или **Fly.io** - они точно поддерживают TCP/UDP.

---

**Готово! Сервер на Railway, менеджер на вашем ПК, клиент на другом компьютере! 🎉**

