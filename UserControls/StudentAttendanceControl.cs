using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace dnevnik.UserControls
{
    public partial class StudentAttendanceControl : UserControl
    {
        private DataGridView attendanceDataGrid = null!;
        private Button refreshButton = null!;
        private Button exportButton = null!;
        private ComboBox subjectFilterCombo = null!;
        private ComboBox periodFilterCombo = null!;
        private Label totalDaysLabel = null!;
        private Label presentDaysLabel = null!;
        private Label absentDaysLabel = null!;
        private Label attendancePercentLabel = null!;

        public StudentAttendanceControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Моя посещаемость",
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

            var subjectLabel = new Label
            {
                Text = "Предмет:",
                Location = new Point(10, 15),
                Size = new Size(60, 20),
                Font = new Font("Segoe UI", 9)
            };

            subjectFilterCombo = new ComboBox
            {
                Location = new Point(80, 12),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            var periodLabel = new Label
            {
                Text = "Период:",
                Location = new Point(250, 15),
                Size = new Size(50, 20),
                Font = new Font("Segoe UI", 9)
            };

            periodFilterCombo = new ComboBox
            {
                Location = new Point(310, 12),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(450, 10),
                Size = new Size(80, 30),
                BackColor = Color.DodgerBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };

            exportButton = new Button
            {
                Text = "Экспорт",
                Location = new Point(540, 10),
                Size = new Size(80, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            exportButton.Click += (s, e) => ExportGrid();

            filterPanel.Controls.AddRange(new Control[] { subjectLabel, subjectFilterCombo, periodLabel, periodFilterCombo, refreshButton, exportButton });

            // Панель со статистикой
            var statsPanel = new Panel
            {
                Location = new Point(20, 120),
                Size = new Size(800, 60),
                BackColor = Color.LightBlue,
                BorderStyle = BorderStyle.FixedSingle
            };

            totalDaysLabel = new Label
            {
                Text = "Всего дней: 0",
                Location = new Point(20, 10),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            presentDaysLabel = new Label
            {
                Text = "Присутствовал: 0",
                Location = new Point(20, 35),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Green
            };

            absentDaysLabel = new Label
            {
                Text = "Отсутствовал: 0",
                Location = new Point(200, 10),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Red
            };

            attendancePercentLabel = new Label
            {
                Text = "Посещаемость: 0%",
                Location = new Point(200, 35),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            statsPanel.Controls.AddRange(new Control[] { totalDaysLabel, presentDaysLabel, absentDaysLabel, attendancePercentLabel });

            // DataGridView для посещаемости
            attendanceDataGrid = new DataGridView
            {
                Location = new Point(20, 190),
                Size = new Size(800, 380),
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
            attendanceDataGrid.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            attendanceDataGrid.DefaultCellStyle.SelectionForeColor = Color.Black;
            attendanceDataGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.DodgerBlue;
            attendanceDataGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            attendanceDataGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            attendanceDataGrid.EnableHeadersVisualStyles = false;

            // Обработчики событий
            refreshButton.Click += RefreshButton_Click;
            subjectFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            periodFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

            this.Controls.AddRange(new Control[] { titleLabel, filterPanel, statsPanel, attendanceDataGrid });
            this.Size = new Size(850, 600);
            this.BackColor = Color.White;

            this.ResumeLayout(false);

            // Загружаем данные
            LoadFilters();
            LoadAttendance();
        }

        private void ExportGrid()
        {
            try
            {
                var dataSource = attendanceDataGrid.DataSource as DataTable;
                if (dataSource == null || dataSource.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel XML (*.xls)|*.xls|CSV Files (*.csv)|*.csv";
                    sfd.FileName = "student_attendance.xls";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        if (sfd.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                        {
                            dnevnik.Utils.CsvUtils.ExportDataTableToCsv(dataSource, sfd.FileName);
                        }
                        else
                        {
                            dnevnik.Utils.ExcelUtils.ExportDataTableToExcelXml(dataSource, sfd.FileName, "Attendance");
                        }
                        MessageBox.Show("Экспорт завершён.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFilters()
        {
            try
            {
                // Загружаем предметы
                var subjectQuery = @"
                    SELECT DISTINCT s.[Id], s.[Название]
                    FROM [Предметы] s
                    INNER JOIN [Посещаемость] a ON s.[Id] = a.[SubjectId]
                    INNER JOIN [Пользователи] u ON a.[StudentId] = u.[Id]
                    WHERE u.[Id] = @studentId AND s.[Активен] = 1
                    ORDER BY s.[Название]";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(subjectQuery, connection))
                    {
                        var currentUser = MainMenuForm.CurrentUser;
                        if (currentUser == null)
                        {
                            MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        command.Parameters.AddWithValue("@studentId", currentUser.Id);
                        using (var reader = command.ExecuteReader())
                        {
                            subjectFilterCombo.Items.Clear();
                            subjectFilterCombo.Items.Add("Все предметы");
                            
                            while (reader.Read())
                            {
                                var item = new ComboBoxItem();
                                item.Text = reader.GetString("Название");
                                item.Value = reader.GetInt32("Id");
                                subjectFilterCombo.Items.Add(item);
                            }
                        }
                    }
                }

                // Загружаем периоды
                periodFilterCombo.Items.Clear();
                periodFilterCombo.Items.AddRange(new object[] { "Все время", "Текущий месяц", "Прошлый месяц", "Текущая четверть", "Прошлая четверть" });
                periodFilterCombo.SelectedIndex = 0;
                subjectFilterCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAttendance()
        {
            try
            {
                var currentUser = MainMenuForm.CurrentUser;
                if (currentUser == null) return;

                var query = @"
                    SELECT 
                        s.[Название] as 'Предмет',
                        a.[Дата],
                        CASE 
                            WHEN a.[Статус] = 1 THEN 'Присутствовал'
                            WHEN a.[Статус] = 2 THEN 'Отсутствовал'
                            WHEN a.[Статус] = 3 THEN 'Опоздал'
                            ELSE 'Не отмечен'
                        END as 'Статус',
                        a.[Причина] as 'Причина отсутствия',
                        t.[Фамилия] || ' ' || t.[Имя] || ' ' || COALESCE(t.[Отчество], '') as 'Преподаватель'
                    FROM [Посещаемость] a
                    INNER JOIN [Предметы] s ON a.[SubjectId] = s.[Id]
                    INNER JOIN [Пользователи] t ON a.[TeacherId] = t.[Id]
                    WHERE a.[StudentId] = @studentId";

                var parameters = new List<System.Data.SQLite.SQLiteParameter>
                {
                    new System.Data.SQLite.SQLiteParameter("@studentId", currentUser.Id)
                };

                // Фильтр по предмету
                if (subjectFilterCombo.SelectedItem is ComboBoxItem selectedSubject && selectedSubject.Value > 0)
                {
                    query += " AND a.[SubjectId] = @subjectId";
                    parameters.Add(new System.Data.SQLite.SQLiteParameter("@subjectId", selectedSubject.Value));
                }

                // Фильтр по периоду
                var periodFilter = GetPeriodFilter();
                if (!string.IsNullOrEmpty(periodFilter))
                {
                    query += periodFilter;
                }

                query += " ORDER BY a.[Дата] DESC, s.[Название]";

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
                            attendanceDataGrid.DataSource = dataTable;
                        }
                    }
                }

                // Обновляем статистику
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки посещаемости: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetPeriodFilter()
        {
            var selectedPeriod = periodFilterCombo.SelectedItem?.ToString();
            return selectedPeriod switch
            {
                "Текущий месяц" => " AND strftime('%m', a.[Дата]) = strftime('%m','now') AND strftime('%Y', a.[Дата]) = strftime('%Y','now')",
                "Прошлый месяц" => " AND strftime('%m', a.[Дата]) = strftime('%m','now','-1 month') AND strftime('%Y', a.[Дата]) = strftime('%Y','now','-1 month')",
                "Текущая четверть" => " AND CAST(strftime('%m', a.[Дата]) AS INTEGER) IN (9, 10, 11) AND strftime('%Y', a.[Дата]) = strftime('%Y','now')",
                "Прошлая четверть" => " AND CAST(strftime('%m', a.[Дата]) AS INTEGER) IN (12, 1, 2) AND (strftime('%Y', a.[Дата]) = strftime('%Y','now') OR strftime('%Y', a.[Дата]) = strftime('%Y','now','-1 year'))",
                _ => ""
            };
        }

        private void UpdateStatistics()
        {
            try
            {
                var currentUser = MainMenuForm.CurrentUser;
                if (currentUser == null) return;

                var statsQuery = @"
                    SELECT 
                        COUNT(*) as TotalDays,
                        SUM(CASE WHEN a.[Статус] = 1 THEN 1 ELSE 0 END) as PresentDays,
                        SUM(CASE WHEN a.[Статус] = 2 THEN 1 ELSE 0 END) as AbsentDays
                    FROM [Посещаемость] a
                    WHERE a.[StudentId] = @studentId";

                var parameters = new List<System.Data.SQLite.SQLiteParameter>
                {
                    new System.Data.SQLite.SQLiteParameter("@studentId", currentUser.Id)
                };

                // Применяем те же фильтры
                if (subjectFilterCombo.SelectedItem is ComboBoxItem selectedSubject && selectedSubject.Value > 0)
                {
                    statsQuery += " AND a.[SubjectId] = @subjectId";
                    parameters.Add(new System.Data.SQLite.SQLiteParameter("@subjectId", selectedSubject.Value));
                }

                var periodFilter = GetPeriodFilter();
                if (!string.IsNullOrEmpty(periodFilter))
                {
                    statsQuery += periodFilter;
                }

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new System.Data.SQLite.SQLiteCommand(statsQuery, connection))
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.Add(param);
                        }

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var totalDays = reader.GetInt32("TotalDays");
                                var presentDays = reader.GetInt32("PresentDays");
                                var absentDays = reader.GetInt32("AbsentDays");
                                var attendancePercent = totalDays > 0 ? (double)presentDays / totalDays * 100 : 0;

                                totalDaysLabel.Text = $"Всего дней: {totalDays}";
                                presentDaysLabel.Text = $"Присутствовал: {presentDays}";
                                absentDaysLabel.Text = $"Отсутствовал: {absentDays}";
                                attendancePercentLabel.Text = $"Посещаемость: {attendancePercent:F1}%";
                            }
                        }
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
            LoadAttendance();
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAttendance();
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
