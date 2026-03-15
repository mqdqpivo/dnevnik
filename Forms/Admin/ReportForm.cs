using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace dnevnik.Forms.Admin
{
    public partial class ReportForm : Form
    {
        private int? reportId;
        private bool isEditMode;

        public ReportForm(int? id = null)
        {
            reportId = id;
            isEditMode = id.HasValue;
            InitializeComponent();
            
            // Устанавливаем заголовок после инициализации
            this.Text = isEditMode ? "Редактирование отчета" : "Создание отчета";
            
            LoadComboBoxes();
            if (isEditMode)
            {
                LoadData();
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                LoadReportTypes();
                LoadClasses();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadReportTypes()
        {
            typeCombo.Items.Clear();
            typeCombo.Items.AddRange(new string[] { 
                "Отчет по успеваемости", 
                "Отчет по посещаемости", 
                "Отчет по поведению",
                "Сводный отчет"
            });
        }

        private void LoadClasses()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                // Если текущий пользователь преподаватель, показываем только его классы (из расписания)
                var current = MainMenuForm.CurrentUser;
                bool isTeacher = current != null && current.RoleId == 2;
                string query;
                if (isTeacher)
                {
                    query = @"
                        SELECT DISTINCT c.[Id], c.[Название]
                        FROM [Классы] c
                        INNER JOIN [Расписание] r ON c.[Id] = r.[ClassId]
                        WHERE r.[TeacherId] = @teacherId AND c.[Активен] = 1
                        ORDER BY c.[Название]";
                }
                else
                {
                    query = "SELECT [Id], [Название] FROM [Классы] WHERE [Активен] = 1 ORDER BY [Название]";
                }

                using (var command = new SQLiteCommand(query, connection))
                {
                    if (isTeacher)
                    {
                        command.Parameters.AddWithValue("@teacherId", current!.Id);
                    }

                    using (var reader = command.ExecuteReader())
                    {
                        classCombo.Items.Clear();
                        classCombo.Items.Add(new ComboBoxItem { Text = "Все классы", Value = 0 });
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
        }

        private void LoadData()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = "SELECT [Название], [Тип], [ClassId], [Дата_с], [Дата_по], [Сгенерирован] FROM [Отчеты] WHERE [Id] = @id";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", reportId);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                nameTextBox.Text = reader["Название"].ToString();
                                typeCombo.SelectedItem = reader["Тип"].ToString();
                                
                                var classIdValue = reader["ClassId"];
                                if (classIdValue != DBNull.Value)
                                {
                                    var classId = Convert.ToInt32(classIdValue);
                                    foreach (ComboBoxItem item in classCombo.Items)
                                    {
                                        if (item.Value == classId)
                                        {
                                            classCombo.SelectedItem = item;
                                            break;
                                        }
                                    }
                                }
                                else
                                {
                                    classCombo.SelectedIndex = 0; // "Все классы"
                                }

                                var startDateValue = reader["Дата_с"];
                                if (startDateValue != DBNull.Value)
                                {
                                    startDatePicker.Value = Convert.ToDateTime(startDateValue);
                                }

                                var endDateValue = reader["Дата_по"];
                                if (endDateValue != DBNull.Value)
                                {
                                    endDatePicker.Value = Convert.ToDateTime(endDateValue);
                                }

                                var generatedValue = reader["Сгенерирован"];
                                generatedCheckBox.Checked = generatedValue != DBNull.Value && Convert.ToBoolean(generatedValue);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных отчета: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите название отчета.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameTextBox.Focus();
                return;
            }

            // Валидация названия отчета (только буквы, цифры, пробелы, дефисы и скобки)
            if (!System.Text.RegularExpressions.Regex.IsMatch(nameTextBox.Text.Trim(), @"^[а-яА-ЯёЁa-zA-Z0-9\s\-\(\)]+$"))
            {
                MessageBox.Show("Название отчета может содержать только буквы, цифры, пробелы, дефисы и скобки.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameTextBox.Focus();
                return;
            }

            if (typeCombo.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите тип отчета.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                typeCombo.Focus();
                return;
            }

            if (startDatePicker.Value > endDatePicker.Value)
            {
                MessageBox.Show("Дата начала не может быть больше даты окончания.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                startDatePicker.Focus();
                return;
            }

            try
            {
                if (isEditMode)
                {
                    UpdateReport();
                }
                else
                {
                    CreateReport();
                }

                MessageBox.Show(isEditMode ? "Отчет успешно обновлен!" : "Отчет успешно создан!", 
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения отчета: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateReport()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = @"
                    INSERT INTO [Отчеты] ([CreatedById], [Название], [Тип], [ClassId], [Дата_с], [Дата_по], [Сгенерирован], [Дата_создания])
                    VALUES (@createdById, @name, @type, @classId, @startDate, @endDate, @generated, CURRENT_TIMESTAMP)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    var currentUserForReport = MainMenuForm.CurrentUser;
                    if (currentUserForReport == null)
                    {
                        MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.Close();
                        return;
                    }
                    command.Parameters.AddWithValue("@createdById", currentUserForReport.Id);
                    command.Parameters.AddWithValue("@name", nameTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@type", typeCombo.SelectedItem.ToString());
                    
                    var selectedClass = classCombo.SelectedItem as ComboBoxItem;
                    command.Parameters.AddWithValue("@classId", selectedClass?.Value == 0 ? (object)DBNull.Value : selectedClass?.Value);
                    
                    command.Parameters.AddWithValue("@startDate", startDatePicker.Value.Date);
                    command.Parameters.AddWithValue("@endDate", endDatePicker.Value.Date);
                    command.Parameters.AddWithValue("@generated", generatedCheckBox.Checked);

                    command.ExecuteNonQuery();
                }
            }

            // Логируем действие
            var currentUser = MainMenuForm.CurrentUser;
            if (currentUser != null)
            {
                var reportName = nameTextBox.Text.Trim();
                var reportType = typeCombo.SelectedItem?.ToString() ?? "Неизвестный тип";
                var className = classCombo.SelectedItem is ComboBoxItem selectedClassItem ? selectedClassItem.Text : "Все классы";
                DbHelper.LogAction(currentUser.Id, "Создание", $"Создан новый отчет: {reportName} (Тип: {reportType}, Класс: {className})", "Отчет");
            }
        }

        private void UpdateReport()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = @"
                    UPDATE [Отчеты] 
                    SET [Название] = @name, [Тип] = @type, [ClassId] = @classId, 
                        [Дата_с] = @startDate, [Дата_по] = @endDate, [Сгенерирован] = @generated, 
                        [Дата_обновления] = CURRENT_TIMESTAMP
                    WHERE [Id] = @id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", nameTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@type", typeCombo.SelectedItem.ToString());
                    
                    var selectedClass = classCombo.SelectedItem as ComboBoxItem;
                    command.Parameters.AddWithValue("@classId", selectedClass?.Value == 0 ? (object)DBNull.Value : selectedClass?.Value);
                    
                    command.Parameters.AddWithValue("@startDate", startDatePicker.Value.Date);
                    command.Parameters.AddWithValue("@endDate", endDatePicker.Value.Date);
                    command.Parameters.AddWithValue("@generated", generatedCheckBox.Checked);
                    command.Parameters.AddWithValue("@id", reportId.Value);

                    command.ExecuteNonQuery();
                }
            }

            // Логируем действие
            var currentUser = MainMenuForm.CurrentUser;
            if (currentUser != null)
            {
                var reportName = nameTextBox.Text.Trim();
                var reportType = typeCombo.SelectedItem?.ToString() ?? "Неизвестный тип";
                var className = classCombo.SelectedItem is ComboBoxItem selectedClassItem ? selectedClassItem.Text : "Все классы";
                DbHelper.LogAction(currentUser.Id, "Редактирование", $"Обновлен отчет: {reportName} (Тип: {reportType}, Класс: {className})", "Отчет", reportId);
            }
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
