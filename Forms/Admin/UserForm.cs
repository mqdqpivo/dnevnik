using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace dnevnik.Forms.Admin
{
    public partial class UserForm : Form
    {
        private int? userId;
        private bool isEditMode;

        public UserForm(int? userId = null)
        {
            this.userId = userId;
            this.isEditMode = userId.HasValue;
            InitializeComponent();
            
            // Устанавливаем заголовок после инициализации
            this.Text = isEditMode ? "Редактирование пользователя" : "Добавление пользователя";
            
            LoadData();
        }

        private void LoadData()
        {
            // Загружаем роли
            LoadRoles();
            
            // Загружаем классы
            LoadClasses();

            // Если режим редактирования, загружаем данные пользователя
            if (isEditMode && userId.HasValue)
            {
                LoadUserData();
            }
        }

        private void LoadRoles()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = "SELECT [Id], [Название] FROM [Роли] ORDER BY [Название]";
                    using (var command = new SQLiteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        roleCombo.Items.Clear();
                        while (reader.Read())
                        {
                            var roleItem = new ComboBoxItem
                            {
                                Text = reader.GetString("Название"),
                                Value = reader.GetInt32("Id")
                            };
                            roleCombo.Items.Add(roleItem);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ролей: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadClasses()
        {
            try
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
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки классов: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUserData()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT u.*, r.[Название] as RoleName, c.[Название] as ClassName
                        FROM [Пользователи] u
                        LEFT JOIN [Роли] r ON u.[RoleId] = r.[Id]
                        LEFT JOIN [Классы] c ON u.[ClassId] = c.[Id]
                        WHERE u.[Id] = @userId";
                    
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userId.Value);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                firstNameTextBox.Text = reader["Имя"].ToString();
                                lastNameTextBox.Text = reader["Фамилия"].ToString();
                                middleNameTextBox.Text = reader["Отчество"].ToString();
                                loginTextBox.Text = reader["Логин"].ToString();
                                emailTextBox.Text = reader["Email"].ToString();
                                phoneTextBox.Text = reader["Телефон"].ToString();
                                isActiveCheckBox.Checked = reader.GetBoolean("Активен");

                                // Устанавливаем роль
                                var roleName = reader["RoleName"].ToString();
                                foreach (ComboBoxItem item in roleCombo.Items)
                                {
                                    if (item.Text == roleName)
                                    {
                                        roleCombo.SelectedItem = item;
                                        break;
                                    }
                                }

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
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных пользователя: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(firstNameTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите имя.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                firstNameTextBox.Focus();
                return;
            }

            // Валидация имени (только буквы, пробелы и дефисы)
            if (!System.Text.RegularExpressions.Regex.IsMatch(firstNameTextBox.Text.Trim(), @"^[а-яА-ЯёЁa-zA-Z\s\-]+$"))
            {
                MessageBox.Show("Имя может содержать только буквы, пробелы и дефисы.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                firstNameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(lastNameTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите фамилию.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lastNameTextBox.Focus();
                return;
            }

            // Валидация фамилии (только буквы, пробелы и дефисы)
            if (!System.Text.RegularExpressions.Regex.IsMatch(lastNameTextBox.Text.Trim(), @"^[а-яА-ЯёЁa-zA-Z\s\-]+$"))
            {
                MessageBox.Show("Фамилия может содержать только буквы, пробелы и дефисы.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lastNameTextBox.Focus();
                return;
            }

            // Валидация отчества (если заполнено)
            if (!string.IsNullOrWhiteSpace(middleNameTextBox.Text))
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(middleNameTextBox.Text.Trim(), @"^[а-яА-ЯёЁa-zA-Z\s\-]+$"))
                {
                    MessageBox.Show("Отчество может содержать только буквы, пробелы и дефисы.", "Ошибка валидации", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    middleNameTextBox.Focus();
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(loginTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите логин.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                loginTextBox.Focus();
                return;
            }

            // Валидация логина (только латинские буквы, цифры и подчеркивания)
            if (!System.Text.RegularExpressions.Regex.IsMatch(loginTextBox.Text.Trim(), @"^[a-zA-Z0-9_]+$"))
            {
                MessageBox.Show("Логин может содержать только латинские буквы, цифры и подчеркивания.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                loginTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(emailTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите email.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                emailTextBox.Focus();
                return;
            }

            // Валидация email
            if (!System.Text.RegularExpressions.Regex.IsMatch(emailTextBox.Text.Trim(), 
                @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
            {
                MessageBox.Show("Пожалуйста, введите корректный email адрес.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                emailTextBox.Focus();
                return;
            }

            if (roleCombo.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите роль.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                roleCombo.Focus();
                return;
            }

            // Валидация телефона (если заполнен)
            if (!string.IsNullOrWhiteSpace(phoneTextBox.Text))
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(phoneTextBox.Text.Trim(), 
                    @"^[\+]?[0-9\s\-\(\)]{10,15}$"))
                {
                    MessageBox.Show("Пожалуйста, введите корректный номер телефона.", "Ошибка валидации", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    phoneTextBox.Focus();
                    return;
                }
            }

            if (!isEditMode && string.IsNullOrWhiteSpace(passwordTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите пароль.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextBox.Focus();
                return;
            }

            // Валидация пароля (минимум 6 символов)
            if (!string.IsNullOrWhiteSpace(passwordTextBox.Text) && passwordTextBox.Text.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextBox.Focus();
                return;
            }

            try
            {
                if (isEditMode)
                {
                    UpdateUser();
                }
                else
                {
                    CreateUser();
                }

                MessageBox.Show(isEditMode ? "Пользователь успешно обновлен!" : "Пользователь успешно создан!", 
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения пользователя: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateUser()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = @"
                    INSERT INTO [Пользователи] ([Имя], [Фамилия], [Отчество], [Логин], [Email], [Телефон], [Хеш_пароля], [RoleId], [ClassId], [Активен], [Дата_создания])
                    VALUES (@firstName, @lastName, @middleName, @login, @email, @phone, @password, @roleId, @classId, @isActive, CURRENT_TIMESTAMP)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    var selectedRole = (ComboBoxItem)roleCombo.SelectedItem;
                    var selectedClass = (ComboBoxItem)classCombo.SelectedItem;

                    command.Parameters.AddWithValue("@firstName", firstNameTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@lastName", lastNameTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@middleName", string.IsNullOrWhiteSpace(middleNameTextBox.Text) ? (object)DBNull.Value : middleNameTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@login", loginTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@email", emailTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(phoneTextBox.Text) ? (object)DBNull.Value : phoneTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@password", BCrypt.Net.BCrypt.HashPassword(passwordTextBox.Text));
                    command.Parameters.AddWithValue("@roleId", selectedRole.Value);
                    command.Parameters.AddWithValue("@classId", selectedClass?.Value ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@isActive", isActiveCheckBox.Checked);

                    command.ExecuteNonQuery();
                }
            }

            // Логируем действие
            var currentUser = MainMenuForm.CurrentUser;
            if (currentUser != null)
            {
                var description = $"Создан пользователь: {firstNameTextBox.Text.Trim()} {lastNameTextBox.Text.Trim()} ({loginTextBox.Text.Trim()})";
                DbHelper.LogAction(currentUser.Id, "Создание", description, "Пользователь");
            }
        }

        private void UpdateUser()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                
                string query;
                if (!string.IsNullOrWhiteSpace(passwordTextBox.Text))
                {
                    // Обновляем с паролем
                    query = @"
                        UPDATE [Пользователи] 
                        SET [Имя] = @firstName, [Фамилия] = @lastName, [Отчество] = @middleName, 
                            [Логин] = @login, [Email] = @email, [Телефон] = @phone, 
                            [Хеш_пароля] = @password, [RoleId] = @roleId, [ClassId] = @classId, 
                            [Активен] = @isActive
                        WHERE [Id] = @userId";
                }
                else
                {
                    // Обновляем без пароля
                    query = @"
                        UPDATE [Пользователи] 
                        SET [Имя] = @firstName, [Фамилия] = @lastName, [Отчество] = @middleName, 
                            [Логин] = @login, [Email] = @email, [Телефон] = @phone, 
                            [RoleId] = @roleId, [ClassId] = @classId, 
                            [Активен] = @isActive
                        WHERE [Id] = @userId";
                }

                using (var command = new SQLiteCommand(query, connection))
                {
                    var selectedRole = (ComboBoxItem)roleCombo.SelectedItem;
                    var selectedClass = (ComboBoxItem)classCombo.SelectedItem;

                    command.Parameters.AddWithValue("@firstName", firstNameTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@lastName", lastNameTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@middleName", string.IsNullOrWhiteSpace(middleNameTextBox.Text) ? (object)DBNull.Value : middleNameTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@login", loginTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@email", emailTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(phoneTextBox.Text) ? (object)DBNull.Value : phoneTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@roleId", selectedRole.Value);
                    command.Parameters.AddWithValue("@classId", selectedClass?.Value ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@isActive", isActiveCheckBox.Checked);
                    command.Parameters.AddWithValue("@userId", userId.Value);

                    if (!string.IsNullOrWhiteSpace(passwordTextBox.Text))
                    {
                        command.Parameters.AddWithValue("@password", BCrypt.Net.BCrypt.HashPassword(passwordTextBox.Text));
                    }

                    command.ExecuteNonQuery();
                }
            }

            // Логируем действие
            var currentUser = MainMenuForm.CurrentUser;
            if (currentUser != null)
            {
                var description = $"Обновлен пользователь: {firstNameTextBox.Text.Trim()} {lastNameTextBox.Text.Trim()} ({loginTextBox.Text.Trim()})";
                DbHelper.LogAction(currentUser.Id, "Редактирование", description, "Пользователь", userId);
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
