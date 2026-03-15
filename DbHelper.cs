using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SQLite;
using System.Linq;

namespace dnevnik
{
    public class DbHelper
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        public static void CreateDatabase()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    Console.WriteLine("База данных готова к работе (SQLite).");
                    EnsureSchema(connection);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания базы данных: {ex.Message}");
                throw;
            }
        }

        private static void EnsureSchema(SQLiteConnection connection)
        {
            try
            {
                using (var checkCmd = new SQLiteCommand("SELECT name FROM sqlite_master WHERE type='table' AND name='Пользователи'", connection))
                {
                    var exists = checkCmd.ExecuteScalar();
                    if (exists == null)
                    {
                        Console.WriteLine("Схема не найдена. Создаем таблицы...");
                        CreateTables(connection);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка проверки/создания схемы: {ex.Message}");
                throw;
            }
        }

        private static void CreateTables(SQLiteConnection connection)
        {
            // Создаем все таблицы заново (база данных уже пересоздана)

            try
            {
                var createTablesScript = @"
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS [Роли] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
  [Название] TEXT NOT NULL UNIQUE,
  [Описание] TEXT,
  [Дата_создания] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS [Классы] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
  [Название] TEXT NOT NULL UNIQUE,
  [Описание] TEXT,
  [Учебный_год] INTEGER NOT NULL CHECK([Учебный_год] BETWEEN 2000 AND 2100),
  [Дата_создания] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  [Активен] INTEGER NOT NULL DEFAULT 1 CHECK([Активен] IN (0,1))
);

CREATE TABLE IF NOT EXISTS [Предметы] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
  [Название] TEXT NOT NULL UNIQUE,
  [Описание] TEXT,
  [Учебный_год] INTEGER,
  [Дата_создания] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  [Активен] INTEGER NOT NULL DEFAULT 1 CHECK([Активен] IN (0,1))
);

CREATE TABLE IF NOT EXISTS [Пользователи] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
  [Имя] TEXT NOT NULL,
  [Фамилия] TEXT NOT NULL,
  [Отчество] TEXT,
  [Логин] TEXT NOT NULL UNIQUE,
  [Хеш_пароля] TEXT NOT NULL,
  [Email] TEXT NOT NULL UNIQUE,
  [Телефон] TEXT,
  [Дата_создания] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  [Последний_вход] TEXT,
  [RoleId] INTEGER NOT NULL,
  [ClassId] INTEGER,
  [Активен] INTEGER NOT NULL DEFAULT 1 CHECK([Активен] IN (0,1)),
  FOREIGN KEY ([RoleId]) REFERENCES [Роли]([Id]) ON DELETE RESTRICT,
  FOREIGN KEY ([ClassId]) REFERENCES [Классы]([Id]) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS [Предметы_Преподаватели] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
  [SubjectId] INTEGER NOT NULL,
  [TeacherId] INTEGER NOT NULL,
  [Дата_создания] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  [Активен] INTEGER NOT NULL DEFAULT 1 CHECK([Активен] IN (0,1)),
  FOREIGN KEY ([SubjectId]) REFERENCES [Предметы]([Id]) ON DELETE CASCADE,
  FOREIGN KEY ([TeacherId]) REFERENCES [Пользователи]([Id]) ON DELETE CASCADE,
  UNIQUE([SubjectId],[TeacherId])
);

CREATE TABLE IF NOT EXISTS [Расписание] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
  [ClassId] INTEGER NOT NULL,
  [SubjectId] INTEGER NOT NULL,
  [TeacherId] INTEGER NOT NULL,
  [День_недели] INTEGER NOT NULL CHECK([День_недели] BETWEEN 1 AND 7),
  [Время_начала] TEXT NOT NULL,
  [Время_окончания] TEXT NOT NULL,
  [Аудитория] TEXT,
  [Дата_создания] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  [Дата_обновления] TEXT,
  [Активен] INTEGER NOT NULL DEFAULT 1 CHECK([Активен] IN (0,1)),
  FOREIGN KEY ([ClassId]) REFERENCES [Классы]([Id]) ON DELETE CASCADE,
  FOREIGN KEY ([SubjectId]) REFERENCES [Предметы]([Id]) ON DELETE CASCADE,
  FOREIGN KEY ([TeacherId]) REFERENCES [Пользователи]([Id]) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS [Оценки] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
  [StudentId] INTEGER NOT NULL,
  [SubjectId] INTEGER NOT NULL,
  [TeacherId] INTEGER NOT NULL,
  [ClassId] INTEGER NOT NULL,
  [Оценка] INTEGER NOT NULL CHECK([Оценка] BETWEEN 2 AND 5),
  [Тип_оценки] TEXT,
  [Дата_оценки] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  [Комментарий] TEXT,
  [Дата_создания] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  [Активна] INTEGER NOT NULL DEFAULT 1 CHECK([Активна] IN (0,1)),
  FOREIGN KEY ([StudentId]) REFERENCES [Пользователи]([Id]) ON DELETE CASCADE,
  FOREIGN KEY ([SubjectId]) REFERENCES [Предметы]([Id]) ON DELETE CASCADE,
  FOREIGN KEY ([TeacherId]) REFERENCES [Пользователи]([Id]) ON DELETE SET NULL,
  FOREIGN KEY ([ClassId]) REFERENCES [Классы]([Id]) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS [Посещаемость] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
  [StudentId] INTEGER NOT NULL,
  [SubjectId] INTEGER NOT NULL,
  [TeacherId] INTEGER NOT NULL,
  [ClassId] INTEGER NOT NULL,
  [Статус] INTEGER NOT NULL CHECK([Статус] IN (1,2,3)),
  [Причина] TEXT,
  [Дата] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  [Дата_создания] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  [Активна] INTEGER NOT NULL DEFAULT 1 CHECK([Активна] IN (0,1)),
  FOREIGN KEY ([StudentId]) REFERENCES [Пользователи]([Id]) ON DELETE CASCADE,
  FOREIGN KEY ([SubjectId]) REFERENCES [Предметы]([Id]) ON DELETE CASCADE,
  FOREIGN KEY ([TeacherId]) REFERENCES [Пользователи]([Id]) ON DELETE SET NULL,
  FOREIGN KEY ([ClassId]) REFERENCES [Классы]([Id]) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS [Уведомления] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
  [UserId] INTEGER NOT NULL,
  [Заголовок] TEXT NOT NULL,
  [Сообщение] TEXT NOT NULL,
  [Тип] INTEGER NOT NULL CHECK([Тип] IN (1,2,3,4)),
  [ID_связанной_сущности] INTEGER,
  [Тип_связанной_сущности] TEXT,
  [Прочитано] INTEGER NOT NULL DEFAULT 0 CHECK([Прочитано] IN (0,1)),
  [Дата_создания] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  [Дата_прочтения] TEXT,
  FOREIGN KEY ([UserId]) REFERENCES [Пользователи]([Id]) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS [Родители_Дети] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
  [ParentId] INTEGER NOT NULL,
  [ChildId] INTEGER NOT NULL,
  [Родство] TEXT,
  [Дата_создания] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  [Активна] INTEGER NOT NULL DEFAULT 1 CHECK([Активна] IN (0,1)),
  FOREIGN KEY ([ParentId]) REFERENCES [Пользователи]([Id]) ON DELETE CASCADE,
  FOREIGN KEY ([ChildId]) REFERENCES [Пользователи]([Id]) ON DELETE CASCADE,
  UNIQUE([ParentId],[ChildId])
);

