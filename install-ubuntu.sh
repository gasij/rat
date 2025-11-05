#!/bin/bash

echo "=== Установка RAT Server на Ubuntu ==="

# Проверка прав root
if [ "$EUID" -eq 0 ]; then 
   echo "Пожалуйста, не запускайте скрипт от root"
   exit 1
fi

# Установка .NET SDK
echo "Установка .NET 8.0 SDK..."
if ! command -v dotnet &> /dev/null; then
    wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
    sudo dpkg -i packages-microsoft-prod.deb
    rm packages-microsoft-prod.deb
    sudo apt-get update
    sudo apt-get install -y dotnet-sdk-8.0
else
    echo ".NET уже установлен: $(dotnet --version)"
fi

# Открытие портов в firewall
echo "Открытие портов в firewall..."
sudo ufw allow 1748/tcp
sudo ufw allow 1749/udp

echo ""
echo "=== Установка завершена! ==="
echo ""
echo "Следующие шаги:"
echo "1. Загрузите код сервера в папку ~/Server"
echo "2. Выполните: cd ~/Server && dotnet build"
echo "3. Создайте systemd service:"
echo "   sudo cp rat-server.service /etc/systemd/system/"
echo "   sudo nano /etc/systemd/system/rat-server.service"
echo "   (замените your-username на ваше имя пользователя)"
echo "4. Запустите:"
echo "   sudo systemctl daemon-reload"
echo "   sudo systemctl enable rat-server.service"
echo "   sudo systemctl start rat-server.service"
echo ""

