# 🐧 Развертывание сервера на Ubuntu

## ✅ Преимущества

- ✅ Не нужен порт-форвардинг на роутере
- ✅ Публичный IP всегда доступен
- ✅ Работает 24/7
- ✅ Стабильное подключение

---

## 🚀 Пошаговая инструкция

### Шаг 1: Подключитесь к серверу Ubuntu

```bash
ssh username@your-server-ip
```

Или используйте PuTTY на Windows.

---

### Шаг 2: Установите .NET 8.0 SDK

```bash
# Обновите систему
sudo apt update

# Установите .NET 8.0 SDK
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
chmod +x ./dotnet-install.sh
sudo ./dotnet-install.sh --version 8.0.0

# Добавьте .NET в PATH
export DOTNET_ROOT=$HOME/.dotnet
export PATH=$PATH:$HOME/.dotnet:$HOME/.dotnet/tools

# Проверьте установку
dotnet --version
```

Или используйте официальный способ:

```bash
# Добавьте репозиторий Microsoft
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# Установите .NET SDK
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0
```

---

### Шаг 3: Загрузите код на сервер

#### Вариант А: Через Git (если есть репозиторий)

```bash
cd ~
git clone <your-repo-url>
cd rat
```

#### Вариант Б: Через SCP (с вашего Windows компьютера)

На Windows в PowerShell:

```powershell
# Перейдите в папку проекта
cd D:\rat

# Загрузите файлы на сервер
scp -r src/Server username@your-server-ip:~/
```

#### Вариант В: Через WinSCP или FileZilla

Просто скопируйте папку `src/Server` на сервер.

---

### Шаг 4: Соберите и запустите сервер

```bash
cd ~/Server  # или путь где находится Server.csproj
dotnet restore
dotnet build
dotnet run
```

Сервер должен запуститься! Вы увидите:

```
 >> Получение публичного IP адреса...
 >> Публичный IP адрес: <ваш-публичный-ip>
 >> Сервер обнаружения запущен на порту 1749
 >> Старт сервера.
 >> Ожидание подключений.
```

---

### Шаг 5: Откройте порты в firewall Ubuntu

```bash
# Установите ufw если не установлен
sudo apt install ufw

# Откройте порты
sudo ufw allow 1748/tcp
sudo ufw allow 1749/udp

# Проверьте статус
sudo ufw status
```

---

### Шаг 6: Настройте автозапуск (systemd service)

Создайте файл сервиса:

```bash
sudo nano /etc/systemd/system/rat-server.service
```

Вставьте следующее содержимое:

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

**Замените:**
- `your-username` на ваше имя пользователя
- `/home/your-username/Server` на реальный путь к папке Server

Включите и запустите сервис:

```bash
# Перезагрузите systemd
sudo systemctl daemon-reload

# Включите автозапуск
sudo systemctl enable rat-server.service

# Запустите сервис
sudo systemctl start rat-server.service

# Проверьте статус
sudo systemctl status rat-server.service
```

---

## 📋 Полезные команды

### Управление сервисом:

```bash
# Запустить
sudo systemctl start rat-server.service

# Остановить
sudo systemctl stop rat-server.service

# Перезапустить
sudo systemctl restart rat-server.service

# Статус
sudo systemctl status rat-server.service

# Логи
sudo journalctl -u rat-server.service -f
```

### Просмотр логов:

```bash
# Последние логи
sudo journalctl -u rat-server.service -n 50

# Логи в реальном времени
sudo journalctl -u rat-server.service -f
```

---

## 🔧 Настройка клиента и менеджера

### На вашем компьютере (Windows):

#### Вариант 1: Через файл конфигурации

Создайте файл `src/Client/server_config.txt`:

```
your-server-ip
```

И файл `src/Manager/server_config.txt`:

```
your-server-ip
```

#### Вариант 2: Через аргументы

```powershell
dotnet run --project src/Client/Client.csproj your-server-ip
dotnet run --project src/Manager/Manager.csproj your-server-ip
```

---

## 🎯 Быстрая установка (скрипт)

