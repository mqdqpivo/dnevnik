# Выкладка на GitHub

Репозиторий уже инициализирован и первый коммит сделан. Осталось создать репозиторий на GitHub и отправить код.

## Шаг 1: Создайте репозиторий на GitHub

1. Откройте https://github.com/new
2. **Repository name:** например `dnevnik` или `dnevnikch`
3. **Description:** по желанию, например «Электронный дневник на C# WinForms и SQLite»
4. Выберите **Public**
5. **Не** ставьте галочки «Add a README», «Add .gitignore», «Choose a license» — у вас уже есть локальный код
6. Нажмите **Create repository**

## Шаг 2: Подключите remote и отправьте код

В терминале из папки проекта выполните (подставьте свой логин и имя репозитория):

```bash
cd /Users/yakush/Desktop/dnevnikchv2/dnevnik

# Подставить YOUR_USERNAME и YOUR_REPO (например: yakush/dnevnik)
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO.git

git push -u origin main
```

Если используете SSH:

```bash
git remote add origin git@github.com:YOUR_USERNAME/YOUR_REPO.git
git push -u origin main
```

При первом `git push` может потребоваться авторизация (логин/пароль или токен, либо SSH-ключ).

После этого проект будет доступен по адресу:  
`https://github.com/YOUR_USERNAME/YOUR_REPO`
