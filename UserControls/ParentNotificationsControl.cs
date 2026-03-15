using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using dnevnik.Models;

namespace dnevnik.UserControls
{
    public partial class ParentNotificationsControl : UserControl
    {
        private DataGridView notificationsDataGrid = null!;
        private ComboBox childCombo = null!;
        private ComboBox typeFilterCombo = null!;
        private ComboBox statusFilterCombo = null!;
        private Button refreshButton = null!;
        private Button markAsReadButton = null!;
        private Label childLabel = null!;
        private Label typeLabel = null!;
        private Label statusLabel = null!;

        public ParentNotificationsControl()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitializeFilters();
            LoadChildren();
            LoadNotifications();
        }

        private void CreateControls()
        {
            // Создаем DataGridView для уведомлений
            notificationsDataGrid = new DataGridView
            {
                Location = new Point(20, 120),
                Size = new Size(800, 400),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };

            // Создаем ComboBox для выбора ребенка
            childCombo = new ComboBox
            {
                Location = new Point(20, 40),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            childCombo.SelectedIndexChanged += ChildCombo_SelectedIndexChanged;

            // Создаем ComboBox для фильтра по типу
            typeFilterCombo = new ComboBox
            {
                Location = new Point(240, 40),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            typeFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

            // Создаем ComboBox для фильтра по статусу
            statusFilterCombo = new ComboBox
            {
                Location = new Point(410, 40),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            statusFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

            // Создаем кнопку "Отметить как прочитанное"
            markAsReadButton = new Button
            {
                Text = "Отметить как прочитанное",
                Location = new Point(580, 40),
                Size = new Size(180, 25)
            };
            markAsReadButton.Click += MarkAsReadButton_Click;

            // Создаем метки
            childLabel = new Label
            {
                Text = "Ребенок:",
                Location = new Point(20, 20),
                Size = new Size(60, 15)
            };

            typeLabel = new Label
            {
                Text = "Тип:",
                Location = new Point(240, 20),
                Size = new Size(40, 15)
            };

            statusLabel = new Label
            {
                Text = "Статус:",
                Location = new Point(410, 20),
                Size = new Size(60, 15)
            };

            // Добавляем контролы на форму
            this.Controls.Add(notificationsDataGrid);
            this.Controls.Add(childCombo);
            this.Controls.Add(typeFilterCombo);
            this.Controls.Add(statusFilterCombo);
            this.Controls.Add(markAsReadButton);
            this.Controls.Add(childLabel);
            this.Controls.Add(typeLabel);
            this.Controls.Add(statusLabel);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Настройка UserControl
            this.Size = new Size(800, 600);
            this.BackColor = Color.White;

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Уведомления",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                Location = new Point(20, 20),
                Size = new Size(300, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(titleLabel);

            // Выбор ребенка
            childLabel = new Label
            {
                Text = "Ребенок:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 70),
                Size = new Size(80, 25)
            };
            this.Controls.Add(childLabel);

            childCombo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(110, 68),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10)
            };
            childCombo.SelectedIndexChanged += ChildCombo_SelectedIndexChanged;
            this.Controls.Add(childCombo);

            // Фильтр по типу
            typeLabel = new Label
            {
                Text = "Тип:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(330, 70),
                Size = new Size(40, 25)
            };
            this.Controls.Add(typeLabel);

            typeFilterCombo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(380, 68),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10)
            };
            typeFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            this.Controls.Add(typeFilterCombo);

            // Фильтр по статусу
            statusLabel = new Label
            {
                Text = "Статус:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(520, 70),
                Size = new Size(60, 25)
            };
            this.Controls.Add(statusLabel);

            statusFilterCombo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(590, 68),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10)
            };
            statusFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            this.Controls.Add(statusFilterCombo);

            // Кнопка обновления
            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(20, 110),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            refreshButton.Click += RefreshButton_Click;
            this.Controls.Add(refreshButton);

            // Кнопка "Отметить как прочитанное"
            markAsReadButton = new Button
            {
                Text = "Отметить как прочитанное",
                Location = new Point(140, 110),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            markAsReadButton.Click += MarkAsReadButton_Click;
            this.Controls.Add(markAsReadButton);

            // DataGridView для уведомлений
            notificationsDataGrid = new DataGridView
            {
                Location = new Point(20, 150),
                Size = new Size(740, 400),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                Font = new Font("Segoe UI", 9)
            };

            // Настройка стиля заголовков
            notificationsDataGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            notificationsDataGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            notificationsDataGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            notificationsDataGrid.EnableHeadersVisualStyles = false;

            // Настройка стиля строк
            notificationsDataGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            notificationsDataGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            notificationsDataGrid.DefaultCellStyle.SelectionForeColor = Color.White;

            this.Controls.Add(notificationsDataGrid);

            this.ResumeLayout(false);
        }

        private void LoadChildren()
        {
            try
            {
                var currentUser = MainMenuForm.CurrentUser;
                if (currentUser == null) return;

                var query = @"
                    SELECT c.Id, c.Имя || ' ' || c.Фамилия || ' (' || cl.Название || ')' as DisplayName
                    FROM [Пользователи] c
                    INNER JOIN [Родители_Дети] pc ON c.Id = pc.ChildId
                    INNER JOIN [Классы] cl ON c.ClassId = cl.Id
                    WHERE pc.ParentId = @parentId AND c.Активен = 1
                    ORDER BY c.Фамилия, c.Имя
                ";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@parentId", currentUser.Id);
                        using (var reader = command.ExecuteReader())
                        {
                            childCombo.Items.Clear();
                            while (reader.Read())
                            {
                                var item = new ComboBoxItem
                                {
                                    Text = reader.GetString("DisplayName"),
                                    Value = reader.GetInt32("Id")
                                };
                                childCombo.Items.Add(item);
                            }
                        }
                    }
                }

                if (childCombo.Items.Count > 0)
                {
                    childCombo.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки детей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNotifications()
        {
            try
            {
                if (childCombo?.SelectedItem == null || notificationsDataGrid == null) return;

                var selectedChild = (ComboBoxItem)childCombo.SelectedItem;
                var childId = selectedChild.Value;

                var query = @"
                    SELECT 
                        n.[Id],
                        n.[Заголовок] as 'Заголовок',
                        n.[Сообщение] as 'Содержание',
                        CASE 
                            WHEN n.[Тип] = 1 THEN 'Оценка'
                            WHEN n.[Тип] = 2 THEN 'Посещаемость'
                            WHEN n.[Тип] = 3 THEN 'Общее'
                            ELSE 'Неизвестно'
                        END as 'Тип',
                        n.[Дата_создания] as 'Дата',
                        CASE 
                            WHEN n.[Прочитано] = 1 THEN 'Прочитано'
                            ELSE 'Непрочитано'
                        END as 'Статус',
                        n.[Прочитано]
                    FROM [Уведомления] n
                    WHERE n.[UserId] = @childId
                ";

                // Применяем фильтры
                if (typeFilterCombo?.SelectedItem is ComboBoxItem selectedTypeFilter && selectedTypeFilter.Value > 0)
                {
                    query += " AND n.[Тип] = @type";
                }

                if (statusFilterCombo?.SelectedItem is ComboBoxItem selectedStatusFilter && selectedStatusFilter.Value >= 0)
                {
                    query += " AND n.[Прочитано] = @status";
                }

                query += " ORDER BY n.[Дата_создания] DESC";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@childId", childId);
                        
                        if (typeFilterCombo?.SelectedItem is ComboBoxItem typeFilterItem && typeFilterItem.Value > 0)
                        {
                            command.Parameters.AddWithValue("@type", typeFilterItem.Value);
                        }
                        
                        if (statusFilterCombo?.SelectedItem is ComboBoxItem statusFilterItem && statusFilterItem.Value >= 0)
                        {
                            command.Parameters.AddWithValue("@status", statusFilterItem.Value);
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            notificationsDataGrid.DataSource = dataTable;
                        }
                    }
                }

                // Настройка отображения
                if (notificationsDataGrid != null && notificationsDataGrid.Columns != null)
                {
                    if (notificationsDataGrid.Columns.Contains("Дата"))
                    {
                        notificationsDataGrid.Columns["Дата"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                        notificationsDataGrid.Columns["Дата"].Width = 120;
                    }

                    if (notificationsDataGrid.Columns.Contains("Статус"))
                    {
                        notificationsDataGrid.Columns["Статус"].Width = 100;
                    }

                    if (notificationsDataGrid.Columns.Contains("Тип"))
                    {
                        notificationsDataGrid.Columns["Тип"].Width = 100;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки уведомлений: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChildCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadChildren();
            LoadNotifications();
        }

        private void MarkAsReadButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (notificationsDataGrid?.SelectedRows?.Count == 0)
                {
                    MessageBox.Show("Выберите уведомление для отметки как прочитанное.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var selectedRow = notificationsDataGrid.SelectedRows[0];
                var notificationId = Convert.ToInt32(selectedRow.Cells["Id"].Value);

                var query = "UPDATE [Уведомления] SET [Прочитано] = 1, [Дата_прочтения] = CURRENT_TIMESTAMP WHERE [Id] = @id";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", notificationId);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Уведомление отмечено как прочитанное.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNotifications();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления уведомления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Инициализация фильтров
        private void InitializeFilters()
        {
            // Фильтр по типу
            typeFilterCombo.Items.Clear();
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Все типы", Value = 0 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Оценка", Value = 1 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Посещаемость", Value = 2 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Общее", Value = 3 });
            typeFilterCombo.SelectedIndex = 0;

            // Фильтр по статусу
            statusFilterCombo.Items.Clear();
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Все", Value = -1 });
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Непрочитанные", Value = 0 });
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Прочитанные", Value = 1 });
            statusFilterCombo.SelectedIndex = 0;
        }

    }

}
