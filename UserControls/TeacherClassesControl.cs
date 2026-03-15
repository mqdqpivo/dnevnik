using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Data.SQLite;

namespace dnevnik.UserControls
{
    public partial class TeacherClassesControl : UserControl
    {
        private DataGridView classesDataGrid;
        private TextBox searchTextBox;
        private Button refreshButton;
        private Label titleLabel;

        public TeacherClassesControl()
        {
            InitializeComponent();
            LoadTeacherClasses();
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
                Text = "Мои классы",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(20, 20),
                Size = new Size(200, 30),
                AutoSize = true
            };

            // Поиск
            var searchLabel = new Label
            {
                Text = "Поиск:",
                Location = new Point(20, 70),
                Size = new Size(50, 20),
                AutoSize = true
            };

            searchTextBox = new TextBox
            {
                Location = new Point(80, 68),
                Size = new Size(200, 25),
                PlaceholderText = "Введите название класса..."
            };
            searchTextBox.TextChanged += SearchTextBox_TextChanged;

            // Кнопка обновления
            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(300, 65),
                Size = new Size(80, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            refreshButton.Click += RefreshButton_Click;

            // DataGridView
            classesDataGrid = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(740, 450),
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
            this.Controls.Add(searchLabel);
            this.Controls.Add(searchTextBox);
            this.Controls.Add(refreshButton);
            this.Controls.Add(classesDataGrid);

            this.ResumeLayout(false);
        }

        private void LoadTeacherClasses()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT DISTINCT 
                            c.[Id],
                            c.[Название] as 'Название класса',
                            c.[Учебный_год] as 'Учебный год',
                            COUNT(DISTINCT s.[Id]) as 'Количество учеников',
                            c.[Активен] as 'Активен'
                        FROM [Классы] c
                        INNER JOIN [Расписание] r ON c.[Id] = r.[ClassId]
                        LEFT JOIN [Пользователи] s ON s.[ClassId] = c.[Id] AND s.[RoleId] = 3
                        WHERE r.[TeacherId] = @teacherId AND c.[Активен] = 1
                        GROUP BY c.[Id], c.[Название], c.[Учебный_год], c.[Активен]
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
                            classesDataGrid.DataSource = dataTable;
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

        private void LoadTeacherClassesWithFilters()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT DISTINCT 
                            c.[Id],
                            c.[Название] as 'Название класса',
                            c.[Учебный_год] as 'Учебный год',
                            COUNT(DISTINCT s.[Id]) as 'Количество учеников',
                            c.[Активен] as 'Активен'
                        FROM [Классы] c
                        INNER JOIN [Расписание] r ON c.[Id] = r.[ClassId]
                        LEFT JOIN [Пользователи] s ON s.[ClassId] = c.[Id] AND s.[RoleId] = 3
                        WHERE r.[TeacherId] = @teacherId AND c.[Активен] = 1";

                    if (!string.IsNullOrWhiteSpace(searchTextBox.Text))
                    {
                        query += " AND c.[Название] LIKE @search";
                    }

                    query += @"
                        GROUP BY c.[Id], c.[Название], c.[Учебный_год], c.[Активен]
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
                        
                        if (!string.IsNullOrWhiteSpace(searchTextBox.Text))
                        {
                            command.Parameters.AddWithValue("@search", $"%{searchTextBox.Text.Trim()}%");
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            classesDataGrid.DataSource = dataTable;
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

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            LoadTeacherClassesWithFilters();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            searchTextBox.Clear();
            LoadTeacherClasses();
        }
    }
}
