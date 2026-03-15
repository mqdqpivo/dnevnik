using System;
using System.Data.SQLite;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;

namespace dnevnik
{
    class FixTeacherData
    {
        public static void RunFix()
        {
            try
            {
                var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    
                    Console.WriteLine("=== Исправление данных учителей ===");
                    
                    // Получаем всех учителей
                    var allTeachers = new List<int>();
                    using (var command = new SQLiteCommand("SELECT [Id] FROM [Пользователи] WHERE [RoleId] = 2 ORDER BY [Id]", connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            allTeachers.Add(reader.GetInt32(0));
                        }
                    }
                    
                    // Получаем все предметы
                    var allSubjects = new List<int>();
                    using (var command = new SQLiteCommand("SELECT [Id] FROM [Предметы] ORDER BY [Id]", connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            allSubjects.Add(reader.GetInt32(0));
                        }
                    }
                    
                    // Получаем все классы
                    var allClasses = new List<int>();
                    using (var command = new SQLiteCommand("SELECT [Id] FROM [Классы] WHERE [Активен] = 1 ORDER BY [Id]", connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            allClasses.Add(reader.GetInt32(0));
                        }
                    }
                    
                    Console.WriteLine($"Найдено учителей: {allTeachers.Count}");
                    Console.WriteLine($"Найдено предметов: {allSubjects.Count}");
                    Console.WriteLine($"Найдено классов: {allClasses.Count}");
                    
                    if (allTeachers.Count == 0 || allSubjects.Count == 0 || allClasses.Count == 0)
                    {
                        Console.WriteLine("Недостаточно данных для создания связей!");
                        return;
                    }
                    
                    // Создаем связи учителей с предметами для тех, у кого их нет
                    var random = new Random();
                    foreach (var teacherId in allTeachers)
                    {
                        // Проверяем, есть ли у учителя связи с предметами
                        var hasSubjectLinks = false;
                        using (var command = new SQLiteCommand("SELECT COUNT(*) FROM [Предметы_Преподаватели] WHERE [TeacherId] = @teacherId", connection))
                        {
                            command.Parameters.AddWithValue("@teacherId", teacherId);
                            hasSubjectLinks = Convert.ToInt32(command.ExecuteScalar()) > 0;
                        }
                        
                        if (!hasSubjectLinks)
                        {
                            Console.WriteLine($"Создаем связи с предметами для учителя ID: {teacherId}");
                            
                            // Назначаем случайные предметы учителю
                            var subjectsForTeacher = allSubjects.OrderBy(x => random.Next()).Take(random.Next(2, 5)).ToList();
                            foreach (var subjectId in subjectsForTeacher)
                            {
                                var insertQuery = @"
                                    INSERT INTO [Предметы_Преподаватели] ([SubjectId], [TeacherId]) 
                                    VALUES (@subjectId, @teacherId)";
                                
                                using (var command = new SQLiteCommand(insertQuery, connection))
                                {
                                    command.Parameters.AddWithValue("@subjectId", subjectId);
                                    command.Parameters.AddWithValue("@teacherId", teacherId);
                                    command.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                    
                    // Создаем расписание для учителей, у которых его нет
                    foreach (var teacherId in allTeachers)
                    {
                        // Проверяем, есть ли у учителя расписание
                        var hasSchedule = false;
                        using (var command = new SQLiteCommand("SELECT COUNT(*) FROM [Расписание] WHERE [TeacherId] = @teacherId", connection))
                        {
                            command.Parameters.AddWithValue("@teacherId", teacherId);
                            hasSchedule = Convert.ToInt32(command.ExecuteScalar()) > 0;
                        }
                        
                        if (!hasSchedule)
                        {
                            Console.WriteLine($"Создаем расписание для учителя ID: {teacherId}");
                            
                            // Получаем предметы учителя
                            var teacherSubjects = new List<int>();
                            using (var command = new SQLiteCommand("SELECT [SubjectId] FROM [Предметы_Преподаватели] WHERE [TeacherId] = @teacherId", connection))
                            {
                                command.Parameters.AddWithValue("@teacherId", teacherId);
                                using (var reader = command.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        teacherSubjects.Add(reader.GetInt32(0));
                                    }
                                }
                            }
                            
                            if (teacherSubjects.Count > 0)
                            {
                                // Создаем расписание для нескольких классов
                                var classesForTeacher = allClasses.OrderBy(x => random.Next()).Take(Math.Min(3, allClasses.Count)).ToList();
                                
                                var timeSlots = new[] { 
                                    new { Start = "08:00", End = "08:45" },
                                    new { Start = "09:00", End = "09:45" },
                                    new { Start = "10:00", End = "10:45" },
                                    new { Start = "11:00", End = "11:45" },
                                    new { Start = "12:00", End = "12:45" }
                                };
                                
                                foreach (var classId in classesForTeacher)
                                {
                                    for (int day = 1; day <= 5; day++)
                                    {
                                        var lessonsPerDay = random.Next(2, 4);
                                        var selectedTimeSlots = timeSlots.OrderBy(x => random.Next()).Take(lessonsPerDay).OrderBy(x => x.Start).ToList();
                                        
                                        foreach (var timeSlot in selectedTimeSlots)
                                        {
                                            var subjectId = teacherSubjects[random.Next(teacherSubjects.Count)];
                                            
                                            var insertScheduleQuery = @"
                                                INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания], [Аудитория]) 
                                                VALUES (@classId, @subjectId, @teacherId, @day, @startTime, @endTime, @auditorium)";
                                            
                                            using (var command = new SQLiteCommand(insertScheduleQuery, connection))
                                            {
                                                command.Parameters.AddWithValue("@classId", classId);
                                                command.Parameters.AddWithValue("@subjectId", subjectId);
                                                command.Parameters.AddWithValue("@teacherId", teacherId);
                                                command.Parameters.AddWithValue("@day", day);
                                                command.Parameters.AddWithValue("@startTime", timeSlot.Start);
                                                command.Parameters.AddWithValue("@endTime", timeSlot.End);
                                                command.Parameters.AddWithValue("@auditorium", $"Ауд. {random.Next(100, 200)}");
                                                command.ExecuteNonQuery();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    
                    Console.WriteLine("\n=== Проверка после исправления ===");
                    
                    // Проверяем результат
                    foreach (var teacherId in allTeachers)
                    {
                        int subjectCount = 0;
                        int scheduleCount = 0;
                        
                        using (var command = new SQLiteCommand("SELECT COUNT(*) FROM [Предметы_Преподаватели] WHERE [TeacherId] = @teacherId", connection))
                        {
                            command.Parameters.AddWithValue("@teacherId", teacherId);
                            subjectCount = Convert.ToInt32(command.ExecuteScalar());
                        }
                        
                        using (var command = new SQLiteCommand("SELECT COUNT(*) FROM [Расписание] WHERE [TeacherId] = @teacherId", connection))
                        {
                            command.Parameters.AddWithValue("@teacherId", teacherId);
                            scheduleCount = Convert.ToInt32(command.ExecuteScalar());
                        }
                        
                        Console.WriteLine($"Учитель ID {teacherId}: {subjectCount} предметов, {scheduleCount} уроков в расписании");
                    }
                    
                    Console.WriteLine("\n✅ Данные успешно исправлены!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка: {ex.Message}");
            }
            
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
