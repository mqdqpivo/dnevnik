using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace dnevnik.UserControls
{
    public partial class ActionLogControl : UserControl
    {
        private DataGridView actionLogDataGrid = null!;
        private Button refreshButton = null!;
        private Button clearButton = null!;
        private ComboBox userFilterCombo = null!;
        private ComboBox actionFilterCombo = null!;
        private ComboBox roleFilterCombo = null!;
        private DateTimePicker dateFromPicker = null!;
        private DateTimePicker dateToPicker = null!;

        public ActionLogControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Журнал действий пользователей",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(400, 30),
                ForeColor = Color.DarkBlue
            };

            // Панель с кнопками
            var buttonPanel = new Panel
            {
                Location = new Point(20, 60),
                Size = new Size(800, 50)
            };

            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(0, 10),
                Size = new Size(100, 35),
                BackColor = Color.LightBlue,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };

            clearButton = new Button
            {
                Text = "Очистить журнал",
                Location = new Point(110, 10),
                Size = new Size(150, 35),
                BackColor = Color.LightCoral,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };

            buttonPanel.Controls.AddRange(new Control[] { refreshButton, clearButton });

            // Панель фильтров
            var filterPanel = new Panel
            {
                Location = new Point(20, 120),
                Size = new Size(800, 80)
            };

            var userFilterLabel = new Label
            {
                Text = "Пользователь:",
                Location = new Point(0, 15),
                Size = new Size(80, 20)
            };

            userFilterCombo = new ComboBox
            {
                Location = new Point(90, 12),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var actionFilterLabel = new Label
            {
                Text = "Действие:",
                Location = new Point(260, 15),
                Size = new Size(60, 20)
            };

            actionFilterCombo = new ComboBox
            {
                Location = new Point(330, 12),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var roleFilterLabel = new Label
            {
                Text = "Роль:",
                Location = new Point(470, 15),
                Size = new Size(40, 20)
            };

            roleFilterCombo = new ComboBox
            {
                Location = new Point(520, 12),
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var dateFromLabel = new Label
            {
                Text = "С даты:",
                Location = new Point(0, 45),
                Size = new Size(60, 20)
            };

            dateFromPicker = new DateTimePicker
            {
                Location = new Point(70, 42),
                Size = new Size(120, 25),
                Format = DateTimePickerFormat.Short
            };

            var dateToLabel = new Label
            {
                Text = "По дату:",
                Location = new Point(210, 45),
                Size = new Size(60, 20)
            };

            dateToPicker = new DateTimePicker
            {
                Location = new Point(280, 42),
                Size = new Size(120, 25),
                Format = DateTimePickerFormat.Short
            };

            filterPanel.Controls.AddRange(new Control[] { 
                userFilterLabel, userFilterCombo, 
                actionFilterLabel, actionFilterCombo,
                roleFilterLabel, roleFilterCombo,
                dateFromLabel, dateFromPicker,
                dateToLabel, dateToPicker
            });

            // DataGridView для журнала действий
            actionLogDataGrid = new DataGridView
            {
                Location = new Point(20, 210),
                Size = new Size(800, 370),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D
            };

            // Добавляем все элементы
            this.Controls.AddRange(new Control[] {
                titleLabel,
                buttonPanel,
                filterPanel,
                actionLogDataGrid
            });

            // Обработчики событий
            refreshButton.Click += RefreshButton_Click;
            clearButton.Click += ClearButton_Click;
            userFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            actionFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            roleFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            dateFromPicker.ValueChanged += DatePicker_ValueChanged;
            dateToPicker.ValueChanged += DatePicker_ValueChanged;

            this.Size = new Size(850, 600);
            this.ResumeLayout(false);

            // Загружаем данные
            LoadActionLog();
            LoadFilters();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadActionLog();
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите очистить весь журнал действий?\n\nЭто действие нельзя отменить!", 
                "Подтверждение очистки", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var connection = DbHelper.GetConnection())
                    {
                        connection.Open();
                        var query = "DELETE FROM [Журнал_действий]";
                        using (var command = new SQLiteCommand(query, connection))
                        {
                            var deletedCount = command.ExecuteNonQuery();
                            
                            // Логируем действие очистки
                            var currentUser = MainMenuForm.CurrentUser;
                            if (currentUser != null)
                            {
                                DbHelper.LogAction(currentUser.Id, "Очистка", $"Очищен журнал действий. Удалено записей: {deletedCount}", "Журнал действий");
                            }

                            MessageBox.Show($"Журнал действий успешно очищен!\n\nУдалено записей: {deletedCount}", "Успех", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadActionLog(); // Обновляем список
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка очистки журнала: {ex.Message}", "Ошибка", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadActionLogWithFilters();
        }

        private void DatePicker_ValueChanged(object sender, EventArgs e)
        {
            LoadActionLogWithFilters();
        }

        private void LoadActionLog()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            al.[Id],
                            u.[Имя] || ' ' || u.[Фамилия] as 'Пользователь',
                            r.[Название] as 'Роль',
                            al.[Действие] as 'Действие',
                            al.[Описание] as 'Описание',
                            al.[IP_адрес] as 'IP адрес',
                            al.[Дата_создания] as 'Дата и время'
                        FROM [Журнал_действий] al
                        INNER JOIN [Пользователи] u ON al.[UserId] = u.[Id]
                        INNER JOIN [Роли] r ON u.[RoleId] = r.[Id]
                        ORDER BY al.[Дата_создания] DESC";

                    using (var adapter = new SQLiteDataAdapter(query, connection))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        actionLogDataGrid.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки журнала действий: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadActionLogWithFilters()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            al.[Id],
                            u.[Имя] || ' ' || u.[Фамилия] as 'Пользователь',
                            r.[Название] as 'Роль',
                            al.[Действие] as 'Действие',
                            al.[Описание] as 'Описание',
                            al.[IP_адрес] as 'IP адрес',
                            al.[Дата_создания] as 'Дата и время'
                        FROM [Журнал_действий] al
                        INNER JOIN [Пользователи] u ON al.[UserId] = u.[Id]
                        INNER JOIN [Роли] r ON u.[RoleId] = r.[Id]
                        WHERE 1=1";

                    var parameters = new List<System.Data.SQLite.SQLiteParameter>();

                    if (userFilterCombo.SelectedItem != null && userFilterCombo.SelectedItem.ToString() != "Все пользователи")
                    {
                        query += " AND u.[Имя] || ' ' || u.[Фамилия] = @user";
                        parameters.Add(new System.Data.SQLite.SQLiteParameter("@user", userFilterCombo.SelectedItem.ToString()));
                    }

                    if (actionFilterCombo.SelectedItem != null && actionFilterCombo.SelectedItem.ToString() != "Все действия")
                    {
                        query += " AND al.[Действие] = @action";
                        parameters.Add(new System.Data.SQLite.SQLiteParameter("@action", actionFilterCombo.SelectedItem.ToString()));
                    }

                    if (roleFilterCombo.SelectedItem != null && roleFilterCombo.SelectedItem.ToString() != "Все роли")
                    {
                        query += " AND r.[Название] = @role";
                        parameters.Add(new System.Data.SQLite.SQLiteParameter("@role", roleFilterCombo.SelectedItem.ToString()));
                    }

                    query += " AND al.[Дата_создания] >= @dateFrom AND al.[Дата_создания] <= @dateTo";
                    parameters.Add(new System.Data.SQLite.SQLiteParameter("@dateFrom", dateFromPicker.Value.Date));
                    parameters.Add(new System.Data.SQLite.SQLiteParameter("@dateTo", dateToPicker.Value.Date.AddDays(1)));

                    query += " ORDER BY al.[Дата_создания] DESC";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.Add(param);
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            actionLogDataGrid.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации журнала действий: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFilters()
        {
            // Загружаем пользователей
            userFilterCombo.Items.Clear();
            userFilterCombo.Items.Add("Все пользователи");
            
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = "SELECT [Имя], [Фамилия] FROM [Пользователи] ORDER BY [Имя], [Фамилия]";
                    using (var command = new SQLiteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            userFilterCombo.Items.Add($"{reader["Имя"]} {reader["Фамилия"]}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Загружаем типы действий
            actionFilterCombo.Items.Clear();
            actionFilterCombo.Items.Add("Все действия");
            actionFilterCombo.Items.AddRange(new string[] { "Вход", "Выход", "Создание", "Редактирование", "Удаление", "Просмотр" });

            // Загружаем роли
            roleFilterCombo.Items.Clear();
            roleFilterCombo.Items.Add("Все роли");
            roleFilterCombo.Items.AddRange(new string[] { "Администратор", "Преподаватель", "Студент", "Родитель" });

            // Устанавливаем даты по умолчанию
            dateFromPicker.Value = DateTime.Now.AddDays(-30);
            dateToPicker.Value = DateTime.Now;

            userFilterCombo.SelectedIndex = 0;
            actionFilterCombo.SelectedIndex = 0;
            roleFilterCombo.SelectedIndex = 0;
        }
    }
}
