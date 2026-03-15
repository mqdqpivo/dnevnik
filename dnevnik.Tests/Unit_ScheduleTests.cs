using System;
using System.Data.SQLite;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Модульные тесты для модуля расписания (белый ящик)
    /// Покрытие: граничные значения дней недели, валидация времени
    /// </summary>
    public class Unit_ScheduleTests : IDisposable
    {
        private int _teacherId;
        private int _subjectId;
        private int _classId;

        public Unit_ScheduleTests()
        {
            TestHelpers.SetupTestDatabase();
            SetupTestData();
        }

        private void SetupTestData()
        {
            _classId = TestHelpers.CreateTestClass("ТестКласс", 2024);
            _subjectId = TestHelpers.CreateTestSubject("ТестПредмет");
            _teacherId = TestHelpers.CreateTestUser("test_teacher", "pass123", 2);
        }

        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }

        #region Граничные значения дней недели (Boundary Value Analysis)

        [Theory]
        [InlineData(1, "Понедельник")]
        [InlineData(2, "Вторник")]
        [InlineData(3, "Среда")]
        [InlineData(4, "Четверг")]
        [InlineData(5, "Пятница")]
        [InlineData(6, "Суббота")]
        [InlineData(7, "Воскресенье")]
        public void AddSchedule_ValidDayOfWeek_Success(int dayOfWeek, string dayName)
        {
            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания])
                  VALUES (@classId, @subjectId, @teacherId, @day, '08:00', '08:45')",
                ("@classId", _classId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@day", dayOfWeek));

            // Assert
            var savedDay = TestHelpers.ExecuteScalar(
                "SELECT [День_недели] FROM [Расписание] WHERE [ClassId] = @classId AND [День_недели] = @day",
                ("@classId", _classId),
                ("@day", dayOfWeek));
            Assert.Equal(dayOfWeek, Convert.ToInt32(savedDay));
        }

        [Theory]
        [InlineData(0)]  // Ниже минимума
        [InlineData(-1)] // Отрицательное
        [InlineData(8)]  // Выше максимума
        [InlineData(10)] // Значительно выше
        public void AddSchedule_InvalidDayOfWeek_ThrowsException(int dayOfWeek)
        {
            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания])
                      VALUES (@classId, @subjectId, @teacherId, @day, '08:00', '08:45')",
                    ("@classId", _classId),
                    ("@subjectId", _subjectId),
                    ("@teacherId", _teacherId),
                    ("@day", dayOfWeek));
            });
        }

        #endregion

        #region Временные слоты

        [Theory]
        [InlineData("08:00", "08:45")]
        [InlineData("09:00", "09:45")]
        [InlineData("10:00", "10:45")]
        [InlineData("11:00", "11:45")]
        [InlineData("12:00", "12:45")]
        [InlineData("13:00", "13:45")]
        [InlineData("14:00", "14:45")]
        public void AddSchedule_ValidTimeSlots_Success(string startTime, string endTime)
        {
            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания])
                  VALUES (@classId, @subjectId, @teacherId, 1, @start, @end)",
                ("@classId", _classId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@start", startTime),
                ("@end", endTime));

            // Assert
            var savedStart = TestHelpers.ExecuteScalar(
                "SELECT [Время_начала] FROM [Расписание] WHERE [ClassId] = @classId AND [Время_начала] = @start",
                ("@classId", _classId),
                ("@start", startTime));
            Assert.Equal(startTime, savedStart?.ToString());
        }

        #endregion

        #region Аудитории

        [Theory]
        [InlineData("Ауд. 101")]
        [InlineData("Ауд. 205")]
        [InlineData("Спортзал")]
        [InlineData("Компьютерный класс")]
        [InlineData(null)]
        public void AddSchedule_WithRoom_Success(string? room)
        {
            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания], [Аудитория])
                  VALUES (@classId, @subjectId, @teacherId, 1, '08:00', '08:45', @room)",
                ("@classId", _classId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId),
                ("@room", room ?? (object)DBNull.Value));

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Расписание] WHERE [ClassId] = @classId",
                ("@classId", _classId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        #endregion

        #region Полное расписание класса

        [Fact]
        public void AddSchedule_FullWeekSchedule_Success()
        {
            // Act - создаем расписание на всю неделю
            for (int day = 1; day <= 5; day++)
            {
                for (int lesson = 0; lesson < 6; lesson++)
                {
                    var startHour = 8 + lesson;
                    TestHelpers.ExecuteNonQuery(
                        @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания], [Аудитория])
                          VALUES (@classId, @subjectId, @teacherId, @day, @start, @end, @room)",
                        ("@classId", _classId),
                        ("@subjectId", _subjectId),
                        ("@teacherId", _teacherId),
                        ("@day", day),
                        ("@start", $"{startHour:D2}:00"),
                        ("@end", $"{startHour:D2}:45"),
                        ("@room", $"Ауд. {100 + lesson}"));
                }
            }

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Расписание] WHERE [ClassId] = @classId",
                ("@classId", _classId));
            Assert.Equal(30, Convert.ToInt32(count)); // 5 дней * 6 уроков
        }

        #endregion

        #region Деактивация расписания

        [Fact]
        public void DeactivateSchedule_SetsActiveToFalse()
        {
            // Arrange
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания])
                  VALUES (@classId, @subjectId, @teacherId, 1, '08:00', '08:45')",
                ("@classId", _classId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId));

            // Act
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Расписание] SET [Активен] = 0 WHERE [ClassId] = @classId",
                ("@classId", _classId));

            // Assert
            var isActive = TestHelpers.ExecuteScalar(
                "SELECT [Активен] FROM [Расписание] WHERE [ClassId] = @classId",
                ("@classId", _classId));
            Assert.Equal(0, Convert.ToInt32(isActive));
        }

        #endregion

        #region Каскадное удаление

        [Fact]
        public void DeleteClass_CascadesScheduleDeletion()
        {
            // Arrange
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания])
                  VALUES (@classId, @subjectId, @teacherId, 1, '08:00', '08:45')",
                ("@classId", _classId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId));

            // Act
            TestHelpers.ExecuteNonQuery("DELETE FROM [Классы] WHERE [Id] = @classId", ("@classId", _classId));

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Расписание] WHERE [ClassId] = @classId",
                ("@classId", _classId));
            Assert.Equal(0, Convert.ToInt32(count));
        }

        [Fact]
        public void DeleteSubject_CascadesScheduleDeletion()
        {
            // Arrange
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания])
                  VALUES (@classId, @subjectId, @teacherId, 1, '08:00', '08:45')",
                ("@classId", _classId),
                ("@subjectId", _subjectId),
                ("@teacherId", _teacherId));

            // Act
            TestHelpers.ExecuteNonQuery("DELETE FROM [Предметы] WHERE [Id] = @subjectId", ("@subjectId", _subjectId));

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Расписание] WHERE [SubjectId] = @subjectId",
                ("@subjectId", _subjectId));
            Assert.Equal(0, Convert.ToInt32(count));
        }

        #endregion
    }
}
