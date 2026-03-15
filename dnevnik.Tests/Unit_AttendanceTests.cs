using System;
using System.Data.SQLite;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Модульные тесты для модуля посещаемости (белый ящик)
    /// Покрытие: граничные значения статусов, валидация, CRUD операции
    /// </summary>
    public class Unit_AttendanceTests : IDisposable
    {
        private int _studentId;
        private int _teacherId;
        private int _subjectId;
        private int _classId;

        public Unit_AttendanceTests()
        {
            TestHelpers.SetupTestDatabase();
            SetupTestData();
        }

        private void SetupTestData()
        {
            _classId = TestHelpers.CreateTestClass("ТестКласс", 2024);
            _subjectId = TestHelpers.CreateTestSubject("ТестПредмет");
            _studentId = TestHelpers.CreateTestUser("test_student", "pass123", 3, _classId);
            _teacherId = TestHelpers.CreateTestUser("test_teacher", "pass123", 2);
        }

        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }

        #region Граничные значения статусов (Boundary Value Analysis)

        [Theory]
        [InlineData(1, "Присутствует")]
        [InlineData(2, "Отсутствует")]
        [InlineData(3, "Опоздал")]
        public void AddAttendance_ValidStatusValues_Success(int status, string description)
        {
            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, @status, date('now'))",
                ("@studentId", _studentId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@classId", _classId),
                ("@status", status));

            // Assert
            var savedStatus = TestHelpers.ExecuteScalar(
                "SELECT [Статус] FROM [Посещаемость] WHERE [StudentId] = @studentId AND [Статус] = @status",
                ("@studentId", _studentId),
                ("@status", status));
            Assert.Equal(status, Convert.ToInt32(savedStatus));
        }

        [Theory]
        [InlineData(0)]  // Ниже минимума
        [InlineData(-1)] // Отрицательное
        [InlineData(4)]  // Выше максимума
        [InlineData(10)] // Значительно выше
        public void AddAttendance_InvalidStatusValues_ThrowsException(int status)
        {
            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                      VALUES (@studentId, @subjectId, @teacherId, @classId, @status, date('now'))",
                    ("@studentId", _studentId),
                    ("@subjectId", _subjectId),
                    ("@teacherId", _teacherId),
                    ("@classId", _classId),
                    ("@status", status));
            });
        }

        #endregion

        #region Причины отсутствия

        [Theory]
        [InlineData("Болезнь")]
        [InlineData("Семейные обстоятельства")]
        [InlineData("Участие в олимпиаде")]
        [InlineData("Уважительная причина")]
        public void AddAttendance_WithReason_Success(string reason)
        {
            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Причина], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 2, @reason, date('now'))",
                ("@studentId", _studentId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@classId", _classId),
                ("@reason", reason));

            // Assert
            var savedReason = TestHelpers.ExecuteScalar(
                "SELECT [Причина] FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", _studentId));
            Assert.Equal(reason, savedReason?.ToString());
        }

        [Fact]
        public void AddAttendance_WithoutReason_Success()
        {
            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 1, date('now'))",
                ("@studentId", _studentId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@classId", _classId));

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", _studentId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        #endregion

        #region Даты посещаемости

        [Fact]
        public void AddAttendance_WithSpecificDate_Success()
        {
            // Arrange
            var date = "2024-01-15";

            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 1, @date)",
                ("@studentId", _studentId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@classId", _classId),
                ("@date", date));

            // Assert
            var savedDate = TestHelpers.ExecuteScalar(
                "SELECT [Дата] FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", _studentId));
            Assert.Contains("2024-01-15", savedDate?.ToString() ?? "");
        }

        [Fact]
        public void AddAttendance_MultipleDates_Success()
        {
            // Act - добавляем посещаемость за несколько дней
            for (int i = 0; i < 5; i++)
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                      VALUES (@studentId, @subjectId, @teacherId, @classId, 1, date('now', @offset))",
                    ("@studentId", _studentId),
                    ("@subjectId", _subjectId),
                    ("@teacherId", _teacherId),
                    ("@classId", _classId),
                    ("@offset", $"-{i} days"));
            }

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", _studentId));
            Assert.Equal(5, Convert.ToInt32(count));
        }

        #endregion

        #region Деактивация записей

        [Fact]
        public void DeactivateAttendance_SetsActiveToFalse()
        {
            // Arrange
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 1, date('now'))",
                ("@studentId", _studentId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@classId", _classId));

            // Act
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Посещаемость] SET [Активна] = 0 WHERE [StudentId] = @studentId",
                ("@studentId", _studentId));

            // Assert
            var isActive = TestHelpers.ExecuteScalar(
                "SELECT [Активна] FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", _studentId));
            Assert.Equal(0, Convert.ToInt32(isActive));
        }

        #endregion

        #region Статистика посещаемости

        [Fact]
        public void GetAttendanceStats_CalculatesCorrectly()
        {
            // Arrange - добавляем разные статусы
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 1, date('now', '-1 days'))",
                ("@studentId", _studentId), ("@subjectId", _subjectId), ("@teacherId", _teacherId), ("@classId", _classId));
            
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 1, date('now', '-2 days'))",
                ("@studentId", _studentId), ("@subjectId", _subjectId), ("@teacherId", _teacherId), ("@classId", _classId));
            
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 2, date('now', '-3 days'))",
                ("@studentId", _studentId), ("@subjectId", _subjectId), ("@teacherId", _teacherId), ("@classId", _classId));
            
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 3, date('now', '-4 days'))",
                ("@studentId", _studentId), ("@subjectId", _subjectId), ("@teacherId", _teacherId), ("@classId", _classId));

            // Assert
            var presentCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Посещаемость] WHERE [StudentId] = @studentId AND [Статус] = 1",
                ("@studentId", _studentId));
            var absentCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Посещаемость] WHERE [StudentId] = @studentId AND [Статус] = 2",
                ("@studentId", _studentId));
            var lateCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Посещаемость] WHERE [StudentId] = @studentId AND [Статус] = 3",
                ("@studentId", _studentId));

            Assert.Equal(2, Convert.ToInt32(presentCount));
            Assert.Equal(1, Convert.ToInt32(absentCount));
            Assert.Equal(1, Convert.ToInt32(lateCount));
        }

        #endregion
    }
}
