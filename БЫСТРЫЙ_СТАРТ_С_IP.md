# 🚀 Быстрый старт с IP сервера: 31.130.148.11

## ✅ Ваш сервер на Ubuntu: 31.130.148.11

---

## 🐧 На Ubuntu сервере (31.130.148.11)

### 1. Подключитесь к серверу:

```bash
ssh username@31.130.148.11
```

### 2. Установите .NET 8.0:

```bash
sudo apt update
sudo apt install -y dotnet-sdk-8.0
```

### 3. Загрузите код сервера:

**С вашего Windows компьютера:**

```powershell
# В PowerShell
cd D:\rat
scp -r src/Server username@31.130.148.11:~/
```

Или используйте WinSCP/FileZilla для копирования папки `src/Server`.

### 4. На сервере соберите и запустите:

```bash
cd ~/Server
dotnet restore
dotnet build
dotnet run
```

Вы увидите:
```
 >> Получение публичного IP адреса...
 >> Публичный IP адрес: 31.130.148.11
 >> Сервер обнаружения запущен на порту 1749
 >> Старт сервера.
```

### 5. Откройте порты в firewall:

```bash
sudo ufw allow 1748/tcp
sudo ufw allow 1749/udp
```

### 6. Настройте автозапуск:

Создайте файл `/etc/systemd/system/rat-server.service`:

```bash
sudo nano /etc/systemd/system/rat-server.service
```

Вставьте (замените `your-username` на ваше имя пользователя):

```ini
[Unit]
Description=RAT Server
After=network.target

[Service]
Type=simple
User=your-username
WorkingDirectory=/home/your-username/Server
ExecStart=/usr/bin/dotnet /home/your-username/Server/bin/Debug/net8.0/Server.dll
Restart=always
RestartSec=10

[Install]
WantedBy=multi-user.target
```

Затем:

```bash
sudo systemctl daemon-reload
sudo systemctl enable rat-server.service
sudo systemctl start rat-server.service
sudo systemctl status rat-server.service
```

---

## 💻 На вашем Windows компьютере

### Настройте клиент:

Создайте файл `src/Client/server_config.txt`:

```
31.130.148.11
```

### Настройте менеджер:

Создайте файл `src/Manager/server_config.txt`:

```
31.130.148.11
```

### Запустите:

**Клиент:**
```powershell
dotnet run --project src/Client/Client.csproj
```

**Менеджер:**
```powershell
dotnet run --project src/Manager/Manager.csproj
```

---

## ✅ Проверка

### На сервере проверьте:

```bash
# Проверка что сервер работает
sudo systemctl status rat-server.service

# Проверка портов
sudo netstat -tulpn | grep 1748

# Просмотр логов
sudo journalctl -u rat-server.service -f
```

### На клиенте вы должны увидеть:

```
Поиск сервера в сети...
Сервер найден автоматически: 31.130.148.11
ID клиента: 5234567
Подключение к серверу: 31.130.148.11:1748
Подключение...
Подключено к серверу!
```

---

## 🎯 Готово!

Теперь всё работает через ваш Ubuntu сервер на IP **31.130.148.11**!

**Преимущества:**
- ✅ Не нужен порт-форвардинг
- ✅ Работает 24/7
- ✅ Стабильное подключение из любой сети

---

## 🐛 Если что-то не работает

### Проверка подключения с Windows:

```powershell
# Проверка доступности сервера
ping 31.130.148.11

# Проверка порта
Test-NetConnection -ComputerName 31.130.148.11 -Port 1748
```

### На сервере проверьте firewall:

```bash
sudo ufw status
```

Если порты закрыты:
```bash
sudo ufw allow 1748/tcp
sudo ufw allow 1749/udp
```

---

**Всё готово к работе! 🎉**

