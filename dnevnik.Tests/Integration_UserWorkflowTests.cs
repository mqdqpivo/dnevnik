using System;
using System.Data.SQLite;
using System.Configuration;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Интеграционные тесты: проверка взаимодействия между модулями
    /// Покрытие: сквозные сценарии работы пользователей разных ролей
    /// </summary>
    public class Integration_UserWorkflowTests : IDisposable
    {
        public Integration_UserWorkflowTests()
        {
            TestHelpers.SetupTestDatabase();
        }

        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }

        #region Сценарий: Администратор создает полную структуру

        [Fact]
        public void AdminWorkflow_CreateFullSchoolStructure()
        {
            // 1. Создаем класс
            var classId = TestHelpers.CreateTestClass("10А", 2024);
            Assert.True(classId > 0);

            // 2. Создаем предмет
            var subjectId = TestHelpers.CreateTestSubject("Алгебра");
            Assert.True(subjectId > 0);

            // 3. Создаем преподавателя
            var teacherId = TestHelpers.CreateTestUser("teacher_algebra", "pass123", 2);
            Assert.True(teacherId > 0);

            // 4. Связываем преподавателя с предметом
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Предметы_Преподаватели] ([SubjectId], [TeacherId])
                  VALUES (@subjectId, @teacherId)",
                ("@subjectId", subjectId),
                ("@teacherId", teacherId));

            // 5. Создаем студента в классе
            var studentId = TestHelpers.CreateTestUser("student_10a", "pass123", 3, classId);
            Assert.True(studentId > 0);

            // 6. Создаем родителя
            var parentId = TestHelpers.CreateTestUser("parent_10a", "pass123", 4);
            Assert.True(parentId > 0);

            // 7. Связываем родителя и ребенка
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                  VALUES (@parentId, @childId, 'Родитель')",
                ("@parentId", parentId),
                ("@childId", studentId));

            // 8. Создаем расписание
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания], [Аудитория])
                  VALUES (@classId, @subjectId, @teacherId, 1, '08:00', '08:45', 'Ауд. 101')",
                ("@classId", classId),
                ("@subjectId", subjectId),
                ("@teacherId", teacherId));

            // Проверяем целостность структуры
            var teacherSubjectCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Предметы_Преподаватели] WHERE [TeacherId] = @teacherId",
                ("@teacherId", teacherId));
            var parentChildCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Родители_Дети] WHERE [ParentId] = @parentId",
                ("@parentId", parentId));
            var scheduleCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Расписание] WHERE [ClassId] = @classId",
                ("@classId", classId));

            Assert.Equal(1, Convert.ToInt32(teacherSubjectCount));
            Assert.Equal(1, Convert.ToInt32(parentChildCount));
            Assert.Equal(1, Convert.ToInt32(scheduleCount));
        }

        #endregion

        #region Сценарий: Преподаватель выставляет оценки и посещаемость

        [Fact]
        public void TeacherWorkflow_GradesAndAttendance()
        {
            // Подготовка данных
            var classId = TestHelpers.CreateTestClass("9Б", 2024);
            var subjectId = TestHelpers.CreateTestSubject("Физика");
            var teacherId = TestHelpers.CreateTestUser("teacher_physics", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("student_9b", "pass123", 3, classId);

            // Связываем преподавателя с предметом
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Предметы_Преподаватели] ([SubjectId], [TeacherId])
                  VALUES (@subjectId, @teacherId)",
                ("@subjectId", subjectId),
                ("@teacherId", teacherId));

            // 1. Преподаватель авторизуется
            var teacher = DbHelper.AuthenticateUser("teacher_physics", "pass123");
            Assert.NotNull(teacher);
            Assert.Equal(2, teacher.RoleId);

            // 2. Выставляет оценку
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Тип_оценки], [Дата_оценки], [Комментарий])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, 'Контрольная', date('now'), 'Отлично!')",
                ("@studentId", studentId),
                ("@subjectId", subjectId),
                ("@teacherId", teacherId),
                ("@classId", classId));

            // 3. Отмечает посещаемость
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 1, date('now'))",
                ("@studentId", studentId),
                ("@subjectId", subjectId),
                ("@teacherId", teacherId),
                ("@classId", classId));

            // Проверяем результаты
            var gradeCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [TeacherId] = @teacherId AND [StudentId] = @studentId",
                ("@teacherId", teacherId),
                ("@studentId", studentId));
            var attendanceCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Посещаемость] WHERE [TeacherId] = @teacherId AND [StudentId] = @studentId",
                ("@teacherId", teacherId),
                ("@studentId", studentId));

            Assert.Equal(1, Convert.ToInt32(gradeCount));
            Assert.Equal(1, Convert.ToInt32(attendanceCount));
        }

        #endregion

        #region Сценарий: Студент просматривает свои данные

        [Fact]
        public void StudentWorkflow_ViewOwnData()
        {
            // Подготовка данных
            var classId = TestHelpers.CreateTestClass("8А", 2024);
            var subjectId = TestHelpers.CreateTestSubject("История");
            var teacherId = TestHelpers.CreateTestUser("teacher_history", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("student_8a", "pass123", 3, classId);

            // Добавляем оценки студенту
            for (int i = 0; i < 5; i++)
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                      VALUES (@studentId, @subjectId, @teacherId, @classId, @grade, date('now', @offset))",
                    ("@studentId", studentId),
                    ("@subjectId", subjectId),
                    ("@teacherId", teacherId),
                    ("@classId", classId),
                    ("@grade", (i % 4) + 2),
                    ("@offset", $"-{i} days"));
            }

            // 1. Студент авторизуется
            var student = DbHelper.AuthenticateUser("student_8a", "pass123");
            Assert.NotNull(student);
            Assert.Equal(3, student.RoleId);
            Assert.Equal(classId, student.ClassId);

            // 2. Получает свои оценки
            var grades = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(5, Convert.ToInt32(grades));

            // 3. Получает среднюю оценку
            var avgGrade = TestHelpers.ExecuteScalar(
                "SELECT AVG(CAST([Оценка] AS REAL)) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.NotNull(avgGrade);
        }

        #endregion

        #region Сценарий: Родитель просматривает данные ребенка

        [Fact]
        public void ParentWorkflow_ViewChildData()
        {
            // Подготовка данных
            var classId = TestHelpers.CreateTestClass("7В", 2024);
            var subjectId = TestHelpers.CreateTestSubject("Биология");
            var teacherId = TestHelpers.CreateTestUser("teacher_bio", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("student_7v", "pass123", 3, classId);
            var parentId = TestHelpers.CreateTestUser("parent_7v", "pass123", 4);

            // Связываем родителя и ребенка
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                  VALUES (@parentId, @childId, 'Мать')",
                ("@parentId", parentId),
                ("@childId", studentId));

            // Добавляем оценки и посещаемость
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 4, date('now'))",
                ("@studentId", studentId),
                ("@subjectId", subjectId),
                ("@teacherId", teacherId),
                ("@classId", classId));

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Причина], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 2, 'Болезнь', date('now'))",
                ("@studentId", studentId),
                ("@subjectId", subjectId),
                ("@teacherId", teacherId),
                ("@classId", classId));

            // 1. Родитель авторизуется
            var parent = DbHelper.AuthenticateUser("parent_7v", "pass123");
            Assert.NotNull(parent);
            Assert.Equal(4, parent.RoleId);

            // 2. Получает ID ребенка
            var childId = TestHelpers.ExecuteScalar(
                "SELECT [ChildId] FROM [Родители_Дети] WHERE [ParentId] = @parentId",
                ("@parentId", parentId));
            Assert.Equal(studentId, Convert.ToInt32(childId));

            // 3. Просматривает оценки ребенка
            var grades = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(1, Convert.ToInt32(grades));

            // 4. Просматривает посещаемость ребенка
            var absences = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Посещаемость] WHERE [StudentId] = @studentId AND [Статус] = 2",
                ("@studentId", studentId));
            Assert.Equal(1, Convert.ToInt32(absences));
        }

        #endregion

        #region Сценарий: Уведомления при выставлении оценки

        [Fact]
        public void NotificationWorkflow_GradeNotification()
        {
            // Подготовка данных
            var classId = TestHelpers.CreateTestClass("6А", 2024);
            var subjectId = TestHelpers.CreateTestSubject("Математика");
            var teacherId = TestHelpers.CreateTestUser("teacher_math", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("student_6a", "pass123", 3, classId);
            var parentId = TestHelpers.CreateTestUser("parent_6a", "pass123", 4);

            // Связываем родителя и ребенка
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                  VALUES (@parentId, @childId, 'Отец')",
                ("@parentId", parentId),
                ("@childId", studentId));

            // Выставляем оценку
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, date('now'))",
                ("@studentId", studentId),
                ("@subjectId", subjectId),
                ("@teacherId", teacherId),
                ("@classId", classId));

            // Создаем уведомление для студента
            DbHelper.CreateNotification(studentId, "Новая оценка", "Вам выставлена оценка 5 по Математике", 1);

            // Создаем уведомление для родителя
            DbHelper.CreateNotification(parentId, "Новая оценка ребенка", "Вашему ребенку выставлена оценка 5 по Математике", 1);

            // Проверяем уведомления
            var studentNotifications = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", studentId));
            var parentNotifications = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", parentId));

            Assert.Equal(1, Convert.ToInt32(studentNotifications));
            Assert.Equal(1, Convert.ToInt32(parentNotifications));
        }

        #endregion

        #region Сценарий: Журнал действий

        [Fact]
        public void AuditWorkflow_LogsAllActions()
        {
            // Создаем пользователя
            var userId = TestHelpers.CreateTestUser("audit_user", "pass123", 1);

            // Логируем различные действия
            DbHelper.LogAction(userId, "Вход", "Пользователь вошел в систему");
            DbHelper.LogAction(userId, "Создание", "Создан новый класс", "Класс", 1);
            DbHelper.LogAction(userId, "Изменение", "Изменены данные пользователя", "Пользователь", 2, "Старое имя", "Новое имя");
            DbHelper.LogAction(userId, "Удаление", "Удален предмет", "Предмет", 3);
            DbHelper.LogAction(userId, "Выход", "Пользователь вышел из системы");

            // Проверяем журнал
            var logCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Журнал_действий] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.Equal(5, Convert.ToInt32(logCount));

            // Проверяем наличие старых/новых значений
            var changeLog = TestHelpers.ExecuteScalar(
                "SELECT [Старые_значения] FROM [Журнал_действий] WHERE [UserId] = @userId AND [Действие] = 'Изменение'",
                ("@userId", userId));
            Assert.Equal("Старое имя", changeLog?.ToString());
        }

        #endregion
    }
}
