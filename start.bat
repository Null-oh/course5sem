@echo off
chcp 65001 > nul
title ЗАПУСК МИКРОСЕРВИСОВ
setlocal enabledelayedexpansion

echo ============================
echo         ЗАПУСК 
echo ============================
echo.

cd /d "C:\Users\B-ZONE\Documents\политех\5сем\бэ\кп\course5sem"


if not exist "UserService" (
    echo Папка UserService не найдена!
    pause
    exit /b 1
)
if not exist "CallService" (
    echo Папка CallService не найдена!
    pause
    exit /b 1
)
if not exist "TariffService" (
    echo Папка TariffService не найдена!
    pause
    exit /b 1
)
if not exist "Frontend" (
    echo Папка Frontend не найдена!
    pause
    exit /b 1
)

echo [1/6] Проверка Docker...
docker info >nul 2>&1
if %errorlevel% neq 0 (
    echo Docker не запущен!
    pause
    exit /b 1
)
echo   Docker работает
echo.

echo [2/6] Запуск Docker контейнеров...
docker-compose up -d
if %errorlevel% neq 0 (
    echo Ошибка запуска контейнеров
    pause
    exit /b 1
)
echo   Контейнеры запускаются
timeout /t 10 /nobreak >nul
echo.

echo [3/6] Проверка баз данных...

echo   Проверка user_service_db...
docker exec -it user_postgres psql -U postgres -c "\l" | findstr "user_service_db" >nul
if %errorlevel% neq 0 (
    echo     Создание user_service_db...
    docker exec -it user_postgres psql -U postgres -c "CREATE DATABASE user_service_db;" >nul
    echo     База user_service_db создана
) else (
    echo     База user_service_db уже существует
)

echo   Проверка call_service_db...
docker exec -it call_postgres psql -U postgres -c "\l" | findstr "call_service_db" >nul
if %errorlevel% neq 0 (
    echo     Создание call_service_db...
    docker exec -it call_postgres psql -U postgres -c "CREATE DATABASE call_service_db;" >nul
    echo     База call_service_db создана
) else (
    echo     База call_service_db уже существует
)

echo   Проверка tariff_service_db...
docker exec -it tariff_postgres psql -U postgres -c "\l" | findstr "tariff_service_db" >nul
if %errorlevel% neq 0 (
    echo     Создание tariff_service_db...
    docker exec -it tariff_postgres psql -U postgres -c "CREATE DATABASE tariff_service_db;" >nul
    echo     База tariff_service_db создана
) else (
    echo     База tariff_service_db уже существует
)
echo.

echo [4/6] Проверка Kafka топиков...

for /f "tokens=*" %%i in ('docker ps --format "{{.Names}}" ^| findstr /i "kafka"') do set KAFKA_CONTAINER=%%i

if "%KAFKA_CONTAINER%"=="" (
    echo   Kafka контейнер не найден!
    pause
    exit /b 1
)

echo   Найден Kafka контейнер: %KAFKA_CONTAINER%
echo.

docker exec %KAFKA_CONTAINER% kafka-topics --list --bootstrap-server localhost:9092 >nul 2>&1
if %errorlevel% neq 0 (
    echo   Kafka не отвечает!
    echo   Проверить контейнер %KAFKA_CONTAINER%
    pause
    exit /b 1
)

echo   Создание топика call-made-events...
docker exec %KAFKA_CONTAINER% kafka-topics --create --topic call-made-events --bootstrap-server localhost:9092 --partitions 3 --replication-factor 1 --if-not-exists
echo   Топик call-made-events готов

echo   Создание топика balance-update-events...
docker exec %KAFKA_CONTAINER% kafka-topics --create --topic balance-update-events --bootstrap-server localhost:9092 --partitions 3 --replication-factor 1 --if-not-exists
echo   Топик balance-update-events готов

echo   Создание топика tariff-update-events...
docker exec %KAFKA_CONTAINER% kafka-topics --create --topic tariff-update-events --bootstrap-server localhost:9092 --partitions 3 --replication-factor 1 --if-not-exists
echo   Топик tariff-update-events готов
echo.

echo [5/6] Запуск микросервисов...