Создайте файл `install.sh` на сервере:

```bash
#!/bin/bash

# Установка .NET
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
chmod +x ./dotnet-install.sh
sudo ./dotnet-install.sh --version 8.0.0

# Настройка PATH
echo 'export DOTNET_ROOT=$HOME/.dotnet' >> ~/.bashrc
echo 'export PATH=$PATH:$HOME/.dotnet:$HOME/.dotnet/tools' >> ~/.bashrc
source ~/.bashrc

# Открытие портов
sudo ufw allow 1748/tcp
sudo ufw allow 1749/udp

echo "Установка завершена!"
echo "Теперь загрузите код и запустите: dotnet run"
```

Сделайте исполняемым и запустите:

```bash
chmod +x install.sh
./install.sh
```

---

## ⚠️ Важные моменты

### 1. Безопасность

- ✅ Используйте SSH ключи вместо паролей
- ✅ Настройте firewall (ufw)
- ✅ Регулярно обновляйте систему
- ✅ Используйте нестандартные порты (опционально)

### 2. Мониторинг

```bash
# Проверка что сервер работает
netstat -tulpn | grep 1748

# Проверка использования ресурсов
htop
# или
top
```

### 3. Резервное копирование

Регулярно делайте бэкап кода:

```bash
# Создайте архив
tar -czf rat-server-backup.tar.gz ~/Server

# Или используйте git
git add .
git commit -m "Backup"
git push
```

---

## 🐛 Устранение проблем

### Проблема: .NET не найден

**Решение:**
```bash
export DOTNET_ROOT=$HOME/.dotnet
export PATH=$PATH:$HOME/.dotnet:$HOME/.dotnet/tools
```

Или добавьте в `~/.bashrc` для постоянного эффекта.

### Проблема: Порт не открывается

**Решение:**
```bash
# Проверьте firewall
sudo ufw status

# Проверьте что порт слушается
sudo netstat -tulpn | grep 1748

# Проверьте что сервер запущен
sudo systemctl status rat-server.service
```

### Проблема: Сервер не запускается автоматически

**Решение:**
```bash
# Проверьте логи
sudo journalctl -u rat-server.service

# Проверьте путь в service файле
sudo systemctl cat rat-server.service

# Перезагрузите systemd
sudo systemctl daemon-reload
sudo systemctl restart rat-server.service
```

---

## 📝 Пример полного процесса

```bash
# 1. Подключитесь к серверу
ssh user@server-ip

# 2. Установите .NET
sudo apt update
sudo apt install -y dotnet-sdk-8.0

# 3. Загрузите код (через git или scp)
cd ~
git clone <repo>
cd rat/src/Server

# 4. Соберите
dotnet build

# 5. Откройте порты
sudo ufw allow 1748/tcp
sudo ufw allow 1749/udp

# 6. Создайте systemd service
sudo nano /etc/systemd/system/rat-server.service
# (вставьте содержимое из шага 6)

# 7. Запустите
sudo systemctl daemon-reload
sudo systemctl enable rat-server.service
sudo systemctl start rat-server.service

# 8. Проверьте
sudo systemctl status rat-server.service
```

---

## 🎉 Готово!

Теперь ваш сервер работает на Ubuntu и доступен из интернета!

**Преимущества:**
- ✅ Не нужен порт-форвардинг на роутере
- ✅ Работает 24/7
- ✅ Автоматический перезапуск при сбоях
- ✅ Легко масштабировать

---

## 💡 Дополнительные советы

### Для продакшена:

1. **Используйте reverse proxy** (nginx) для дополнительной защиты
2. **Настройте SSL/TLS** для шифрования
3. **Используйте мониторинг** (Prometheus, Grafana)
4. **Настройте логирование** в файлы
5. **Используйте Docker** для изоляции

### Для отладки:

```bash
# Запустите вручную для просмотра логов
cd ~/Server
dotnet run

# Или с подробными логами
dotnet run --verbosity detailed
```

---

**Готово! Сервер на Ubuntu настроен и работает! 🚀**

