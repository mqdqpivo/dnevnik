using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Data.SQLite;

namespace dnevnik.Forms.Teacher
{
    public partial class TeacherAttendanceForm : Form
    {
        private int classId;
        private DateTime attendanceDate;

        public TeacherAttendanceForm(int selectedClassId, DateTime selectedDate)
        {
            classId = selectedClassId;
            attendanceDate = selectedDate;
            InitializeComponent();
            
            // Устанавливаем заголовок после инициализации
            this.Text = $"Отметка посещаемости - {attendanceDate:dd.MM.yyyy}";
            
            LoadStudents();
        }


        private void LoadStudents()
        {
            try
            {
                Console.WriteLine($"LoadStudents: classId = {classId}, date = {attendanceDate:yyyy-MM-dd}");
                Console.WriteLine($"LoadStudents: studentsDataGrid.Columns.Count = {studentsDataGrid.Columns.Count}");
                
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    
                    // Сначала проверим, есть ли вообще ученики в базе
                    var checkQuery = @"
                        SELECT COUNT(*) as TotalStudents
                        FROM [Пользователи] u
                        WHERE u.[RoleId] = 3 AND u.[Активен] = 1";
                    
                    using (var checkCommand = new SQLiteCommand(checkQuery, connection))
                    {
                        var totalStudents = Convert.ToInt32(checkCommand.ExecuteScalar());
                        Console.WriteLine($"LoadStudents: всего учеников в базе: {totalStudents}");
                    }
                    
                    // Проверим, есть ли ученики в конкретном классе
                    var classCheckQuery = @"
                        SELECT COUNT(*) as ClassStudents
                        FROM [Пользователи] u
                        WHERE u.[ClassId] = @classId AND u.[RoleId] = 3 AND u.[Активен] = 1";
                    
                    using (var classCheckCommand = new SQLiteCommand(classCheckQuery, connection))
                    {
                        classCheckCommand.Parameters.AddWithValue("@classId", classId);
                        var classStudents = Convert.ToInt32(classCheckCommand.ExecuteScalar());
                        Console.WriteLine($"LoadStudents: учеников в классе {classId}: {classStudents}");
                    }
                    
                    // Проверим название класса
                    var classNameQuery = @"
                        SELECT [Название] 
                        FROM [Классы] 
                        WHERE [Id] = @classId";
                    
                    using (var classNameCommand = new SQLiteCommand(classNameQuery, connection))
                    {
                        classNameCommand.Parameters.AddWithValue("@classId", classId);
                        var className = classNameCommand.ExecuteScalar()?.ToString() ?? "Неизвестно";
                        Console.WriteLine($"LoadStudents: название класса {classId}: {className}");
                    }
                    
                    // Проверим все классы и количество учеников в каждом
                    var allClassesQuery = @"
                        SELECT c.[Id], c.[Название], COUNT(u.[Id]) as StudentCount
                        FROM [Классы] c
                        LEFT JOIN [Пользователи] u ON c.[Id] = u.[ClassId] AND u.[RoleId] = 3 AND u.[Активен] = 1
                        GROUP BY c.[Id], c.[Название]
                        ORDER BY c.[Название]";
                    
                    using (var allClassesCommand = new SQLiteCommand(allClassesQuery, connection))
                    {
                        using (var reader = allClassesCommand.ExecuteReader())
                        {
                            Console.WriteLine("Все классы и количество учеников:");
                            while (reader.Read())
                            {
                                var classId = reader.GetInt32("Id");
                                var className = reader.GetString("Название");
                                var studentCount = reader.GetInt32("StudentCount");
                                Console.WriteLine($"  Класс {className} (ID: {classId}): {studentCount} учеников");
                            }
                        }
                    }
                    
                    var query = @"
                        SELECT u.[Id], u.[Фамилия], u.[Имя], u.[Отчество]
                        FROM [Пользователи] u
                        WHERE u.[ClassId] = @classId AND u.[RoleId] = 3 AND u.[Активен] = 1
                        ORDER BY u.[Фамилия], u.[Имя]";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@classId", classId);
                        using (var reader = command.ExecuteReader())
                        {
                            int studentCount = 0;
                            while (reader.Read())
                            {
                                var fullName = $"{reader["Фамилия"]} {reader["Имя"]} {reader["Отчество"]}".Trim();
                                Console.WriteLine($"LoadStudents: найден ученик: {fullName} (ID: {reader["Id"]})");
                                
                                var row = new DataGridViewRow();
                                row.CreateCells(studentsDataGrid);
                                
                                // Используем индексы колонок вместо имен
                                if (studentsDataGrid.Columns.Count >= 4)
                                {
                                    row.Cells[0].Value = reader.GetInt32("Id"); // StudentId
                                    row.Cells[1].Value = fullName; // StudentName
                                    row.Cells[2].Value = "Присутствовал"; // Status
                                    row.Cells[3].Value = ""; // Reason
                                    
                                    Console.WriteLine($"LoadStudents: добавлена строка для {fullName}");
                                }
                                else
                                {
                                    Console.WriteLine($"LoadStudents: ОШИБКА - недостаточно колонок в DataGridView: {studentsDataGrid.Columns.Count}");
                                }
                                
                                studentsDataGrid.Rows.Add(row);
                                studentCount++;
                            }
                            
                            Console.WriteLine($"LoadStudents: загружено {studentCount} учеников для класса {classId}");
                            
                            if (studentCount == 0)
                            {
                                Console.WriteLine("Нет учеников в выбранном классе");
                                
                                // Покажем сообщение пользователю
                                MessageBox.Show($"В классе с ID {classId} не найдено учеников.\n\nПроверьте:\n1. Есть ли ученики в базе данных\n2. Правильно ли выбран класс\n3. Активны ли ученики", 
                                    "Нет данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки учеников: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                MessageBox.Show($"Ошибка загрузки учеников: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            // Валидация
            if (studentsDataGrid.Rows.Count == 0)
            {
                MessageBox.Show("Нет учеников для отметки посещаемости.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяем, что все ученики имеют выбранный статус
            foreach (DataGridViewRow row in studentsDataGrid.Rows)
            {
                var statusText = row.Cells[2].Value?.ToString();
                if (string.IsNullOrWhiteSpace(statusText))
                {
                    MessageBox.Show("Пожалуйста, выберите статус посещаемости для всех учеников.", "Ошибка валидации", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    studentsDataGrid.CurrentCell = row.Cells[2];
                    studentsDataGrid.Focus();
                    return;
                }
            }

            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    
                    // Получаем предметы для этого класса и текущего преподавателя
                    var subjectsQuery = @"
                        SELECT DISTINCT s.[Id] as SubjectId
                        FROM [Предметы] s
                        INNER JOIN [Расписание] r ON s.[Id] = r.[SubjectId]
                        WHERE r.[ClassId] = @classId AND r.[TeacherId] = @teacherId AND r.[Активен] = 1
                    ";
                    
                    var subjectIds = new List<int>();
                    using (var command = new System.Data.SQLite.SQLiteCommand(subjectsQuery, connection))
                    {
                        command.Parameters.AddWithValue("@classId", classId);
                        var teacherId = MainMenuForm.CurrentUser?.Id;
                        if (teacherId == null)
                        {
                            MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            this.Close();
                            return;
                        }
                        command.Parameters.AddWithValue("@teacherId", teacherId.Value);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                subjectIds.Add(reader.GetInt32("SubjectId"));
                            }
                        }
                    }

                    // Сохраняем посещаемость для каждого ученика по каждому предмету
                    foreach (DataGridViewRow row in studentsDataGrid.Rows)
                    {
                        // Используем индексы колонок вместо имен
                        var studentId = Convert.ToInt32(row.Cells[0].Value); // StudentId
                        var statusText = row.Cells[2].Value?.ToString() ?? "Присутствовал"; // Status
                        var reason = row.Cells[3].Value?.ToString() ?? ""; // Reason
                        
                        // Конвертируем статус в число
                        var status = statusText switch
                        {
                            "Присутствовал" => 1,
                            "Отсутствовал" => 2,
                            "Опоздал" => 3,
                            _ => 1
                        };

                        foreach (var subjectId in subjectIds)
                        {
                            // Проверяем, есть ли уже запись посещаемости
                            var checkQuery = @"
                                SELECT COUNT(*) FROM [Посещаемость] 
                                WHERE [StudentId] = @studentId AND [SubjectId] = @subjectId 
                                AND [TeacherId] = @teacherId AND [ClassId] = @classId 
                                AND date([Дата]) = date(@date)
                            ";
                            
                            int existingCount = 0;
                            using (var checkCommand = new SQLiteCommand(checkQuery, connection))
                            {
                                checkCommand.Parameters.AddWithValue("@studentId", studentId);
                                checkCommand.Parameters.AddWithValue("@subjectId", subjectId);
                                var teacherId2 = MainMenuForm.CurrentUser?.Id;
                                if (teacherId2 == null)
                                {
                                    MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    this.Close();
                                    return;
                                }
                                checkCommand.Parameters.AddWithValue("@teacherId", teacherId2.Value);
                                checkCommand.Parameters.AddWithValue("@classId", classId);
                                checkCommand.Parameters.AddWithValue("@date", attendanceDate.Date);
                                existingCount = Convert.ToInt32(checkCommand.ExecuteScalar());
                            }

                            if (existingCount > 0)
                            {
                                // Обновляем существующую запись
                                var updateQuery = @"
                                    UPDATE [Посещаемость] 
                                    SET [Статус] = @status, [Причина] = @reason
                                    WHERE [StudentId] = @studentId AND [SubjectId] = @subjectId 
                                    AND [TeacherId] = @teacherId AND [ClassId] = @classId 
                                    AND date([Дата]) = date(@date)
                                ";
                                
                                using (var updateCommand = new SQLiteCommand(updateQuery, connection))
                                {
                                    updateCommand.Parameters.AddWithValue("@status", status);
                                    updateCommand.Parameters.AddWithValue("@reason", reason);
                                    updateCommand.Parameters.AddWithValue("@studentId", studentId);
                                    updateCommand.Parameters.AddWithValue("@subjectId", subjectId);
                                    var teacherId3 = MainMenuForm.CurrentUser?.Id;
                                    if (teacherId3 == null)
                                    {
                                        MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        this.Close();
                                        return;
                                    }
                                    updateCommand.Parameters.AddWithValue("@teacherId", teacherId3.Value);
                                    updateCommand.Parameters.AddWithValue("@classId", classId);
                                    updateCommand.Parameters.AddWithValue("@date", attendanceDate.Date);
                                    updateCommand.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // Создаем новую запись
                                var insertQuery = @"
                                    INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], 
                                                               [Статус], [Причина], [Дата], [Дата_создания]) 
                                    VALUES (@studentId, @subjectId, @teacherId, @classId, @status, @reason, @date, CURRENT_TIMESTAMP)
                                ";
                                
                                using (var insertCommand = new SQLiteCommand(insertQuery, connection))
                                {
                                    insertCommand.Parameters.AddWithValue("@studentId", studentId);
                                    insertCommand.Parameters.AddWithValue("@subjectId", subjectId);
                                    var teacherId4 = MainMenuForm.CurrentUser?.Id;
                                    if (teacherId4 == null)
                                    {
                                        MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        this.Close();
                                        return;
                                    }
                                    insertCommand.Parameters.AddWithValue("@teacherId", teacherId4.Value);
                                    insertCommand.Parameters.AddWithValue("@classId", classId);
                                    insertCommand.Parameters.AddWithValue("@status", status);
                                    insertCommand.Parameters.AddWithValue("@reason", reason);
                                    insertCommand.Parameters.AddWithValue("@date", attendanceDate.Date);
                                    insertCommand.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }

                // Логируем действие
                var currentUser = MainMenuForm.CurrentUser;
                if (currentUser != null)
                {
                    DbHelper.LogAction(currentUser.Id, "Редактирование", 
                        $"Отмечена посещаемость для класса ID: {classId} на дату {attendanceDate:dd.MM.yyyy}", "Посещаемость");

                    // Создаем уведомления для студентов об изменении посещаемости
                    foreach (DataGridViewRow row in studentsDataGrid.Rows)
                    {
                        var studentId = Convert.ToInt32(row.Cells[0].Value); // StudentId
                        var statusText = row.Cells[2].Value?.ToString() ?? "Присутствовал"; // Status
                        var reason = row.Cells[3].Value?.ToString() ?? ""; // Reason
                        
                        if (statusText == "Отсутствовал" || statusText == "Опоздал")
                        {
                            var title = "Отметка посещаемости";
                            var message = $"Вам отмечена посещаемость: {statusText} на {attendanceDate:dd.MM.yyyy}";
                            if (!string.IsNullOrEmpty(reason))
                            {
                                message += $". Причина: {reason}";
                            }
                            DbHelper.CreateNotification(studentId, title, message, 2, null, "Посещаемость");
                        }
                    }
                }

                MessageBox.Show("Посещаемость успешно сохранена!", "Успех", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения посещаемости: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
