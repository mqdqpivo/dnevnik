using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Data.SQLite;

namespace dnevnik.UserControls
{
    public partial class TeacherAttendanceControl : UserControl
    {
        private DataGridView attendanceDataGrid;
        private ComboBox classCombo;
        private DateTimePicker datePicker;
        private Button markPresentButton;
        private Button markAbsentButton;
        private Button refreshButton;
        private Button exportButton;
        private Label titleLabel;

        public TeacherAttendanceControl()
        {
            InitializeComponent();
            LoadComboBoxes();
            // Загружаем посещаемость после загрузки комбобоксов
            this.Load += (s, e) => LoadAttendance();
            
            // Отладочная информация
            var teacherIdText = MainMenuForm.CurrentUser != null ? MainMenuForm.CurrentUser.Id.ToString() : "<unknown>";
            Console.WriteLine($"TeacherAttendanceControl инициализирован для учителя {teacherIdText}");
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
                Text = "Учет посещаемости",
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

            var dateLabel = new Label
            {
                Text = "Дата:",
                Location = new Point(250, 70),
                Size = new Size(40, 20),
                AutoSize = true
            };

            datePicker = new DateTimePicker
            {
                Location = new Point(300, 68),
                Size = new Size(120, 25),
                Format = DateTimePickerFormat.Short
            };
            datePicker.ValueChanged += DatePicker_ValueChanged;

            // Кнопки
            markPresentButton = new Button
            {
                Text = "Отметить присутствие",
                Location = new Point(450, 65),
                Size = new Size(150, 30),
                BackColor = Color.LightGreen,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            markPresentButton.Click += MarkPresentButton_Click;

            markAbsentButton = new Button
            {
                Text = "Отметить отсутствие",
                Location = new Point(610, 65),
                Size = new Size(150, 30),
                BackColor = Color.LightCoral,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            markAbsentButton.Click += MarkAbsentButton_Click;

            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(450, 105),
                Size = new Size(80, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            refreshButton.Click += RefreshButton_Click;

            exportButton = new Button
            {
                Text = "Экспорт",
                Location = new Point(540, 105),
                Size = new Size(80, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            exportButton.Click += (s, e) => ExportGrid();

            // DataGridView
            attendanceDataGrid = new DataGridView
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
            this.Controls.Add(dateLabel);
            this.Controls.Add(datePicker);
            this.Controls.Add(markPresentButton);
            this.Controls.Add(markAbsentButton);
            this.Controls.Add(refreshButton);
            this.Controls.Add(exportButton);
            this.Controls.Add(attendanceDataGrid);

            this.ResumeLayout(false);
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
                    sfd.FileName = "attendance.xls";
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

        private void LoadComboBoxes()
        {
            LoadClasses();
            
            // Отладочная информация
            Console.WriteLine($"Загружено {classCombo.Items.Count} классов для посещаемости");
            
            // Устанавливаем значения по умолчанию
            if (classCombo.Items.Count > 0)
                classCombo.SelectedIndex = 0;
        }

        private void LoadClasses()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    
                    // Сначала попробуем найти классы через расписание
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
                            Console.WriteLine($"Загружено {classCount} классов через расписание для учителя {teacherId}");
                            
                            // Если классов не найдено в расписании, сообщений достаточно — список останется пустым
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки классов: {ex.Message}");
                MessageBox.Show($"Ошибка загрузки классов: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAttendance()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT DISTINCT
                            a.[Id],
                            s.[Фамилия] || ' ' || s.[Имя] || ' ' || COALESCE(s.[Отчество], '') as 'Ученик',
                            c.[Название] as 'Класс',
                            a.[Дата] as 'Дата',
                            CASE 
                                WHEN a.[Статус] = 1 THEN 'Присутствовал'
                                WHEN a.[Статус] = 2 THEN 'Отсутствовал'
                                WHEN a.[Статус] = 3 THEN 'Опоздал'
                                ELSE 'Не отмечен'
                            END as 'Статус',
                            a.[Причина] as 'Причина отсутствия',
                            a.[Дата] as 'SortDate',
                            s.[Фамилия] as 'SortSurname'
                        FROM [Посещаемость] a
                        INNER JOIN [Пользователи] s ON a.[StudentId] = s.[Id]
                        INNER JOIN [Классы] c ON s.[ClassId] = c.[Id]
                        WHERE a.[TeacherId] = @teacherId
                        ORDER BY SortDate DESC, SortSurname";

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
                            attendanceDataGrid.DataSource = dataTable;
                            
                            // Отладочная информация
                            Console.WriteLine($"Загружено {dataTable.Rows.Count} записей посещаемости для учителя {teacherId}");
                            
                            // Если данных нет, показываем сообщение
                            if (dataTable.Rows.Count == 0)
                            {
                                Console.WriteLine("Нет данных о посещаемости для данного учителя");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки посещаемости: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAttendanceWithFilters()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT DISTINCT
                            a.[Id],
                            s.[Фамилия] || ' ' || s.[Имя] || ' ' || COALESCE(s.[Отчество], '') as 'Ученик',
                            c.[Название] as 'Класс',
                            a.[Дата] as 'Дата',
                            CASE 
                                WHEN a.[Статус] = 1 THEN 'Присутствовал'
                                WHEN a.[Статус] = 2 THEN 'Отсутствовал'
                                WHEN a.[Статус] = 3 THEN 'Опоздал'
                                ELSE 'Не отмечен'
                            END as 'Статус',
                            a.[Причина] as 'Причина отсутствия',
                            a.[Дата] as 'SortDate',
                            s.[Фамилия] as 'SortSurname'
                        FROM [Посещаемость] a
                        INNER JOIN [Пользователи] s ON a.[StudentId] = s.[Id]
                        INNER JOIN [Классы] c ON s.[ClassId] = c.[Id]
                        WHERE a.[TeacherId] = @teacherId";

                    var selectedClass = (classCombo.SelectedItem as ComboBoxItem)?.Value ?? 0;
                    var selectedDate = datePicker.Value.Date;

                    if (selectedClass > 0)
                    {
                        query += " AND c.[Id] = @classId";
                    }

                    query += " AND date(a.[Дата]) = date(@selectedDate)";

                    query += " ORDER BY SortDate DESC, SortSurname";

                    using (var command = new System.Data.SQLite.SQLiteCommand(query, connection))
                    {
                        var teacherId = MainMenuForm.CurrentUser?.Id;
                        if (teacherId == null)
                        {
                            MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        command.Parameters.AddWithValue("@teacherId", teacherId.Value);
                        command.Parameters.AddWithValue("@selectedDate", selectedDate);
                        
                        if (selectedClass > 0)
                        {
                            command.Parameters.AddWithValue("@classId", selectedClass);
                        }

                        using (var adapter = new System.Data.SQLite.SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            attendanceDataGrid.DataSource = dataTable;
                            
                            // Отладочная информация
                            Console.WriteLine($"Загружено {dataTable.Rows.Count} записей посещаемости с фильтрами для учителя {teacherId}");
                            
                            // Если данных нет, показываем сообщение
                            if (dataTable.Rows.Count == 0)
                            {
                                Console.WriteLine("Нет данных о посещаемости с выбранными фильтрами");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки посещаемости: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAttendanceWithFilters();
        }

        private void DatePicker_ValueChanged(object sender, EventArgs e)
        {
            LoadAttendanceWithFilters();
        }

        private void MarkPresentButton_Click(object sender, EventArgs e)
        {
            if (classCombo.SelectedItem == null || (classCombo.SelectedItem as ComboBoxItem)?.Value == 0)
            {
                MessageBox.Show("Выберите класс для отметки посещаемости.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedClass = (ComboBoxItem)classCombo.SelectedItem;
            Console.WriteLine($"MarkPresentButton_Click: выбран класс {selectedClass.Text} с ID {selectedClass.Value}");
            Console.WriteLine($"MarkPresentButton_Click: дата {datePicker.Value:yyyy-MM-dd}");
            
            var attendanceForm = new Forms.Teacher.TeacherAttendanceForm(selectedClass.Value, datePicker.Value);
            if (attendanceForm.ShowDialog() == DialogResult.OK)
            {
                LoadAttendanceWithFilters();
            }
        }

        private void MarkAbsentButton_Click(object sender, EventArgs e)
        {
            if (classCombo.SelectedItem == null || (classCombo.SelectedItem as ComboBoxItem)?.Value == 0)
            {
                MessageBox.Show("Выберите класс для отметки посещаемости.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedClass = (ComboBoxItem)classCombo.SelectedItem;
            var attendanceForm = new Forms.Teacher.TeacherAttendanceForm(selectedClass.Value, datePicker.Value);
            if (attendanceForm.ShowDialog() == DialogResult.OK)
            {
                LoadAttendanceWithFilters();
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            classCombo.SelectedIndex = 0;
            datePicker.Value = DateTime.Today;
            LoadAttendance();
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
