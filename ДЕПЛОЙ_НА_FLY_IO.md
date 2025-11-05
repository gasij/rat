# 🐦 Развертывание на Fly.io

## 🚀 Быстрый старт

### Шаг 1: Установите Fly CLI

#### Windows (PowerShell):

```powershell
powershell -Command "iwr https://fly.io/install.ps1 -useb | iex"
```

Или скачайте с: https://fly.io/docs/hands-on/install-flyctl/

#### Проверьте установку:

```powershell
fly version
```

### Шаг 2: Зарегистрируйтесь / Войдите

```powershell
fly auth signup
```

Или если уже есть аккаунт:

```powershell
fly auth login
```

### Шаг 3: Подготовьте проект

Убедитесь что файлы на месте:
- ✅ `Dockerfile` (уже создан)
- ✅ `fly.toml` (уже создан)
- ✅ Код в `src/Server/`

### Шаг 4: Создайте приложение

```powershell
cd D:\rat
fly launch
```

Fly CLI спросит:
- **App name:** `rat-server` (или любое другое имя)
- **Region:** выберите ближайший (например: `iad` для Washington)
- **Postgres, Redis:** No (не нужны)

### Шаг 5: Деплой

```powershell
fly deploy
```

Fly.io автоматически:
1. Соберет Docker образ
2. Задеплоит на серверы
3. Даст вам публичный IP/домен

### Шаг 6: Получите URL

```powershell
fly status
```

Или в выводе деплоя вы увидите:
```
App: rat-server
URL: https://rat-server.fly.dev
IP: 123.45.67.89
```

---

## 📝 Настройка клиента и менеджера

### На вашем компьютере (менеджер):

Создайте файл `src/Manager/server_config.txt`:

```
rat-server.fly.dev
```

Или используйте IP адрес из `fly status`.

### На другом компьютере (клиент):

Создайте файл `src/Client/server_config.txt`:

```
rat-server.fly.dev
```

---

## 🔧 Полезные команды Fly.io

### Просмотр логов:

```powershell
fly logs
```

### Просмотр статуса:

```powershell
fly status
```

### Перезапуск:

```powershell
fly apps restart rat-server
```

### Просмотр метрик:

```powershell
fly metrics
```

### SSH подключение:

```powershell
fly ssh console
```

### Просмотр IP адресов:

```powershell
fly ips list
```

---

## ⚙️ Настройка fly.toml

Если нужно изменить настройки, отредактируйте `fly.toml`:

```toml
app = "rat-server"
primary_region = "iad"

[build]
  dockerfile = "Dockerfile"

[env]
  PORT = "1748"

[[services]]
  internal_port = 1748
  protocol = "tcp"
  processes = ["app"]

  [[services.ports]]
    port = 1748
    handlers = ["tcp"]

[[services]]
  internal_port = 1749
  protocol = "udp"
  processes = ["app"]

  [[services.ports]]
    port = 1749
    handlers = ["udp"]
```

После изменения:

```powershell
fly deploy
```

---

## 🐛 Устранение проблем

### Проблема: "fly: command not found"

**Решение:**
1. Установите Fly CLI (см. Шаг 1)
2. Перезапустите PowerShell/терминал
3. Проверьте: `fly version`

### Проблема: Ошибка при деплое

**Решение:**
```powershell
# Проверьте логи
fly logs

# Проверьте статус
fly status

# Попробуйте пересобрать
fly deploy --build-only
fly deploy
```

### Проблема: Клиент не подключается

**Решение:**
1. Проверьте что сервер запущен:
   ```powershell
   fly status
   ```

2. Проверьте логи:
   ```powershell
   fly logs
   ```

3. Проверьте IP адрес:
   ```powershell
   fly ips list
   ```

4. Используйте IP вместо домена в `server_config.txt`

### Проблема: Порт не открывается

**Решение:**
Fly.io автоматически открывает порты из `fly.toml`. Убедитесь что:
- ✅ `fly.toml` правильно настроен
- ✅ Порты указаны в `[[services.ports]]`

---

## 💰 Тарифы Fly.io

### Бесплатный тариф:
- ✅ 3 shared-cpu-1x VM
- ✅ 3GB RAM общий
- ✅ 160GB выходной трафик
- ✅ Достаточно для работы сервера!

### Ограничения:
- ⚠️ Приложения могут "засыпать" при отсутствии трафика
- ⚠️ Первый запуск может быть медленным

---

## 🎯 Полная схема работы

```
┌─────────────────┐
│   Fly.io        │
│   (Сервер)      │◄────┐
│   rat-server    │     │
│   .fly.dev      │     │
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

## 📋 Быстрый чеклист

- [ ] Установлен Fly CLI
- [ ] Выполнен `fly auth signup` или `fly auth login`
- [ ] Выполнен `fly launch` для создания приложения
- [ ] Выполнен `fly deploy` для деплоя
- [ ] Получен URL/IP из `fly status`
- [ ] Создан `src/Manager/server_config.txt` с URL
- [ ] Создан `src/Client/server_config.txt` с URL
- [ ] Запущен менеджер на вашем ПК
- [ ] Запущен клиент на другом ПК

---

## ✅ Проверка работы

### На сервере (Fly.io):

```powershell
fly logs
```

Вы должны увидеть:
```
 >> Получение публичного IP адреса...
 >> Публичный IP адрес: <fly-ip>
 >> Сервер обнаружения запущен на порту 1749
 >> Старт сервера.
```

### В менеджере:

```
> refresh
[Сервер] 1
[Сервер] 5234567
```

### В клиенте:

```
Подключение к серверу: rat-server.fly.dev:1748
Подключение...
Подключено к серверу!
```

---

## 🚀 Готово!

Сервер развернут на Fly.io и готов к работе!

**Преимущества Fly.io:**
- ✅ Бесплатный тариф
- ✅ Поддерживает TCP/UDP
- ✅ Быстрый деплой
- ✅ Глобальная сеть
- ✅ Docker поддержка

---

## 💡 Дополнительные советы

### Для автоматического перезапуска:

Fly.io автоматически перезапускает приложения при сбоях.

### Для мониторинга:

```powershell
# Метрики в реальном времени
fly metrics

# Логи
fly logs -a rat-server
```

### Для масштабирования:

```powershell
# Увеличить количество VM
fly scale count 2

# Увеличить RAM
fly scale vm shared-cpu-2x
```

---

**Всё готово! Сервер работает на Fly.io! 🎉**

