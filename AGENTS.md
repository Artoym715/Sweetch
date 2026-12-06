# AGENTS.md

Обновляйте карту при существенных изменениях структуры проекта.

## Проект

Sweetch — локальный файловый конвертер для Windows с круговым меню. Основной стек — C#, .NET 10 и WPF. Подробности приведены в [описании проекта](.ai-factory/DESCRIPTION.md).

## Карта репозитория

| Путь | Назначение |
| --- | --- |
| `src/Sweetch.App/` | Windows-приложение. `App.cs` содержит `Program.Main`. `Wheel`, `UI`, `Jobs` и `Shell` отвечают за меню, окна, задания и интеграцию с Windows. |
| `src/Sweetch.App.Linux/` | Прототип Linux-приложения на Avalonia. `Program.cs` запускает окно, `Activation/` принимает выделение из файлового менеджера. |
| `src/Sweetch.Core/` | Модели и конвертация. `Operations/Catalog.cs` содержит каталог операций, а `Backends/` содержит реализации по форматам. |
| `tests/Sweetch.Tests/` | Модульные и интеграционные тесты ядра на xUnit. |
| `build.ps1`, `scripts/bundle-pandoc.ps1` | Сборка переносимого приложения и упаковка Pandoc. |
| `packaging/linux/` | Launcher и описания действий Thunar и Dolphin. |
| `.github/workflows/build.yml` | Тесты, сборка, проверка пакета и публикация релизов по тегам. |
| `README.md`, `docs/` | Инструкции по запуску и сборке, список форматов и изображения интерфейса. |

## Контекст AI Factory

| Файл | Назначение |
| --- | --- |
| [.ai-factory/config.yaml](.ai-factory/config.yaml) | Языки, пути и параметры рабочего процесса. |
| [.ai-factory/DESCRIPTION.md](.ai-factory/DESCRIPTION.md) | Назначение, стек и поставка. |
| [.ai-factory/ARCHITECTURE.md](.ai-factory/ARCHITECTURE.md) | Границы приложения и ядра. |
| [.ai-factory/rules/base.md](.ai-factory/rules/base.md) | Соглашения по коду и проверкам. |

Запускайте зависимые команды PowerShell отдельными вызовами, проверяя результат предыдущего шага. Команды сборки и проверки приведены в [README.md](README.md#сборка).