CREATE TABLE IF NOT EXISTS [Журнал_действий] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
  [UserId] INTEGER NOT NULL,
  [Действие] TEXT NOT NULL,
  [Описание] TEXT,
  [Тип_сущности] TEXT,
  [EntityId] INTEGER,
  [Старые_значения] TEXT,
  [Новые_значения] TEXT,
  [IP_адрес] TEXT,
  [User_Agent] TEXT,
  [Дата_создания] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY ([UserId]) REFERENCES [Пользователи]([Id]) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS [Резервные_копии] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
  [CreatedById] INTEGER NOT NULL,
  [Имя_файла] TEXT NOT NULL,
  [Путь_к_файлу] TEXT NOT NULL,
  [Размер_файла_байт] INTEGER NOT NULL,
  [Тип_копии] TEXT NOT NULL,
  [Описание] TEXT,
  [Дата_создания] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  [Дата_истечения] TEXT,
  [Дата_обновления] TEXT,
  [Активна] INTEGER NOT NULL DEFAULT 1 CHECK([Активна] IN (0,1)),
  FOREIGN KEY ([CreatedById]) REFERENCES [Пользователи]([Id]) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS [Отчеты] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
  [CreatedById] INTEGER NOT NULL,
  [Название] TEXT NOT NULL,
  [Тип] TEXT NOT NULL,
  [Описание] TEXT,
  [StudentId] INTEGER,
  [ClassId] INTEGER,
  [SubjectId] INTEGER,
  [Дата_с] TEXT,
  [Дата_по] TEXT,
  [Сгенерирован] INTEGER CHECK([Сгенерирован] IN (0,1)),
  [Дата_создания] TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  [Дата_обновления] TEXT,
  [Активен] INTEGER NOT NULL DEFAULT 1 CHECK([Активен] IN (0,1)),
  FOREIGN KEY ([CreatedById]) REFERENCES [Пользователи]([Id]) ON DELETE SET NULL,
  FOREIGN KEY ([StudentId]) REFERENCES [Пользователи]([Id]) ON DELETE CASCADE,
  FOREIGN KEY ([ClassId]) REFERENCES [Классы]([Id]) ON DELETE CASCADE,
  FOREIGN KEY ([SubjectId]) REFERENCES [Предметы]([Id]) ON DELETE SET NULL
);

