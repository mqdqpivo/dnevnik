using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Data.SQLite;

namespace dnevnik.UserControls
{
    public partial class BackupsControl : UserControl
    {
        private DataGridView backupsDataGrid = null!;
        private Button createButton = null!;
        private Button restoreButton = null!;
        private Button deleteButton = null!;
        private Button refreshButton = null!;
        private ComboBox typeFilterCombo = null!;

        public BackupsControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Управление резервными копиями",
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

            createButton = new Button
            {
                Text = "Создать копию",
                Location = new Point(0, 10),
                Size = new Size(150, 35),
                BackColor = Color.LightGreen,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };

            restoreButton = new Button
            {
                Text = "Восстановить",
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

            buttonPanel.Controls.AddRange(new Control[] { createButton, restoreButton, deleteButton, refreshButton });

            // Панель фильтров
            var filterPanel = new Panel
            {
                Location = new Point(20, 120),
                Size = new Size(800, 50)
            };

            var typeFilterLabel = new Label
            {
                Text = "Тип копии:",
                Location = new Point(0, 15),
                Size = new Size(80, 20)
            };

            typeFilterCombo = new ComboBox
            {
                Location = new Point(90, 12),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            filterPanel.Controls.AddRange(new Control[] { typeFilterLabel, typeFilterCombo });

            // DataGridView для резервных копий
            backupsDataGrid = new DataGridView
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
                backupsDataGrid
            });

            // Обработчики событий
            createButton.Click += CreateButton_Click;
            restoreButton.Click += RestoreButton_Click;
            deleteButton.Click += DeleteButton_Click;
            refreshButton.Click += RefreshButton_Click;
            typeFilterCombo.SelectedIndexChanged += TypeFilterCombo_SelectedIndexChanged;
            backupsDataGrid.SelectionChanged += BackupsDataGrid_SelectionChanged;

            this.Size = new Size(850, 600);
            this.ResumeLayout(false);

            // Загружаем данные
            LoadBackups();
            LoadTypeFilters();
        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            var backupForm = new Forms.Admin.BackupForm();
            if (backupForm.ShowDialog() == DialogResult.OK)
            {
                LoadBackups(); // Обновляем список после создания
            }
        }

