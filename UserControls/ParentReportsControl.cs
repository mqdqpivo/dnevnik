using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using dnevnik.Models;

namespace dnevnik.UserControls
{
    public partial class ParentReportsControl : UserControl
    {
        private DataGridView reportsDataGrid = null!;
        private ComboBox childCombo = null!;
        private ComboBox typeFilterCombo = null!;
        private Button refreshButton = null!;
        private Button viewReportButton = null!;
        private Label childLabel = null!;
        private Label typeLabel = null!;

        public ParentReportsControl()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitializeTypeFilter();
            LoadChildren();
            LoadReports();
        }

        private void CreateControls()
        {
            // Создаем DataGridView для отчетов
            reportsDataGrid = new DataGridView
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

            // Создаем кнопку обновления
            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(410, 40),
                Size = new Size(80, 25)
            };
            refreshButton.Click += RefreshButton_Click;

            // Создаем кнопку просмотра отчета
            viewReportButton = new Button
            {
                Text = "Просмотреть отчет",
                Location = new Point(510, 40),
                Size = new Size(120, 25)
            };
            viewReportButton.Click += ViewReportButton_Click;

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

            // Добавляем контролы на форму
            this.Controls.Add(reportsDataGrid);
            this.Controls.Add(childCombo);
            this.Controls.Add(typeFilterCombo);
            this.Controls.Add(refreshButton);
            this.Controls.Add(viewReportButton);
            this.Controls.Add(childLabel);
            this.Controls.Add(typeLabel);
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
                Text = "Отчеты по ребенку",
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
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10)
            };
            typeFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            this.Controls.Add(typeFilterCombo);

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

            // Кнопка "Просмотр отчета"
            viewReportButton = new Button
            {
                Text = "Просмотр отчета",
                Location = new Point(140, 110),
                Size = new Size(150, 30),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            viewReportButton.Click += ViewReportButton_Click;
            this.Controls.Add(viewReportButton);

            // DataGridView для отчетов
            reportsDataGrid = new DataGridView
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
            reportsDataGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            reportsDataGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            reportsDataGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            reportsDataGrid.EnableHeadersVisualStyles = false;

            // Настройка стиля строк
            reportsDataGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            reportsDataGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            reportsDataGrid.DefaultCellStyle.SelectionForeColor = Color.White;

            this.Controls.Add(reportsDataGrid);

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

        private void LoadReports()
        {
            try
            {
                if (childCombo?.SelectedItem == null || reportsDataGrid == null) return;

                var selectedChild = (ComboBoxItem)childCombo.SelectedItem;
                var childId = selectedChild.Value;

                var query = @"
                    SELECT 
                        r.[Id],
                        r.[Название] as 'Название отчета',
                        r.[Тип] as 'Тип',
                        r.[Описание] as 'Описание',
                        r.[Дата_создания] as 'Дата создания',
                        CASE 
                            WHEN r.[Сгенерирован] = 1 THEN 'Сгенерирован'
                            ELSE 'Не сгенерирован'
                        END as 'Статус',
                        u.[Имя] || ' ' || u.[Фамилия] as 'Создатель'
                    FROM [Отчеты] r
                    INNER JOIN [Пользователи] u ON r.[CreatedById] = u.[Id]
                    WHERE r.[StudentId] = @childId AND r.[Активен] = 1
                ";

                // Применяем фильтр по типу
                if (typeFilterCombo?.SelectedItem is ComboBoxItem selectedTypeFilter && selectedTypeFilter.Value > 0)
                {
                    query += " AND r.[Тип] = @type";
                }

                query += " ORDER BY r.[Дата_создания] DESC";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@childId", childId);
                        
                        if (typeFilterCombo?.SelectedItem is ComboBoxItem typeFilterItem && typeFilterItem.Value > 0)
                        {
                            command.Parameters.AddWithValue("@type", typeFilterItem.Text);
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            reportsDataGrid.DataSource = dataTable;
                        }
                    }
                }

                // Настройка отображения
                if (reportsDataGrid != null && reportsDataGrid.Columns != null)
                {
                    if (reportsDataGrid.Columns.Contains("Дата создания"))
                    {
                        reportsDataGrid.Columns["Дата создания"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                        reportsDataGrid.Columns["Дата создания"].Width = 120;
                    }

                    if (reportsDataGrid.Columns.Contains("Статус"))
                    {
                        reportsDataGrid.Columns["Статус"].Width = 120;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчетов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChildCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadChildren();
            LoadReports();
        }

        private void ViewReportButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (reportsDataGrid?.SelectedRows?.Count == 0)
                {
                    MessageBox.Show("Выберите отчет для просмотра.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var selectedRow = reportsDataGrid.SelectedRows[0];
                var reportId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                var reportName = selectedRow.Cells["Название отчета"].Value.ToString();
                var reportType = selectedRow.Cells["Тип"].Value.ToString();
                var isGenerated = selectedRow.Cells["Статус"].Value.ToString() == "Сгенерирован";

                if (!isGenerated)
                {
                    MessageBox.Show("Отчет еще не сгенерирован.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Здесь можно добавить логику для отображения отчета
                // Пока просто показываем информацию
                var message = $"Отчет: {reportName}\nТип: {reportType}\nID: {reportId}";
                MessageBox.Show(message, "Информация об отчете", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка просмотра отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Инициализация фильтра типов отчетов
        private void InitializeTypeFilter()
        {
            typeFilterCombo.Items.Clear();
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Все типы", Value = 0 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Успеваемость", Value = 1 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Посещаемость", Value = 2 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Поведение", Value = 3 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Общий", Value = 4 });
            typeFilterCombo.SelectedIndex = 0;
        }

    }

}
