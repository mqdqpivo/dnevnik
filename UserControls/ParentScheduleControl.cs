using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using dnevnik.Models;

namespace dnevnik.UserControls
{
    public partial class ParentScheduleControl : UserControl
    {
        private DataGridView scheduleDataGrid = null!;
        private ComboBox childCombo = null!;
        private ComboBox dayFilterCombo = null!;
        private Button refreshButton = null!;
        private Label childLabel = null!;
        private Label dayLabel = null!;

        public ParentScheduleControl()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitializeDayFilter();
            LoadChildren();
            LoadSchedule();
        }

        private void CreateControls()
        {
            // Создаем DataGridView для расписания
            scheduleDataGrid = new DataGridView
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

            // Создаем ComboBox для фильтра по дню недели
            dayFilterCombo = new ComboBox
            {
                Location = new Point(240, 40),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            dayFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

            // Создаем кнопку обновления
            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(410, 40),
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

            dayLabel = new Label
            {
                Text = "День недели:",
                Location = new Point(240, 20),
                Size = new Size(80, 15)
            };

            // Добавляем контролы на форму
            this.Controls.Add(scheduleDataGrid);
            this.Controls.Add(childCombo);
            this.Controls.Add(dayFilterCombo);
            this.Controls.Add(refreshButton);
            this.Controls.Add(childLabel);
            this.Controls.Add(dayLabel);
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
                Text = "Расписание класса",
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

            // Фильтр по дню недели
            dayLabel = new Label
            {
                Text = "День:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(330, 70),
                Size = new Size(50, 25)
            };
            this.Controls.Add(dayLabel);

            dayFilterCombo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(390, 68),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10)
            };
            dayFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            this.Controls.Add(dayFilterCombo);

            // Кнопка обновления
            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(530, 65),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            refreshButton.Click += RefreshButton_Click;
            this.Controls.Add(refreshButton);

            // DataGridView для расписания
            scheduleDataGrid = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(740, 440),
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
            scheduleDataGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            scheduleDataGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            scheduleDataGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            scheduleDataGrid.EnableHeadersVisualStyles = false;

            // Настройка стиля строк
            scheduleDataGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            scheduleDataGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            scheduleDataGrid.DefaultCellStyle.SelectionForeColor = Color.White;

            this.Controls.Add(scheduleDataGrid);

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

        private void LoadSchedule()
        {
            try
            {
                if (childCombo?.SelectedItem == null || scheduleDataGrid == null) return;

                var selectedChild = (ComboBoxItem)childCombo.SelectedItem;
                var childId = selectedChild.Value;

                // Получаем класс ребенка
                int classId;
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand("SELECT ClassId FROM [Пользователи] WHERE Id = @childId", connection))
                    {
                        command.Parameters.AddWithValue("@childId", childId);
                        classId = Convert.ToInt32(command.ExecuteScalar());
                    }
                }

                var query = @"
                    SELECT 
                        s.[Id],
                        CASE s.[День_недели]
                            WHEN 1 THEN 'Понедельник'
                            WHEN 2 THEN 'Вторник'
                            WHEN 3 THEN 'Среда'
                            WHEN 4 THEN 'Четверг'
                            WHEN 5 THEN 'Пятница'
                            WHEN 6 THEN 'Суббота'
                            WHEN 7 THEN 'Воскресенье'
                            ELSE 'Неизвестно'
                        END as 'День недели',
                        s.[Время_начала] as 'Начало',
                        s.[Время_окончания] as 'Конец',
                        sub.[Название] as 'Предмет',
                        t.[Имя] || ' ' || t.[Фамилия] as 'Преподаватель',
                        s.[Аудитория]
                    FROM [Расписание] s
                    INNER JOIN [Предметы] sub ON s.[SubjectId] = sub.[Id]
                    INNER JOIN [Пользователи] t ON s.[TeacherId] = t.[Id]
                    WHERE s.[ClassId] = @classId AND s.[Активен] = 1
                ";

                // Применяем фильтр по дню недели
                if (dayFilterCombo?.SelectedItem is ComboBoxItem selectedDayFilter && selectedDayFilter.Value > 0)
                {
                    query += " AND s.[День_недели] = @day";
                }

                query += " ORDER BY s.[День_недели], s.[Время_начала]";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@classId", classId);
                        
                        if (dayFilterCombo?.SelectedItem is ComboBoxItem dayFilterItem && dayFilterItem.Value > 0)
                        {
                            command.Parameters.AddWithValue("@day", dayFilterItem.Value);
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            scheduleDataGrid.DataSource = dataTable;
                        }
                    }
                }

                // Настройка отображения времени
                if (scheduleDataGrid != null && scheduleDataGrid.Columns != null)
                {
                    if (scheduleDataGrid.Columns.Contains("Начало"))
                    {
                        scheduleDataGrid.Columns["Начало"].Width = 80;
                    }

                    if (scheduleDataGrid.Columns.Contains("Конец"))
                    {
                        scheduleDataGrid.Columns["Конец"].Width = 80;
                    }

                    if (scheduleDataGrid.Columns.Contains("День недели"))
                    {
                        scheduleDataGrid.Columns["День недели"].Width = 120;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки расписания: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChildCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadChildren();
            LoadSchedule();
        }

        // Инициализация фильтра дней недели
        private void InitializeDayFilter()
        {
            dayFilterCombo.Items.Clear();
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Все дни", Value = 0 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Понедельник", Value = 1 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Вторник", Value = 2 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Среда", Value = 3 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Четверг", Value = 4 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Пятница", Value = 5 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Суббота", Value = 6 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Воскресенье", Value = 7 });
            dayFilterCombo.SelectedIndex = 0;
        }

    }

}
