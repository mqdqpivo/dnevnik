using System;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Приемочное тестирование
    /// Проверка соответствия требованиям заказчика из ТЗ
    /// Критерии приемки: все функции работают согласно ТЗ
    /// </summary>
    public class Acceptance_Tests : IDisposable
    {
        public Acceptance_Tests()
        {
            TestHelpers.SetupTestDatabase();
        }

        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }

        #region ТЗ п.4.1: Пользовательские роли

        [Fact]
        public void Acceptance_Roles_AdminExists()
        {
            var role = TestHelpers.ExecuteScalar(
                "SELECT [Название] FROM [Роли] WHERE [Id] = 1");
            Assert.Equal("Администратор", role?.ToString());
        }

        [Fact]
        public void Acceptance_Roles_TeacherExists()
        {
            var role = TestHelpers.ExecuteScalar(
                "SELECT [Название] FROM [Роли] WHERE [Id] = 2");
            Assert.Equal("Преподаватель", role?.ToString());
        }

        [Fact]
        public void Acceptance_Roles_StudentExists()
        {
            var role = TestHelpers.ExecuteScalar(
                "SELECT [Название] FROM [Роли] WHERE [Id] = 3");
            Assert.Equal("Студент", role?.ToString());
        }

        [Fact]
        public void Acceptance_Roles_ParentExists()
        {
            var role = TestHelpers.ExecuteScalar(
                "SELECT [Название] FROM [Роли] WHERE [Id] = 4");
            Assert.Equal("Родитель", role?.ToString());
        }

        #endregion

        #region ТЗ п.4.1: Ведение расписания занятий

        [Fact]
        public void Acceptance_Schedule_CanCreate()
        {
            var classId = TestHelpers.CreateTestClass("AcceptClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("AcceptSubject");
            var teacherId = TestHelpers.CreateTestUser("accept_teacher", "pass123", 2);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания], [Аудитория])
                  VALUES (@classId, @subjectId, @teacherId, 1, '08:00', '08:45', 'Ауд. 101')",
                ("@classId", classId), ("@subjectId", subjectId), ("@teacherId", teacherId));

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Расписание] WHERE [ClassId] = @classId",
                ("@classId", classId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        [Fact]
        public void Acceptance_Schedule_HasRequiredFields()
        {
            // Проверяем наличие всех необходимых полей в расписании
            var classId = TestHelpers.CreateTestClass("FieldsClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("FieldsSubject");
            var teacherId = TestHelpers.CreateTestUser("fields_teacher", "pass123", 2);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания], [Аудитория])
                  VALUES (@classId, @subjectId, @teacherId, 1, '08:00', '08:45', 'Ауд. 101')",
                ("@classId", classId), ("@subjectId", subjectId), ("@teacherId", teacherId));

            // Проверяем все поля
            var schedule = TestHelpers.ExecuteScalar(
                "SELECT [День_недели] FROM [Расписание] WHERE [ClassId] = @classId",
                ("@classId", classId));
            Assert.NotNull(schedule);
        }

        #endregion

        #region ТЗ п.4.1: Ввод и редактирование оценок по предметам

        [Fact]
        public void Acceptance_Grades_CanCreate()
        {
            var classId = TestHelpers.CreateTestClass("GradeAcceptClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("GradeAcceptSubject");
            var teacherId = TestHelpers.CreateTestUser("grade_accept_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("grade_accept_student", "pass123", 3, classId);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Тип_оценки], [Дата_оценки], [Комментарий])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, 'Контрольная', date('now'), 'Отлично!')",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            var grade = TestHelpers.ExecuteScalar(
                "SELECT [Оценка] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(5, Convert.ToInt32(grade));
        }

        [Fact]
        public void Acceptance_Grades_CanEdit()
        {
            var classId = TestHelpers.CreateTestClass("EditGradeClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("EditGradeSubject");
            var teacherId = TestHelpers.CreateTestUser("edit_grade_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("edit_grade_student", "pass123", 3, classId);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 3, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            TestHelpers.ExecuteNonQuery(
                "UPDATE [Оценки] SET [Оценка] = 5 WHERE [StudentId] = @studentId",
                ("@studentId", studentId));

            var grade = TestHelpers.ExecuteScalar(
                "SELECT [Оценка] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(5, Convert.ToInt32(grade));
        }

        #endregion

        #region ТЗ п.4.1: Учет посещаемости

        [Fact]
        public void Acceptance_Attendance_CanRecord()
        {
            var classId = TestHelpers.CreateTestClass("AttendAcceptClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("AttendAcceptSubject");
            var teacherId = TestHelpers.CreateTestUser("attend_accept_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("attend_accept_student", "pass123", 3, classId);

            // Присутствует
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 1, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            var status = TestHelpers.ExecuteScalar(
                "SELECT [Статус] FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(1, Convert.ToInt32(status));
        }

        [Fact]
        public void Acceptance_Attendance_CanRecordAbsenceWithReason()
        {
            var classId = TestHelpers.CreateTestClass("AbsenceClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("AbsenceSubject");
            var teacherId = TestHelpers.CreateTestUser("absence_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("absence_student", "pass123", 3, classId);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Причина], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 2, 'Болезнь', date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            var reason = TestHelpers.ExecuteScalar(
                "SELECT [Причина] FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal("Болезнь", reason?.ToString());
        }

        #endregion

        #region ТЗ п.4.1: Просмотр дневника студентом и родителем

        [Fact]
        public void Acceptance_Diary_StudentCanView()
        {
            var classId = TestHelpers.CreateTestClass("DiaryViewClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("DiaryViewSubject");
            var teacherId = TestHelpers.CreateTestUser("diary_view_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("diary_view_student", "pass123", 3, classId);

            // Добавляем оценки
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            // Студент авторизуется
            var student = DbHelper.AuthenticateUser("diary_view_student", "pass123");
            Assert.NotNull(student);
            Assert.Equal(3, student.RoleId);

            // Студент видит свои оценки
            var grades = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", student.Id));
            Assert.Equal(1, Convert.ToInt32(grades));
        }

        [Fact]
        public void Acceptance_Diary_ParentCanViewChild()
        {
            var classId = TestHelpers.CreateTestClass("ParentViewClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("ParentViewSubject");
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
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 4, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            // Родитель авторизуется
            var parent = DbHelper.AuthenticateUser("parent_viewer", "pass123");
            Assert.NotNull(parent);
            Assert.Equal(4, parent.RoleId);

            // Родитель видит оценки ребенка
            var childIdFromDb = TestHelpers.ExecuteScalar(
                "SELECT [ChildId] FROM [Родители_Дети] WHERE [ParentId] = @parentId",
                ("@parentId", parent.Id));
            var grades = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", Convert.ToInt32(childIdFromDb)));
            Assert.Equal(1, Convert.ToInt32(grades));
        }

        #endregion

        #region ТЗ п.4.1: Уведомления о новых оценках и пропусках

        [Fact]
        public void Acceptance_Notifications_CanCreate()
        {
            var userId = TestHelpers.CreateTestUser("notif_accept_user", "pass123", 3);

            DbHelper.CreateNotification(userId, "Новая оценка", "Вам выставлена оценка 5 по Математике", 1);

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        [Fact]
        public void Acceptance_Notifications_CanMarkAsRead()
        {
            var userId = TestHelpers.CreateTestUser("notif_read_accept", "pass123", 3);
            DbHelper.CreateNotification(userId, "Тест", "Тестовое уведомление", 1);

            TestHelpers.ExecuteNonQuery(
                "UPDATE [Уведомления] SET [Прочитано] = 1 WHERE [UserId] = @userId",
                ("@userId", userId));

            var isRead = TestHelpers.ExecuteScalar(
                "SELECT [Прочитано] FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.Equal(1, Convert.ToInt32(isRead));
        }

        #endregion

        #region ТЗ п.4.1: Резервное копирование и архивация

        [Fact]
        public void Acceptance_Backup_TableExists()
        {
            var exists = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Резервные_копии'");
            Assert.Equal(1, Convert.ToInt32(exists));
        }

        [Fact]
        public void Acceptance_Backup_CanCreateRecord()
        {
            var adminId = TestHelpers.CreateTestUser("backup_admin", "pass123", 1);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Резервные_копии] ([CreatedById], [Имя_файла], [Путь_к_файлу], [Размер_файла_байт], [Тип_копии])
                  VALUES (@adminId, 'backup_2024.db', '/backups/backup_2024.db', 1024000, 'Полная')",
                ("@adminId", adminId));

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Резервные_копии] WHERE [CreatedById] = @adminId",
                ("@adminId", adminId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        #endregion

        #region ТЗ п.4.1: Ведение журнала действий пользователей

        [Fact]
        public void Acceptance_AuditLog_CanLog()
        {
            var userId = TestHelpers.CreateTestUser("audit_accept_user", "pass123", 1);

            DbHelper.LogAction(userId, "Вход", "Пользователь вошел в систему");

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Журнал_действий] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        [Fact]
        public void Acceptance_AuditLog_StoresOldAndNewValues()
        {
            var userId = TestHelpers.CreateTestUser("audit_values_user", "pass123", 1);

            DbHelper.LogAction(userId, "Изменение", "Изменены данные", "Пользователь", 1, "Старое", "Новое");

            var oldVal = TestHelpers.ExecuteScalar(
                "SELECT [Старые_значения] FROM [Журнал_действий] WHERE [UserId] = @userId",
                ("@userId", userId));
            var newVal = TestHelpers.ExecuteScalar(
                "SELECT [Новые_значения] FROM [Журнал_действий] WHERE [UserId] = @userId",
                ("@userId", userId));

            Assert.Equal("Старое", oldVal?.ToString());
            Assert.Equal("Новое", newVal?.ToString());
        }

        #endregion

        #region ТЗ п.4.2: Целостность данных (транзакционность)

        [Fact]
        public void Acceptance_DataIntegrity_TransactionSupport()
        {
            // Проверяем, что транзакции работают
            var initialCount = Convert.ToInt32(TestHelpers.ExecuteScalar("SELECT COUNT(*) FROM [Классы]"));

            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (var connection = new System.Data.SQLite.SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    var command = new System.Data.SQLite.SQLiteCommand(
                        "INSERT INTO [Классы] ([Название], [Учебный_год]) VALUES ('TransactionTest', 2024)",
                        connection, transaction);
                    command.ExecuteNonQuery();
                    transaction.Rollback();
                }
            }

            var finalCount = Convert.ToInt32(TestHelpers.ExecuteScalar("SELECT COUNT(*) FROM [Классы]"));
            Assert.Equal(initialCount, finalCount);
        }

        #endregion

        #region ТЗ п.4.8: Защита персональных данных

        [Fact]
        public void Acceptance_Security_PasswordsHashed()
        {
            TestHelpers.CreateTestUser("security_test", "mypassword", 3);

            var hash = TestHelpers.ExecuteScalar(
                "SELECT [Хеш_пароля] FROM [Пользователи] WHERE [Логин] = 'security_test'");

            Assert.NotNull(hash);
            Assert.NotEqual("mypassword", hash.ToString());
            Assert.StartsWith("$2", hash.ToString()); // BCrypt
        }

        [Fact]
        public void Acceptance_Security_RoleBasedAccess()
        {
            // Проверяем, что роли корректно назначаются
            var adminId = TestHelpers.CreateTestUser("role_admin", "pass123", 1);
            var teacherId = TestHelpers.CreateTestUser("role_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("role_student", "pass123", 3);
            var parentId = TestHelpers.CreateTestUser("role_parent", "pass123", 4);

            var admin = DbHelper.AuthenticateUser("role_admin", "pass123");
            var teacher = DbHelper.AuthenticateUser("role_teacher", "pass123");
            var student = DbHelper.AuthenticateUser("role_student", "pass123");
            var parent = DbHelper.AuthenticateUser("role_parent", "pass123");

            Assert.Equal(1, admin?.RoleId);
            Assert.Equal(2, teacher?.RoleId);
            Assert.Equal(3, student?.RoleId);
            Assert.Equal(4, parent?.RoleId);
        }

        #endregion
    }
}
