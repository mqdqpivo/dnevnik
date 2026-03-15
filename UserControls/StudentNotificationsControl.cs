using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace dnevnik.UserControls
{
    public partial class StudentNotificationsControl : UserControl
    {
        private DataGridView notificationsDataGrid = null!;
        private Button refreshButton = null!;
        private Button markAsReadButton = null!;
        private ComboBox typeFilterCombo = null!;
        private ComboBox statusFilterCombo = null!;
        private Label unreadCountLabel = null!;

        public StudentNotificationsControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Мои уведомления",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(400, 30),
                ForeColor = Color.DarkBlue
            };

            // Панель с фильтрами
            var filterPanel = new Panel
            {
                Location = new Point(20, 60),
                Size = new Size(800, 50),
                BackColor = Color.LightGray,
                BorderStyle = BorderStyle.FixedSingle
            };

            var typeLabel = new Label
            {
                Text = "Тип:",
                Location = new Point(10, 15),
                Size = new Size(40, 20),
                Font = new Font("Segoe UI", 9)
            };

            typeFilterCombo = new ComboBox
            {
                Location = new Point(60, 12),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            var statusLabel = new Label
            {
                Text = "Статус:",
                Location = new Point(200, 15),
                Size = new Size(50, 20),
                Font = new Font("Segoe UI", 9)
            };

            statusFilterCombo = new ComboBox
            {
                Location = new Point(260, 12),
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(380, 10),
                Size = new Size(80, 30),
                BackColor = Color.DodgerBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };

            markAsReadButton = new Button
            {
                Text = "Отметить прочитанным",
                Location = new Point(470, 10),
                Size = new Size(150, 30),
                BackColor = Color.Green,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };

            filterPanel.Controls.AddRange(new Control[] { typeLabel, typeFilterCombo, statusLabel, statusFilterCombo, refreshButton, markAsReadButton });

            // Панель со статистикой
            var statsPanel = new Panel
            {
                Location = new Point(20, 120),
                Size = new Size(800, 40),
                BackColor = Color.LightBlue,
                BorderStyle = BorderStyle.FixedSingle
            };

            unreadCountLabel = new Label
            {
                Text = "Непрочитанных: 0",
                Location = new Point(20, 10),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            statsPanel.Controls.Add(unreadCountLabel);

            // DataGridView для уведомлений
            notificationsDataGrid = new DataGridView
            {
                Location = new Point(20, 170),
                Size = new Size(800, 400),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                Font = new Font("Segoe UI", 9),
                RowHeadersVisible = false,
                GridColor = Color.LightGray
            };

            // Настройка стилей DataGridView
            notificationsDataGrid.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            notificationsDataGrid.DefaultCellStyle.SelectionForeColor = Color.Black;
            notificationsDataGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.DodgerBlue;
            notificationsDataGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            notificationsDataGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            notificationsDataGrid.EnableHeadersVisualStyles = false;

            // Обработчики событий
            refreshButton.Click += RefreshButton_Click;
            markAsReadButton.Click += MarkAsReadButton_Click;
            typeFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            statusFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

            this.Controls.AddRange(new Control[] { titleLabel, filterPanel, statsPanel, notificationsDataGrid });
            this.Size = new Size(850, 600);
            this.BackColor = Color.White;

            this.ResumeLayout(false);

            // Загружаем данные
            LoadFilters();
            LoadNotifications();
        }

        private void LoadFilters()
        {
            try
            {
                // Загружаем типы уведомлений
                typeFilterCombo.Items.Clear();
                typeFilterCombo.Items.AddRange(new object[] { "Все типы", "Оценка", "Посещаемость", "Расписание", "Общее" });
                typeFilterCombo.SelectedIndex = 0;

                // Загружаем статусы
                statusFilterCombo.Items.Clear();
                statusFilterCombo.Items.AddRange(new object[] { "Все", "Непрочитанные", "Прочитанные" });
                statusFilterCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNotifications()
        {
            try
            {
                var currentUser = MainMenuForm.CurrentUser;
                if (currentUser == null) return;

                var query = @"
                    SELECT 
                        n.[Id],
                        n.[Тип] as 'Тип',
                        n.[Заголовок] as 'Заголовок',
                        n.[Сообщение] as 'Содержание',
                        n.[Дата_создания] as 'Дата',
                        CASE 
                            WHEN n.[Прочитано] = 1 THEN 'Прочитано'
                            ELSE 'Непрочитано'
                        END as 'Статус',
                        n.[Прочитано]
                    FROM [Уведомления] n
                    WHERE n.[UserId] = @studentId";

                var parameters = new List<System.Data.SQLite.SQLiteParameter>
                {
                    new System.Data.SQLite.SQLiteParameter("@studentId", currentUser.Id)
                };

                // Фильтр по типу
                if (typeFilterCombo.SelectedItem?.ToString() != "Все типы")
                {
                    query += " AND n.[Тип] = @type";
                    parameters.Add(new System.Data.SQLite.SQLiteParameter("@type", typeFilterCombo.SelectedItem?.ToString()));
                }

                // Фильтр по статусу
                var statusFilter = statusFilterCombo.SelectedItem?.ToString();
                if (statusFilter == "Непрочитанные")
                {
                    query += " AND n.[Прочитано] = 0";
                }
                else if (statusFilter == "Прочитанные")
                {
                    query += " AND n.[Прочитано] = 1";
                }

                query += " ORDER BY n.[Дата_создания] DESC";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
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
                            notificationsDataGrid.DataSource = dataTable;
                        }
                    }
                }

                // Обновляем статистику
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки уведомлений: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                var currentUser = MainMenuForm.CurrentUser;
                if (currentUser == null) return;

                var statsQuery = @"
                    SELECT COUNT(*) as UnreadCount
                    FROM [Уведомления] n
                    WHERE n.[UserId] = @studentId AND n.[Прочитано] = 0";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(statsQuery, connection))
                    {
                        command.Parameters.AddWithValue("@studentId", currentUser.Id);
                        var unreadCount = Convert.ToInt32(command.ExecuteScalar());
                        unreadCountLabel.Text = $"Непрочитанных: {unreadCount}";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновления статистики: {ex.Message}");
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void MarkAsReadButton_Click(object sender, EventArgs e)
        {
            if (notificationsDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите уведомление для отметки как прочитанное.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedRow = notificationsDataGrid.SelectedRows[0];
                var notificationId = Convert.ToInt32(selectedRow.Cells["Id"].Value);

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = "UPDATE [Уведомления] SET [Прочитано] = 1 WHERE [Id] = @id";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", notificationId);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Уведомление отмечено как прочитанное!", "Успех", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNotifications();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления уведомления: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadNotifications();
        }
    }
}
