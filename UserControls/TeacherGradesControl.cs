using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Data.SQLite;

namespace dnevnik.UserControls
{
    public partial class TeacherGradesControl : UserControl
    {
        private DataGridView gradesDataGrid;
        private ComboBox classCombo;
        private ComboBox subjectCombo;
        private Button addButton;
        private Button editButton;
        private Button deleteButton;
        private Button refreshButton;
        private Button exportButton;
        private Button importButton;
        private Label titleLabel;

        public TeacherGradesControl()
        {
            InitializeComponent();
            LoadComboBoxes();
            // Загружаем оценки после загрузки комбобоксов
            this.Load += (s, e) => LoadGrades();
            
            // Отладочная информация
            var teacherIdText = MainMenuForm.CurrentUser != null ? MainMenuForm.CurrentUser.Id.ToString() : "<unknown>";
            Console.WriteLine($"TeacherGradesControl инициализирован для учителя {teacherIdText}");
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
                Text = "Управление оценками",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(20, 20),
                Size = new Size(250, 30),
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

            var subjectLabel = new Label
            {
                Text = "Предмет:",
                Location = new Point(250, 70),
                Size = new Size(60, 20),
                AutoSize = true
            };

            subjectCombo = new ComboBox
            {
                Location = new Point(320, 68),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            subjectCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

            // Кнопки
            addButton = new Button
            {
                Text = "Добавить оценку",
                Location = new Point(480, 65),
                Size = new Size(120, 30),
                BackColor = Color.LightGreen,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            addButton.Click += AddButton_Click;

            editButton = new Button
            {
                Text = "Редактировать",
                Location = new Point(610, 65),
                Size = new Size(100, 30),
                BackColor = Color.Orange,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            editButton.Click += EditButton_Click;

            deleteButton = new Button
            {
                Text = "Удалить",
                Location = new Point(500, 105),
                Size = new Size(100, 30),
                BackColor = Color.LightCoral,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            deleteButton.Click += DeleteButton_Click;

            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(610, 105),
                Size = new Size(80, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            refreshButton.Click += RefreshButton_Click;

            exportButton = new Button
            {
                Text = "Экспорт",
                Location = new Point(700, 105),
                Size = new Size(80, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            exportButton.Click += (s, e) => ExportGrid();

            importButton = new Button
            {
                Text = "Импорт",
                Location = new Point(720, 65),
                Size = new Size(70, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            importButton.Click += ImportButton_Click;

            // DataGridView
            gradesDataGrid = new DataGridView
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
            this.Controls.Add(subjectLabel);
            this.Controls.Add(subjectCombo);
            this.Controls.Add(addButton);
            this.Controls.Add(editButton);
            this.Controls.Add(deleteButton);
            this.Controls.Add(refreshButton);
            this.Controls.Add(exportButton);
            this.Controls.Add(importButton);
            this.Controls.Add(gradesDataGrid);

            this.ResumeLayout(false);
        }

        private void ExportGrid()
        {
            try
            {
                var dataSource = gradesDataGrid.DataSource as DataTable;
                if (dataSource == null || dataSource.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel XML (*.xls)|*.xls|CSV Files (*.csv)|*.csv";
                    sfd.FileName = "grades.xls";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        if (sfd.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                        {
                            dnevnik.Utils.CsvUtils.ExportDataTableToCsv(dataSource, sfd.FileName);
                        }
                        else
                        {
                            dnevnik.Utils.ExcelUtils.ExportDataTableToExcelXml(dataSource, sfd.FileName, "Grades");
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

        private void LoadComboBoxes()
        {
            LoadClasses();
            LoadSubjects();
            
            // Отладочная информация
            Console.WriteLine($"Загружено {classCombo.Items.Count} классов и {subjectCombo.Items.Count} предметов");
            
            // Устанавливаем значения по умолчанию
            if (classCombo.Items.Count > 0)
                classCombo.SelectedIndex = 0;
            if (subjectCombo.Items.Count > 0)
                subjectCombo.SelectedIndex = 0;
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
                            
                            int classCount = 0;
                            foreach (DataRow row in dataTable.Rows)
                            {
                                classCombo.Items.Add(new ComboBoxItem
                                {
                                    Text = row["Название"].ToString(),
                                    Value = Convert.ToInt32(row["Id"])
                                });
                                classCount++;
                            }
                            
                            // Отладочная информация
                            Console.WriteLine($"Загружено {classCount} классов для учителя {teacherId}");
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

        private void LoadSubjects()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT DISTINCT s.[Id], s.[Название]
                        FROM [Предметы] s
                        INNER JOIN [Расписание] r ON s.[Id] = r.[SubjectId]
                        WHERE r.[TeacherId] = @teacherId
                        ORDER BY s.[Название]";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        var teacherId = MainMenuForm.CurrentUser?.Id;
                        if (teacherId == null)
                        {
                            MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        command.Parameters.AddWithValue("@teacherId", teacherId.Value);
                        using (var reader = command.ExecuteReader())
                        {
                            subjectCombo.Items.Clear();
                            subjectCombo.Items.Add(new ComboBoxItem { Text = "Все предметы", Value = 0 });
                            
                            int subjectCount = 0;
                            while (reader.Read())
                            {
                                subjectCombo.Items.Add(new ComboBoxItem
                                {
                                    Text = reader["Название"].ToString(),
                                    Value = reader.GetInt32("Id")
                                });
                                subjectCount++;
                            }
                            
                            // Отладочная информация
                            Console.WriteLine($"Загружено {subjectCount} предметов для учителя {teacherId}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки предметов: {ex.Message}", "Ошибка", 
MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGrades()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            g.[Id],
                        s.[Фамилия] || ' ' || s.[Имя] || ' ' || COALESCE(s.[Отчество], '') as 'Ученик',
                            c.[Название] as 'Класс',
                            sub.[Название] as 'Предмет',
                            g.[Оценка],
                            g.[Дата_оценки] as 'Дата',
                            g.[Тип_оценки] as 'Тип',
                            g.[Комментарий]
                        FROM [Оценки] g
                        INNER JOIN [Пользователи] s ON g.[StudentId] = s.[Id]
                        INNER JOIN [Классы] c ON s.[ClassId] = c.[Id]
                        INNER JOIN [Предметы] sub ON g.[SubjectId] = sub.[Id]
                        WHERE g.[TeacherId] = @teacherId
                        ORDER BY g.[Дата_оценки] DESC";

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
                            gradesDataGrid.DataSource = dataTable;
                            
                            // Отладочная информация
                            Console.WriteLine($"Загружено {dataTable.Rows.Count} оценок для учителя {teacherId}");
                            
                            // Если данных нет, показываем сообщение
                            if (dataTable.Rows.Count == 0)
                            {
                                Console.WriteLine("Нет данных об оценках для данного учителя");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки оценок: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGradesWithFilters()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            g.[Id],
                        s.[Фамилия] || ' ' || s.[Имя] || ' ' || COALESCE(s.[Отчество], '') as 'Ученик',
                            c.[Название] as 'Класс',
                            sub.[Название] as 'Предмет',
                            g.[Оценка],
                            g.[Дата_оценки] as 'Дата',
                            g.[Тип_оценки] as 'Тип',
                            g.[Комментарий]
                        FROM [Оценки] g
                        INNER JOIN [Пользователи] s ON g.[StudentId] = s.[Id]
                        INNER JOIN [Классы] c ON s.[ClassId] = c.[Id]
                        INNER JOIN [Предметы] sub ON g.[SubjectId] = sub.[Id]
                        WHERE g.[TeacherId] = @teacherId";

                    var selectedClass = (classCombo.SelectedItem as ComboBoxItem)?.Value ?? 0;
                    var selectedSubject = (subjectCombo.SelectedItem as ComboBoxItem)?.Value ?? 0;

                    if (selectedClass > 0)
                    {
                        query += " AND c.[Id] = @classId";
                    }

                    if (selectedSubject > 0)
                    {
                        query += " AND sub.[Id] = @subjectId";
                    }

                    query += " ORDER BY g.[Дата_оценки] DESC";

                    using (var command = new SQLiteCommand(query, connection))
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
                        
                        if (selectedSubject > 0)
                        {
                            command.Parameters.AddWithValue("@subjectId", selectedSubject);
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            gradesDataGrid.DataSource = dataTable;
                            
                            // Отладочная информация
                            Console.WriteLine($"Загружено {dataTable.Rows.Count} оценок с фильтрами для учителя {teacherId}");
                            
                            // Если данных нет, показываем сообщение
                            if (dataTable.Rows.Count == 0)
                            {
                                Console.WriteLine("Нет данных об оценках с выбранными фильтрами");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки оценок: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGradesWithFilters();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            var gradeForm = new Forms.Teacher.TeacherGradeForm();
            if (gradeForm.ShowDialog() == DialogResult.OK)
            {
                LoadGrades();
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (gradesDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите оценку для редактирования.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var gradeId = Convert.ToInt32(gradesDataGrid.SelectedRows[0].Cells["Id"].Value);
            var gradeForm = new Forms.Teacher.TeacherGradeForm(gradeId);
            if (gradeForm.ShowDialog() == DialogResult.OK)
            {
                LoadGrades();
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (gradesDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите оценку для удаления.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить выбранную оценку?", "Подтверждение", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    var gradeId = Convert.ToInt32(gradesDataGrid.SelectedRows[0].Cells["Id"].Value);
                    
                    using (var connection = DbHelper.GetConnection())
                    {
                        connection.Open();
                        var query = "DELETE FROM [Оценки] WHERE [Id] = @id AND [TeacherId] = @teacherId";
                        using (var command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", gradeId);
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
                        DbHelper.LogAction(currentUser.Id, "Удаление", $"Удалена оценка ID: {gradeId}", "Оценка", gradeId);
                    }

                    MessageBox.Show("Оценка успешно удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadGrades();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления оценки: {ex.Message}", "Ошибка", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            classCombo.SelectedIndex = 0;
            subjectCombo.SelectedIndex = 0;
            LoadGrades();
        }

        private void ImportButton_Click(object? sender, EventArgs e)
        {
            try
            {
                using (var ofd = new OpenFileDialog())
                {
                    ofd.Filter = "CSV Files (*.csv)|*.csv";
                    if (ofd.ShowDialog() != DialogResult.OK) return;

                    var dt = dnevnik.Utils.CsvUtils.ImportCsvToDataTable(ofd.FileName);
                    string[] required = { "StudentId", "SubjectId", "ClassId", "Оценка" };
                    foreach (var col in required)
                    {
                        if (!dt.Columns.Contains(col))
                        {
                            MessageBox.Show($"Отсутствует колонка '{col}'.", "Импорт", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    var teacherId = MainMenuForm.CurrentUser?.Id;
                    if (teacherId == null)
                    {
                        MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using (var connection = DbHelper.GetConnection())
                    {
                        connection.Open();
                        foreach (DataRow row in dt.Rows)
                        {
                            if (!int.TryParse(Convert.ToString(row["StudentId"]) ?? "", out var studentId)) continue;
                            if (!int.TryParse(Convert.ToString(row["SubjectId"]) ?? "", out var subjectId)) continue;
                            if (!int.TryParse(Convert.ToString(row["ClassId"]) ?? "", out var classId)) continue;
                            if (!int.TryParse(Convert.ToString(row["Оценка"]) ?? "", out var grade)) continue;
                            var type = dt.Columns.Contains("Тип") ? Convert.ToString(row["Тип"]) : (dt.Columns.Contains("Тип_оценки") ? Convert.ToString(row["Тип_оценки"]) : "");
                            var comment = dt.Columns.Contains("Комментарий") ? Convert.ToString(row["Комментарий"]) : "";
                            DateTime date = DateTime.Now.Date;
                            if (dt.Columns.Contains("Дата") && DateTime.TryParse(Convert.ToString(row["Дата"]) ?? "", out var d1)) date = d1.Date;
                            else if (dt.Columns.Contains("Дата_оценки") && DateTime.TryParse(Convert.ToString(row["Дата_оценки"]) ?? "", out var d2)) date = d2.Date;

                            // Проверяем, что предмет прикреплён к учителю
                            bool subjectAllowed = false;
                            using (var cmd = new System.Data.SQLite.SQLiteCommand("SELECT COUNT(*) FROM [Предметы_Преподаватели] WHERE [TeacherId] = @t AND [SubjectId] = @s", connection))
                            {
                                cmd.Parameters.AddWithValue("@t", teacherId.Value);
                                cmd.Parameters.AddWithValue("@s", subjectId);
                                subjectAllowed = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                            }
                            if (!subjectAllowed) continue;

                            var insert = @"
                                				INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Тип_оценки], [Дата_оценки], [Комментарий], [Дата_создания])
                                				VALUES (@studentId, @subjectId, @teacherId, @classId, @grade, @type, @date, @comment, CURRENT_TIMESTAMP)";
                            using (var cmd = new System.Data.SQLite.SQLiteCommand(insert, connection))
                            {
                                cmd.Parameters.AddWithValue("@studentId", studentId);
                                cmd.Parameters.AddWithValue("@subjectId", subjectId);
                                cmd.Parameters.AddWithValue("@teacherId", teacherId.Value);
                                cmd.Parameters.AddWithValue("@classId", classId);
                                cmd.Parameters.AddWithValue("@grade", grade);
                                cmd.Parameters.AddWithValue("@type", (object?)type ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@date", date);
                                cmd.Parameters.AddWithValue("@comment", (object?)comment ?? DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // Логирование
                    var cu = MainMenuForm.CurrentUser;
                    if (cu != null)
                    {
                        DbHelper.LogAction(cu.Id, "Импорт", "Импорт оценок из CSV", "Оценка");
                    }

                    MessageBox.Show("Импорт оценок завершён.", "Импорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadGradesWithFilters();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка импорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
