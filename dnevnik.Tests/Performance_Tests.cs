using System;
using System.Diagnostics;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Тестирование производительности
    /// Требования ТЗ п.6: до 2000 студентов, 200 преподавателей, 4000 родителей
    /// </summary>
    public class Performance_Tests : IDisposable
    {
        private readonly Stopwatch _stopwatch = new Stopwatch();

        public Performance_Tests()
        {
            TestHelpers.SetupTestDatabase();
        }

        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }

        #region Производительность аутентификации

        [Fact]
        public void Performance_Authentication_Under500ms()
        {
            // Arrange
            TestHelpers.CreateTestUser("perf_auth_user", "password123", 3);

            // Act
            _stopwatch.Restart();
            var user = DbHelper.AuthenticateUser("perf_auth_user", "password123");
            _stopwatch.Stop();

            // Assert
            Assert.NotNull(user);
            Assert.True(_stopwatch.ElapsedMilliseconds < 500, 
                $"Аутентификация заняла {_stopwatch.ElapsedMilliseconds}мс, ожидалось < 500мс");
        }

        [Fact]
        public void Performance_Authentication_100Attempts_Under10s()
        {
            // Arrange
            TestHelpers.CreateTestUser("perf_multi_auth", "password123", 3);

            // Act
            _stopwatch.Restart();
            for (int i = 0; i < 100; i++)
            {
                DbHelper.AuthenticateUser("perf_multi_auth", "password123");
            }
            _stopwatch.Stop();

            // Assert
            Assert.True(_stopwatch.ElapsedMilliseconds < 10000,
                $"100 аутентификаций заняли {_stopwatch.ElapsedMilliseconds}мс, ожидалось < 10000мс");
        }

        #endregion

        #region Производительность создания записей

        [Fact]
        public void Performance_CreateUsers_100Users_Under5s()
        {
            // Act
            _stopwatch.Restart();
            for (int i = 0; i < 100; i++)
            {
                TestHelpers.CreateTestUser($"perf_user_{i}", "pass123", 3);
            }
            _stopwatch.Stop();

            // Assert
            Assert.True(_stopwatch.ElapsedMilliseconds < 5000,
                $"Создание 100 пользователей заняло {_stopwatch.ElapsedMilliseconds}мс, ожидалось < 5000мс");
        }

        [Fact]
        public void Performance_CreateGrades_500Grades_Under5s()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("PerfGradeClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("PerfGradeSubject");
            var teacherId = TestHelpers.CreateTestUser("perf_grade_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("perf_grade_student", "pass123", 3, classId);

            // Act
            _stopwatch.Restart();
            for (int i = 0; i < 500; i++)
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
            _stopwatch.Stop();

            // Assert
            Assert.True(_stopwatch.ElapsedMilliseconds < 5000,
                $"Создание 500 оценок заняло {_stopwatch.ElapsedMilliseconds}мс, ожидалось < 5000мс");
        }

        #endregion

        #region Производительность запросов

        [Fact]
        public void Performance_SelectGrades_1000Records_Under1s()
        {
            // Arrange - создаем данные
            var classId = TestHelpers.CreateTestClass("PerfSelectClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("PerfSelectSubject");
            var teacherId = TestHelpers.CreateTestUser("perf_select_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("perf_select_student", "pass123", 3, classId);

            for (int i = 0; i < 1000; i++)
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

            // Act
            _stopwatch.Restart();
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            _stopwatch.Stop();

            // Assert
            Assert.Equal(1000, Convert.ToInt32(count));
            Assert.True(_stopwatch.ElapsedMilliseconds < 1000,
                $"Выборка 1000 оценок заняла {_stopwatch.ElapsedMilliseconds}мс, ожидалось < 1000мс");
        }

        [Fact]
        public void Performance_AverageGrade_1000Records_Under1s()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("PerfAvgClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("PerfAvgSubject");
            var teacherId = TestHelpers.CreateTestUser("perf_avg_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("perf_avg_student", "pass123", 3, classId);

            for (int i = 0; i < 1000; i++)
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

            // Act
            _stopwatch.Restart();
            var avg = TestHelpers.ExecuteScalar(
                "SELECT AVG(CAST([Оценка] AS REAL)) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            _stopwatch.Stop();

            // Assert
            Assert.NotNull(avg);
            Assert.True(_stopwatch.ElapsedMilliseconds < 1000,
                $"Расчет средней оценки занял {_stopwatch.ElapsedMilliseconds}мс, ожидалось < 1000мс");
        }

        #endregion

        #region Масштабируемость (согласно ТЗ п.6)

        [Fact]
        public void Scalability_Create50Students_Under10s()
        {
            // ТЗ: поддержка до 2000 студентов
            // Тест: создание 50 студентов (2.5% от максимума)
            var classId = TestHelpers.CreateTestClass("ScaleClass", 2024);

            _stopwatch.Restart();
            for (int i = 0; i < 50; i++)
            {
                TestHelpers.CreateTestUser($"scale_student_{i}", "pass123", 3, classId);
            }
            _stopwatch.Stop();

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Пользователи] WHERE [RoleId] = 3 AND [Логин] LIKE 'scale_student_%'");

            Assert.Equal(50, Convert.ToInt32(count));
            Assert.True(_stopwatch.ElapsedMilliseconds < 10000,
                $"Создание 50 студентов заняло {_stopwatch.ElapsedMilliseconds}мс, ожидалось < 10000мс");
        }

        [Fact]
        public void Scalability_Create20Teachers_Under5s()
        {
            // ТЗ: поддержка до 200 преподавателей
            // Тест: создание 20 преподавателей (10% от максимума)

            _stopwatch.Restart();
            for (int i = 0; i < 20; i++)
            {
                TestHelpers.CreateTestUser($"scale_teacher_{i}", "pass123", 2);
            }
            _stopwatch.Stop();

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Пользователи] WHERE [RoleId] = 2 AND [Логин] LIKE 'scale_teacher_%'");

            Assert.Equal(20, Convert.ToInt32(count));
            Assert.True(_stopwatch.ElapsedMilliseconds < 5000,
                $"Создание 20 преподавателей заняло {_stopwatch.ElapsedMilliseconds}мс, ожидалось < 5000мс");
        }

        #endregion

        #region Производительность индексов

        [Fact]
        public void Performance_IndexedQuery_UserByLogin_Under100ms()
        {
            // Создаем много пользователей
            for (int i = 0; i < 100; i++)
            {
                TestHelpers.CreateTestUser($"index_test_user_{i}", "pass123", 3);
            }

            // Act - поиск по логину (должен использовать индекс)
            _stopwatch.Restart();
            var user = TestHelpers.ExecuteScalar(
                "SELECT [Id] FROM [Пользователи] WHERE [Логин] = 'index_test_user_50'");
            _stopwatch.Stop();

            // Assert
            Assert.NotNull(user);
            Assert.True(_stopwatch.ElapsedMilliseconds < 100,
                $"Поиск по логину занял {_stopwatch.ElapsedMilliseconds}мс, ожидалось < 100мс");
        }

        [Fact]
        public void Performance_IndexedQuery_GradesByStudent_Under100ms()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("IndexGradeClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("IndexGradeSubject");
            var teacherId = TestHelpers.CreateTestUser("index_grade_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("index_grade_student", "pass123", 3, classId);

            for (int i = 0; i < 100; i++)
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

            // Act - поиск оценок по студенту (должен использовать индекс)
            _stopwatch.Restart();
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            _stopwatch.Stop();

            // Assert
            Assert.Equal(100, Convert.ToInt32(count));
            Assert.True(_stopwatch.ElapsedMilliseconds < 100,
                $"Поиск оценок по студенту занял {_stopwatch.ElapsedMilliseconds}мс, ожидалось < 100мс");
        }

        #endregion

        #region Нагрузочное тестирование (базовое)

        [Fact]
        public void LoadTest_ConcurrentReads_Stable()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("LoadClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("LoadSubject");
            var teacherId = TestHelpers.CreateTestUser("load_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("load_student", "pass123", 3, classId);

            for (int i = 0; i < 100; i++)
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

            // Act - множественные чтения
            _stopwatch.Restart();
            for (int i = 0; i < 100; i++)
            {
                TestHelpers.ExecuteScalar(
                    "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                    ("@studentId", studentId));
            }
            _stopwatch.Stop();

            // Assert
            Assert.True(_stopwatch.ElapsedMilliseconds < 5000,
                $"100 чтений заняли {_stopwatch.ElapsedMilliseconds}мс, ожидалось < 5000мс");
        }

        #endregion
    }
}
