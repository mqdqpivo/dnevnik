using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;

namespace dnevnik.Forms.Admin
{
    public partial class ClassForm : Form
    {
        private int? classId;
        private bool isEditMode;

        public ClassForm(int? id = null)
        {
            classId = id;
            isEditMode = id.HasValue;
            InitializeComponent();
            
            // Устанавливаем заголовок после инициализации
            this.Text = isEditMode ? "Редактирование класса" : "Добавление класса";
            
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
                    var query = "SELECT [Название], [Описание], [Учебный_год], [Активен] FROM [Классы] WHERE [Id] = @id";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", classId);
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
                MessageBox.Show($"Ошибка загрузки данных класса: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите название класса.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameTextBox.Focus();
                return;
            }

            // Валидация названия класса (формат: цифра + буква, например "10А", "1Б")
            if (!System.Text.RegularExpressions.Regex.IsMatch(nameTextBox.Text.Trim(), @"^[1-9]|1[0-1][А-Яа-я]$"))
            {
                MessageBox.Show("Название класса должно быть в формате: цифра + буква (например: 1А, 10Б, 11В).", "Ошибка валидации", 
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
                    UpdateClass();
                }
                else
                {
                    CreateClass();
                }

                MessageBox.Show(isEditMode ? "Класс успешно обновлен!" : "Класс успешно создан!", 
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения класса: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateClass()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = @"
                    INSERT INTO [Классы] ([Название], [Описание], [Учебный_год], [Активен], [Дата_создания])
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
                DbHelper.LogAction(currentUser.Id, "Создание", $"Создан новый класс: {nameTextBox.Text.Trim()}", "Класс");
            }
        }

        private void UpdateClass()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = @"
                    UPDATE [Классы] 
                    SET [Название] = @name, [Описание] = @description, [Учебный_год] = @year, 
                        [Активен] = @active, [Дата_обновления] = CURRENT_TIMESTAMP
                    WHERE [Id] = @id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", nameTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@description", string.IsNullOrWhiteSpace(descriptionTextBox.Text) ? (object)DBNull.Value : descriptionTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@year", (int)yearNumeric.Value);
                    command.Parameters.AddWithValue("@active", activeCheckBox.Checked);
                    command.Parameters.AddWithValue("@id", classId.Value);

                    command.ExecuteNonQuery();
                }
            }

            // Логируем действие
            var currentUser = MainMenuForm.CurrentUser;
            if (currentUser != null)
            {
                DbHelper.LogAction(currentUser.Id, "Редактирование", $"Обновлен класс: {nameTextBox.Text.Trim()}", "Класс", classId);
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
