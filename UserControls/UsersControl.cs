using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace dnevnik.UserControls
{
    public partial class UsersControl : UserControl
    {
        private DataGridView usersDataGrid;
        private Button addButton;
        private Button editButton;
        private Button deleteButton;
        private Button refreshButton;
        private Button importButton;
        private TextBox searchTextBox;
        private ComboBox roleFilterCombo;
        private ComboBox classFilterCombo;
        private Label searchLabel;
        private Label roleFilterLabel;
        private Label classFilterLabel;

        public UsersControl()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Управление пользователями",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(20, 20),
                Size = new Size(400, 40)
            };

            // Панель поиска и фильтров
            var searchPanel = new Panel
            {
                Location = new Point(20, 70),
                Size = new Size(800, 60),
                BackColor = Color.LightGray,
                BorderStyle = BorderStyle.FixedSingle
            };

            searchLabel = new Label
            {
                Text = "Поиск:",
                Location = new Point(10, 20),
                Size = new Size(50, 20)
            };

            searchTextBox = new TextBox
            {
                Location = new Point(70, 18),
                Size = new Size(200, 25),
                PlaceholderText = "Введите имя, фамилию или логин..."
            };

            roleFilterLabel = new Label
            {
                Text = "Роль:",
                Location = new Point(290, 20),
                Size = new Size(40, 20)
            };

            roleFilterCombo = new ComboBox
            {
                Location = new Point(340, 18),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            classFilterLabel = new Label
            {
                Text = "Класс:",
                Location = new Point(480, 20),
                Size = new Size(50, 20)
            };

            classFilterCombo = new ComboBox
            {
                Location = new Point(540, 18),
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            searchPanel.Controls.AddRange(new Control[] { 
                searchLabel, searchTextBox, 
                roleFilterLabel, roleFilterCombo, 
                classFilterLabel, classFilterCombo 
            });

            // Панель кнопок
            var buttonPanel = new Panel
            {
                Location = new Point(20, 140),
                Size = new Size(800, 50)
            };

            addButton = new Button
            {
                Text = "Добавить пользователя",
                Location = new Point(0, 10),
                Size = new Size(150, 35),
                BackColor = Color.LightGreen,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };

            editButton = new Button
            {
                Text = "Редактировать",
                Location = new Point(160, 10),
                Size = new Size(120, 35),
                BackColor = Color.Orange,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Enabled = false
            };

            deleteButton = new Button
            {
                Text = "Удалить",
                Location = new Point(290, 10),
                Size = new Size(100, 35),
                BackColor = Color.LightCoral,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Enabled = false
            };

            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(400, 10),
                Size = new Size(100, 35),
                BackColor = Color.LightBlue,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };

            importButton = new Button
            {
                Text = "Импорт CSV",
                Location = new Point(510, 10),
                Size = new Size(110, 35),
                BackColor = Color.LightBlue,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            importButton.Click += ImportButton_Click;

            buttonPanel.Controls.AddRange(new Control[] { addButton, editButton, deleteButton, refreshButton, importButton });

            // DataGridView для пользователей
            usersDataGrid = new DataGridView
            {
                Location = new Point(20, 200),
                Size = new Size(800, 400),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                RowHeadersVisible = false
            };

            // Добавляем все элементы
            this.Controls.AddRange(new Control[] { 
                titleLabel, 
                searchPanel,
                buttonPanel, 
                usersDataGrid 
            });

            // Обработчики событий
            addButton.Click += AddButton_Click;
            editButton.Click += EditButton_Click;
            deleteButton.Click += DeleteButton_Click;
            refreshButton.Click += RefreshButton_Click;
            usersDataGrid.SelectionChanged += UsersDataGrid_SelectionChanged;
            searchTextBox.TextChanged += SearchTextBox_TextChanged;
            roleFilterCombo.SelectedIndexChanged += RoleFilterCombo_SelectedIndexChanged;
            classFilterCombo.SelectedIndexChanged += ClassFilterCombo_SelectedIndexChanged;

            this.ResumeLayout(false);
        }

        private void ImportButton_Click(object? sender, EventArgs e)
        {
            try
            {
                using (var ofd = new OpenFileDialog())
                {
                    ofd.Filter = "CSV Files (*.csv)|*.csv";
                    if (ofd.ShowDialog() != DialogResult.OK) return;

                    var table = dnevnik.Utils.CsvUtils.ImportCsvToDataTable(ofd.FileName);
                    if (table.Columns.Count == 0)
                    {
                        MessageBox.Show("Файл пуст или неверный формат.", "Импорт", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Ожидаемые колонки: Имя,Фамилия,Отчество,Логин,Email,Телефон,RoleId,ClassId,Активен,Пароль
                    string[] required = { "Имя", "Фамилия", "Логин", "Email", "RoleId" };
                    foreach (var col in required)
                    {
                        if (!table.Columns.Contains(col))
                        {
                            MessageBox.Show($"Отсутствует колонка '{col}'.", "Импорт", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (var connection = DbHelper.GetConnection())
                    {
                        connection.Open();
                        foreach (DataRow row in table.Rows)
                        {
                            var firstName = (row["Имя"]?.ToString() ?? "").Trim();
                            var lastName = (row["Фамилия"]?.ToString() ?? "").Trim();
                            var middleName = (row.Table.Columns.Contains("Отчество") ? row["Отчество"]?.ToString() : null);
                            var login = (row["Логин"]?.ToString() ?? "").Trim();
                            var email = (row["Email"]?.ToString() ?? "").Trim();
                            var phone = (row.Table.Columns.Contains("Телефон") ? row["Телефон"]?.ToString() : null);
                            var roleIdStr = (row["RoleId"]?.ToString() ?? "").Trim();
                            var classIdStr = (row.Table.Columns.Contains("ClassId") ? row["ClassId"]?.ToString() : null);
                            var activeStr = (row.Table.Columns.Contains("Активен") ? row["Активен"]?.ToString() : null);
                            var passwordPlain = (row.Table.Columns.Contains("Пароль") ? row["Пароль"]?.ToString() : null);

                            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(roleIdStr))
                                continue;

                            if (!int.TryParse(roleIdStr, out var roleId)) continue;
                            int? classId = null;
                            if (!string.IsNullOrWhiteSpace(classIdStr) && int.TryParse(classIdStr, out var cls)) classId = cls;
                            bool isActive = true;
                            if (!string.IsNullOrWhiteSpace(activeStr) && bool.TryParse(activeStr, out var act)) isActive = act;

                            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(string.IsNullOrWhiteSpace(passwordPlain) ? "changeme123" : passwordPlain);

                            var query = @"
                                INSERT INTO [Пользователи] ([Имя], [Фамилия], [Отчество], [Логин], [Email], [Телефон], [Хеш_пароля], [RoleId], [ClassId], [Активен], [Дата_создания])
                                VALUES (@firstName, @lastName, @middleName, @login, @email, @phone, @password, @roleId, @classId, @isActive, CURRENT_TIMESTAMP)";

                            using (var command = new SQLiteCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@firstName", firstName);
                                command.Parameters.AddWithValue("@lastName", lastName);
                                command.Parameters.AddWithValue("@middleName", string.IsNullOrWhiteSpace(middleName) ? (object)DBNull.Value : middleName);
                                command.Parameters.AddWithValue("@login", login);
                                command.Parameters.AddWithValue("@email", email);
                                command.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone);
                                command.Parameters.AddWithValue("@password", hashedPassword);
                                command.Parameters.AddWithValue("@roleId", roleId);
                                command.Parameters.AddWithValue("@classId", classId.HasValue ? (object)classId.Value : DBNull.Value);
                                command.Parameters.AddWithValue("@isActive", isActive);
                                command.ExecuteNonQuery();
                            }
                        }
                    }

                    // Логирование
                    var currentUser = MainMenuForm.CurrentUser;
                    if (currentUser != null)
                    {
                        DbHelper.LogAction(currentUser.Id, "Импорт", $"Импорт пользователей из файла: {Path.GetFileName(ofd.FileName)}", "Пользователь");
                    }

                    MessageBox.Show("Импорт завершён.", "Импорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка импорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUsers()
        {
            try
            {
                // Загружаем фильтры
                LoadFilters();

                // Загружаем пользователей с фильтрацией
                LoadUsersWithFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFilters()
        {
            try
            {
                // Загружаем роли
                var roleQuery = "SELECT [Id], [Название] FROM [Роли] ORDER BY [Название]";
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(roleQuery, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        roleFilterCombo.Items.Clear();
                        roleFilterCombo.Items.Add("Все роли");
                        
                        while (reader.Read())
                        {
                            var item = new ComboBoxItem();
                            item.Text = reader.GetString("Название");
                            item.Value = reader.GetInt32("Id");
                            roleFilterCombo.Items.Add(item);
                        }
                    }

                    // Загружаем классы
                    var classQuery = "SELECT [Id], [Название] FROM [Классы] ORDER BY [Название]";
                    using (var command = new SQLiteCommand(classQuery, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        classFilterCombo.Items.Clear();
                        classFilterCombo.Items.Add("Все классы");
                        
                        while (reader.Read())
                        {
                            var item = new ComboBoxItem();
                            item.Text = reader.GetString("Название");
                            item.Value = reader.GetInt32("Id");
                            classFilterCombo.Items.Add(item);
                        }
                    }
                }
                
                roleFilterCombo.SelectedIndex = 0;
                classFilterCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUsersWithFilters()
        {
            try
            {
                var query = @"
                    SELECT u.[Id], u.[Имя], u.[Фамилия], u.[Отчество], u.[Логин], 
                           u.[Email], u.[Телефон], u.[Активен], u.[Дата_создания],
                           r.[Название] as Роль,
                           c.[Название] as Класс
                    FROM [Пользователи] u
                    LEFT JOIN [Роли] r ON u.[RoleId] = r.[Id]
                    LEFT JOIN [Классы] c ON u.[ClassId] = c.[Id]
                    WHERE u.[Активен] = 1
                ";

                // Добавляем фильтры
                if (!string.IsNullOrWhiteSpace(searchTextBox.Text))
                {
                    query += " AND (u.[Имя] LIKE @search OR u.[Фамилия] LIKE @search OR u.[Логин] LIKE @search)";
                }

                if (roleFilterCombo.SelectedItem is ComboBoxItem roleItem && roleItem.Value > 0)
                {
                    query += " AND u.[RoleId] = @roleId";
                }

                if (classFilterCombo.SelectedItem is ComboBoxItem classItem && classItem.Value > 0)
                {
                    query += " AND u.[ClassId] = @classId";
                }

                query += " ORDER BY u.[Фамилия], u.[Имя]";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        if (!string.IsNullOrWhiteSpace(searchTextBox.Text))
                        {
                            command.Parameters.AddWithValue("@search", $"%{searchTextBox.Text}%");
                        }

                        if (roleFilterCombo.SelectedItem is ComboBoxItem selectedRoleItem && selectedRoleItem.Value > 0)
                        {
                            command.Parameters.AddWithValue("@roleId", selectedRoleItem.Value);
                        }

                        if (classFilterCombo.SelectedItem is ComboBoxItem selectedClassItem && selectedClassItem.Value > 0)
                        {
                            command.Parameters.AddWithValue("@classId", selectedClassItem.Value);
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            usersDataGrid.DataSource = dataTable;
                        }
                    }
                }

                // Настраиваем колонки
                ConfigureDataGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridColumns()
        {
            if (usersDataGrid.Columns.Count > 0)
            {
                // Скрываем ID колонку
                if (usersDataGrid.Columns.Contains("Id"))
                    usersDataGrid.Columns["Id"].Visible = false;

                // Настраиваем заголовки
                if (usersDataGrid.Columns.Contains("Имя"))
                    usersDataGrid.Columns["Имя"].HeaderText = "Имя";
                if (usersDataGrid.Columns.Contains("Фамилия"))
                    usersDataGrid.Columns["Фамилия"].HeaderText = "Фамилия";
                if (usersDataGrid.Columns.Contains("Отчество"))
                    usersDataGrid.Columns["Отчество"].HeaderText = "Отчество";
                if (usersDataGrid.Columns.Contains("Логин"))
                    usersDataGrid.Columns["Логин"].HeaderText = "Логин";
                if (usersDataGrid.Columns.Contains("Email"))
                    usersDataGrid.Columns["Email"].HeaderText = "Email";
                if (usersDataGrid.Columns.Contains("Телефон"))
                    usersDataGrid.Columns["Телефон"].HeaderText = "Телефон";
                if (usersDataGrid.Columns.Contains("Роль"))
                    usersDataGrid.Columns["Роль"].HeaderText = "Роль";
                if (usersDataGrid.Columns.Contains("Класс"))
                    usersDataGrid.Columns["Класс"].HeaderText = "Класс";
                if (usersDataGrid.Columns.Contains("Активен"))
                    usersDataGrid.Columns["Активен"].HeaderText = "Активен";
                if (usersDataGrid.Columns.Contains("Дата_создания"))
                    usersDataGrid.Columns["Дата_создания"].HeaderText = "Дата создания";
            }
        }

        private void UsersDataGrid_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = usersDataGrid.SelectedRows.Count > 0;
            editButton.Enabled = hasSelection;
            deleteButton.Enabled = hasSelection;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            var userForm = new Forms.Admin.UserForm();
            if (userForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsers(); // Обновляем список после добавления
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (usersDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите пользователя для редактирования.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = usersDataGrid.SelectedRows[0];
            var userId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            
            var userForm = new Forms.Admin.UserForm(userId);
            if (userForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsers(); // Обновляем список после редактирования
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (usersDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите пользователя для удаления.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = usersDataGrid.SelectedRows[0];
            var userId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            var userName = $"{selectedRow.Cells["Имя"].Value} {selectedRow.Cells["Фамилия"].Value}";

            var result = MessageBox.Show($"Вы уверены, что хотите деактивировать пользователя '{userName}'?\n\nПользователь будет скрыт из списка и потеряет доступ.", 
                "Подтверждение деактивации", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                using (var connection = DbHelper.GetConnection())
                    {
                        connection.Open();
                        var query = "UPDATE [Пользователи] SET [Активен] = 0 WHERE [Id] = @userId";
                    using (var command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@userId", userId);
                            command.ExecuteNonQuery();
                        }
                    }

                    // Логируем действие
                    var currentUser = MainMenuForm.CurrentUser;
                    if (currentUser != null)
                    {
                        DbHelper.LogAction(currentUser.Id, "Удаление", $"Удален пользователь: {userName}", "Пользователь", userId);
                    }

                    MessageBox.Show("Пользователь деактивирован!", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers(); // Обновляем список после удаления
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления пользователя: {ex.Message}", "Ошибка", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            LoadUsersWithFilters();
        }

        private void RoleFilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsersWithFilters();
        }

        private void ClassFilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsersWithFilters();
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
    }
}