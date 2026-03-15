using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace dnevnik.UserControls
{
    public partial class ScheduleControl : UserControl
    {
        private DataGridView scheduleDataGrid = null!;
        private Button addButton = null!;
        private Button editButton = null!;
        private Button deleteButton = null!;
        private Button refreshButton = null!;
        private ComboBox classFilterCombo = null!;
        private ComboBox dayFilterCombo = null!;

        public ScheduleControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Управление расписанием",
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

            addButton = new Button
            {
                Text = "Добавить урок",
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

            buttonPanel.Controls.AddRange(new Control[] { addButton, editButton, deleteButton, refreshButton });

            // Панель фильтров
            var filterPanel = new Panel
            {
                Location = new Point(20, 120),
                Size = new Size(800, 50)
            };

            var classFilterLabel = new Label
            {
                Text = "Класс:",
                Location = new Point(0, 15),
                Size = new Size(50, 20)
            };

            classFilterCombo = new ComboBox
            {
                Location = new Point(60, 12),
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var dayFilterLabel = new Label
            {
                Text = "День:",
                Location = new Point(180, 15),
                Size = new Size(50, 20)
            };

            dayFilterCombo = new ComboBox
            {
                Location = new Point(240, 12),
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            filterPanel.Controls.AddRange(new Control[] { classFilterLabel, classFilterCombo, dayFilterLabel, dayFilterCombo });

            // DataGridView для расписания
            scheduleDataGrid = new DataGridView
            {
                Location = new Point(20, 180),
                Size = new Size(800, 400),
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
                scheduleDataGrid
            });

            // Обработчики событий
            addButton.Click += AddButton_Click;
            editButton.Click += EditButton_Click;
            deleteButton.Click += DeleteButton_Click;
            refreshButton.Click += RefreshButton_Click;
            classFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            dayFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            scheduleDataGrid.SelectionChanged += ScheduleDataGrid_SelectionChanged;

            this.Size = new Size(850, 600);
            this.ResumeLayout(false);

            // Загружаем данные
            LoadFilters();
            // Загружаем расписание после загрузки фильтров
            this.Load += (s, e) => LoadSchedule();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            var scheduleForm = new Forms.Admin.ScheduleForm();
            if (scheduleForm.ShowDialog() == DialogResult.OK)
            {
                LoadSchedule(); // Обновляем список после добавления
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (scheduleDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите урок для редактирования.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = scheduleDataGrid.SelectedRows[0];
            var scheduleId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            
            var scheduleForm = new Forms.Admin.ScheduleForm(scheduleId);
            if (scheduleForm.ShowDialog() == DialogResult.OK)
            {
                LoadSchedule(); // Обновляем список после редактирования
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (scheduleDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите урок для удаления.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = scheduleDataGrid.SelectedRows[0];
            var scheduleId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            var className = selectedRow.Cells["Класс"].Value.ToString();
            var subjectName = selectedRow.Cells["Предмет"].Value.ToString();
            var dayName = selectedRow.Cells["День недели"].Value.ToString();

            var result = MessageBox.Show($"Вы уверены, что хотите удалить урок '{subjectName}' в классе '{className}' ({dayName})?\n\nЭто действие нельзя отменить!", 
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var connection = DbHelper.GetConnection())
                    {
                        connection.Open();
                        var query = "DELETE FROM [Расписание] WHERE [Id] = @scheduleId";
                        using (var command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@scheduleId", scheduleId);
                            command.ExecuteNonQuery();
                        }
                    }

                    // Логируем действие
                    var currentUser = MainMenuForm.CurrentUser;
                    if (currentUser != null)
                    {
                        DbHelper.LogAction(currentUser.Id, "Удаление", $"Удален урок: {subjectName} в классе {className} ({dayName})", "Расписание", scheduleId);
                    }

                    MessageBox.Show("Урок успешно удален!", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSchedule(); // Обновляем список после удаления
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления урока: {ex.Message}", "Ошибка", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadScheduleWithFilters();
        }

        private void ScheduleDataGrid_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = scheduleDataGrid.SelectedRows.Count > 0;
            editButton.Enabled = hasSelection;
            deleteButton.Enabled = hasSelection;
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
                            u.[Имя] + ' ' + u.[Фамилия] as 'Преподаватель',
                            s.[День_недели],
                            s.[Время_начала] as 'Время начала',
                            s.[Время_окончания] as 'Время окончания',
                            s.[Аудитория] as 'Аудитория'
                        FROM [Расписание] s
                        INNER JOIN [Классы] c ON s.[ClassId] = c.[Id]
                        INNER JOIN [Предметы] sub ON s.[SubjectId] = sub.[Id]
                        INNER JOIN [Пользователи] u ON s.[TeacherId] = u.[Id]
                        ORDER BY c.[Название], s.[День_недели], s.[Время_начала]";

                    using (var adapter = new SQLiteDataAdapter(query, connection))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        
                        // Добавляем колонку для дня недели на русском языке
                        dataTable.Columns.Add("День недели", typeof(string));
                        
                        // Преобразуем числа дней недели в русские названия
                        foreach (DataRow row in dataTable.Rows)
                        {
                            var dayNumber = Convert.ToInt32(row["День_недели"]);
                            var dayName = GetDayName(dayNumber);
                            row["День недели"] = dayName;
                        }
                        
                        // Удаляем исходную колонку с числом
                        dataTable.Columns.Remove("День_недели");
                        
                        scheduleDataGrid.DataSource = dataTable;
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
                            u.[Имя] + ' ' + u.[Фамилия] as 'Преподаватель',
                            s.[День_недели],
                            s.[Время_начала] as 'Время начала',
                            s.[Время_окончания] as 'Время окончания',
                            s.[Аудитория] as 'Аудитория'
                        FROM [Расписание] s
                        INNER JOIN [Классы] c ON s.[ClassId] = c.[Id]
                        INNER JOIN [Предметы] sub ON s.[SubjectId] = sub.[Id]
                        INNER JOIN [Пользователи] u ON s.[TeacherId] = u.[Id]
                        WHERE 1=1";

                    var parameters = new List<SQLiteParameter>();

                    if (classFilterCombo.SelectedItem != null && classFilterCombo.SelectedItem.ToString() != "Все классы")
                    {
                        query += " AND c.[Название] = @class";
                        parameters.Add(new SQLiteParameter("@class", classFilterCombo.SelectedItem.ToString()));
                    }

                    if (dayFilterCombo.SelectedItem != null && dayFilterCombo.SelectedItem.ToString() != "Все дни")
                    {
                        var dayNumber = GetDayNumber(dayFilterCombo.SelectedItem.ToString());
                        if (dayNumber > 0)
                        {
                            query += " AND s.[День_недели] = @day";
                            parameters.Add(new SQLiteParameter("@day", dayNumber));
                        }
                    }

                    query += " ORDER BY c.[Название], s.[День_недели], s.[Время_начала]";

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
                            
                            // Добавляем колонку для дня недели на русском языке
                            dataTable.Columns.Add("День недели", typeof(string));
                            
                            // Преобразуем числа дней недели в русские названия
                            foreach (DataRow row in dataTable.Rows)
                            {
                                var dayNumber = Convert.ToInt32(row["День_недели"]);
                                var dayName = GetDayName(dayNumber);
                                row["День недели"] = dayName;
                            }
                            
                            // Удаляем исходную колонку с числом
                            dataTable.Columns.Remove("День_недели");
                            
                            scheduleDataGrid.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации расписания: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFilters()
        {
            // Загружаем классы
            classFilterCombo.Items.Clear();
            classFilterCombo.Items.Add("Все классы");
            
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = "SELECT [Название] FROM [Классы] ORDER BY [Название]";
                    using (var command = new SQLiteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            classFilterCombo.Items.Add(reader["Название"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки классов: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Загружаем дни недели
            dayFilterCombo.Items.Clear();
            dayFilterCombo.Items.Add("Все дни");
            dayFilterCombo.Items.AddRange(new string[] { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота" });

            classFilterCombo.SelectedIndex = 0;
            dayFilterCombo.SelectedIndex = 0;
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
    }
}
