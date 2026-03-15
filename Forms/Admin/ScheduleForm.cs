using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Data.SQLite;

namespace dnevnik.Forms.Admin
{
    public partial class ScheduleForm : Form
    {
        private int? scheduleId;
        private bool isEditMode;

        public ScheduleForm(int? id = null)
        {
            scheduleId = id;
            isEditMode = id.HasValue;
            InitializeComponent();
            
            // Устанавливаем заголовок после инициализации
            this.Text = isEditMode ? "Редактирование урока" : "Добавление урока";
            
            LoadComboBoxes();
            if (isEditMode)
            {
                // Загружаем данные после загрузки комбобоксов
                this.Load += (s, e) => LoadData();
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                LoadClasses();
                LoadSubjects();
                LoadTeachers();
                LoadDays();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadClasses()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = "SELECT [Id], [Название] FROM [Классы] ORDER BY [Название]";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    classCombo.Items.Clear();
                    while (reader.Read())
                    {
                        var classItem = new ComboBoxItem
                        {
                            Text = reader.GetString("Название"),
                            Value = reader.GetInt32("Id")
                        };
                        classCombo.Items.Add(classItem);
                    }
                }
            }
        }

        private void LoadSubjects()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = "SELECT [Id], [Название] FROM [Предметы] ORDER BY [Название]";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    subjectCombo.Items.Clear();
                    while (reader.Read())
                    {
                        var subjectItem = new ComboBoxItem
                        {
                            Text = reader.GetString("Название"),
                            Value = reader.GetInt32("Id")
                        };
                        subjectCombo.Items.Add(subjectItem);
                    }
                }
            }
        }

        private void LoadTeachers()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT u.[Id], u.[Фамилия], u.[Имя], u.[Отчество]
                        FROM [Пользователи] u
                        INNER JOIN [Роли] r ON u.[RoleId] = r.[Id]
                        WHERE r.[Название] = 'Преподаватель' AND u.[Активен] = 1
                        ORDER BY u.[Фамилия], u.[Имя]";
                    using (var command = new SQLiteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        teacherCombo.Items.Clear();
                        while (reader.Read())
                        {
                            var teacherItem = new ComboBoxItem
                            {
                                Text = $"{reader.GetString("Фамилия")} {reader.GetString("Имя")} {reader.GetString("Отчество")}".Trim(),
                                Value = reader.GetInt32("Id")
                            };
                            teacherCombo.Items.Add(teacherItem);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки учителей: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDays()
        {
            dayCombo.Items.Clear();
            dayCombo.Items.AddRange(new string[] { 
                "Понедельник", 
                "Вторник", 
                "Среда", 
                "Четверг", 
                "Пятница", 
                "Суббота", 
                "Воскресенье" 
            });
        }

        private void LoadData()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT s.*, c.[Название] as ClassName, sub.[Название] as SubjectName,
                               u.[Фамилия], u.[Имя], u.[Отчество]
                        FROM [Расписание] s
                        INNER JOIN [Классы] c ON s.[ClassId] = c.[Id]
                        INNER JOIN [Предметы] sub ON s.[SubjectId] = sub.[Id]
                        INNER JOIN [Пользователи] u ON s.[TeacherId] = u.[Id]
                        WHERE s.[Id] = @id";
                    
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", scheduleId);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Устанавливаем класс
                                var className = reader["ClassName"].ToString();
                                foreach (ComboBoxItem item in classCombo.Items)
                                {
                                    if (item.Text == className)
                                    {
                                        classCombo.SelectedItem = item;
                                        break;
                                    }
                                }

                                // Устанавливаем предмет
                                var subjectName = reader["SubjectName"].ToString();
                                foreach (ComboBoxItem item in subjectCombo.Items)
                                {
                                    if (item.Text == subjectName)
                                    {
                                        subjectCombo.SelectedItem = item;
                                        break;
                                    }
                                }

                                // Устанавливаем преподавателя
                                var teacherName = $"{reader["Фамилия"]} {reader["Имя"]} {reader["Отчество"]}".Trim();
                                foreach (ComboBoxItem item in teacherCombo.Items)
                                {
                                    if (item.Text == teacherName)
                                    {
                                        teacherCombo.SelectedItem = item;
                                        break;
                                    }
                                }

                                // Устанавливаем день недели
                                var dayNumber = reader.GetInt32("День_недели");
                                var dayNames = new string[] { "", "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" };
                                if (dayNumber >= 1 && dayNumber <= 7)
                                {
                                    dayCombo.SelectedItem = dayNames[dayNumber];
                                }

                                // Устанавливаем время
                                var startTimeValue = reader["Время_начала"];
                                var endTimeValue = reader["Время_окончания"];
                                if (startTimeValue != DBNull.Value && endTimeValue != DBNull.Value)
                                {
                                    var startTime = (TimeSpan)startTimeValue;
                                    var endTime = (TimeSpan)endTimeValue;
                                    startTimePicker.Value = DateTime.Today.Add(startTime);
                                    endTimePicker.Value = DateTime.Today.Add(endTime);
                                }
                                classroomTextBox.Text = reader["Аудитория"].ToString();
                                
                                var activeValue = reader["Активен"];
                                activeCheckBox.Checked = activeValue != DBNull.Value && Convert.ToBoolean(activeValue);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных урока: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            // Валидация
            if (classCombo.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите класс.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                classCombo.Focus();
                return;
            }

            if (subjectCombo.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите предмет.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                subjectCombo.Focus();
                return;
            }

            if (teacherCombo.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите преподавателя.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                teacherCombo.Focus();
                return;
            }

            if (dayCombo.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите день недели.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dayCombo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(classroomTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите номер аудитории.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                classroomTextBox.Focus();
                return;
            }

            // Валидация аудитории (только буквы, цифры, дефисы и слеши)
            if (!System.Text.RegularExpressions.Regex.IsMatch(classroomTextBox.Text.Trim(), @"^[а-яА-ЯёЁa-zA-Z0-9\-\/]+$"))
            {
                MessageBox.Show("Номер аудитории может содержать только буквы, цифры, дефисы и слеши.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                classroomTextBox.Focus();
                return;
            }

            // Валидация времени (время окончания должно быть позже времени начала)
            var startTime = startTimePicker.Value.TimeOfDay;
            var endTime = endTimePicker.Value.TimeOfDay;
            
            if (endTime <= startTime)
            {
                MessageBox.Show("Время окончания урока должно быть позже времени начала.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                endTimePicker.Focus();
                return;
            }

            // Валидация времени (урок не должен быть слишком коротким или длинным)
            var duration = endTime - startTime;
            if (duration.TotalMinutes < 30)
            {
                MessageBox.Show("Урок не может быть короче 30 минут.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                endTimePicker.Focus();
                return;
            }
            
            if (duration.TotalMinutes > 120)
            {
                MessageBox.Show("Урок не может быть длиннее 2 часов.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                endTimePicker.Focus();
                return;
            }

            try
            {
                if (isEditMode)
                {
                    UpdateSchedule();
                }
                else
                {
                    CreateSchedule();
                }

                MessageBox.Show(isEditMode ? "Урок успешно обновлен!" : "Урок успешно создан!", 
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения урока: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateSchedule()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = @"
                    INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], 
                                             [Время_начала], [Время_окончания], [Аудитория], [Активен], [Дата_создания])
                    VALUES (@classId, @subjectId, @teacherId, @day, @startTime, @endTime, @classroom, @active, CURRENT_TIMESTAMP)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    var selectedClass = (ComboBoxItem)classCombo.SelectedItem;
                    var selectedSubject = (ComboBoxItem)subjectCombo.SelectedItem;
                    var selectedTeacher = (ComboBoxItem)teacherCombo.SelectedItem;
                    var dayNumber = GetDayNumber(dayCombo.SelectedItem.ToString());

                    command.Parameters.AddWithValue("@classId", selectedClass.Value);
                    command.Parameters.AddWithValue("@subjectId", selectedSubject.Value);
                    command.Parameters.AddWithValue("@teacherId", selectedTeacher.Value);
                    command.Parameters.AddWithValue("@day", dayNumber);
                    command.Parameters.AddWithValue("@startTime", startTimePicker.Value.ToString("HH:mm"));
                    command.Parameters.AddWithValue("@endTime", endTimePicker.Value.ToString("HH:mm"));
                    command.Parameters.AddWithValue("@classroom", classroomTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@active", activeCheckBox.Checked);

                    command.ExecuteNonQuery();
                }
            }

            // Логируем действие
            var currentUser = MainMenuForm.CurrentUser;
            if (currentUser != null)
            {
                var className = ((ComboBoxItem)classCombo.SelectedItem).Text;
                var subjectName = ((ComboBoxItem)subjectCombo.SelectedItem).Text;
                var dayName = dayCombo.SelectedItem.ToString();
                DbHelper.LogAction(currentUser.Id, "Создание", $"Создан новый урок: {subjectName} в классе {className} ({dayName})", "Расписание");
            }
        }

        private void UpdateSchedule()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = @"
                    UPDATE [Расписание] 
                    SET [ClassId] = @classId, [SubjectId] = @subjectId, [TeacherId] = @teacherId, 
                        [День_недели] = @day, [Время_начала] = @startTime, [Время_окончания] = @endTime, 
                        [Аудитория] = @classroom, [Активен] = @active, [Дата_обновления] = CURRENT_TIMESTAMP
                    WHERE [Id] = @id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    var selectedClass = (ComboBoxItem)classCombo.SelectedItem;
                    var selectedSubject = (ComboBoxItem)subjectCombo.SelectedItem;
                    var selectedTeacher = (ComboBoxItem)teacherCombo.SelectedItem;
                    var dayNumber = GetDayNumber(dayCombo.SelectedItem.ToString());

                    command.Parameters.AddWithValue("@classId", selectedClass.Value);
                    command.Parameters.AddWithValue("@subjectId", selectedSubject.Value);
                    command.Parameters.AddWithValue("@teacherId", selectedTeacher.Value);
                    command.Parameters.AddWithValue("@day", dayNumber);
                    command.Parameters.AddWithValue("@startTime", startTimePicker.Value.ToString("HH:mm"));
                    command.Parameters.AddWithValue("@endTime", endTimePicker.Value.ToString("HH:mm"));
                    command.Parameters.AddWithValue("@classroom", classroomTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@active", activeCheckBox.Checked);
                    command.Parameters.AddWithValue("@id", scheduleId.Value);

                    command.ExecuteNonQuery();
                }
            }

            // Логируем действие
            var currentUser = MainMenuForm.CurrentUser;
            if (currentUser != null)
            {
                var className = ((ComboBoxItem)classCombo.SelectedItem).Text;
                var subjectName = ((ComboBoxItem)subjectCombo.SelectedItem).Text;
                var dayName = dayCombo.SelectedItem.ToString();
                DbHelper.LogAction(currentUser.Id, "Редактирование", $"Обновлен урок: {subjectName} в классе {className} ({dayName})", "Расписание", scheduleId);
            }
        }

        private int GetDayNumber(string dayName)
        {
            return dayName switch
            {
                "Понедельник" => 1,
                "Вторник" => 2,
                "Среда" => 3,
                "Четверг" => 4,
                "Пятница" => 5,
                "Суббота" => 6,
                "Воскресенье" => 7,
                _ => 1
            };
        }

        private class ComboBoxItem
        {
            public string Text { get; set; } = string.Empty;
            public int Value { get; set; }
            
            public override string ToString()
            {
                return Text;
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
