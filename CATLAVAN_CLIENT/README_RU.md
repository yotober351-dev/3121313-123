# CATLAVAN CLIENT — стартовый проект

Это стартовый WPF-проект отдельного лаунчера для Windows 11 в чёрно-фиолетовом стиле.

## Требования
- Windows 11
- .NET 8 SDK (или Visual Studio 2022 с workload .NET desktop development)
- Установленный официальный Minecraft Launcher

## Запуск из Visual Studio
1. Распакуй архив.
2. Открой `CATLAVAN_CLIENT.csproj` в Visual Studio 2022.
3. Нажми F5.

## Запуск из терминала
В папке проекта:
```powershell
dotnet run
```

Кнопка пока открывает официальный Minecraft Launcher. Авторизация Microsoft и установка Minecraft
обрабатываются официальным лаунчером. Это безопасная стартовая оболочка; подключение Fabric,
игровых модулей и собственного процесса запуска — следующие этапы разработки.
