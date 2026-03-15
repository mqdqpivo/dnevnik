using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace dnevnik.Forms.Common
{
    public partial class ReportViewerForm : Form
    {
        private int reportId;
        private DataGridView dataGrid = null!;
        private Label infoLabel = null!;
        private Button exportButton = null!;

        public ReportViewerForm(int reportId)
        {
            this.reportId = reportId;
            InitializeComponent();
            LoadReport();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Просмотр отчёта";
            this.Size = new Size(900, 600);
            this.BackColor = Color.White;

            infoLabel = new Label
            {
                Text = "",
                Location = new Point(20, 20),
                Size = new Size(720, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };

            exportButton = new Button
            {
                Text = "Экспорт",
                Location = new Point(760, 20),
                Size = new Size(100, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            exportButton.Click += ExportButton_Click;

            dataGrid = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(840, 460),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D
            };

            this.Controls.Add(infoLabel);
            this.Controls.Add(exportButton);
            this.Controls.Add(dataGrid);

            this.ResumeLayout(false);
        }

        private void ExportButton_Click(object? sender, EventArgs e)
        {
            try
            {
                var table = dataGrid.DataSource as DataTable;
                if (table == null || table.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel XML (*.xls)|*.xls|CSV Files (*.csv)|*.csv";
                    sfd.FileName = $"report_{reportId}.xls";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        if (sfd.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                        {
                            dnevnik.Utils.CsvUtils.ExportDataTableToCsv(table, sfd.FileName);
                        }
                        else
                        {
                            dnevnik.Utils.ExcelUtils.ExportDataTableToExcelXml(table, sfd.FileName, "Report");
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

        private void LoadReport()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();

                    // Получаем метаданные отчёта
                    string metaQuery = @"
                        SELECT r.[Название], r.[Тип], r.[ClassId], r.[Дата_с], r.[Дата_по]
                        FROM [Отчеты] r
                        WHERE r.[Id] = @id";

                    string reportName = "";
                    string reportType = "";
                    int? classId = null;
                    DateTime? dateFrom = null;
                    DateTime? dateTo = null;

                    using (var cmd = new SQLiteCommand(metaQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", reportId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                reportName = reader["Название"].ToString() ?? "";
                                reportType = reader["Тип"].ToString() ?? "";
                                classId = reader["ClassId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["ClassId"]);
                                dateFrom = reader["Дата_с"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["Дата_с"]);
                                dateTo = reader["Дата_по"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["Дата_по"]);
                            }
                            else
                            {
                                MessageBox.Show("Отчёт не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                this.Close();
                                return;
                            }
                        }
                    }

                    infoLabel.Text = $"{reportName} | Тип: {reportType} | Период: {FormatDate(dateFrom)} - {FormatDate(dateTo)}";

                    // Строим данные по типу
                    DataTable table = new DataTable();

                    if (reportType.IndexOf("успеваем", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        string q = @"
                            SELECT 
                                s.[Фамилия] + ' ' + s.[Имя] as 'Ученик',
                                subj.[Название] as 'Предмет',
                                AVG(CAST(g.[Оценка] as float)) as 'Средний балл',
                                COUNT(*) as 'Кол-во оценок'
                            FROM [Оценки] g
                            INNER JOIN [Пользователи] s ON s.[Id] = g.[StudentId]
                            INNER JOIN [Предметы] subj ON subj.[Id] = g.[SubjectId]";

                        var where = " WHERE 1=1";
                        if (classId.HasValue) where += " AND g.[ClassId] = @classId";
                        if (dateFrom.HasValue) where += " AND g.[Дата_оценки] >= @dateFrom";
                        if (dateTo.HasValue) where += " AND g.[Дата_оценки] <= @dateTo";

                        q += where + " GROUP BY s.[Фамилия], s.[Имя], subj.[Название] ORDER BY s.[Фамилия], subj.[Название]";

                        using (var cmd = new SQLiteCommand(q, connection))
                        {
                            if (classId.HasValue) cmd.Parameters.AddWithValue("@classId", classId.Value);
                            if (dateFrom.HasValue) cmd.Parameters.AddWithValue("@dateFrom", dateFrom.Value.Date);
                            if (dateTo.HasValue) cmd.Parameters.AddWithValue("@dateTo", dateTo.Value.Date);
                            using (var adapter = new SQLiteDataAdapter(cmd))
                            {
                                adapter.Fill(table);
                            }
                        }
                    }
                    else if (reportType.IndexOf("посещаем", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        string q = @"
                            SELECT 
                                s.[Фамилия] + ' ' + s.[Имя] as 'Ученик',
                                subj.[Название] as 'Предмет',
                                SUM(CASE WHEN a.[Статус] = 1 THEN 1 ELSE 0 END) as 'Дней присутствия',
                                SUM(CASE WHEN a.[Статус] = 2 THEN 1 ELSE 0 END) as 'Дней отсутствия',
                                SUM(CASE WHEN a.[Статус] = 3 THEN 1 ELSE 0 END) as 'Опозданий'
                            FROM [Посещаемость] a
                            INNER JOIN [Пользователи] s ON s.[Id] = a.[StudentId]
                            INNER JOIN [Предметы] subj ON subj.[Id] = a.[SubjectId]";

                        var where = " WHERE 1=1";
                        if (classId.HasValue) where += " AND a.[ClassId] = @classId";
                        if (dateFrom.HasValue) where += " AND a.[Дата] >= @dateFrom";
                        if (dateTo.HasValue) where += " AND a.[Дата] <= @dateTo";

                        q += where + " GROUP BY s.[Фамилия], s.[Имя], subj.[Название] ORDER BY s.[Фамилия], subj.[Название]";

                        using (var cmd = new SQLiteCommand(q, connection))
                        {
                            if (classId.HasValue) cmd.Parameters.AddWithValue("@classId", classId.Value);
                            if (dateFrom.HasValue) cmd.Parameters.AddWithValue("@dateFrom", dateFrom.Value.Date);
                            if (dateTo.HasValue) cmd.Parameters.AddWithValue("@dateTo", dateTo.Value.Date);
                            using (var adapter = new SQLiteDataAdapter(cmd))
                            {
                                adapter.Fill(table);
                            }
                        }
                    }
                    else // Общий/Сводный
                    {
                        string q = @"
                            SELECT 
                                c.[Название] as 'Класс',
                                COUNT(DISTINCT g.[Id]) as 'Всего оценок',
                                AVG(CAST(g.[Оценка] as float)) as 'Средний балл',
                                (SELECT COUNT(*) FROM [Посещаемость] a WHERE (@classId IS NULL OR a.[ClassId] = @classId) 
                                    AND (@dateFrom IS NULL OR a.[Дата] >= @dateFrom) 
                                    AND (@dateTo IS NULL OR a.[Дата] <= @dateTo)) as 'Записей посещаемости'
                            FROM [Классы] c
                            LEFT JOIN [Оценки] g ON g.[ClassId] = c.[Id]";

                        var where = " WHERE 1=1";
                        if (classId.HasValue) where += " AND c.[Id] = @classId";
                        if (dateFrom.HasValue) where += " AND g.[Дата_оценки] >= @dateFrom";
                        if (dateTo.HasValue) where += " AND g.[Дата_оценки] <= @dateTo";

                        q += where + " GROUP BY c.[Название] ORDER BY c.[Название]";

                        using (var cmd = new SQLiteCommand(q, connection))
                        {
                            cmd.Parameters.AddWithValue("@classId", (object?)classId ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@dateFrom", (object?)dateFrom ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@dateTo", (object?)dateTo ?? DBNull.Value);
                            using (var adapter = new SQLiteDataAdapter(cmd))
                            {
                                adapter.Fill(table);
                            }
                        }
                    }

                    dataGrid.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчёта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string FormatDate(DateTime? dt) => dt.HasValue ? dt.Value.ToString("dd.MM.yyyy") : "-";
    }
}


