using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using dnevnik.Models;

namespace dnevnik.UserControls
{
    public partial class ParentDiaryControl : UserControl
    {
        private DataGridView gradesDataGrid = null!;
        private ComboBox childCombo = null!;
        private ComboBox subjectFilterCombo = null!;
        private ComboBox gradeFilterCombo = null!;
        private Button refreshButton = null!;
        private Button exportButton = null!;
        private Label childLabel = null!;
        private Label subjectLabel = null!;
        private Label gradeLabel = null!;

        public ParentDiaryControl()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitializeGradeFilter();
            LoadChildren();
            LoadSubjects();
            LoadGrades();
        }

        private void CreateControls()
        {
            // Создаем DataGridView для оценок
            gradesDataGrid = new DataGridView
            {
                Location = new Point(20, 120),
                Size = new Size(800, 400),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };

            // Создаем ComboBox для выбора ребенка
            childCombo = new ComboBox
            {
                Location = new Point(20, 40),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            childCombo.SelectedIndexChanged += ChildCombo_SelectedIndexChanged;

            // Создаем ComboBox для фильтра по предмету
            subjectFilterCombo = new ComboBox
            {
                Location = new Point(240, 40),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            subjectFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

            // Создаем ComboBox для фильтра по оценке
            gradeFilterCombo = new ComboBox
            {
                Location = new Point(410, 40),
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            gradeFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

            // Создаем кнопку обновления
            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(20, 110),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            refreshButton.Click += RefreshButton_Click;
            this.Controls.Add(refreshButton);

            exportButton = new Button
            {
                Text = "Экспорт",
                Location = new Point(130, 110),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            exportButton.Click += (s, e) => ExportGrid();
            this.Controls.Add(exportButton);

            // Создаем метки
            childLabel = new Label
            {
                Text = "Ребенок:",
                Location = new Point(20, 20),
                Size = new Size(60, 15)
            };

            subjectLabel = new Label
            {
                Text = "Предмет:",
                Location = new Point(240, 20),
                Size = new Size(60, 15)
            };

            gradeLabel = new Label
            {
                Text = "Оценка:",
                Location = new Point(410, 20),
                Size = new Size(60, 15)
            };

            // Добавляем контролы на форму
            this.Controls.Add(gradesDataGrid);
            this.Controls.Add(childCombo);
            this.Controls.Add(subjectFilterCombo);
            this.Controls.Add(gradeFilterCombo);
            this.Controls.Add(childLabel);
            this.Controls.Add(subjectLabel);
            this.Controls.Add(gradeLabel);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Настройка UserControl
            this.Size = new Size(800, 600);
            this.BackColor = Color.White;

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Дневник ребенка",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                Location = new Point(20, 20),
                Size = new Size(300, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(titleLabel);

            // Выбор ребенка
            childLabel = new Label
            {
                Text = "Ребенок:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 70),
                Size = new Size(80, 25)
            };
            this.Controls.Add(childLabel);

            childCombo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(110, 68),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10)
            };
            childCombo.SelectedIndexChanged += ChildCombo_SelectedIndexChanged;
            this.Controls.Add(childCombo);

            // Фильтр по предмету
            subjectLabel = new Label
            {
                Text = "Предмет:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(330, 70),
                Size = new Size(80, 25)
            };
            this.Controls.Add(subjectLabel);

            subjectFilterCombo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(420, 68),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10)
            };
            subjectFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            this.Controls.Add(subjectFilterCombo);

            // Фильтр по оценке
            gradeLabel = new Label
            {
                Text = "Оценка:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(590, 70),
                Size = new Size(60, 25)
            };
            this.Controls.Add(gradeLabel);

            gradeFilterCombo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(660, 68),
                Size = new Size(80, 25),
                Font = new Font("Segoe UI", 10)
            };
            gradeFilterCombo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            this.Controls.Add(gradeFilterCombo);

            // Кнопка обновления
            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(20, 110),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            refreshButton.Click += RefreshButton_Click;
            this.Controls.Add(refreshButton);

            exportButton = new Button
            {
                Text = "Экспорт",
                Location = new Point(130, 110),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            exportButton.Click += (s, e) => ExportGrid();
            this.Controls.Add(exportButton);

            // DataGridView для оценок
            gradesDataGrid = new DataGridView
            {
                Location = new Point(20, 150),
                Size = new Size(740, 400),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                Font = new Font("Segoe UI", 9)
            };

            // Настройка стиля заголовков
            gradesDataGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            gradesDataGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gradesDataGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gradesDataGrid.EnableHeadersVisualStyles = false;

            // Настройка стиля строк
            gradesDataGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            gradesDataGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            gradesDataGrid.DefaultCellStyle.SelectionForeColor = Color.White;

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
                    sfd.FileName = "child_grades.xls";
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

        private void LoadChildren()
        {
            try
            {
                var currentUser = MainMenuForm.CurrentUser;
                if (currentUser == null) 
                {
                    Console.WriteLine("LoadChildren: currentUser is null");
                    return;
                }

                Console.WriteLine($"LoadChildren: Loading children for parent ID {currentUser.Id}");

                var query = @"
                    SELECT c.Id, c.Имя + ' ' + c.Фамилия + ' (' + cl.Название + ')' as DisplayName
                    FROM [Пользователи] c
                    INNER JOIN [Родители_Дети] pc ON c.Id = pc.ChildId
                    INNER JOIN [Классы] cl ON c.ClassId = cl.Id
                    WHERE pc.ParentId = @parentId AND c.Активен = 1
                    ORDER BY c.Фамилия, c.Имя
                ";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@parentId", currentUser.Id);
                        using (var reader = command.ExecuteReader())
                        {
                            childCombo.Items.Clear();
                            int count = 0;
                            while (reader.Read())
                            {
                                var item = new ComboBoxItem
                                {
                                    Text = reader.GetString("DisplayName"),
                                    Value = reader.GetInt32("Id")
                                };
                                childCombo.Items.Add(item);
                                count++;
                                Console.WriteLine($"LoadChildren: Added child {item.Text} with ID {item.Value}");
                            }
                            Console.WriteLine($"LoadChildren: Total children loaded: {count}");
                        }
                    }
                }

                if (childCombo.Items.Count > 0)
                {
                    childCombo.SelectedIndex = 0;
                    Console.WriteLine($"LoadChildren: Selected first child: {childCombo.SelectedItem}");
                }
                else
                {
                    Console.WriteLine("LoadChildren: No children found for this parent");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LoadChildren error: {ex.Message}");
                MessageBox.Show($"Ошибка загрузки детей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSubjects()
        {
            try
            {
                subjectFilterCombo.Items.Clear();
                subjectFilterCombo.Items.Add(new ComboBoxItem { Text = "Все предметы", Value = 0 });

                var query = "SELECT Id, Название FROM [Предметы] WHERE Активен = 1 ORDER BY Название";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var item = new ComboBoxItem
                                {
                                    Text = reader.GetString("Название"),
                                    Value = reader.GetInt32("Id")
                                };
                                subjectFilterCombo.Items.Add(item);
                            }
                        }
                    }
                }

                subjectFilterCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки предметов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGrades()
        {
            try
            {
                if (childCombo?.SelectedItem == null || gradesDataGrid == null) return;

                var selectedChild = (ComboBoxItem)childCombo.SelectedItem;
                var childId = selectedChild.Value;

                var query = @"
                    SELECT 
                        g.[Id],
                        s.[Название] as 'Предмет',
                        g.[Оценка],
                        g.[Тип_оценки] as 'Тип',
                        g.[Дата_оценки] as 'Дата',
                        g.[Комментарий],
                        t.[Имя] + ' ' + t.[Фамилия] as 'Преподаватель'
                    FROM [Оценки] g
                    INNER JOIN [Предметы] s ON g.[SubjectId] = s.[Id]
                    INNER JOIN [Пользователи] t ON g.[TeacherId] = t.[Id]
                    WHERE g.[StudentId] = @childId AND g.[Активна] = 1
                ";

                // Применяем фильтры
                if (subjectFilterCombo?.SelectedItem is ComboBoxItem selectedSubjectFilter && selectedSubjectFilter.Value > 0)
                {
                    query += " AND g.[SubjectId] = @subjectId";
                }

                if (gradeFilterCombo?.SelectedItem is ComboBoxItem selectedGradeFilter && selectedGradeFilter.Value > 0)
                {
                    query += " AND g.[Оценка] = @grade";
                }

                query += " ORDER BY g.[Дата_оценки] DESC";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@childId", childId);
                        
                        if (subjectFilterCombo?.SelectedItem is ComboBoxItem subjectFilterItem && subjectFilterItem.Value > 0)
                        {
                            command.Parameters.AddWithValue("@subjectId", subjectFilterItem.Value);
                        }
                        
                        if (gradeFilterCombo?.SelectedItem is ComboBoxItem gradeFilterItem && gradeFilterItem.Value > 0)
                        {
                            command.Parameters.AddWithValue("@grade", gradeFilterItem.Value);
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            gradesDataGrid.DataSource = dataTable;
                        }
                    }
                }

                // Настройка отображения оценок
                if (gradesDataGrid != null && gradesDataGrid.Columns != null)
                {
                    if (gradesDataGrid.Columns.Contains("Оценка"))
                    {
                        gradesDataGrid.Columns["Оценка"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        gradesDataGrid.Columns["Оценка"].Width = 60;
                    }

                    if (gradesDataGrid.Columns.Contains("Дата"))
                    {
                        gradesDataGrid.Columns["Дата"].DefaultCellStyle.Format = "dd.MM.yyyy";
                        gradesDataGrid.Columns["Дата"].Width = 100;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки оценок: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChildCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrades();
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrades();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadChildren();
            LoadGrades();
        }

        // Инициализация фильтра оценок
        private void InitializeGradeFilter()
        {
            gradeFilterCombo.Items.Clear();
            gradeFilterCombo.Items.Add(new ComboBoxItem { Text = "Все оценки", Value = 0 });
            gradeFilterCombo.Items.Add(new ComboBoxItem { Text = "5", Value = 5 });
            gradeFilterCombo.Items.Add(new ComboBoxItem { Text = "4", Value = 4 });
            gradeFilterCombo.Items.Add(new ComboBoxItem { Text = "3", Value = 3 });
            gradeFilterCombo.Items.Add(new ComboBoxItem { Text = "2", Value = 2 });
            gradeFilterCombo.SelectedIndex = 0;
        }

    }

}
