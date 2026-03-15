using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;

namespace dnevnik.Forms.Admin
{
    public partial class SubjectForm : Form
    {
        private int? subjectId;
        private bool isEditMode;

        public SubjectForm(int? id = null)
        {
            subjectId = id;
            isEditMode = id.HasValue;
            InitializeComponent();
            
            // Устанавливаем заголовок после инициализации
            this.Text = isEditMode ? "Редактирование предмета" : "Добавление предмета";
            
            if (isEditMode)
            {
                LoadData();
            }
        }

        private void LoadData()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = "SELECT [Название], [Описание], [Учебный_год], [Активен] FROM [Предметы] WHERE [Id] = @id";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", subjectId);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                nameTextBox.Text = reader["Название"].ToString();
                                descriptionTextBox.Text = reader["Описание"].ToString();
                                var yearValue = reader["Учебный_год"];
                                if (yearValue == DBNull.Value)
                                {
                                    yearNumeric.Value = DateTime.Now.Year;
                                }
                                else
                                {
                                    if (int.TryParse(yearValue.ToString(), out int year))
                                    {
                                        yearNumeric.Value = year;
                                    }
                                    else
                                    {
                                        yearNumeric.Value = DateTime.Now.Year;
                                    }
                                }
                                var activeValue = reader["Активен"];
                                activeCheckBox.Checked = activeValue != DBNull.Value && Convert.ToBoolean(activeValue);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных предмета: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите название предмета.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameTextBox.Focus();
                return;
            }

            // Валидация названия предмета (только буквы, пробелы, дефисы и скобки)
            if (!System.Text.RegularExpressions.Regex.IsMatch(nameTextBox.Text.Trim(), @"^[а-яА-ЯёЁa-zA-Z\s\-\(\)]+$"))
            {
                MessageBox.Show("Название предмета может содержать только буквы, пробелы, дефисы и скобки.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameTextBox.Focus();
                return;
            }

            // Валидация учебного года (должен быть в разумных пределах)
            var currentYear = DateTime.Now.Year;
            if (yearNumeric.Value < 2000 || yearNumeric.Value > currentYear + 5)
            {
                MessageBox.Show($"Учебный год должен быть в диапазоне от 2000 до {currentYear + 5}.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                yearNumeric.Focus();
                return;
            }

            try
            {
                if (isEditMode)
                {
                    UpdateSubject();
                }
                else
                {
                    CreateSubject();
                }

                MessageBox.Show(isEditMode ? "Предмет успешно обновлен!" : "Предмет успешно создан!", 
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения предмета: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateSubject()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = @"
                    INSERT INTO [Предметы] ([Название], [Описание], [Учебный_год], [Активен], [Дата_создания])
                    VALUES (@name, @description, @year, @active, CURRENT_TIMESTAMP)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", nameTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@description", string.IsNullOrWhiteSpace(descriptionTextBox.Text) ? (object)DBNull.Value : descriptionTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@year", (int)yearNumeric.Value);
                    command.Parameters.AddWithValue("@active", activeCheckBox.Checked);

                    command.ExecuteNonQuery();
                }
            }

            // Логируем действие
            var currentUser = MainMenuForm.CurrentUser;
            if (currentUser != null)
            {
                DbHelper.LogAction(currentUser.Id, "Создание", $"Создан новый предмет: {nameTextBox.Text.Trim()}", "Предмет");
            }
        }

        private void UpdateSubject()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = @"
                    UPDATE [Предметы] 
                    SET [Название] = @name, [Описание] = @description, [Учебный_год] = @year, 
                        [Активен] = @active, [Дата_обновления] = CURRENT_TIMESTAMP
                    WHERE [Id] = @id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", nameTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@description", string.IsNullOrWhiteSpace(descriptionTextBox.Text) ? (object)DBNull.Value : descriptionTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@year", (int)yearNumeric.Value);
                    command.Parameters.AddWithValue("@active", activeCheckBox.Checked);
                    command.Parameters.AddWithValue("@id", subjectId.Value);

                    command.ExecuteNonQuery();
                }
            }

            // Логируем действие
            var currentUser = MainMenuForm.CurrentUser;
            if (currentUser != null)
            {
                DbHelper.LogAction(currentUser.Id, "Редактирование", $"Обновлен предмет: {nameTextBox.Text.Trim()}", "Предмет", subjectId);
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
