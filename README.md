# Dnevnik

Электронный дневник для образовательного учреждения на C# WinForms и SQLite. Проект поддерживает роли администратора, преподавателя, студента и родителя, включая модули оценок, посещаемости, расписания, уведомлений и отчётности.

## Статус проекта
- Статус: в разработке (учебный проект)
- Технологический стек: `.NET 10`, `WinForms`, `SQLite`
- Трекер задач/известных проблем: `TODO: добавить ссылку на доску задач`

## Начало работы

### Предварительные требования
- `Git` 2.40+
- `.NET SDK` 10.0.100+
- Windows 10/11 x64 (для запуска GUI)

Проверка окружения:
```bash
dotnet --version
dotnet --list-sdks
```

### Установка
```bash
git clone <URL_РЕПОЗИТОРИЯ>
cd dnevnik
dotnet restore
```

### Конфигурация
Основной файл: `App.config`

Ключевой параметр:
```xml
<add name="DefaultConnection"
     connectionString="Data Source=|DataDirectory|\\dnevnik.db;Version=3;Foreign Keys=True;"
     providerName="System.Data.SQLite" />
```

### Запуск
```bash
dotnet run --project dnevnik.csproj
```

Дополнительные сервисные режимы:
```bash
dotnet run --project dnevnik.csproj -- smoketest
dotnet run --project dnevnik.csproj -- bootstrapadmin
dotnet run --project dnevnik.csproj -- resetdb
```

## Сборка и тестирование
```bash
dotnet build
dotnet test
```

Если возникают ошибки `CS0579` (дубли AssemblyInfo), см. `FIX_TESTS.md`.

## Развертывание
Подробная инструкция: `docs/practice11/04-deployment-guide.md`.

## Внесение вклада
1. Создайте ветку (`feature/*`, `fix/*`, `docs/*`).
2. Соблюдайте `docs/practice11/02-coding-standards.md`.
3. Перед PR выполните `dotnet build` и `dotnet test`.
4. Оформляйте коммиты по Conventional Commits.

## Лицензия
`TODO: указать фактическую лицензию (например, MIT/Apache-2.0/проприетарная)`

## Дополнительная документация
- Руководство разработчика: `docs/practice11/01-developer-guide.md`
- Система справки: `docs/practice11/help/`
- План DR: `docs/practice11/05-disaster-recovery-plan.md`
- Паспорт программы: `docs/practice11/06-program-passport.md`
# dnevnik
