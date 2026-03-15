using System;
using System.Data.SQLite;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Интеграционные тесты: проверка целостности данных
    /// Покрытие: транзакционность, каскадные операции, внешние ключи
    /// </summary>
    public class Integration_DataIntegrityTests : IDisposable
    {
        public Integration_DataIntegrityTests()
        {
            TestHelpers.SetupTestDatabase();
        }

        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }

        #region Транзакционность операций

        [Fact]
        public void Transaction_RollbackOnError_DataNotSaved()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("ТестКласс", 2024);
            var initialCount = Convert.ToInt32(TestHelpers.ExecuteScalar("SELECT COUNT(*) FROM [Пользователи]"));

            // Act - пытаемся создать пользователя с некорректными данными в транзакции
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Создаем первого пользователя
                            var cmd1 = new SQLiteCommand(
                                @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен])
                                  VALUES ('Test1', 'User1', 'trans_user1', 'hash', 'trans1@test.ru', 3, 1)", connection, transaction);
                            cmd1.ExecuteNonQuery();

                            // Пытаемся создать второго с дублирующим email (должна быть ошибка)
                            var cmd2 = new SQLiteCommand(
                                @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен])
                                  VALUES ('Test2', 'User2', 'trans_user2', 'hash', 'trans1@test.ru', 3, 1)", connection, transaction);
                            cmd2.ExecuteNonQuery();

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (SQLiteException)
            {
                // Ожидаемое исключение
            }

            // Assert - данные не должны быть сохранены
            var finalCount = Convert.ToInt32(TestHelpers.ExecuteScalar("SELECT COUNT(*) FROM [Пользователи]"));
            Assert.Equal(initialCount, finalCount);
        }

        [Fact]
        public void Transaction_CommitOnSuccess_DataSaved()
        {
            // Arrange
            var initialCount = Convert.ToInt32(TestHelpers.ExecuteScalar("SELECT COUNT(*) FROM [Пользователи]"));

            // Act
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    var cmd1 = new SQLiteCommand(
                        @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен])
                          VALUES ('Test1', 'User1', 'commit_user1', 'hash', 'commit1@test.ru', 3, 1)", connection, transaction);
                    cmd1.ExecuteNonQuery();

                    var cmd2 = new SQLiteCommand(
                        @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен])
                          VALUES ('Test2', 'User2', 'commit_user2', 'hash', 'commit2@test.ru', 3, 1)", connection, transaction);
                    cmd2.ExecuteNonQuery();

                    transaction.Commit();
                }
            }

            // Assert
            var finalCount = Convert.ToInt32(TestHelpers.ExecuteScalar("SELECT COUNT(*) FROM [Пользователи]"));
            Assert.Equal(initialCount + 2, finalCount);
        }

        #endregion

        #region Каскадное удаление

        [Fact]
        public void CascadeDelete_Student_RemovesAllRelatedData()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("КаскадКласс", 2024);
            var subjectId = TestHelpers.CreateTestSubject("КаскадПредмет");
            var teacherId = TestHelpers.CreateTestUser("cascade_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("cascade_student", "pass123", 3, classId);
            var parentId = TestHelpers.CreateTestUser("cascade_parent", "pass123", 4);

            // Создаем связанные данные
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 1, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                  VALUES (@parentId, @childId, 'Родитель')",
                ("@parentId", parentId), ("@childId", studentId));

            DbHelper.CreateNotification(studentId, "Тест", "Тестовое уведомление", 1);

            // Act - удаляем студента
            TestHelpers.ExecuteNonQuery("DELETE FROM [Пользователи] WHERE [Id] = @id", ("@id", studentId));

            // Assert - все связанные данные должны быть удалены
            Assert.Equal(0, Convert.ToInt32(TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @id", ("@id", studentId))));
            Assert.Equal(0, Convert.ToInt32(TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Посещаемость] WHERE [StudentId] = @id", ("@id", studentId))));
            Assert.Equal(0, Convert.ToInt32(TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Родители_Дети] WHERE [ChildId] = @id", ("@id", studentId))));
            Assert.Equal(0, Convert.ToInt32(TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Уведомления] WHERE [UserId] = @id", ("@id", studentId))));
        }

        [Fact]
        public void CascadeDelete_Class_RemovesSchedule()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("УдаляемыйКласс", 2024);
            var subjectId = TestHelpers.CreateTestSubject("ПредметДляРасписания");
            var teacherId = TestHelpers.CreateTestUser("schedule_teacher", "pass123", 2);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания])
                  VALUES (@classId, @subjectId, @teacherId, 1, '08:00', '08:45')",
                ("@classId", classId), ("@subjectId", subjectId), ("@teacherId", teacherId));

            // Act
            TestHelpers.ExecuteNonQuery("DELETE FROM [Классы] WHERE [Id] = @id", ("@id", classId));

            // Assert
            Assert.Equal(0, Convert.ToInt32(TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Расписание] WHERE [ClassId] = @id", ("@id", classId))));
        }

        [Fact]
        public void CascadeDelete_Subject_RemovesTeacherLinks()
        {
            // Arrange
            var subjectId = TestHelpers.CreateTestSubject("УдаляемыйПредмет");
            var teacherId = TestHelpers.CreateTestUser("subject_teacher", "pass123", 2);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Предметы_Преподаватели] ([SubjectId], [TeacherId])
                  VALUES (@subjectId, @teacherId)",
                ("@subjectId", subjectId), ("@teacherId", teacherId));

            // Act
            TestHelpers.ExecuteNonQuery("DELETE FROM [Предметы] WHERE [Id] = @id", ("@id", subjectId));

            // Assert
            Assert.Equal(0, Convert.ToInt32(TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Предметы_Преподаватели] WHERE [SubjectId] = @id", ("@id", subjectId))));
        }

        #endregion

        #region Ограничения внешних ключей

        [Fact]
        public void ForeignKey_InvalidRoleId_ThrowsException()
        {
            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен])
                      VALUES ('Test', 'User', 'fk_test', 'hash', 'fk@test.ru', 999, 1)");
            });
        }

        [Fact]
        public void ForeignKey_InvalidClassId_ThrowsException()
        {
            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [ClassId], [Активен])
                      VALUES ('Test', 'User', 'fk_class_test', 'hash', 'fkclass@test.ru', 3, 99999, 1)");
            });
        }

        [Fact]
        public void ForeignKey_DeleteRole_BlockedByUsers()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("role_block_test", "pass123", 3);

            // Act & Assert - нельзя удалить роль, если есть пользователи
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery("DELETE FROM [Роли] WHERE [Id] = 3");
            });
        }

        #endregion

        #region Уникальные ограничения

        [Fact]
        public void UniqueConstraint_DuplicateLogin_ThrowsException()
        {
            // Arrange
            TestHelpers.CreateTestUser("unique_login", "pass123", 3);

            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.CreateTestUser("unique_login", "pass456", 3);
            });
        }

        [Fact]
        public void UniqueConstraint_DuplicateClassName_ThrowsException()
        {
            // Arrange
            TestHelpers.CreateTestClass("УникальныйКласс", 2024);

            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.CreateTestClass("УникальныйКласс", 2024);
            });
        }

        [Fact]
        public void UniqueConstraint_DuplicateSubjectName_ThrowsException()
        {
            // Arrange
            TestHelpers.CreateTestSubject("УникальныйПредмет");

            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.CreateTestSubject("УникальныйПредмет");
            });
        }

        [Fact]
        public void UniqueConstraint_DuplicateTeacherSubjectLink_ThrowsException()
        {
            // Arrange
            var subjectId = TestHelpers.CreateTestSubject("СвязьПредмет");
            var teacherId = TestHelpers.CreateTestUser("link_teacher", "pass123", 2);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Предметы_Преподаватели] ([SubjectId], [TeacherId])
                  VALUES (@subjectId, @teacherId)",
                ("@subjectId", subjectId), ("@teacherId", teacherId));

            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Предметы_Преподаватели] ([SubjectId], [TeacherId])
                      VALUES (@subjectId, @teacherId)",
                    ("@subjectId", subjectId), ("@teacherId", teacherId));
            });
        }

        [Fact]
        public void UniqueConstraint_DuplicateParentChildLink_ThrowsException()
        {
            // Arrange
            var parentId = TestHelpers.CreateTestUser("dup_parent", "pass123", 4);
            var childId = TestHelpers.CreateTestUser("dup_child", "pass123", 3);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                  VALUES (@parentId, @childId, 'Родитель')",
                ("@parentId", parentId), ("@childId", childId));

            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                      VALUES (@parentId, @childId, 'Мать')",
                    ("@parentId", parentId), ("@childId", childId));
            });
        }

        #endregion

        #region Целостность данных при обновлении

        [Fact]
        public void Update_UserClass_MaintainsIntegrity()
        {
            // Arrange
            var class1Id = TestHelpers.CreateTestClass("Класс1", 2024);
            var class2Id = TestHelpers.CreateTestClass("Класс2", 2024);
            var studentId = TestHelpers.CreateTestUser("move_student", "pass123", 3, class1Id);

            // Act - переводим студента в другой класс
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Пользователи] SET [ClassId] = @newClassId WHERE [Id] = @studentId",
                ("@newClassId", class2Id), ("@studentId", studentId));

            // Assert
            var currentClassId = TestHelpers.ExecuteScalar(
                "SELECT [ClassId] FROM [Пользователи] WHERE [Id] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(class2Id, Convert.ToInt32(currentClassId));
        }

        #endregion
    }
}
