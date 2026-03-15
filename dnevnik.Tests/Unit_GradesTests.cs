using System;
using System.Data.SQLite;
using System.Configuration;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Модульные тесты для модуля оценок (белый ящик)
    /// Покрытие: граничные значения, валидация, CRUD операции
    /// </summary>
    public class Unit_GradesTests : IDisposable
    {
        private int _studentId;
        private int _teacherId;
        private int _subjectId;
        private int _classId;

        public Unit_GradesTests()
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

        #region Граничные значения оценок (Boundary Value Analysis)

        [Theory]
        [InlineData(2)] // Минимальная допустимая
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)] // Максимальная допустимая
        public void AddGrade_ValidGradeValues_Success(int grade)
        {
            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, @grade, date('now'))",
                ("@studentId", _studentId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@classId", _classId),
                ("@grade", grade));

            // Assert
            var savedGrade = TestHelpers.ExecuteScalar(
                "SELECT [Оценка] FROM [Оценки] WHERE [StudentId] = @studentId AND [Оценка] = @grade",
                ("@studentId", _studentId),
                ("@grade", grade));
            Assert.Equal(grade, Convert.ToInt32(savedGrade));
        }

        [Theory]
        [InlineData(1)]  // Ниже минимума
        [InlineData(0)]  // Ноль
        [InlineData(-1)] // Отрицательное
        [InlineData(6)]  // Выше максимума
        [InlineData(10)] // Значительно выше
        public void AddGrade_InvalidGradeValues_ThrowsException(int grade)
        {
            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                      VALUES (@studentId, @subjectId, @teacherId, @classId, @grade, date('now'))",
                    ("@studentId", _studentId),
                    ("@subjectId", _subjectId),
                    ("@teacherId", _teacherId),
                    ("@classId", _classId),
                    ("@grade", grade));
            });
        }

        #endregion

        #region Типы оценок

        [Theory]
        [InlineData("Контрольная")]
        [InlineData("Самостоятельная")]
        [InlineData("Домашняя работа")]
        [InlineData("Устный ответ")]
        [InlineData("Проект")]
        public void AddGrade_WithGradeType_Success(string gradeType)
        {
            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Тип_оценки], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, @type, date('now'))",
                ("@studentId", _studentId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@classId", _classId),
                ("@type", gradeType));

            // Assert
            var savedType = TestHelpers.ExecuteScalar(
                "SELECT [Тип_оценки] FROM [Оценки] WHERE [StudentId] = @studentId AND [Тип_оценки] = @type",
                ("@studentId", _studentId),
                ("@type", gradeType));
            Assert.Equal(gradeType, savedType?.ToString());
        }

        #endregion

        #region Комментарии к оценкам

        [Fact]
        public void AddGrade_WithComment_Success()
        {
            // Arrange
            var comment = "Отличная работа!";

            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Комментарий], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, @comment, date('now'))",
                ("@studentId", _studentId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@classId", _classId),
                ("@comment", comment));

            // Assert
            var savedComment = TestHelpers.ExecuteScalar(
                "SELECT [Комментарий] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", _studentId));
            Assert.Equal(comment, savedComment?.ToString());
        }

        [Fact]
        public void AddGrade_WithLongComment_Success()
        {
            // Arrange
            var comment = new string('А', 500); // Длинный комментарий

            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Комментарий], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, @comment, date('now'))",
                ("@studentId", _studentId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@classId", _classId),
                ("@comment", comment));

            // Assert
            var savedComment = TestHelpers.ExecuteScalar(
                "SELECT [Комментарий] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", _studentId));
            Assert.Equal(comment, savedComment?.ToString());
        }

        #endregion

        #region Даты оценок

        [Fact]
        public void AddGrade_WithSpecificDate_Success()
        {
            // Arrange
            var date = "2024-01-15";

            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, @date)",
                ("@studentId", _studentId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@classId", _classId),
                ("@date", date));

            // Assert
            var savedDate = TestHelpers.ExecuteScalar(
                "SELECT [Дата_оценки] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", _studentId));
            Assert.Contains("2024-01-15", savedDate?.ToString() ?? "");
        }

        #endregion

        #region Удаление и деактивация оценок

        [Fact]
        public void DeactivateGrade_SetsActiveToFalse()
        {
            // Arrange
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, date('now'))",
                ("@studentId", _studentId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@classId", _classId));

            // Act
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Оценки] SET [Активна] = 0 WHERE [StudentId] = @studentId",
                ("@studentId", _studentId));

            // Assert
            var isActive = TestHelpers.ExecuteScalar(
                "SELECT [Активна] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", _studentId));
            Assert.Equal(0, Convert.ToInt32(isActive));
        }

        #endregion

        #region Множественные оценки

        [Fact]
        public void AddMultipleGrades_ForSameStudent_Success()
        {
            // Act
            for (int i = 0; i < 5; i++)
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                      VALUES (@studentId, @subjectId, @teacherId, @classId, @grade, date('now', @offset))",
                    ("@studentId", _studentId),
                    ("@subjectId", _subjectId),
                    ("@teacherId", _teacherId),
                    ("@classId", _classId),
                    ("@grade", (i % 4) + 2),
                    ("@offset", $"-{i} days"));
            }

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", _studentId));
            Assert.Equal(5, Convert.ToInt32(count));
        }

        #endregion
    }
}
