using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Data.SQLite;

namespace dnevnik.UserControls
{
    public partial class TeacherScheduleControl : UserControl
    {
        private DataGridView scheduleDataGrid;
        private ComboBox classCombo;
        private ComboBox dayCombo;
        private Button refreshButton;
        private Label titleLabel;

        public TeacherScheduleControl()
        {
            InitializeComponent();
            LoadComboBoxes();
            // Загружаем расписание после загрузки комбобоксов
            this.Load += (s, e) => LoadSchedule();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Настройка UserControl
            this.Size = new Size(800, 600);
            this.BackColor = Color.White;

            // Заголовок
            titleLabel = new Label
            {
                Text = "Мое расписание",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(20, 20),
                Size = new Size(200, 30),
                AutoSize = true
            };

            // Фильтры
            var classLabel = new Label
            {
                Text = "Класс:",
                Location = new Point(20, 70),
                Size = new Size(50, 20),
                AutoSize = true
            };

            classCombo = new ComboBox
            {
                Location = new Point(80, 68),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            classCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

            var dayLabel = new Label
            {
                Text = "День недели:",
                Location = new Point(250, 70),
                Size = new Size(80, 20),
                AutoSize = true
            };

            dayCombo = new ComboBox
            {
                Location = new Point(340, 68),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            dayCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

            // Кнопка обновления
            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(480, 65),
                Size = new Size(80, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            refreshButton.Click += RefreshButton_Click;

            // DataGridView
            scheduleDataGrid = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(740, 450),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                RowHeadersVisible = false
            };

            // Добавляем элементы
            this.Controls.Add(titleLabel);
            this.Controls.Add(classLabel);
            this.Controls.Add(classCombo);
            this.Controls.Add(dayLabel);
            this.Controls.Add(dayCombo);
            this.Controls.Add(refreshButton);
            this.Controls.Add(scheduleDataGrid);

            this.ResumeLayout(false);
        }

        private void LoadComboBoxes()
        {
            LoadClasses();
            LoadDays();
        }

        private void LoadClasses()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT DISTINCT c.[Id], c.[Название]
                        FROM [Классы] c
                        INNER JOIN [Расписание] r ON c.[Id] = r.[ClassId]
                        WHERE r.[TeacherId] = @teacherId AND c.[Активен] = 1
                        ORDER BY c.[Название]";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        var teacherId = MainMenuForm.CurrentUser?.Id;
                        if (teacherId == null)
                        {
                            MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        command.Parameters.AddWithValue("@teacherId", teacherId.Value);
                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            
                            classCombo.Items.Clear();
                            classCombo.Items.Add(new ComboBoxItem { Text = "Все классы", Value = 0 });
                            
                            foreach (DataRow row in dataTable.Rows)
                            {
                                classCombo.Items.Add(new ComboBoxItem
                                {
                                    Text = row["Название"].ToString(),
                                    Value = Convert.ToInt32(row["Id"])
                                });
                            }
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

        private void LoadDays()
        {
            dayCombo.Items.Clear();
            dayCombo.Items.Add(new ComboBoxItem { Text = "Все дни", Value = 0 });
            dayCombo.Items.Add(new ComboBoxItem { Text = "Понедельник", Value = 1 });
            dayCombo.Items.Add(new ComboBoxItem { Text = "Вторник", Value = 2 });
            dayCombo.Items.Add(new ComboBoxItem { Text = "Среда", Value = 3 });
            dayCombo.Items.Add(new ComboBoxItem { Text = "Четверг", Value = 4 });
            dayCombo.Items.Add(new ComboBoxItem { Text = "Пятница", Value = 5 });
            dayCombo.Items.Add(new ComboBoxItem { Text = "Суббота", Value = 6 });
            dayCombo.Items.Add(new ComboBoxItem { Text = "Воскресенье", Value = 7 });
        }

        private void LoadSchedule()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            s.[Id],
                            c.[Название] as 'Класс',
                            sub.[Название] as 'Предмет',
                            s.[День_недели],
                            s.[Время_начала],
                            s.[Время_окончания],
                            s.[Аудитория]
                        FROM [Расписание] s
                        INNER JOIN [Классы] c ON s.[ClassId] = c.[Id]
                        INNER JOIN [Предметы] sub ON s.[SubjectId] = sub.[Id]
                        WHERE s.[TeacherId] = @teacherId AND s.[Активен] = 1
                        ORDER BY s.[День_недели], s.[Время_начала]";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        var teacherId = MainMenuForm.CurrentUser?.Id;
                        if (teacherId == null)
                        {
                            MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        command.Parameters.AddWithValue("@teacherId", teacherId.Value);
                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            
                            // Добавляем колонку с названием дня недели
                            dataTable.Columns.Add("День недели", typeof(string));
                            
                            foreach (DataRow row in dataTable.Rows)
                            {
                                var dayNumber = Convert.ToInt32(row["День_недели"]);
                                row["День недели"] = GetDayName(dayNumber);
                            }
                            
                            // Удаляем числовую колонку дня недели
                            dataTable.Columns.Remove("День_недели");
                            
                            scheduleDataGrid.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки расписания: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadScheduleWithFilters()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            s.[Id],
                            c.[Название] as 'Класс',
                            sub.[Название] as 'Предмет',
                            s.[День_недели],
                            s.[Время_начала],
                            s.[Время_окончания],
                            s.[Аудитория]
                        FROM [Расписание] s
                        INNER JOIN [Классы] c ON s.[ClassId] = c.[Id]
                        INNER JOIN [Предметы] sub ON s.[SubjectId] = sub.[Id]
                        WHERE s.[TeacherId] = @teacherId AND s.[Активен] = 1";

                    var selectedClass = (classCombo.SelectedItem as ComboBoxItem)?.Value ?? 0;
                    var selectedDay = (dayCombo.SelectedItem as ComboBoxItem)?.Value ?? 0;

                    if (selectedClass > 0)
                    {
                        query += " AND c.[Id] = @classId";
                    }

                    if (selectedDay > 0)
                    {
                        query += " AND s.[День_недели] = @dayNumber";
                    }

                    query += " ORDER BY s.[День_недели], s.[Время_начала]";

                    using (var command = new System.Data.SQLite.SQLiteCommand(query, connection))
                    {
                        var teacherId = MainMenuForm.CurrentUser?.Id;
                        if (teacherId == null)
                        {
                            MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        command.Parameters.AddWithValue("@teacherId", teacherId.Value);
                        
                        if (selectedClass > 0)
                        {
                            command.Parameters.AddWithValue("@classId", selectedClass);
                        }
                        
                        if (selectedDay > 0)
                        {
                            command.Parameters.AddWithValue("@dayNumber", selectedDay);
                        }

                        using (var adapter = new System.Data.SQLite.SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            
                            // Добавляем колонку с названием дня недели
                            dataTable.Columns.Add("День недели", typeof(string));
                            
                            foreach (DataRow row in dataTable.Rows)
                            {
                                var dayNumber = Convert.ToInt32(row["День_недели"]);
                                row["День недели"] = GetDayName(dayNumber);
                            }
                            
                            // Удаляем числовую колонку дня недели
                            dataTable.Columns.Remove("День_недели");
                            
                            scheduleDataGrid.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки расписания: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetDayName(int dayNumber)
        {
            return dayNumber switch
            {
                1 => "Понедельник",
                2 => "Вторник",
                3 => "Среда",
                4 => "Четверг",
                5 => "Пятница",
                6 => "Суббота",
                7 => "Воскресенье",
                _ => "Неизвестно"
            };
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadScheduleWithFilters();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            classCombo.SelectedIndex = 0;
            dayCombo.SelectedIndex = 0;
            LoadSchedule();
        }

        private class ComboBoxItem
        {
            public string Text { get; set; } = "";
            public int Value { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }
    }
}
