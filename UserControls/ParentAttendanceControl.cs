using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using dnevnik.Models;

namespace dnevnik.UserControls
{
    public partial class ParentAttendanceControl : UserControl
    {
        private DataGridView attendanceDataGrid = null!;
        private ComboBox childCombo = null!;
        private ComboBox statusFilterCombo = null!;
        private DateTimePicker fromDatePicker = null!;
        private DateTimePicker toDatePicker = null!;
        private Button refreshButton = null!;
        private Label childLabel = null!;
        private Label statusLabel = null!;
        private Label fromLabel = null!;
        private Label toLabel = null!;

        public ParentAttendanceControl()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitializeStatusFilter();
            LoadChildren();
            LoadAttendance();
        }

        private void CreateControls()
        {
            // Создаем DataGridView для посещаемости
            attendanceDataGrid = new DataGridView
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

            // Создаем ComboBox для фильтра по статусу
            statusFilterCombo = new ComboBox
            {
                Location = new Point(240, 40),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            statusFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

            // Создаем DateTimePicker для начальной даты
            fromDatePicker = new DateTimePicker
            {
                Location = new Point(410, 40),
                Size = new Size(120, 25),
                Format = DateTimePickerFormat.Short
            };
            fromDatePicker.ValueChanged += (s, e) => LoadAttendance();

            // Создаем DateTimePicker для конечной даты
            toDatePicker = new DateTimePicker
            {
                Location = new Point(550, 40),
                Size = new Size(120, 25),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now
            };
            toDatePicker.ValueChanged += (s, e) => LoadAttendance();

            // Создаем кнопку обновления
            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(690, 40),
                Size = new Size(80, 25)
            };
            refreshButton.Click += RefreshButton_Click;

            // Создаем метки
            childLabel = new Label
            {
                Text = "Ребенок:",
                Location = new Point(20, 20),
                Size = new Size(60, 15)
            };

            statusLabel = new Label
            {
                Text = "Статус:",
                Location = new Point(240, 20),
                Size = new Size(60, 15)
            };

            fromLabel = new Label
            {
                Text = "С:",
                Location = new Point(410, 20),
                Size = new Size(20, 15)
            };

            toLabel = new Label
            {
                Text = "По:",
                Location = new Point(550, 20),
                Size = new Size(20, 15)
            };

            // Добавляем контролы на форму
            this.Controls.Add(attendanceDataGrid);
            this.Controls.Add(childCombo);
            this.Controls.Add(statusFilterCombo);
            this.Controls.Add(fromDatePicker);
            this.Controls.Add(toDatePicker);
            this.Controls.Add(refreshButton);
            this.Controls.Add(childLabel);
            this.Controls.Add(statusLabel);
            this.Controls.Add(fromLabel);
            this.Controls.Add(toLabel);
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
                Text = "Посещаемость ребенка",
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

            // Фильтр по статусу
            statusLabel = new Label
            {
                Text = "Статус:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(330, 70),
                Size = new Size(60, 25)
            };
            this.Controls.Add(statusLabel);

            statusFilterCombo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(400, 68),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10)
            };
            statusFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            this.Controls.Add(statusFilterCombo);

            // Период с
            fromLabel = new Label
            {
                Text = "С:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 110),
                Size = new Size(30, 25)
            };
            this.Controls.Add(fromLabel);

            fromDatePicker = new DateTimePicker
            {
                Location = new Point(60, 108),
                Size = new Size(120, 25),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now.AddDays(-30)
            };
            fromDatePicker.ValueChanged += FilterCombo_SelectedIndexChanged;
            this.Controls.Add(fromDatePicker);

            // Период по
            toLabel = new Label
            {
                Text = "По:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(200, 110),
                Size = new Size(30, 25)
            };
            this.Controls.Add(toLabel);

            toDatePicker = new DateTimePicker
            {
                Location = new Point(240, 108),
                Size = new Size(120, 25),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now
            };
            toDatePicker.ValueChanged += FilterCombo_SelectedIndexChanged;
            this.Controls.Add(toDatePicker);

            // Кнопка обновления
            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(380, 105),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            refreshButton.Click += RefreshButton_Click;
            this.Controls.Add(refreshButton);

            // DataGridView для посещаемости
            attendanceDataGrid = new DataGridView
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
            attendanceDataGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            attendanceDataGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            attendanceDataGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            attendanceDataGrid.EnableHeadersVisualStyles = false;

            // Настройка стиля строк
            attendanceDataGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            attendanceDataGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            attendanceDataGrid.DefaultCellStyle.SelectionForeColor = Color.White;

            this.Controls.Add(attendanceDataGrid);

            this.ResumeLayout(false);
        }

        private void LoadChildren()
        {
            try
            {
                var currentUser = MainMenuForm.CurrentUser;
                if (currentUser == null) return;

                var query = @"
                    SELECT c.Id, c.Имя + ' ' + c.Фамилия + ' (' + cl.Название + ')' as DisplayName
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

        private void LoadAttendance()
        {
            try
            {
                if (childCombo?.SelectedItem == null || attendanceDataGrid == null) return;

                var selectedChild = (ComboBoxItem)childCombo.SelectedItem;
                var childId = selectedChild.Value;

                var query = @"
                    SELECT 
                        a.[Id],
                        strftime('%d.%m.%Y', a.[Дата]) as 'Дата',
                        s.[Название] as 'Предмет',
                        CASE 
                            WHEN a.[Статус] = 1 THEN 'Присутствовал'
                            WHEN a.[Статус] = 2 THEN 'Отсутствовал'
                            WHEN a.[Статус] = 3 THEN 'Опоздал'
                            ELSE 'Неизвестно'
                        END as 'Статус',
                        a.[Причина],
                        t.[Имя] || ' ' || t.[Фамилия] as 'Преподаватель'
                    FROM [Посещаемость] a
                    INNER JOIN [Предметы] s ON a.[SubjectId] = s.[Id]
                    INNER JOIN [Пользователи] t ON a.[TeacherId] = t.[Id]
                    WHERE a.[StudentId] = @childId 
                        AND a.[Активна] = 1
                        AND date(a.[Дата]) >= date(@fromDate)
                        AND date(a.[Дата]) <= date(@toDate)
                ";

                // Применяем фильтр по статусу
                if (statusFilterCombo?.SelectedItem is ComboBoxItem selectedStatusFilter && selectedStatusFilter.Value > 0)
                {
                    query += " AND a.[Статус] = @status";
                }

                query += " ORDER BY a.[Дата] DESC";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@childId", childId);
                        command.Parameters.AddWithValue("@fromDate", fromDatePicker?.Value.Date ?? DateTime.Now.AddDays(-30));
                        command.Parameters.AddWithValue("@toDate", toDatePicker?.Value.Date ?? DateTime.Now);
                        
                        if (statusFilterCombo?.SelectedItem is ComboBoxItem statusFilterItem && statusFilterItem.Value > 0)
                        {
                            command.Parameters.AddWithValue("@status", statusFilterItem.Value);
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            attendanceDataGrid.DataSource = dataTable;
                        }
                    }
                }

                // Настройка отображения
                if (attendanceDataGrid != null && attendanceDataGrid.Columns != null)
                {
                    if (attendanceDataGrid.Columns.Contains("Дата"))
                    {
                        attendanceDataGrid.Columns["Дата"].Width = 100;
                    }

                    if (attendanceDataGrid.Columns.Contains("Статус"))
                    {
                        attendanceDataGrid.Columns["Статус"].Width = 120;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки посещаемости: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChildCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAttendance();
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAttendance();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadChildren();
            LoadAttendance();
        }

        // Инициализация фильтра статусов
        private void InitializeStatusFilter()
        {
            statusFilterCombo.Items.Clear();
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Все статусы", Value = 0 });
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Присутствовал", Value = 1 });
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Отсутствовал", Value = 2 });
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Опоздал", Value = 3 });
            statusFilterCombo.SelectedIndex = 0;
        }

    }

}
