using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Data.SQLite;

namespace dnevnik.Forms.Teacher
{
    public partial class TeacherGradeForm : Form
    {
        private int? gradeId;
        private bool isEditMode;

        public TeacherGradeForm(int? id = null)
        {
            gradeId = id;
            isEditMode = id.HasValue;
            InitializeComponent();
            
            // Устанавливаем заголовок после инициализации
            this.Text = isEditMode ? "Редактирование оценки" : "Добавление оценки";
            
            LoadComboBoxes();
            if (isEditMode)
            {
                LoadData();
            }
        }


        private void LoadComboBoxes()
        {
            LoadClasses();
            LoadSubjects();
            LoadGradeTypes();
        }

        private void LoadClasses()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT DISTINCT c.[Id], c.[Название]
                        FROM [Классы] c
                        INNER JOIN [Расписание] r ON c.[Id] = r.[ClassId]
                        WHERE r.[TeacherId] = @teacherId AND c.[Активен] = 1
                        ORDER BY c.[Название]";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        var teacherId = MainMenuForm.CurrentUser?.Id;
                        if (teacherId == null)
                        {
                            MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        command.Parameters.AddWithValue("@teacherId", teacherId.Value);
                        using (var reader = command.ExecuteReader())
                        {
                            classCombo.Items.Clear();
                            
                            while (reader.Read())
                            {
                                classCombo.Items.Add(new ComboBoxItem
                                {
                                    Text = reader["Название"].ToString(),
                                    Value = reader.GetInt32("Id")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки классов: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStudents(int classId)
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT [Id], [Фамилия], [Имя], [Отчество]
                        FROM [Пользователи]
                        WHERE [ClassId] = @classId AND [RoleId] = 3 AND [Активен] = 1
                        ORDER BY [Фамилия], [Имя]";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@classId", classId);
                        using (var reader = command.ExecuteReader())
                        {
                            studentCombo.Items.Clear();
                            
                            while (reader.Read())
                            {
                                var fullName = $"{reader["Фамилия"]} {reader["Имя"]} {reader["Отчество"]}".Trim();
                                studentCombo.Items.Add(new ComboBoxItem
                                {
                                    Text = fullName,
                                    Value = reader.GetInt32("Id")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки учеников: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSubjects()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT DISTINCT s.[Id], s.[Название]
                        FROM [Предметы] s
                        INNER JOIN [Расписание] r ON s.[Id] = r.[SubjectId]
                        WHERE r.[TeacherId] = @teacherId
                        ORDER BY s.[Название]";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        var teacherId = MainMenuForm.CurrentUser?.Id;
                        if (teacherId == null)
                        {
                            MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        command.Parameters.AddWithValue("@teacherId", teacherId.Value);
                        using (var reader = command.ExecuteReader())
                        {
                            subjectCombo.Items.Clear();
                            
                            while (reader.Read())
                            {
                                subjectCombo.Items.Add(new ComboBoxItem
                                {
                                    Text = reader["Название"].ToString(),
                                    Value = reader.GetInt32("Id")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки предметов: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGradeTypes()
        {
            typeCombo.Items.Clear();
            typeCombo.Items.Add("Контрольная работа");
            typeCombo.Items.Add("Самостоятельная работа");
            typeCombo.Items.Add("Домашняя работа");
            typeCombo.Items.Add("Устный ответ");
            typeCombo.Items.Add("Лабораторная работа");
            typeCombo.Items.Add("Проект");
            typeCombo.Items.Add("Экзамен");
            typeCombo.Items.Add("Зачет");
        }

        private void LoadData()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT g.[StudentId], g.[SubjectId], g.[ClassId], g.[Оценка], 
                               g.[Тип_оценки], g.[Дата_оценки], g.[Комментарий]
                        FROM [Оценки] g
                        WHERE g.[Id] = @id AND g.[TeacherId] = @teacherId";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", gradeId);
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
                            if (reader.Read())
                            {
                                // Загружаем классы и выбираем нужный
                                LoadClasses();
                                var classId = reader.GetInt32("ClassId");
                                for (int i = 0; i < classCombo.Items.Count; i++)
                                {
                                    if ((classCombo.Items[i] as ComboBoxItem)?.Value == classId)
                                    {
                                        classCombo.SelectedIndex = i;
                                        break;
                                    }
                                }

                                // Загружаем учеников и выбираем нужного
                                LoadStudents(classId);
                                var studentId = reader.GetInt32("StudentId");
                                for (int i = 0; i < studentCombo.Items.Count; i++)
                                {
                                    if ((studentCombo.Items[i] as ComboBoxItem)?.Value == studentId)
                                    {
                                        studentCombo.SelectedIndex = i;
                                        break;
                                    }
                                }

                                // Загружаем предметы и выбираем нужный
                                LoadSubjects();
                                var subjectId = reader.GetInt32("SubjectId");
                                for (int i = 0; i < subjectCombo.Items.Count; i++)
                                {
                                    if ((subjectCombo.Items[i] as ComboBoxItem)?.Value == subjectId)
                                    {
                                        subjectCombo.SelectedIndex = i;
                                        break;
                                    }
                                }

                                gradeNumeric.Value = Convert.ToDecimal(reader["Оценка"]);
                                typeCombo.Text = reader["Тип_оценки"].ToString();
                                
                                var dateValue = reader["Дата_оценки"];
                                if (dateValue != DBNull.Value)
                                {
                                    datePicker.Value = Convert.ToDateTime(dateValue);
                                }
                                
                                commentTextBox.Text = reader["Комментарий"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Оценка не найдена или у вас нет прав на ее редактирование.", "Доступ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных оценки: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClassCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (classCombo.SelectedItem is ComboBoxItem selectedClass)
            {
                LoadStudents(selectedClass.Value);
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

            if (studentCombo.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите ученика.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                studentCombo.Focus();
                return;
            }

            if (subjectCombo.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите предмет.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                subjectCombo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(typeCombo.Text))
            {
                MessageBox.Show("Пожалуйста, выберите тип оценки.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                typeCombo.Focus();
                return;
            }

            // Валидация оценки (должна быть от 2 до 5)
            if (gradeNumeric.Value < 2 || gradeNumeric.Value > 5)
            {
                MessageBox.Show("Оценка должна быть от 2 до 5.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                gradeNumeric.Focus();
                return;
            }

            // Валидация даты (не может быть в будущем)
            if (datePicker.Value.Date > DateTime.Now.Date)
            {
                MessageBox.Show("Дата оценки не может быть в будущем.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                datePicker.Focus();
                return;
            }

            try
            {
                if (isEditMode)
                {
                    UpdateGrade();
                }
                else
                {
                    CreateGrade();
                }

                MessageBox.Show(isEditMode ? "Оценка успешно обновлена!" : "Оценка успешно добавлена!", 
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения оценки: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateGrade()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = @"
                    INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], 
                                         [Оценка], [Тип_оценки], [Дата_оценки], [Комментарий], [Дата_создания])
                    VALUES (@studentId, @subjectId, @teacherId, @classId, @grade, @type, @date, @comment, CURRENT_TIMESTAMP)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    var selectedStudent = (ComboBoxItem)studentCombo.SelectedItem;
                    var selectedSubject = (ComboBoxItem)subjectCombo.SelectedItem;
                    var selectedClass = (ComboBoxItem)classCombo.SelectedItem;

                    command.Parameters.AddWithValue("@studentId", selectedStudent.Value);
                    command.Parameters.AddWithValue("@subjectId", selectedSubject.Value);
                    var teacherId = MainMenuForm.CurrentUser?.Id;
                    if (teacherId == null)
                    {
                        MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.Close();
                        return;
                    }
                    command.Parameters.AddWithValue("@teacherId", teacherId.Value);
                    command.Parameters.AddWithValue("@classId", selectedClass.Value);
                    command.Parameters.AddWithValue("@grade", (int)gradeNumeric.Value);
                    command.Parameters.AddWithValue("@type", typeCombo.Text);
                    command.Parameters.AddWithValue("@date", datePicker.Value.Date);
                    command.Parameters.AddWithValue("@comment", commentTextBox.Text.Trim());

                    command.ExecuteNonQuery();
                }
            }

            // Логируем действие
            var currentUser = MainMenuForm.CurrentUser;
            if (currentUser != null)
            {
                var studentName = studentCombo.Text;
                var subjectName = subjectCombo.Text;
                var grade = gradeNumeric.Value;
                DbHelper.LogAction(currentUser.Id, "Создание", 
                    $"Добавлена оценка {grade} по предмету '{subjectName}' для ученика {studentName}", "Оценка");

                // Создаем уведомление для студента
                var selectedStudent = (ComboBoxItem)studentCombo.SelectedItem;
                if (selectedStudent != null)
                {
                    var title = "Новая оценка";
                    var message = $"Вам выставлена оценка {grade} по предмету '{subjectName}'";
                    DbHelper.CreateNotification(selectedStudent.Value, title, message, 1, null, "Оценка");
                }
            }
        }

        private void UpdateGrade()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = @"
                    UPDATE [Оценки] 
                    SET [StudentId] = @studentId, [SubjectId] = @subjectId, [ClassId] = @classId,
                        [Оценка] = @grade, [Тип_оценки] = @type, [Дата_оценки] = @date, 
                        [Комментарий] = @comment, [Дата_обновления] = CURRENT_TIMESTAMP
                    WHERE [Id] = @id AND [TeacherId] = @teacherId";

                using (var command = new SQLiteCommand(query, connection))
                {
                    var selectedStudent = (ComboBoxItem)studentCombo.SelectedItem;
                    var selectedSubject = (ComboBoxItem)subjectCombo.SelectedItem;
                    var selectedClass = (ComboBoxItem)classCombo.SelectedItem;

                    command.Parameters.AddWithValue("@studentId", selectedStudent.Value);
                    command.Parameters.AddWithValue("@subjectId", selectedSubject.Value);
                    command.Parameters.AddWithValue("@classId", selectedClass.Value);
                    command.Parameters.AddWithValue("@grade", (int)gradeNumeric.Value);
                    command.Parameters.AddWithValue("@type", typeCombo.Text);
                    command.Parameters.AddWithValue("@date", datePicker.Value.Date);
                    command.Parameters.AddWithValue("@comment", commentTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@id", gradeId.Value);
                    var teacherIdUpdate = MainMenuForm.CurrentUser?.Id;
                    if (teacherIdUpdate == null)
                    {
                        MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.Close();
                        return;
                    }
                    command.Parameters.AddWithValue("@teacherId", teacherIdUpdate.Value);

                    command.ExecuteNonQuery();
                }
            }

            // Логируем действие
            var currentUser = MainMenuForm.CurrentUser;
            if (currentUser != null)
            {
                var studentName = studentCombo.Text;
                var subjectName = subjectCombo.Text;
                var grade = gradeNumeric.Value;
                DbHelper.LogAction(currentUser.Id, "Редактирование", 
                    $"Обновлена оценка {grade} по предмету '{subjectName}' для ученика {studentName}", "Оценка", gradeId);

                // Создаем уведомление для студента об изменении оценки
                var selectedStudent = (ComboBoxItem)studentCombo.SelectedItem;
                if (selectedStudent != null)
                {
                    var title = "Изменена оценка";
                    var message = $"Ваша оценка по предмету '{subjectName}' изменена на {grade}";
                    DbHelper.CreateNotification(selectedStudent.Value, title, message, 1, gradeId, "Оценка");
                }
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private class ComboBoxItem
        {
            public string Text { get; set; } = "";
            public int Value { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }
    }
}