-- Индексы для ускорения запросов
CREATE INDEX IF NOT EXISTS IX_Users_RoleId ON [Пользователи]([RoleId]);
CREATE INDEX IF NOT EXISTS IX_Users_ClassId ON [Пользователи]([ClassId]);
CREATE INDEX IF NOT EXISTS IX_Schedule_ClassId ON [Расписание]([ClassId]);
CREATE INDEX IF NOT EXISTS IX_Schedule_SubjectId ON [Расписание]([SubjectId]);
CREATE INDEX IF NOT EXISTS IX_Schedule_TeacherId ON [Расписание]([TeacherId]);
CREATE INDEX IF NOT EXISTS IX_Grades_StudentSubject ON [Оценки]([StudentId],[SubjectId]);
CREATE INDEX IF NOT EXISTS IX_Attendance_StudentDate ON [Посещаемость]([StudentId],[Дата]);
CREATE INDEX IF NOT EXISTS IX_Notifications_User ON [Уведомления]([UserId],[Прочитано]);
";

                using (var command = new SQLiteCommand(createTablesScript, connection))
                {
                    command.ExecuteNonQuery();
                }

                Console.WriteLine("Таблицы созданы успешно!");
                
                // Проверяем, есть ли данные в базе
                using (var checkCmd = new SQLiteCommand("SELECT COUNT(*) FROM [Роли]", connection))
                {
                    var count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count == 0)
                    {
                        Console.WriteLine("База данных пуста. Заполняем начальными данными...");
                        SeedData(connection);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания таблиц: {ex.Message}");
                throw;
            }
        }

        private static void SeedData(SQLiteConnection connection)
        {
            // Принудительно пересоздаем данные
            Console.WriteLine("\n=======================================");
            Console.WriteLine("Создание тестовых данных...");
            Console.WriteLine("Это включает:");
            Console.WriteLine("  - Базовые данные (пользователи, классы, предметы)");
            Console.WriteLine("  - Расширенные оценки (15-25 оценок на предмет за 4 месяца)");
            Console.WriteLine("  - Расширенную посещаемость (120 рабочих дней)");
            Console.WriteLine("  - Тестовые отчеты");
            Console.WriteLine("  - Тестовые уведомления");
            Console.WriteLine("=======================================\n");
            
            // Очищаем все таблицы вручную
            try
            {
                Console.WriteLine("Очищаем все таблицы...");
                
                // Отключаем проверки внешних ключей (SQLite)
                ExecuteNonQuery(connection, "PRAGMA foreign_keys = OFF;");
                
                // Удаляем данные из всех таблиц
                var tables = new[] { 
                    "Журнал_действий", "Резервные_копии", "Отчеты", "Родители_Дети", 
                    "Уведомления", "Посещаемость", "Оценки", "Расписание", 
                    "Предметы_Преподаватели", "Пользователи", "Предметы", "Классы", "Роли" 
                };
                
                foreach (var table in tables)
                {
                    try
                    {
                        ExecuteNonQuery(connection, $"DELETE FROM [{table}]");
                        Console.WriteLine($"Очищена таблица {table}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка очистки таблицы {table}: {ex.Message}");
                    }
                }
                
                // В SQLite автоинкремент не требует сброса IDENTITY
                
                // Включаем проверки внешних ключей (SQLite)
                ExecuteNonQuery(connection, "PRAGMA foreign_keys = ON;");
                
                Console.WriteLine("Все таблицы очищены и IDENTITY сброшены");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при очистке таблиц: {ex.Message}");
            }
            
            Console.WriteLine("Заполняем базу данных начальными данными...");

            try
            {
                // Вставка ролей
                var insertRoles = @"
                    INSERT INTO [Роли] ([Название], [Описание]) VALUES 
                    ('Администратор', 'Полный доступ к системе'),
                    ('Преподаватель', 'Доступ к оценкам и посещаемости'),
                    ('Студент', 'Просмотр своих оценок и расписания'),
                    ('Родитель', 'Просмотр оценок и посещаемости ребенка')
                ";
                ExecuteNonQuery(connection, insertRoles);

                // Вставка классов (1А-11А, 1Б-9Б)
                Console.WriteLine("Заполняем классы...");
                var insertClasses = @"
                    INSERT INTO [Классы] ([Название], [Описание], [Учебный_год]) VALUES ";
                
                var classValues = new List<string>();
                for (int i = 1; i <= 11; i++)
                {
                    classValues.Add($"('{i}А', '{i} класс А', {DateTime.Now.Year})");
                    if (i <= 9)
                    {
                        classValues.Add($"('{i}Б', '{i} класс Б', {DateTime.Now.Year})");
                    }
                }
                insertClasses += string.Join(", ", classValues) + ";";
                Console.WriteLine($"Создаем {classValues.Count} классов: {string.Join(", ", classValues.Select(v => v.Split('\'')[1]))}");
                ExecuteNonQuery(connection, insertClasses);

                // Вставка предметов
                var insertSubjects = @"
                    INSERT INTO [Предметы] ([Название], [Описание], [Учебный_год]) VALUES 
                    ('Математика', 'Алгебра и геометрия', 2024),
                    ('Русский язык', 'Русский язык и литература', 2024),
                    ('Физика', 'Физика и астрономия', 2024),
                    ('Химия', 'Химия и биология', 2024),
                    ('История', 'История России и мира', 2024),
                    ('География', 'География и экономика', 2024),
                    ('Английский язык', 'Иностранный язык', 2024),
                    ('Информатика', 'Информатика и программирование', 2024),
                    ('Физкультура', 'Физическая культура', 2024),
                    ('ИЗО', 'Изобразительное искусство', 2024),
                    ('Музыка', 'Музыка и пение', 2024),
                    ('Технология', 'Трудовое обучение', 2024)
                ";
                ExecuteNonQuery(connection, insertSubjects);

                // Создание администратора
                var adminPassword = BCrypt.Net.BCrypt.HashPassword("admin123");
                var insertAdmin = $@"
                    INSERT INTO [Пользователи] ([Имя], [Фамилия], [Отчество], [Логин], [Хеш_пароля], [Email], [Телефон], [RoleId], [ClassId]) 
                    VALUES ('Админ', 'Админов', 'Админович', 'admin', '{adminPassword}', 'admin@school.ru', '+7(495)123-45-67', 1, NULL)
                ";
                ExecuteNonQuery(connection, insertAdmin);

                // Определяем пароли для всех ролей
                var studentPassword = BCrypt.Net.BCrypt.HashPassword("student123");
                var parentPassword = BCrypt.Net.BCrypt.HashPassword("parent123");
                var teacherPassword = BCrypt.Net.BCrypt.HashPassword("teacher123");

                // Получаем ID классов
                var classIds = new List<int>();
                using (var command = new SQLiteCommand("SELECT Id FROM [Классы] ORDER BY Id", connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            classIds.Add(reader.GetInt32("Id"));
                        }
                    }
                }

                int studentId = 0;
                int totalUsers = 0; // Счетчик для ограничения до 500 пользователей
                
                foreach (var classId in classIds)
                {
                    // Создаем учеников для всех классов, но ограничиваем общее количество
                    int studentsPerClass = 15; // 15 учеников на класс
                    
                    // Проверяем, не превысим ли лимит в 500 пользователей
                    if (totalUsers + (studentsPerClass * 2) > 500) 
                    {
                        studentsPerClass = Math.Max(0, (500 - totalUsers) / 2);
                    }
                    
                    Console.WriteLine($"Обрабатываем класс ID {classId}, totalUsers: {totalUsers}, studentsPerClass: {studentsPerClass}");
                    
                    if (studentsPerClass <= 0) 
                    {
                        Console.WriteLine($"Прерываем создание учеников на классе ID {classId} - достигнут лимит пользователей");
                        break;
                    }
                    for (int i = 0; i < studentsPerClass; i++)
                    {
                        studentId++;
                        totalUsers += 2; // Студент + родитель
                        
                        var studentFirstName = studentFirstNames[random.Next(studentFirstNames.Length)];
                        var studentLastName = studentLastNames[random.Next(studentLastNames.Length)];
                        var studentMiddleName = studentMiddleNames[random.Next(studentMiddleNames.Length)];
                        var studentLogin = $"student_{classId}_{i + 1:D2}";
                        var studentEmail = $"student{classId}_{i + 1:D2}@class{classId}.school.ru";
                        var studentPhone = $"+7(495){random.Next(100, 999)}-{random.Next(10, 99)}-{random.Next(10, 99)}";

                        // Создание студента
                        var insertStudent = $@"
                            INSERT INTO [Пользователи] ([Имя], [Фамилия], [Отчество], [Логин], [Хеш_пароля], [Email], [Телефон], [RoleId], [ClassId]) 
                            VALUES ('{studentFirstName}', '{studentLastName}', '{studentMiddleName}', '{studentLogin}', '{studentPassword}', '{studentEmail}', '{studentPhone}', 3, {classId});
                        ";
                        ExecuteNonQuery(connection, insertStudent);

                        // Получаем ID созданного студента
                        int currentStudentId;
                        using (var command = new SQLiteCommand("SELECT last_insert_rowid()", connection))
                        {
                            currentStudentId = Convert.ToInt32(command.ExecuteScalar());
                        }

                        // Создание родителя
                        var parentFirstName = parentFirstNames[random.Next(parentFirstNames.Length)];
                        var parentLastName = studentLastName; // Родитель и ребенок имеют одну фамилию
                        var parentMiddleName = parentMiddleNames[random.Next(parentMiddleNames.Length)];
                        var parentLogin = $"parent_{classId}_{i + 1:D2}";
                        var parentEmail = $"parent{classId}_{i + 1:D2}@class{classId}.school.ru";
                        var parentPhone = $"+7(495){random.Next(100, 999)}-{random.Next(10, 99)}-{random.Next(10, 99)}";

                        var insertParent = $@"
                            INSERT INTO [Пользователи] ([Имя], [Фамилия], [Отчество], [Логин], [Хеш_пароля], [Email], [Телефон], [RoleId], [ClassId]) 
                            VALUES ('{parentFirstName}', '{parentLastName}', '{parentMiddleName}', '{parentLogin}', '{parentPassword}', '{parentEmail}', '{parentPhone}', 4, NULL);
                        ";
                        ExecuteNonQuery(connection, insertParent);

                        // Связываем родителя и ребенка
                        // Получаем ID созданного родителя
                        int parentId;
                        using (var command = new SQLiteCommand("SELECT last_insert_rowid()", connection))
                        {
                            parentId = Convert.ToInt32(command.ExecuteScalar());
                        }
                        
                        var insertParentChild = $@"
                            INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство]) 
                            VALUES ({parentId}, {currentStudentId}, 'Родитель')
                        ";
                        ExecuteNonQuery(connection, insertParentChild);
                    }
                }

                // Создание преподавателей (делаем это ДО создания учеников/родителей, чтобы корректно связать)
                var teacherFirstNames = new[] { "Александр", "Анна", "Владимир", "Елена", "Дмитрий", "Ольга", "Сергей", "Татьяна", "Андрей", "Наталья", "Михаил", "Ирина", "Николай", "Светлана", "Павел" };
                var teacherLastNames = new[] { "Иванов", "Петров", "Сидоров", "Козлов", "Морозов", "Волков", "Соколов", "Лебедев", "Новиков", "Федоров", "Морозов", "Петров", "Волков", "Соловьев", "Васильев" };
                var teacherMiddleNames = new[] { "Александрович", "Антонович", "Владимирович", "Евгеньевич", "Дмитриевич", "Олегович", "Сергеевич", "Андреевич", "Михайлович", "Николаевич", "Александровна", "Антоновна", "Владимировна", "Евгеньевна", "Дмитриевна" };

                for (int i = 0; i < 15; i++)
                {
                    var teacherFirstName = teacherFirstNames[i];
                    var teacherLastName = teacherLastNames[i];
                    var teacherMiddleName = teacherMiddleNames[i];
                    var teacherLogin = $"teacher_{i + 1}";
                    var teacherEmail = $"teacher{i + 1}@school.ru";
                    var teacherPhone = $"+7(495){random.Next(100, 999)}-{random.Next(10, 99)}-{random.Next(10, 99)}";

                    var insertTeacher = $@"
                        INSERT INTO [Пользователи] ([Имя], [Фамилия], [Отчество], [Логин], [Хеш_пароля], [Email], [Телефон], [RoleId], [ClassId]) 
                        VALUES ('{teacherFirstName}', '{teacherLastName}', '{teacherMiddleName}', '{teacherLogin}', '{teacherPassword}', '{teacherEmail}', '{teacherPhone}', 2, NULL)
                    ";
                    ExecuteNonQuery(connection, insertTeacher);
                }

                // Получаем фактические ID преподавателей
                var teacherIds = new List<int>();
                using (var command = new SQLiteCommand("SELECT Id FROM [Пользователи] WHERE RoleId = 2 ORDER BY Id", connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        teacherIds.Add(reader.GetInt32("Id"));
                    }
                }

                // Связываем преподавателей с предметами
                var subjectIds = new List<int>();
                using (var command = new SQLiteCommand("SELECT Id FROM [Предметы] ORDER BY Id", connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            subjectIds.Add(reader.GetInt32("Id"));
                        }
                    }
                }

                // Распределяем предметы между преподавателями
                var teacherIdToSubjects = new Dictionary<int, List<int>>();
                foreach (var teacherId in teacherIds)
                {
                    var subjectsForTeacher = subjectIds.OrderBy(x => random.Next()).Take(random.Next(2, 5)).ToList();
                    teacherIdToSubjects[teacherId] = subjectsForTeacher.ToList();
                    foreach (var subjectId in subjectsForTeacher)
                    {
                        var insertSubjectTeacher = $@"
                            INSERT INTO [Предметы_Преподаватели] ([SubjectId], [TeacherId]) 
                            VALUES ({subjectId}, {teacherId})
                        ";
                        ExecuteNonQuery(connection, insertSubjectTeacher);
                    }
                }

                // Создание расписания
                var dayNames = new[] { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница" };
                var timeSlots = new[] { 
                    new { Start = "08:00", End = "08:45" },
                    new { Start = "09:00", End = "09:45" },
                    new { Start = "10:00", End = "10:45" },
                    new { Start = "11:00", End = "11:45" },
                    new { Start = "12:00", End = "12:45" },
                    new { Start = "13:00", End = "13:45" },
                    new { Start = "14:00", End = "14:45" }
                };

                foreach (var classId in classIds)
                {
                    for (int day = 1; day <= 5; day++)
                    {
                        var lessonsPerDay = random.Next(5, 8);
                        var selectedTimeSlots = timeSlots.OrderBy(x => random.Next()).Take(lessonsPerDay).OrderBy(x => x.Start).ToList();
                        
                        foreach (var timeSlot in selectedTimeSlots)
                        {
                            var teacherId = teacherIds[random.Next(teacherIds.Count)];
                            // стараемся выбирать предмет из списка предметов данного преподавателя
                            var possibleSubjects = teacherIdToSubjects.ContainsKey(teacherId) && teacherIdToSubjects[teacherId].Count > 0
                                ? teacherIdToSubjects[teacherId]
                                : subjectIds;
                            var subjectId = possibleSubjects[random.Next(possibleSubjects.Count)];
                            
                            var insertSchedule = $@"
                                INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания], [Аудитория]) 
                                VALUES ({classId}, {subjectId}, {teacherId}, {day}, '{timeSlot.Start}', '{timeSlot.End}', 'Ауд. {random.Next(100, 200)}')
                            ";
                            ExecuteNonQuery(connection, insertSchedule);
                        }
                    }
                }

                // Создание оценок
                var gradeTypes = new[] { "Контрольная", "Самостоятельная", "Домашняя работа", "Устный ответ", "Проект" };
                
                // Получаем всех студентов
                var allStudentIds = new List<int>();
                using (var command = new SQLiteCommand("SELECT Id FROM [Пользователи] WHERE RoleId = 3 ORDER BY Id", connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            allStudentIds.Add(reader.GetInt32("Id"));
                        }
                    }
                }

                foreach (var currentStudentId in allStudentIds)
                {
                    // Получаем класс студента
                    int studentClassId;
                    using (var command = new SQLiteCommand($"SELECT ClassId FROM [Пользователи] WHERE Id = {currentStudentId}", connection))
                    {
                        studentClassId = Convert.ToInt32(command.ExecuteScalar());
                    }

                    // Создаем оценки для каждого предмета
                    foreach (var subjectId in subjectIds)
                    {
                        var numberOfGrades = random.Next(3, 8);
                        for (int i = 0; i < numberOfGrades; i++)
                        {
                            var grade = random.Next(2, 6); // Оценки от 2 до 5
                            var gradeType = gradeTypes[random.Next(gradeTypes.Length)];
                            var gradeDate = DateTime.Now.AddDays(-random.Next(1, 30));
                            var teacherId = GetRandomTeacherForSubject(connection, subjectId, teacherIds);
                            
                            var insertGrade = $@"
                                INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Тип_оценки], [Дата_оценки]) 
                                VALUES ({currentStudentId}, {subjectId}, {teacherId}, {studentClassId}, {grade}, '{gradeType}', '{gradeDate:yyyy-MM-dd}')
                            ";
                            ExecuteNonQuery(connection, insertGrade);
                        }
                    }
                }

                // Создание посещаемости (только одна запись на студента в день)
                foreach (var currentStudentId in allStudentIds)
                {
                    // Получаем класс студента
                    int studentClassId;
                    using (var command = new SQLiteCommand($"SELECT ClassId FROM [Пользователи] WHERE Id = {currentStudentId}", connection))
                    {
                        studentClassId = Convert.ToInt32(command.ExecuteScalar());
                    }

                    // Создаем записи посещаемости за последние 30 дней
                    for (int day = 1; day <= 30; day++)
                    {
                        var attendanceDate = DateTime.Now.AddDays(-day);
                        var status = random.Next(1, 4); // 1-присутствовал, 2-отсутствовал, 3-опоздал
                        var subjectId = subjectIds[random.Next(subjectIds.Count)];
                        var teacherId = GetRandomTeacherForSubject(connection, subjectId, teacherIds);
                        
                        var reason = status == 2 ? (random.Next(2) == 0 ? "Болезнь" : "Семейные обстоятельства") : "";
                        
                        var insertAttendance = $@"
                            INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Причина], [Дата]) 
                            VALUES ({currentStudentId}, {subjectId}, {teacherId}, {studentClassId}, {status}, '{reason}', '{attendanceDate:yyyy-MM-dd}')
                        ";
                        ExecuteNonQuery(connection, insertAttendance);
                    }
                }

                // Удаляем дубликаты посещаемости (оставляем только одну запись на студента в день)
                ExecuteNonQuery(connection, @"
                    WITH DuplicateAttendance AS (
                        SELECT Id, ROW_NUMBER() OVER (PARTITION BY StudentId, CAST(Дата AS DATE) ORDER BY Id) as rn
                        FROM [Посещаемость]
                    )
                    DELETE FROM [Посещаемость] 
                    WHERE Id IN (SELECT Id FROM DuplicateAttendance WHERE rn > 1)
                ");

                // Удаляем классы без учеников
                ExecuteNonQuery(connection, @"
                    DELETE FROM [Классы] 
                    WHERE Id NOT IN (SELECT DISTINCT ClassId FROM [Пользователи] WHERE ClassId IS NOT NULL)
                ");

                // Удаляем связанные записи для удаленных классов
                ExecuteNonQuery(connection, @"
                    DELETE FROM [Расписание] 
                    WHERE ClassId NOT IN (SELECT Id FROM [Классы])
                ");

                ExecuteNonQuery(connection, @"
                    DELETE FROM [Предметы_Преподаватели] 
                    WHERE SubjectId NOT IN (SELECT Id FROM [Предметы])
                ");

                // Создание расширенных тестовых данных - больше оценок за весь год
                Console.WriteLine("\n--- Создание расширенных тестовых данных ---");
                CreateExtendedTestData(connection, allStudentIds, subjectIds, teacherIds, classIds);

                Console.WriteLine("\n✅ ВСЕ ТЕСТОВЫЕ ДАННЫЕ УСПЕШНО СОЗДАНЫ!");
                Console.WriteLine("=======================================\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка заполнения данных: {ex.Message}");
                throw;
            }
        }

        private static void CreateExtendedTestData(SQLiteConnection connection, List<int> allStudentIds, List<int> subjectIds, List<int> teacherIds, List<int> classIds)
        {
            try
            {
                var gradeTypes = new[] { "Контрольная", "Самостоятельная", "Домашняя работа", "Устный ответ", "Проект", "Лабораторная", "Творческая работа", "Тест" };
                
                // Расширяем оценки - добавляем оценки за последние 4 месяца
                Console.WriteLine("Создаём расширенные оценки (за 4 месяца)...");
                foreach (var currentStudentId in allStudentIds)
                {
                    int studentClassId;
                    using (var command = new SQLiteCommand($"SELECT ClassId FROM [Пользователи] WHERE Id = {currentStudentId}", connection))
                    {
                        studentClassId = Convert.ToInt32(command.ExecuteScalar());
                    }

                    // Создаем оценки за последние 4 месяца (120 дней)
                    foreach (var subjectId in subjectIds)
                    {
                        var numberOfGrades = random.Next(15, 25); // Больше оценок
                        for (int i = 0; i < numberOfGrades; i++)
                        {
                            var grade = random.Next(2, 6); // Оценки от 2 до 5
                            var gradeType = gradeTypes[random.Next(gradeTypes.Length)];
                            var gradeDate = DateTime.Now.AddDays(-random.Next(1, 120)); // За последние 4 месяца
                            var teacherId = teacherIds[random.Next(teacherIds.Count)];
                            
                            var insertGrade = $@"
                                INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Тип_оценки], [Дата_оценки], [Комментарий]) 
                                VALUES ({currentStudentId}, {subjectId}, {teacherId}, {studentClassId}, {grade}, '{gradeType}', '{gradeDate:yyyy-MM-dd}', 
                                        CASE WHEN {grade} >= 4 THEN 'Отлично!' WHEN {grade} = 3 THEN 'Хорошо' ELSE 'Нужно подтянуть' END)
                            ";
                            ExecuteNonQuery(connection, insertGrade);
                        }
                    }
                }

                // Расширяем посещаемость - за последние 4 месяца
                Console.WriteLine("Создаём расширенную посещаемость (за 4 месяца)...");
                foreach (var currentStudentId in allStudentIds)
                {
                    int studentClassId;
                    using (var command = new SQLiteCommand($"SELECT ClassId FROM [Пользователи] WHERE Id = {currentStudentId}", connection))
                    {
                        studentClassId = Convert.ToInt32(command.ExecuteScalar());
                    }

                    // Создаем записи посещаемости за последние 120 дней (4 месяца)
                    for (int day = 1; day <= 120; day++)
                    {
                        var attendanceDate = DateTime.Now.AddDays(-day);
                        
                        // Пропускаем выходные (суббота=6, воскресенье=7 в SQLite, 0=воскресенье, 6=суббота)
                        var dayOfWeek = (int)attendanceDate.DayOfWeek;
                        if (dayOfWeek == 0 || dayOfWeek == 6) continue; // Пропускаем выходные
                        
                        var status = random.Next(1, 4); // 1-присутствовал, 2-отсутствовал, 3-опоздал
                        var subjectId = subjectIds[random.Next(subjectIds.Count)];
                        var teacherId = teacherIds[random.Next(teacherIds.Count)];
                        
                        var reason = status == 2 ? (random.Next(2) == 0 ? "Болезнь" : "Семейные обстоятельства") : "";
                        
                        var insertAttendance = $@"
                            INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Причина], [Дата]) 
                            VALUES ({currentStudentId}, {subjectId}, {teacherId}, {studentClassId}, {status}, '{reason}', '{attendanceDate:yyyy-MM-dd}')
                        ";
                        ExecuteNonQuery(connection, insertAttendance);
                    }
                }

                // Создаем тестовые отчеты
                Console.WriteLine("Создаём тестовые отчеты...");
                CreateTestReports(connection, allStudentIds, teacherIds, classIds);
                
                // Создаем уведомления
                Console.WriteLine("Создаём тестовые уведомления...");
                CreateTestNotifications(connection, allStudentIds);
                
                Console.WriteLine("Расширенные тестовые данные созданы!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания расширенных тестовых данных: {ex.Message}");
            }
        }

        private static int GetRandomTeacherForSubject(SQLiteConnection connection, int subjectId, List<int> fallbackTeacherIds)
        {
            try
            {
                var teacherIds = new List<int>();
                using (var cmd = new SQLiteCommand("SELECT [TeacherId] FROM [Предметы_Преподаватели] WHERE [SubjectId] = @s ORDER BY RANDOM()", connection))
                {
                    cmd.Parameters.AddWithValue("@s", subjectId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            teacherIds.Add(Convert.ToInt32(reader[0]));
                        }
                    }
                }
                if (teacherIds.Count > 0)
                {
                    return teacherIds[random.Next(teacherIds.Count)];
                }
            }
            catch { }
            return fallbackTeacherIds[random.Next(fallbackTeacherIds.Count)];
        }

        private static void CreateTestReports(SQLiteConnection connection, List<int> allStudentIds, List<int> teacherIds, List<int> classIds)
        {
            try
            {
                // Типы отчетов
                var reportTypes = new[] { "Успеваемость", "Посещаемость", "Итоговый", "Промежуточный", "Четвертной" };
                
                // Получаем ID администратора
                int adminId;
                using (var cmd = new SQLiteCommand("SELECT Id FROM [Пользователи] WHERE [Логин] = 'admin'", connection))
                {
                    adminId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Определяем даты отчетов
                var reportDateFrom = DateTime.Now.AddMonths(-3).ToString("yyyy-MM-dd");
                var reportDateTo = DateTime.Now.ToString("yyyy-MM-dd");

                // Создаем отчеты для каждого класса
                foreach (var classId in classIds)
                {
                    
                    var insertReport = $@"
                        INSERT INTO [Отчеты] ([CreatedById], [Название], [Тип], [Описание], [ClassId], [Дата_с], [Дата_по], [Сгенерирован], [Активен])
                        VALUES ({adminId}, 'Отчет по успеваемости класса за I четверть', 'Успеваемость', 
                                'Детальный отчет по успеваемости и посещаемости учащихся класса', {classId}, 
                                '{reportDateFrom}', '{reportDateTo}', 1, 1)
                    ";
                    ExecuteNonQuery(connection, insertReport);
                    
                    // Отчет по посещаемости
                    insertReport = $@"
                        INSERT INTO [Отчеты] ([CreatedById], [Название], [Тип], [Описание], [ClassId], [Дата_с], [Дата_по], [Сгенерирован], [Активен])
                        VALUES ({adminId}, 'Отчет по посещаемости класса', 'Посещаемость', 
                                'Отчет об отсутствиях и опозданиях учащихся', {classId}, 
                                '{reportDateFrom}', '{reportDateTo}', 1, 1)
                    ";
                    ExecuteNonQuery(connection, insertReport);
                }
                
                // Создаем индивидуальные отчеты для нескольких студентов
                var selectedStudents = allStudentIds.Take(10).ToList();
                foreach (var studentId in selectedStudents)
                {
                    // Получаем класс студента
                    int studentClassId;
                    using (var command = new SQLiteCommand($"SELECT ClassId FROM [Пользователи] WHERE Id = {studentId}", connection))
                    {
                        studentClassId = Convert.ToInt32(command.ExecuteScalar());
                    }
                    
                    // Индивидуальный отчет по успеваемости
                    var insertReport = $@"
                        INSERT INTO [Отчеты] ([CreatedById], [Название], [Тип], [Описание], [StudentId], [ClassId], [Дата_с], [Дата_по], [Сгенерирован], [Активен])
                        VALUES ({adminId}, 'Индивидуальный отчет успеваемости', 'Итоговый', 
                                'Подробный отчет по успеваемости ученика за четверть', {studentId}, {studentClassId},
                                '{reportDateFrom}', '{reportDateTo}', 1, 1)
                    ";
                    ExecuteNonQuery(connection, insertReport);
                }
                
                Console.WriteLine($"Создано отчетов: {classIds.Count * 2 + selectedStudents.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания тестовых отчетов: {ex.Message}");
            }
        }

        private static void CreateTestNotifications(SQLiteConnection connection, List<int> allStudentIds)
        {
            try
            {
                var notificationTitles = new[] 
                { 
                    "Новая оценка", 
                    "Контрольная работа", 
                    "Родительское собрание", 
                    "Важное объявление" 
                };
                
                var notificationMessages = new[]
                {
                    "У вас появилась новая оценка",
                    "Напоминание о предстоящей контрольной работе",
                    "Уведомление о родительском собрании",
                    "Важная информация для всех учащихся"
                };
                
                // Создаем уведомления для администратора
                int adminId;
                using (var cmd = new SQLiteCommand("SELECT Id FROM [Пользователи] WHERE [Логин] = 'admin'", connection))
                {
                    adminId = Convert.ToInt32(cmd.ExecuteScalar());
                }
                
                // Создаем 5 уведомлений для admin
                for (int i = 0; i < 5; i++)
                {
                    var insertNotification = $@"
                        INSERT INTO [Уведомления] ([UserId], [Заголовок], [Сообщение], [Тип], [Прочитано], [Дата_создания])
                        VALUES ({adminId}, '{notificationTitles[i % notificationTitles.Length]}', 
                                '{notificationMessages[i % notificationMessages.Length]}', 
                                {random.Next(1, 5)}, 0, datetime('now', '-' || {i} || ' days'))
                    ";
                    ExecuteNonQuery(connection, insertNotification);
                }
                
                // Создаем уведомления для случайных студентов
                var selectedStudents = allStudentIds.OrderBy(x => random.Next()).Take(20).ToList();
                foreach (var studentId in selectedStudents)
                {
                    var notificationType = random.Next(1, 5);
                    var insertNotification = $@"
                        INSERT INTO [Уведомления] ([UserId], [Заголовок], [Сообщение], [Тип], [Прочитано], [Дата_создания])
                        VALUES ({studentId}, '{notificationTitles[random.Next(notificationTitles.Length)]}', 
                                '{notificationMessages[random.Next(notificationMessages.Length)]}', 
                                {notificationType}, 0, datetime('now', '-' || {random.Next(0, 10)} || ' days'))
                    ";
                    ExecuteNonQuery(connection, insertNotification);
                }
                
                Console.WriteLine($"Создано уведомлений: {5 + selectedStudents.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания уведомлений: {ex.Message}");
            }
        }

        private static Random random = new Random();
        private static string studentPassword = BCrypt.Net.BCrypt.HashPassword("student123");
        private static string parentPassword = BCrypt.Net.BCrypt.HashPassword("parent123");

        private static string[] studentFirstNames = new[] { "Александр", "Анна", "Владимир", "Елена", "Дмитрий", "Ольга", "Сергей", "Татьяна", "Андрей", "Наталья", "Михаил", "Ирина", "Николай", "Светлана", "Павел", "Мария", "Алексей", "Екатерина", "Иван", "Юлия" };
        private static string[] studentLastNames = new[] { "Иванов", "Петров", "Сидоров", "Козлов", "Морозов", "Волков", "Соколов", "Лебедев", "Новиков", "Федоров", "Морозов", "Петров", "Волков", "Соловьев", "Васильев", "Смирнов", "Попов", "Соколов", "Михайлов", "Новиков" };
        private static string[] studentMiddleNames = new[] { "Александрович", "Антонович", "Владимирович", "Евгеньевич", "Дмитриевич", "Олегович", "Сергеевич", "Андреевич", "Михайлович", "Николаевич", "Александровна", "Антоновна", "Владимировна", "Евгеньевна", "Дмитриевна", "Олеговна", "Сергеевна", "Андреевна", "Михайловна", "Николаевна" };
        private static string[] parentFirstNames = new[] { "Александр", "Анна", "Владимир", "Елена", "Дмитрий", "Ольга", "Сергей", "Татьяна", "Андрей", "Наталья", "Михаил", "Ирина", "Николай", "Светлана", "Павел" };
        private static string[] parentLastNames = new[] { "Иванов", "Петров", "Сидоров", "Козлов", "Морозов", "Волков", "Соколов", "Лебедев", "Новиков", "Федоров", "Морозов", "Петров", "Волков", "Соловьев", "Васильев" };
        private static string[] parentMiddleNames = new[] { "Александрович", "Антонович", "Владимирович", "Евгеньевич", "Дмитриевич", "Олегович", "Сергеевич", "Андреевич", "Михайлович", "Николаевич", "Александровна", "Антоновна", "Владимировна", "Евгеньевна", "Дмитриевна" };

        private static void ExecuteNonQuery(SQLiteConnection connection, string query)
        {
            using (var command = new SQLiteCommand(query, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        public static CurrentUser? AuthenticateUser(string login, string password)
        {
            try
            {
                var query = @"
                    SELECT u.[Id], u.[Имя], u.[Фамилия], u.[Отчество], u.[Логин], u.[Email], u.[Телефон], 
                           u.[RoleId], r.[Название] as [Роль], u.[ClassId], c.[Название] as [Класс], u.[Активен], u.[Хеш_пароля]
                    FROM [Пользователи] u
                    INNER JOIN [Роли] r ON u.[RoleId] = r.[Id]
                    LEFT JOIN [Классы] c ON u.[ClassId] = c.[Id]
                    WHERE LOWER(TRIM(u.[Логин])) = LOWER(@login) AND u.[Активен] = 1
                ";

                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", login);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var user = new CurrentUser
                                {
                                    Id = reader.GetInt32("Id"),
                                    Имя = reader.GetString("Имя"),
                                    Фамилия = reader.GetString("Фамилия"),
                                    Отчество = reader.IsDBNull("Отчество") ? "" : reader.GetString("Отчество"),
                                    Логин = reader.GetString("Логин"),
                                    Email = reader.GetString("Email"),
                                    Телефон = reader.IsDBNull("Телефон") ? "" : reader.GetString("Телефон"),
                                    RoleId = reader.GetInt32("RoleId"),
                                    Роль = reader.GetString("Роль"),
                                    ClassId = reader.IsDBNull("ClassId") ? null : reader.GetInt32("ClassId"),
                                    Класс = reader.IsDBNull("Класс") ? "" : reader.GetString("Класс"),
                                    Активен = Convert.ToBoolean(reader["Активен"])
                                };

                                // Получаем хеш пароля из того же запроса
                                var passwordHash = reader.GetString("Хеш_пароля");
                                
                                if (BCrypt.Net.BCrypt.Verify(password, passwordHash))
                                {
                                    // Обновляем время последнего входа
                                    UpdateLastLogin(user.Id);
                                    return user;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка авторизации: {ex.Message}");
            }
            
            return null;
        }

        private static void UpdateLastLogin(int userId)
        {
            try
            {
                var query = "UPDATE [Пользователи] SET [Последний_вход] = CURRENT_TIMESTAMP WHERE [Id] = @id";
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", userId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновления времени входа: {ex.Message}");
            }
        }

        public static void ResetDatabase()
        {
            try
            {
                throw new NotSupportedException("Сброс базы данных не поддерживается для SQLite в этом режиме. Используйте существующую БД.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сброса базы данных: {ex.Message}");
                throw;
            }
        }

        // Метод для принудительного пересоздания базы данных
        public static void ForceResetDatabase()
        {
            Console.WriteLine("Принудительно пересоздаем базу данных...");
            ResetDatabase();
        }

        public static void LogAction(int userId, string action, string description, string? entityType = null, int? entityId = null, string? oldValues = null, string? newValues = null)
        {
            try
            {
                var query = @"
                    INSERT INTO [Журнал_действий] ([UserId], [Действие], [Описание], [Тип_сущности], [EntityId], [Старые_значения], [Новые_значения], [IP_адрес], [Дата_создания]) 
                    VALUES (@userId, @action, @description, @entityType, @entityId, @oldValues, @newValues, @ipAddress, CURRENT_TIMESTAMP)";

                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userId);
                        command.Parameters.AddWithValue("@action", action);
                        command.Parameters.AddWithValue("@description", description);
                        command.Parameters.AddWithValue("@entityType", entityType ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@entityId", entityId ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@oldValues", oldValues ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@newValues", newValues ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@ipAddress", "127.0.0.1"); // Локальный IP
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка логирования действия: {ex.Message}");
            }
        }

        public static void CreateNotification(int userId, string title, string message, int type, int? relatedEntityId = null, string? relatedEntityType = null)
        {
            try
            {
                var query = @"
                    INSERT INTO [Уведомления] ([UserId], [Заголовок], [Сообщение], [Тип], [ID_связанной_сущности], [Тип_связанной_сущности], [Дата_создания]) 
                    VALUES (@userId, @title, @message, @type, @relatedEntityId, @relatedEntityType, CURRENT_TIMESTAMP)";

                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userId);
                        command.Parameters.AddWithValue("@title", title);
                        command.Parameters.AddWithValue("@message", message);
                        command.Parameters.AddWithValue("@type", type);
                        command.Parameters.AddWithValue("@relatedEntityId", relatedEntityId ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@relatedEntityType", relatedEntityType ?? (object)DBNull.Value);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания уведомления: {ex.Message}");
            }
        }
    }
}