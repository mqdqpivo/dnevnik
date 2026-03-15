using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace dnevnik.UserControls
{
    public partial class StudentScheduleControl : UserControl
    {
        private DataGridView scheduleDataGrid = null!;
        private Button refreshButton = null!;
        private ComboBox dayFilterCombo = null!;
        private Label classInfoLabel = null!;

        public StudentScheduleControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Расписание моего класса",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(400, 30),
                ForeColor = Color.DarkBlue
            };

            // Информация о классе
            var infoPanel = new Panel
            {
                Location = new Point(20, 60),
                Size = new Size(800, 40),
                BackColor = Color.LightBlue,
                BorderStyle = BorderStyle.FixedSingle
            };

            classInfoLabel = new Label
            {
                Text = "Класс: Загрузка...",
                Location = new Point(20, 10),
                Size = new Size(400, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            infoPanel.Controls.Add(classInfoLabel);

            // Панель с фильтрами
            var filterPanel = new Panel
            {
                Location = new Point(20, 110),
                Size = new Size(800, 50),
                BackColor = Color.LightGray,
                BorderStyle = BorderStyle.FixedSingle
            };

            var dayLabel = new Label
            {
                Text = "День недели:",
                Location = new Point(10, 15),
                Size = new Size(100, 20),
                Font = new Font("Segoe UI", 9)
            };

            dayFilterCombo = new ComboBox
            {
                Location = new Point(120, 12),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(300, 10),
                Size = new Size(80, 30),
                BackColor = Color.DodgerBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };

            filterPanel.Controls.AddRange(new Control[] { dayLabel, dayFilterCombo, refreshButton });

            // DataGridView для расписания
            scheduleDataGrid = new DataGridView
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
            scheduleDataGrid.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            scheduleDataGrid.DefaultCellStyle.SelectionForeColor = Color.Black;
            scheduleDataGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.DodgerBlue;
            scheduleDataGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            scheduleDataGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            scheduleDataGrid.EnableHeadersVisualStyles = false;

            // Обработчики событий
            refreshButton.Click += RefreshButton_Click;
            dayFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

            this.Controls.AddRange(new Control[] { titleLabel, infoPanel, filterPanel, scheduleDataGrid });
            this.Size = new Size(850, 600);
            this.BackColor = Color.White;

            this.ResumeLayout(false);

            // Загружаем данные
            LoadFilters();
            LoadSchedule();
        }

        private void LoadFilters()
        {
            try
            {
                // Загружаем дни недели
                dayFilterCombo.Items.Clear();
                dayFilterCombo.Items.AddRange(new object[] { "Все дни", "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" });
                dayFilterCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSchedule()
        {
            try
            {
                var currentUser = MainMenuForm.CurrentUser;
                if (currentUser == null) return;

                // Получаем информацию о классе студента
                var classQuery = @"
                    SELECT c.[Название] as ClassName
                    FROM [Пользователи] u
                    INNER JOIN [Классы] c ON u.[ClassId] = c.[Id]
                    WHERE u.[Id] = @studentId";

                string className = "Неизвестный класс";
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(classQuery, connection))
                    {
                        command.Parameters.AddWithValue("@studentId", currentUser.Id);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                className = reader.GetString("ClassName");
                            }
                        }
                    }
                }

                classInfoLabel.Text = $"Класс: {className}";

                // Загружаем расписание для класса студента
                var query = @"
                    SELECT 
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
                        s.[Время_начала] as 'Время начала',
                        s.[Время_окончания] as 'Время окончания',
                        sub.[Название] as 'Предмет',
                        t.[Фамилия] || ' ' || t.[Имя] || ' ' || COALESCE(t.[Отчество], '') as 'Преподаватель',
                        s.[Аудитория] as 'Аудитория'
                    FROM [Расписание] s
                    INNER JOIN [Классы] c ON s.[ClassId] = c.[Id]
                    INNER JOIN [Предметы] sub ON s.[SubjectId] = sub.[Id]
                    INNER JOIN [Пользователи] t ON s.[TeacherId] = t.[Id]
                    INNER JOIN [Пользователи] u ON c.[Id] = u.[ClassId]
                    WHERE u.[Id] = @studentId AND s.[Активен] = 1 AND sub.[Активен] = 1";

                var parameters = new List<System.Data.SQLite.SQLiteParameter>
                {
                    new System.Data.SQLite.SQLiteParameter("@studentId", currentUser.Id)
                };

                // Фильтр по дню недели
                if (dayFilterCombo.SelectedItem?.ToString() != "Все дни")
                {
                    var dayNumber = GetDayNumber(dayFilterCombo.SelectedItem?.ToString() ?? "");
                    if (dayNumber > 0)
                    {
                        query += " AND s.[День_недели] = @dayNumber";
                        parameters.Add(new System.Data.SQLite.SQLiteParameter("@dayNumber", dayNumber));
                    }
                }

                query += " ORDER BY s.[День_недели], s.[Время_начала]";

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

        private int GetDayNumber(string dayName)
        {
            return dayName switch
            {
                "Понедельник" => 1,
                "Вторник" => 2,
                "Среда" => 3,
                "Четверг" => 4,
                "Пятница" => 5,
                "Суббота" => 6,
                "Воскресенье" => 7,
                _ => 0
            };
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSchedule();
        }
    }
}