taskkill /F /IM dotnet.exe >nul 2>&1
taskkill /F /IM python.exe >nul 2>&1
timeout /t 2 /nobreak >nul

echo   Запуск TariffService (порт 5003)...
start "TariffService" cmd /c "cd /d TariffService && title TariffService && dotnet run --urls=http://localhost:5003"

timeout /t 3 /nobreak >nul

echo   Запуск CallService (порт 5004)...
start "CallService" cmd /c "cd /d CallService && title CallService && dotnet run --urls=http://localhost:5004"

timeout /t 3 /nobreak >nul

echo   Запуск UserService (порт 5001)...
start "UserService" cmd /c "cd /d UserService && title UserService && dotnet run --urls=http://localhost:5001"

timeout /t 5 /nobreak >nul
echo   Микросервисы запущены
echo.

echo [6/6] Запуск фронтенда...

if not exist "Frontend\index.html" (
    echo   index.html не найден, создаю минимальную версию...
    cd Frontend
    (
    echo ^<!DOCTYPE html^>
    echo ^<html^>
    echo ^<head^>
    echo     ^<title^>Микросервисы^</title^>
    echo ^</head^>
    echo ^<body^>
    echo     ^<h1^>Микросервисы^</h1^>
    echo     ^<ul^>
    echo         ^<li^>^<a href="http://localhost:5001/swagger" target="_blank"^>UserService^</a^>^</li^>
    echo         ^<li^>^<a href="http://localhost:5004/swagger" target="_blank"^>CallService^</a^>^</li^>
    echo         ^<li^>^<a href="http://localhost:5003/swagger" target="_blank"^>TariffService^</a^>^</li^>
    echo     ^</ul^>
    echo ^</body^>
    echo ^</html^>
    ) > index.html
    cd ..
) else (
    echo   Файлы фронтенда найдены
)

echo   Запуск фронтенда на http://localhost:8000...
start "Frontend" cmd /c "cd /d Frontend && title Фронтенд && py -m http.server 8000"

timeout /t 2 /nobreak >nul
echo   Фронтенд запущен
echo.

echo Открытие браузера...
start http://localhost:8000/index.html
echo.

echo =========================
echo         ПРОВЕРКА 
echo =========================
echo.

curl -s -o nul -w "%%{http_code}" http://localhost:5003/api/tariff/all > status.txt 2>nul
set /p TARIFF=<status.txt
if "!TARIFF!"=="200" (
    echo   TariffService работает
) else if "!TARIFF!"=="401" (
    echo   TariffService требует авторизацию
) else (
    echo   TariffService не отвечает (HTTP !TARIFF!)
)

curl -s -o nul -w "%%{http_code}" http://localhost:5004/api/call/all > status.txt 2>nul
set /p CALL=<status.txt
if "!CALL!"=="200" (
    echo   CallService работает
) else if "!CALL!"=="401" (
    echo   CallService требует авторизацию
) else (
    echo   CallService не отвечает (HTTP !CALL!)
)

curl -s -o nul -w "%%{http_code}" http://localhost:5001/api/user/health > status.txt 2>nul
set /p USER=<status.txt
if "!USER!"=="200" (
    echo   UserService работает
) else if "!USER!"=="401" (
    echo   UserService требует авторизацию
) else (
    echo   UserService не отвечает (HTTP !USER!)
)

del status.txt 2>nul
echo.

echo ===============================
echo         ПРОЕКТ ЗАПУЩЕН
echo ===============================
echo.
echo Фронтенд: http://localhost:8000/index.html
echo.


:wait_for_stop
echo.
echo Для остановки нажать любую клавишу...
echo.

pause >nul

:stop
echo.
echo ================================
echo         ОСТАНОВКА ПРОЕКТА
echo ================================
echo.

echo 1. Остановка микросервисов...
taskkill /F /IM dotnet.exe >nul 2>&1
taskkill /F /IM python.exe >nul 2>&1
echo Микросервисы остановлены

echo 2. Остановка Docker контейнеров...
docker-compose down
echo Docker контейнеры остановлены

echo.
echo Проект полностью остановлен
timeout /t 3 /nobreak >nul
exit