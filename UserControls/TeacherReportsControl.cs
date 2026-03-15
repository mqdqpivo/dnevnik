using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Data.SQLite;

namespace dnevnik.UserControls
{
    public partial class TeacherReportsControl : UserControl
    {
        private DataGridView reportsDataGrid;
        private ComboBox classCombo;
        private ComboBox typeCombo;
        private Button createButton;
        private Button viewButton;
        private Button deleteButton;
        private Button refreshButton;
        private Label titleLabel;

        public TeacherReportsControl()
        {
            InitializeComponent();
            LoadComboBoxes();
            // Загружаем отчеты после загрузки комбобоксов
            this.Load += (s, e) => LoadReports();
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
                Text = "Отчеты по классам",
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

            var typeLabel = new Label
            {
                Text = "Тип отчета:",
                Location = new Point(250, 70),
                Size = new Size(80, 20),
                AutoSize = true
            };

            typeCombo = new ComboBox
            {
                Location = new Point(340, 68),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            typeCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

            // Кнопки
            createButton = new Button
            {
                Text = "Создать отчет",
                Location = new Point(510, 65),
                Size = new Size(120, 30),
                BackColor = Color.LightGreen,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            createButton.Click += CreateButton_Click;

            viewButton = new Button
            {
                Text = "Просмотр",
                Location = new Point(640, 65),
                Size = new Size(80, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            viewButton.Click += ViewButton_Click;

            deleteButton = new Button
            {
                Text = "Удалить",
                Location = new Point(510, 105),
                Size = new Size(80, 30),
                BackColor = Color.LightCoral,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            deleteButton.Click += DeleteButton_Click;

            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(600, 105),
                Size = new Size(80, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            refreshButton.Click += RefreshButton_Click;

            // DataGridView
            reportsDataGrid = new DataGridView
            {
                Location = new Point(20, 150),
                Size = new Size(740, 410),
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
            this.Controls.Add(typeLabel);
            this.Controls.Add(typeCombo);
            this.Controls.Add(createButton);
            this.Controls.Add(viewButton);
            this.Controls.Add(deleteButton);
            this.Controls.Add(refreshButton);
            this.Controls.Add(reportsDataGrid);

            this.ResumeLayout(false);
        }

        private void LoadComboBoxes()
        {
            LoadClasses();
            LoadReportTypes();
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

        private void LoadReportTypes()
        {
            typeCombo.Items.Clear();
            typeCombo.Items.Add(new ComboBoxItem { Text = "Все типы", Value = 0 });
            typeCombo.Items.Add(new ComboBoxItem { Text = "Отчет по успеваемости", Value = 1 });
            typeCombo.Items.Add(new ComboBoxItem { Text = "Отчет по посещаемости", Value = 2 });
            typeCombo.Items.Add(new ComboBoxItem { Text = "Отчет по классу", Value = 3 });
            typeCombo.Items.Add(new ComboBoxItem { Text = "Отчет по предмету", Value = 4 });
        }

        private void LoadReports()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            r.[Id],
                            r.[Название] as 'Название отчета',
                            r.[Тип] as 'Тип отчета',
                            r.[Дата_с] as 'Период с',
                            r.[Дата_по] as 'Период по',
                            CASE 
                                WHEN r.[Сгенерирован] = 1 THEN 'Сгенерирован'
                                ELSE 'В процессе'
                            END as 'Статус',
                            r.[Дата_создания] as 'Дата создания'
                        FROM [Отчеты] r
                        WHERE r.[CreatedById] = @teacherId
                        ORDER BY r.[Дата_создания] DESC";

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
                            reportsDataGrid.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчетов: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadReportsWithFilters()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            r.[Id],
                            r.[Название] as 'Название отчета',
                            r.[Тип] as 'Тип отчета',
                            r.[Дата_с] as 'Период с',
                            r.[Дата_по] as 'Период по',
                            CASE 
                                WHEN r.[Сгенерирован] = 1 THEN 'Сгенерирован'
                                ELSE 'В процессе'
                            END as 'Статус',
                            r.[Дата_создания] as 'Дата создания'
                        FROM [Отчеты] r
                        WHERE r.[CreatedById] = @teacherId";

                    var selectedType = (typeCombo.SelectedItem as ComboBoxItem)?.Value ?? 0;

                    if (selectedType > 0)
                    {
                        var reportType = GetReportTypeName(selectedType);
                        query += " AND r.[Тип] = @reportType";
                    }

                    query += " ORDER BY r.[Дата_создания] DESC";

                    using (var command = new System.Data.SQLite.SQLiteCommand(query, connection))
                    {
                        var teacherId = MainMenuForm.CurrentUser?.Id;
                        if (teacherId == null)
                        {
                            MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        command.Parameters.AddWithValue("@teacherId", teacherId.Value);
                        
                        if (selectedType > 0)
                        {
                            command.Parameters.AddWithValue("@reportType", GetReportTypeName(selectedType));
                        }

                        using (var adapter = new System.Data.SQLite.SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            reportsDataGrid.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчетов: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetReportTypeName(int typeValue)
        {
            return typeValue switch
            {
                1 => "Отчет по успеваемости",
                2 => "Отчет по посещаемости",
                3 => "Отчет по классу",
                4 => "Отчет по предмету",
                _ => ""
            };
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadReportsWithFilters();
        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            var reportForm = new Forms.Admin.ReportForm();
            if (reportForm.ShowDialog() == DialogResult.OK)
            {
                LoadReports();
            }
        }

        private void ViewButton_Click(object sender, EventArgs e)
        {
            if (reportsDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите отчет для просмотра.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var reportId = Convert.ToInt32(reportsDataGrid.SelectedRows[0].Cells["Id"].Value);
            var viewer = new dnevnik.Forms.Common.ReportViewerForm(reportId);
            viewer.ShowDialog();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (reportsDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите отчет для удаления.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить выбранный отчет?", "Подтверждение", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    var reportId = Convert.ToInt32(reportsDataGrid.SelectedRows[0].Cells["Id"].Value);
                    
                    using (var connection = DbHelper.GetConnection())
                    {
                        connection.Open();
                        var query = "DELETE FROM [Отчеты] WHERE [Id] = @id AND [CreatedById] = @teacherId";
                        using (var command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", reportId);
                            var teacherId = MainMenuForm.CurrentUser?.Id;
                            if (teacherId == null)
                            {
                                MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            command.Parameters.AddWithValue("@teacherId", teacherId.Value);
                            command.ExecuteNonQuery();
                        }
                    }

                    // Логируем действие
                    var currentUser = MainMenuForm.CurrentUser;
                    if (currentUser != null)
                    {
                        DbHelper.LogAction(currentUser.Id, "Удаление", $"Удален отчет ID: {reportId}", "Отчет", reportId);
                    }

                    MessageBox.Show("Отчет успешно удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadReports();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления отчета: {ex.Message}", "Ошибка", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            classCombo.SelectedIndex = 0;
            typeCombo.SelectedIndex = 0;
            LoadReports();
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
