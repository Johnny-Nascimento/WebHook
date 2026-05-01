@echo off

echo Iniciando API .NET...
start "API" cmd /k "cd /d C:\Users\johnn\source\repos\WebHook\GitWebHook && dotnet run --urls http://localhost:5119"

timeout /t 5

echo Iniciando ngrok...
start "NGROK" cmd /k ""C:\Program Files\WindowsApps\ngrok.ngrok_3.39.1.0_x64__1g87z0zv29zzc\ngrok.exe" http 5119"

timeout /t 5

echo Abrindo navegador no health...
start chrome https://portable-certainly-passport.ngrok-free.dev/WebHook

echo Tudo iniciado!