using System;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Регрессионное тестирование
    /// Проверка, что изменения не сломали существующую функциональность
    /// Включает тесты для ранее найденных и исправленных багов
    /// </summary>
    public class Regression_CoreFunctionalityTests : IDisposable
    {
        public Regression_CoreFunctionalityTests()
        {
            TestHelpers.SetupTestDatabase();
        }

        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }

        #region Регрессия: Аутентификация

        [Fact]
        public void Regression_Auth_PasswordWithSpecialChars()
        {
            // Баг: пароли со спецсимволами не работали
            var password = "P@ss!w0rd#$%";
            TestHelpers.CreateTestUser("special_pass_user", password, 3);
            
            var user = DbHelper.AuthenticateUser("special_pass_user", password);
            Assert.NotNull(user);
        }

        [Fact]
        public void Regression_Auth_UnicodePassword()
        {
            // Баг: пароли с кириллицей не работали
            var password = "Пароль123";
            TestHelpers.CreateTestUser("unicode_pass_user", password, 3);
            
            var user = DbHelper.AuthenticateUser("unicode_pass_user", password);
            Assert.NotNull(user);
        }

        [Fact]
        public void Regression_Auth_LongPassword()
        {
            // Баг: длинные пароли обрезались
            var password = new string('a', 100);
            TestHelpers.CreateTestUser("long_pass_user", password, 3);
            
            var user = DbHelper.AuthenticateUser("long_pass_user", password);
            Assert.NotNull(user);
        }

        [Fact]
        public void Regression_Auth_CaseSensitivePassword()
        {
            // Баг: пароли были регистронезависимыми
            TestHelpers.CreateTestUser("case_pass_user", "Password123", 3);
            
            var user = DbHelper.AuthenticateUser("case_pass_user", "password123");
            Assert.Null(user); // Должен быть null, т.к. регистр важен
        }

        [Fact]
        public void Regression_Auth_EmptyStringPassword()
        {
            // Баг: пустой пароль позволял войти
            TestHelpers.CreateTestUser("empty_pass_test", "realpassword", 3);
            
            var user = DbHelper.AuthenticateUser("empty_pass_test", "");
            Assert.Null(user);
        }

        #endregion

        #region Регрессия: Оценки

        [Fact]
        public void Regression_Grades_MultipleGradesSameDay()
        {
            // Баг: нельзя было выставить несколько оценок в один день
            var classId = TestHelpers.CreateTestClass("RegGradeClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("RegGradeSubject");
            var teacherId = TestHelpers.CreateTestUser("reg_grade_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("reg_grade_student", "pass123", 3, classId);

            // Выставляем несколько оценок в один день
            for (int i = 0; i < 3; i++)
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Тип_оценки], [Дата_оценки])
                      VALUES (@studentId, @subjectId, @teacherId, @classId, @grade, @type, date('now'))",
                    ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId),
                    ("@classId", classId), ("@grade", (i % 4) + 2), ("@type", $"Тип{i}"));
            }

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(3, Convert.ToInt32(count));
        }

        [Fact]
        public void Regression_Grades_UpdateDoesNotCreateDuplicate()
        {
            // Баг: обновление оценки создавало дубликат
            var classId = TestHelpers.CreateTestClass("RegUpdateClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("RegUpdateSubject");
            var teacherId = TestHelpers.CreateTestUser("reg_update_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("reg_update_student", "pass123", 3, classId);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 3, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            // Обновляем оценку
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Оценки] SET [Оценка] = 5 WHERE [StudentId] = @studentId",
                ("@studentId", studentId));

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        #endregion

        #region Регрессия: Посещаемость

        [Fact]
        public void Regression_Attendance_ReasonWithQuotes()
        {
            // Баг: причина с кавычками ломала запрос
            var classId = TestHelpers.CreateTestClass("RegAttendClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("RegAttendSubject");
            var teacherId = TestHelpers.CreateTestUser("reg_attend_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("reg_attend_student", "pass123", 3, classId);

            var reason = "Справка от врача \"Поликлиника №1\"";
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Причина], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 2, @reason, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId),
                ("@classId", classId), ("@reason", reason));

            var savedReason = TestHelpers.ExecuteScalar(
                "SELECT [Причина] FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(reason, savedReason?.ToString());
        }

        #endregion

        #region Регрессия: Пользователи

        [Fact]
        public void Regression_User_UnicodeNames()
        {
            // Баг: имена с кириллицей не сохранялись корректно
            var hash = BCrypt.Net.BCrypt.HashPassword("pass123");
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Отчество], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен])
                  VALUES ('Александр', 'Пушкин', 'Сергеевич', 'pushkin', @hash, 'pushkin@test.ru', 3, 1)",
                ("@hash", hash));

            var name = TestHelpers.ExecuteScalar(
                "SELECT [Имя] FROM [Пользователи] WHERE [Логин] = 'pushkin'");
            Assert.Equal("Александр", name?.ToString());
        }

        [Fact]
        public void Regression_User_EmailWithPlus()
        {
            // Баг: email с + не принимался
            var hash = BCrypt.Net.BCrypt.HashPassword("pass123");
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен])
                  VALUES ('Test', 'User', 'plus_email_user', @hash, 'test+tag@school.ru', 3, 1)",
                ("@hash", hash));

            var email = TestHelpers.ExecuteScalar(
                "SELECT [Email] FROM [Пользователи] WHERE [Логин] = 'plus_email_user'");
            Assert.Equal("test+tag@school.ru", email?.ToString());
        }

        [Fact]
        public void Regression_User_PhoneWithDifferentFormats()
        {
            // Баг: телефоны в разных форматах не сохранялись
            var phones = new[] { "+7(495)123-45-67", "84951234567", "+7 495 123 45 67" };
            
            for (int i = 0; i < phones.Length; i++)
            {
                var hash = BCrypt.Net.BCrypt.HashPassword("pass123");
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [Телефон], [RoleId], [Активен])
                      VALUES ('Test', 'User', @login, @hash, @email, @phone, 3, 1)",
                    ("@login", $"phone_user_{i}"),
                    ("@hash", hash),
                    ("@email", $"phone{i}@test.ru"),
                    ("@phone", phones[i]));

                var savedPhone = TestHelpers.ExecuteScalar(
                    "SELECT [Телефон] FROM [Пользователи] WHERE [Логин] = @login",
                    ("@login", $"phone_user_{i}"));
                Assert.Equal(phones[i], savedPhone?.ToString());
            }
        }

        #endregion

        #region Регрессия: Классы и предметы

        [Fact]
        public void Regression_Class_NameWithNumbers()
        {
            // Баг: названия классов с цифрами не работали
            var classNames = new[] { "1А", "10Б", "11В" };
            
            foreach (var name in classNames)
            {
                var classId = TestHelpers.CreateTestClass(name, 2024);
                Assert.True(classId > 0);
            }
        }

        [Fact]
        public void Regression_Subject_LongName()
        {
            // Баг: длинные названия предметов обрезались
            var longName = "Основы безопасности жизнедеятельности и начальная военная подготовка";
            var subjectId = TestHelpers.CreateTestSubject(longName);
            
            var savedName = TestHelpers.ExecuteScalar(
                "SELECT [Название] FROM [Предметы] WHERE [Id] = @id",
                ("@id", subjectId));
            Assert.Equal(longName, savedName?.ToString());
        }

        #endregion

        #region Регрессия: Связи

        [Fact]
        public void Regression_ParentChild_MultipleChildren()
        {
            // Баг: родитель не мог иметь несколько детей
            var parentId = TestHelpers.CreateTestUser("multi_child_parent", "pass123", 4);
            var child1Id = TestHelpers.CreateTestUser("multi_child_1", "pass123", 3);
            var child2Id = TestHelpers.CreateTestUser("multi_child_2", "pass123", 3);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                  VALUES (@parentId, @childId, 'Родитель')",
                ("@parentId", parentId), ("@childId", child1Id));

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                  VALUES (@parentId, @childId, 'Родитель')",
                ("@parentId", parentId), ("@childId", child2Id));

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Родители_Дети] WHERE [ParentId] = @parentId",
                ("@parentId", parentId));
            Assert.Equal(2, Convert.ToInt32(count));
        }

        [Fact]
        public void Regression_TeacherSubject_MultipleSubjects()
        {
            // Баг: преподаватель не мог вести несколько предметов
            var teacherId = TestHelpers.CreateTestUser("multi_subj_teacher", "pass123", 2);
            var subject1Id = TestHelpers.CreateTestSubject("Предмет1");
            var subject2Id = TestHelpers.CreateTestSubject("Предмет2");

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Предметы_Преподаватели] ([SubjectId], [TeacherId])
                  VALUES (@subjectId, @teacherId)",
                ("@subjectId", subject1Id), ("@teacherId", teacherId));

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Предметы_Преподаватели] ([SubjectId], [TeacherId])
                  VALUES (@subjectId, @teacherId)",
                ("@subjectId", subject2Id), ("@teacherId", teacherId));

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Предметы_Преподаватели] WHERE [TeacherId] = @teacherId",
                ("@teacherId", teacherId));
            Assert.Equal(2, Convert.ToInt32(count));
        }

        #endregion

        #region Регрессия: Уведомления

        [Fact]
        public void Regression_Notification_LongMessage()
        {
            // Баг: длинные сообщения обрезались
            var userId = TestHelpers.CreateTestUser("long_notif_user", "pass123", 3);
            var longMessage = new string('А', 1000);
            
            DbHelper.CreateNotification(userId, "Длинное уведомление", longMessage, 1);

            var savedMessage = TestHelpers.ExecuteScalar(
                "SELECT [Сообщение] FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.Equal(longMessage, savedMessage?.ToString());
        }

        #endregion

        #region Регрессия: Журнал действий

        [Fact]
        public void Regression_AuditLog_SpecialCharsInDescription()
        {
            // Баг: спецсимволы в описании ломали запрос
            var userId = TestHelpers.CreateTestUser("audit_special_user", "pass123", 1);
            var description = "Изменение: 'старое' -> \"новое\" & <тег>";
            
            DbHelper.LogAction(userId, "Тест", description);

            var savedDesc = TestHelpers.ExecuteScalar(
                "SELECT [Описание] FROM [Журнал_действий] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.Equal(description, savedDesc?.ToString());
        }

        #endregion
    }
}
