using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace dnevnik.UserControls
{
    public partial class ReportsControl : UserControl
    {
        private DataGridView reportsDataGrid = null!;
        private Button generateButton = null!;
        private Button viewButton = null!;
        private Button deleteButton = null!;
        private Button refreshButton = null!;
        private ComboBox reportTypeCombo = null!;
        private ComboBox classFilterCombo = null!;

        public ReportsControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Управление отчетами",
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

            generateButton = new Button
            {
                Text = "Создать отчет",
                Location = new Point(0, 10),
                Size = new Size(150, 35),
                BackColor = Color.LightGreen,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };

            viewButton = new Button
            {
                Text = "Просмотреть",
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

            buttonPanel.Controls.AddRange(new Control[] { generateButton, viewButton, deleteButton, refreshButton });

            // Панель фильтров
            var filterPanel = new Panel
            {
                Location = new Point(20, 120),
                Size = new Size(800, 50)
            };

            var reportTypeLabel = new Label
            {
                Text = "Тип отчета:",
                Location = new Point(0, 15),
                Size = new Size(80, 20)
            };

            reportTypeCombo = new ComboBox
            {
                Location = new Point(90, 12),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var classFilterLabel = new Label
            {
                Text = "Класс:",
                Location = new Point(260, 15),
                Size = new Size(50, 20)
            };

            classFilterCombo = new ComboBox
            {
                Location = new Point(320, 12),
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            filterPanel.Controls.AddRange(new Control[] { reportTypeLabel, reportTypeCombo, classFilterLabel, classFilterCombo });

            // DataGridView для отчетов
            reportsDataGrid = new DataGridView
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
                reportsDataGrid
            });

            // Обработчики событий
            generateButton.Click += GenerateButton_Click;
            viewButton.Click += ViewButton_Click;
            deleteButton.Click += DeleteButton_Click;
            refreshButton.Click += RefreshButton_Click;
            reportTypeCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            classFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            reportsDataGrid.SelectionChanged += ReportsDataGrid_SelectionChanged;

            this.Size = new Size(850, 600);
            this.ResumeLayout(false);

            // Загружаем данные
            LoadReports();
            LoadFilters();
        }

        private void GenerateButton_Click(object sender, EventArgs e)
        {
            var reportForm = new Forms.Admin.ReportForm();
            if (reportForm.ShowDialog() == DialogResult.OK)
            {
                LoadReports(); // Обновляем список после создания
            }
        }

        private void ViewButton_Click(object sender, EventArgs e)
        {
            if (reportsDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите отчет для просмотра.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = reportsDataGrid.SelectedRows[0];
            var reportId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            var reportName = selectedRow.Cells["Название отчета"].Value.ToString();
            var reportType = selectedRow.Cells["Тип отчета"].Value.ToString();
            var status = selectedRow.Cells["Статус"].Value.ToString();

            var viewer = new dnevnik.Forms.Common.ReportViewerForm(reportId);
            viewer.ShowDialog();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (reportsDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите отчет для удаления.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = reportsDataGrid.SelectedRows[0];
            var reportId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            var reportName = selectedRow.Cells["Название отчета"].Value.ToString();

            var result = MessageBox.Show($"Вы уверены, что хотите удалить отчет '{reportName}'?\n\nЭто действие нельзя отменить!", 
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var connection = DbHelper.GetConnection())
                    {
                        connection.Open();
                        var query = "DELETE FROM [Отчеты] WHERE [Id] = @reportId";
                        using (var command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@reportId", reportId);
                            command.ExecuteNonQuery();
                        }
                    }

                    // Логируем действие
                    var currentUser = MainMenuForm.CurrentUser;
                    if (currentUser != null)
                    {
                        DbHelper.LogAction(currentUser.Id, "Удаление", $"Удален отчет: {reportName}", "Отчет", reportId);
                    }

                    MessageBox.Show("Отчет успешно удален!", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadReports(); // Обновляем список после удаления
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
            LoadReports();
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadReportsWithFilters();
        }

        private void ReportsDataGrid_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = reportsDataGrid.SelectedRows.Count > 0;
            viewButton.Enabled = hasSelection;
            deleteButton.Enabled = hasSelection;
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
                            c.[Название] as 'Класс',
                            r.[Дата_с] as 'Период начала',
                            r.[Дата_по] as 'Период окончания',
                            r.[Дата_создания] as 'Дата создания',
                            CASE WHEN r.[Сгенерирован] = 1 THEN 'Сгенерирован' ELSE 'В процессе' END as 'Статус'
                        FROM [Отчеты] r
                        LEFT JOIN [Классы] c ON r.[ClassId] = c.[Id]
                        ORDER BY r.[Дата_создания] DESC";

                    using (var adapter = new SQLiteDataAdapter(query, connection))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        reportsDataGrid.DataSource = dataTable;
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
                            c.[Название] as 'Класс',
                            r.[Дата_с] as 'Период начала',
                            r.[Дата_по] as 'Период окончания',
                            r.[Дата_создания] as 'Дата создания',
                            CASE WHEN r.[Сгенерирован] = 1 THEN 'Сгенерирован' ELSE 'В процессе' END as 'Статус'
                        FROM [Отчеты] r
                        LEFT JOIN [Классы] c ON r.[ClassId] = c.[Id]
                        WHERE 1=1";

                    var parameters = new List<SQLiteParameter>();

                    if (reportTypeCombo.SelectedItem != null && reportTypeCombo.SelectedItem.ToString() != "Все типы")
                    {
                        query += " AND r.[Тип] = @type";
                        parameters.Add(new SQLiteParameter("@type", reportTypeCombo.SelectedItem.ToString()));
                    }

                    if (classFilterCombo.SelectedItem != null && classFilterCombo.SelectedItem.ToString() != "Все классы")
                    {
                        query += " AND c.[Название] = @class";
                        parameters.Add(new SQLiteParameter("@class", classFilterCombo.SelectedItem.ToString()));
                    }

                    query += " ORDER BY r.[Дата_создания] DESC";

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
                            reportsDataGrid.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации отчетов: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFilters()
        {
            // Загружаем типы отчетов
            reportTypeCombo.Items.Clear();
            reportTypeCombo.Items.Add("Все типы");
            reportTypeCombo.Items.AddRange(new string[] { "Успеваемость", "Посещаемость", "Общий" });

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

            reportTypeCombo.SelectedIndex = 0;
            classFilterCombo.SelectedIndex = 0;
        }
    }
}