        private void RestoreButton_Click(object sender, EventArgs e)
        {
            if (backupsDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите резервную копию для восстановления.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = backupsDataGrid.SelectedRows[0];
            var backupId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            var fileName = selectedRow.Cells["Имя файла"].Value.ToString();
            var backupType = selectedRow.Cells["Тип копии"].Value.ToString();

            var result = MessageBox.Show($"Вы уверены, что хотите восстановить резервную копию '{fileName}'?\n\n" +
                                       $"Тип: {backupType}\n\n" +
                                       "ВНИМАНИЕ: Это действие перезапишет текущие данные!", 
                                       "Подтверждение восстановления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // Логируем действие
                var currentUser = MainMenuForm.CurrentUser;
                if (currentUser != null)
                {
                    DbHelper.LogAction(currentUser.Id, "Восстановление", $"Восстановлена резервная копия: {fileName}", "Резервная копия", backupId);
                }

                try
                {
                    using (var connection = DbHelper.GetConnection())
                    {
                        connection.Open();
                        // Обновляем флаги
                        using (var cmd1 = new SQLiteCommand("UPDATE [Резервные_копии] SET [Активна] = 0", connection))
                        {
                            cmd1.ExecuteNonQuery();
                        }
                        using (var cmd2 = new SQLiteCommand("UPDATE [Резервные_копии] SET [Активна] = 1, [Дата_обновления] = CURRENT_TIMESTAMP WHERE [Id] = @id", connection))
                        {
                            cmd2.Parameters.AddWithValue("@id", backupId);
                            cmd2.ExecuteNonQuery();
                        }

                        // Реальный импорт из ZIP (логический):
                        var zipPath = selectedRow.Cells["Имя файла"].Value?.ToString();
                        string? pathCell = null;
                        if (backupsDataGrid.Columns.Contains("Путь_к_файлу"))
                        {
                            pathCell = selectedRow.Cells["Путь_к_файлу"].Value?.ToString();
                        }
                        // В гриде нет пути; загрузим путь из БД
                        string realZipPath = pathCell ?? GetBackupPathById(connection, backupId);

                        var tempDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"dnevnik_restore_{Guid.NewGuid():N}");
                        System.IO.Directory.CreateDirectory(tempDir);
                        System.IO.Compression.ZipFile.ExtractToDirectory(realZipPath, tempDir);

                        // Отключаем FK (SQLite)
                        ExecNonQuery(connection, "PRAGMA foreign_keys = OFF;");
                        // Чистим данные
                        var tablesOrder = new[] { "Журнал_действий","Резервные_копии","Отчеты","Родители_Дети","Уведомления","Посещаемость","Оценки","Расписание","Предметы_Преподаватели","Пользователи","Предметы","Классы","Роли" };
                        foreach (var t in tablesOrder)
                        {
                            ExecNonQuery(connection, $"DELETE FROM [{t}]");
                        }

                        // Загружаем CSV по порядку (в SQLite можно вставлять явные Id)
                        var insertOrder = new[] { "Роли","Классы","Предметы","Пользователи","Предметы_Преподаватели","Расписание","Оценки","Посещаемость","Уведомления","Родители_Дети","Журнал_действий","Отчеты" };
                        foreach (var t in insertOrder)
                        {
                            var csv = System.IO.Path.Combine(tempDir, $"{t}.csv");
                            if (!System.IO.File.Exists(csv)) continue;
                            var dt = dnevnik.Utils.CsvUtils.ImportCsvToDataTable(csv);
                            BulkInsertWithIdentity(connection, t, dt);
                        }

                        // Включаем FK (SQLite)
                        ExecNonQuery(connection, "PRAGMA foreign_keys = ON;");

                        System.IO.Directory.Delete(tempDir, true);
                    }
                    MessageBox.Show("Восстановление завершено.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBackups();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка восстановления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (backupsDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите резервную копию для удаления.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = backupsDataGrid.SelectedRows[0];
            var backupId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            var fileName = selectedRow.Cells["Имя файла"].Value.ToString();

            var result = MessageBox.Show($"Вы уверены, что хотите удалить резервную копию '{fileName}'?\n\nЭто действие нельзя отменить!", 
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var connection = DbHelper.GetConnection())
                    {
                        connection.Open();
                        var query = "DELETE FROM [Резервные_копии] WHERE [Id] = @backupId";
                        using (var command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@backupId", backupId);
                            command.ExecuteNonQuery();
                        }
                    }

                    // Логируем действие
                    var currentUser = MainMenuForm.CurrentUser;
                    if (currentUser != null)
                    {
                        DbHelper.LogAction(currentUser.Id, "Удаление", $"Удалена резервная копия: {fileName}", "Резервная копия", backupId);
                    }

                    MessageBox.Show("Резервная копия успешно удалена!", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBackups(); // Обновляем список после удаления
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления резервной копии: {ex.Message}", "Ошибка", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadBackups();
        }

        private void TypeFilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBackupsWithFilters();
        }

        private void BackupsDataGrid_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = backupsDataGrid.SelectedRows.Count > 0;
            restoreButton.Enabled = hasSelection;
            deleteButton.Enabled = hasSelection;
        }

        private static string GetBackupPathById(SQLiteConnection connection, int id)
        {
            using (var cmd = new SQLiteCommand("SELECT [Путь_к_файлу] FROM [Резервные_копии] WHERE [Id] = @id", connection))
            {
                cmd.Parameters.AddWithValue("@id", id);
                var obj = cmd.ExecuteScalar();
                return obj?.ToString() ?? "";
            }
        }

        private static void ExecNonQuery(SQLiteConnection connection, string sql)
        {
            using (var cmd = new SQLiteCommand(sql, connection))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private static void BulkInsertWithIdentity(SQLiteConnection connection, string tableName, DataTable dt)
        {
            if (dt.Rows.Count == 0) return;
            bool hasId = dt.Columns.Contains("Id");

            foreach (DataRow row in dt.Rows)
            {
                var cols = string.Join(",", dt.Columns.Cast<DataColumn>().Select(c => $"[{c.ColumnName}]"));
                var vals = string.Join(",", dt.Columns.Cast<DataColumn>().Select((c, i) => $"@p{i}"));
                var insert = $"INSERT INTO [{tableName}] ({cols}) VALUES ({vals})";
                using (var cmd = new SQLiteCommand(insert, connection))
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        var val = row[i];
                        if (val == null || (val is string s && s.Length == 0)) val = DBNull.Value;
                        cmd.Parameters.AddWithValue($"@p{i}", val ?? DBNull.Value);
                    }
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void LoadBackups()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            [Id],
                            [Имя_файла] as 'Имя файла',
                            [Путь_к_файлу],
                            [Тип_копии] as 'Тип копии',
                            [Размер_файла_байт] as 'Размер файла',
                            [Дата_создания] as 'Дата создания',
                            CASE WHEN [Активна] = 1 THEN 'Активна' ELSE 'Неактивна' END as 'Статус'
                        FROM [Резервные_копии]
                        ORDER BY [Дата_создания] DESC";

                    using (var adapter = new SQLiteDataAdapter(query, connection))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        backupsDataGrid.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки резервных копий: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBackupsWithFilters()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            [Id],
                            [Имя_файла] as 'Имя файла',
                            [Путь_к_файлу],
                            [Тип_копии] as 'Тип копии',
                            [Размер_файла_байт] as 'Размер файла',
                            [Дата_создания] as 'Дата создания',
                            CASE WHEN [Активна] = 1 THEN 'Активна' ELSE 'Неактивна' END as 'Статус'
                        FROM [Резервные_копии]
                        WHERE 1=1";

                    var parameters = new List<SQLiteParameter>();

                    if (typeFilterCombo.SelectedItem != null && typeFilterCombo.SelectedItem.ToString() != "Все типы")
                    {
                        query += " AND [Тип_копии] = @type";
                        parameters.Add(new SQLiteParameter("@type", typeFilterCombo.SelectedItem.ToString()));
                    }

                    query += " ORDER BY [Дата_создания] DESC";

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
                            backupsDataGrid.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации резервных копий: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTypeFilters()
        {
            typeFilterCombo.Items.Clear();
            typeFilterCombo.Items.Add("Все типы");
            typeFilterCombo.Items.AddRange(new string[] { "Полная копия", "Инкрементальная копия", "Дифференциальная копия", "Архивная копия" });
            typeFilterCombo.SelectedIndex = 0;
        }
    }
}
