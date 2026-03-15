using System;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Системное тестирование методом черного ящика
    /// Покрытие: функциональные требования из ТЗ без знания внутренней реализации
    /// Техники: анализ граничных значений, таблицы решений
    /// </summary>
    public class System_BlackBoxTests : IDisposable
    {
        public System_BlackBoxTests()
        {
            TestHelpers.SetupTestDatabase();
        }

        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }

        #region ТЗ п.4.1: Пользовательские роли

        [Fact]
        public void Roles_FourRolesExist()
        {
            // Согласно ТЗ должны быть 4 роли: администратор, преподаватель, студент, родитель
            var roleCount = TestHelpers.ExecuteScalar("SELECT COUNT(*) FROM [Роли]");
            Assert.Equal(4, Convert.ToInt32(roleCount));
        }

        [Theory]
        [InlineData(1, "Администратор")]
        [InlineData(2, "Преподаватель")]
        [InlineData(3, "Студент")]
        [InlineData(4, "Родитель")]
        public void Roles_CorrectRoleNames(int roleId, string expectedName)
        {
            var roleName = TestHelpers.ExecuteScalar(
                "SELECT [Название] FROM [Роли] WHERE [Id] = @id",
                ("@id", roleId));
            Assert.Equal(expectedName, roleName?.ToString());
        }

        #endregion

        #region ТЗ п.4.1: Ведение расписания занятий

        [Fact]
        public void Schedule_CanCreateForClass()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("ТестКласс", 2024);
            var subjectId = TestHelpers.CreateTestSubject("ТестПредмет");
            var teacherId = TestHelpers.CreateTestUser("schedule_teacher", "pass123", 2);

            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания], [Аудитория])
                  VALUES (@classId, @subjectId, @teacherId, 1, '08:00', '08:45', 'Ауд. 101')",
                ("@classId", classId), ("@subjectId", subjectId), ("@teacherId", teacherId));

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Расписание] WHERE [ClassId] = @classId",
                ("@classId", classId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        [Fact]
        public void Schedule_SupportsAllWeekdays()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("НеделяКласс", 2024);
            var subjectId = TestHelpers.CreateTestSubject("НеделяПредмет");
            var teacherId = TestHelpers.CreateTestUser("week_teacher", "pass123", 2);

            // Act - создаем расписание на все дни недели
            for (int day = 1; day <= 7; day++)
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания])
                      VALUES (@classId, @subjectId, @teacherId, @day, '08:00', '08:45')",
                    ("@classId", classId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@day", day));
            }

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(DISTINCT [День_недели]) FROM [Расписание] WHERE [ClassId] = @classId",
                ("@classId", classId));
            Assert.Equal(7, Convert.ToInt32(count));
        }

        #endregion

        #region ТЗ п.4.1: Ввод и редактирование оценок

        [Fact]
        public void Grades_CanAddGrade()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("ОценкиКласс", 2024);
            var subjectId = TestHelpers.CreateTestSubject("ОценкиПредмет");
            var teacherId = TestHelpers.CreateTestUser("grade_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("grade_student", "pass123", 3, classId);

            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Тип_оценки], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, 'Контрольная', date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            // Assert
            var grade = TestHelpers.ExecuteScalar(
                "SELECT [Оценка] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(5, Convert.ToInt32(grade));
        }

        [Fact]
        public void Grades_CanEditGrade()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("РедактКласс", 2024);
            var subjectId = TestHelpers.CreateTestSubject("РедактПредмет");
            var teacherId = TestHelpers.CreateTestUser("edit_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("edit_student", "pass123", 3, classId);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 3, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            // Act - редактируем оценку
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Оценки] SET [Оценка] = 5 WHERE [StudentId] = @studentId",
                ("@studentId", studentId));

            // Assert
            var grade = TestHelpers.ExecuteScalar(
                "SELECT [Оценка] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(5, Convert.ToInt32(grade));
        }

        #endregion

        #region ТЗ п.4.1: Учет посещаемости

        [Fact]
        public void Attendance_CanMarkPresent()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("ПосещКласс", 2024);
            var subjectId = TestHelpers.CreateTestSubject("ПосещПредмет");
            var teacherId = TestHelpers.CreateTestUser("attend_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("attend_student", "pass123", 3, classId);

            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 1, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            // Assert
            var status = TestHelpers.ExecuteScalar(
                "SELECT [Статус] FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(1, Convert.ToInt32(status)); // 1 = Присутствует
        }

        [Fact]
        public void Attendance_CanMarkAbsentWithReason()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("ОтсутКласс", 2024);
            var subjectId = TestHelpers.CreateTestSubject("ОтсутПредмет");
            var teacherId = TestHelpers.CreateTestUser("absent_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("absent_student", "pass123", 3, classId);

            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Причина], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 2, 'Болезнь', date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            // Assert
            var reason = TestHelpers.ExecuteScalar(
                "SELECT [Причина] FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal("Болезнь", reason?.ToString());
        }

        #endregion

        #region ТЗ п.4.1: Просмотр дневника студентом и родителем

        [Fact]
        public void Diary_StudentCanViewOwnGrades()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("ДневникКласс", 2024);
            var subjectId = TestHelpers.CreateTestSubject("ДневникПредмет");
            var teacherId = TestHelpers.CreateTestUser("diary_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("diary_student", "pass123", 3, classId);

            // Добавляем оценки
            for (int i = 0; i < 5; i++)
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                      VALUES (@studentId, @subjectId, @teacherId, @classId, @grade, date('now', @offset))",
                    ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId),
                    ("@classId", classId), ("@grade", (i % 4) + 2), ("@offset", $"-{i} days"));
            }

            // Act - студент авторизуется и получает свои оценки
            var student = DbHelper.AuthenticateUser("diary_student", "pass123");
            var gradesCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", student!.Id));

            // Assert
            Assert.NotNull(student);
            Assert.Equal(5, Convert.ToInt32(gradesCount));
        }

        [Fact]
        public void Diary_ParentCanViewChildGrades()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("РодительКласс", 2024);
            var subjectId = TestHelpers.CreateTestSubject("РодительПредмет");
            var teacherId = TestHelpers.CreateTestUser("parent_view_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("parent_view_student", "pass123", 3, classId);
            var parentId = TestHelpers.CreateTestUser("parent_viewer", "pass123", 4);

            // Связываем родителя и ребенка
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                  VALUES (@parentId, @childId, 'Родитель')",
                ("@parentId", parentId), ("@childId", studentId));

            // Добавляем оценки ребенку
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            // Act - родитель авторизуется и получает ID ребенка
            var parent = DbHelper.AuthenticateUser("parent_viewer", "pass123");
            var childIdFromDb = TestHelpers.ExecuteScalar(
                "SELECT [ChildId] FROM [Родители_Дети] WHERE [ParentId] = @parentId",
                ("@parentId", parent!.Id));
            var childGrades = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", Convert.ToInt32(childIdFromDb)));

            // Assert
            Assert.NotNull(parent);
            Assert.Equal(studentId, Convert.ToInt32(childIdFromDb));
            Assert.Equal(1, Convert.ToInt32(childGrades));
        }

        #endregion

        #region ТЗ п.4.1: Уведомления о новых оценках и пропусках

        [Fact]
        public void Notifications_CanCreateForUser()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("notif_user", "pass123", 3);

            // Act
            DbHelper.CreateNotification(userId, "Новая оценка", "Вам выставлена оценка 5", 1);

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        [Fact]
        public void Notifications_CanMarkAsRead()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("read_notif_user", "pass123", 3);
            DbHelper.CreateNotification(userId, "Тест", "Тестовое уведомление", 1);

            // Act
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Уведомления] SET [Прочитано] = 1, [Дата_прочтения] = datetime('now') WHERE [UserId] = @userId",
                ("@userId", userId));

            // Assert
            var isRead = TestHelpers.ExecuteScalar(
                "SELECT [Прочитано] FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.Equal(1, Convert.ToInt32(isRead));
        }

        #endregion

        #region ТЗ п.4.1: Ведение журнала действий пользователей

        [Fact]
        public void AuditLog_LogsUserActions()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("audit_user", "pass123", 1);

            // Act
            DbHelper.LogAction(userId, "Вход", "Пользователь вошел в систему");
            DbHelper.LogAction(userId, "Создание", "Создан новый класс");

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Журнал_действий] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.Equal(2, Convert.ToInt32(count));
        }

        #endregion

        #region Таблица решений: Авторизация

        // Таблица решений для авторизации:
        // | Логин существует | Пароль верный | Пользователь активен | Результат |
        // |------------------|---------------|----------------------|-----------|
        // | Да               | Да            | Да                   | Успех     |
        // | Да               | Да            | Нет                  | Отказ     |
        // | Да               | Нет           | Да                   | Отказ     |
        // | Да               | Нет           | Нет                  | Отказ     |
        // | Нет              | -             | -                    | Отказ     |

        [Fact]
        public void DecisionTable_Auth_ValidCredentialsActiveUser_Success()
        {
            TestHelpers.CreateTestUser("dt_user1", "pass123", 3, null, true);
            var user = DbHelper.AuthenticateUser("dt_user1", "pass123");
            Assert.NotNull(user);
        }

        [Fact]
        public void DecisionTable_Auth_ValidCredentialsInactiveUser_Fail()
        {
            TestHelpers.CreateTestUser("dt_user2", "pass123", 3, null, false);
            var user = DbHelper.AuthenticateUser("dt_user2", "pass123");
            Assert.Null(user);
        }

        [Fact]
        public void DecisionTable_Auth_InvalidPasswordActiveUser_Fail()
        {
            TestHelpers.CreateTestUser("dt_user3", "pass123", 3, null, true);
            var user = DbHelper.AuthenticateUser("dt_user3", "wrongpass");
            Assert.Null(user);
        }

        [Fact]
        public void DecisionTable_Auth_InvalidPasswordInactiveUser_Fail()
        {
            TestHelpers.CreateTestUser("dt_user4", "pass123", 3, null, false);
            var user = DbHelper.AuthenticateUser("dt_user4", "wrongpass");
            Assert.Null(user);
        }

        [Fact]
        public void DecisionTable_Auth_NonexistentUser_Fail()
        {
            var user = DbHelper.AuthenticateUser("nonexistent_user", "anypass");
            Assert.Null(user);
        }

        #endregion

        #region Анализ граничных значений: Учебный год класса

        [Theory]
        [InlineData(2000)] // Минимум
        [InlineData(2001)] // Минимум + 1
        [InlineData(2050)] // Середина
        [InlineData(2099)] // Максимум - 1
        [InlineData(2100)] // Максимум
        public void BoundaryAnalysis_ClassYear_ValidValues(int year)
        {
            var classId = TestHelpers.CreateTestClass($"Класс{year}", year);
            Assert.True(classId > 0);
        }

        [Theory]
        [InlineData(1999)] // Ниже минимума
        [InlineData(2101)] // Выше максимума
        public void BoundaryAnalysis_ClassYear_InvalidValues(int year)
        {
            Assert.Throws<System.Data.SQLite.SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Классы] ([Название], [Учебный_год])
                      VALUES (@name, @year)",
                    ("@name", $"Класс{year}"), ("@year", year));
            });
        }

        #endregion
    }
}
