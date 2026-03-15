using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace dnevnik.UserControls
{
    public partial class ClassesControl : UserControl
    {
        private DataGridView classesDataGrid = null!;
        private Button addButton = null!;
        private Button editButton = null!;
        private Button deleteButton = null!;
        private Button refreshButton = null!;
        private TextBox searchTextBox = null!;
        private ComboBox gradeFilterCombo = null!;

        public ClassesControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Управление классами",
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
                Text = "Добавить класс",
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

            // Панель поиска и фильтров
            var searchPanel = new Panel
            {
                Location = new Point(20, 120),
                Size = new Size(800, 50)
            };

            var searchLabel = new Label
            {
                Text = "Поиск:",
                Location = new Point(0, 15),
                Size = new Size(50, 20)
            };

            searchTextBox = new TextBox
            {
                Location = new Point(60, 12),
                Size = new Size(200, 25),
                PlaceholderText = "Введите название класса..."
            };

            var gradeFilterLabel = new Label
            {
                Text = "Класс:",
                Location = new Point(280, 15),
                Size = new Size(50, 20)
            };

            gradeFilterCombo = new ComboBox
            {
                Location = new Point(340, 12),
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            searchPanel.Controls.AddRange(new Control[] { searchLabel, searchTextBox, gradeFilterLabel, gradeFilterCombo });

            // DataGridView для классов
            classesDataGrid = new DataGridView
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
                searchPanel,
                classesDataGrid
            });

            // Обработчики событий
            addButton.Click += AddButton_Click;
            editButton.Click += EditButton_Click;
            deleteButton.Click += DeleteButton_Click;
            refreshButton.Click += RefreshButton_Click;
            searchTextBox.TextChanged += SearchTextBox_TextChanged;
            gradeFilterCombo.SelectedIndexChanged += GradeFilterCombo_SelectedIndexChanged;
            classesDataGrid.SelectionChanged += ClassesDataGrid_SelectionChanged;

            this.Size = new Size(850, 600);
            this.ResumeLayout(false);

            // Загружаем данные
            LoadGradeFilters();
            // Загружаем классы после загрузки фильтров
            this.Load += (s, e) => LoadClasses();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            var classForm = new Forms.Admin.ClassForm();
            if (classForm.ShowDialog() == DialogResult.OK)
            {
                LoadClasses(); // Обновляем список после добавления
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (classesDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите класс для редактирования.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = classesDataGrid.SelectedRows[0];
            var classId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            
            var classForm = new Forms.Admin.ClassForm(classId);
            if (classForm.ShowDialog() == DialogResult.OK)
            {
                LoadClasses(); // Обновляем список после редактирования
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (classesDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите класс для удаления.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = classesDataGrid.SelectedRows[0];
            var classId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            var className = selectedRow.Cells["Название класса"].Value.ToString();

            var result = MessageBox.Show($"Вы уверены, что хотите удалить класс '{className}'?\n\nЭто действие нельзя отменить!", 
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var connection = DbHelper.GetConnection())
                    {
                        connection.Open();
                        var query = "DELETE FROM [Классы] WHERE [Id] = @classId";
                        using (var command = new System.Data.SQLite.SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@classId", classId);
                            command.ExecuteNonQuery();
                        }
                    }

                    // Логируем действие
                    var currentUser = MainMenuForm.CurrentUser;
                    if (currentUser != null)
                    {
                        DbHelper.LogAction(currentUser.Id, "Удаление", $"Удален класс: {className}", "Класс", classId);
                    }

                    MessageBox.Show("Класс успешно удален!", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadClasses(); // Обновляем список после удаления
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления класса: {ex.Message}", "Ошибка", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadClasses();
        }

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            LoadClassesWithFilters();
        }

        private void GradeFilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadClassesWithFilters();
        }

        private void ClassesDataGrid_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = classesDataGrid.SelectedRows.Count > 0;
            editButton.Enabled = hasSelection;
            deleteButton.Enabled = hasSelection;
        }

        private void LoadClasses()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            [Id],
                            [Название] as 'Название класса',
                            [Описание] as 'Описание',
                            [Дата_создания] as 'Дата создания'
                        FROM [Классы]
                        ORDER BY [Название]";

                    using (var adapter = new SQLiteDataAdapter(query, connection))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        classesDataGrid.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки классов: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadClassesWithFilters()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            [Id],
                            [Название] as 'Название класса',
                            [Описание] as 'Описание',
                            [Дата_создания] as 'Дата создания'
                        FROM [Классы]
                        WHERE 1=1";

                    var parameters = new List<System.Data.SQLite.SQLiteParameter>();

                    if (!string.IsNullOrWhiteSpace(searchTextBox.Text))
                    {
                        query += " AND [Название] LIKE @search";
                        parameters.Add(new System.Data.SQLite.SQLiteParameter("@search", $"%{searchTextBox.Text}%"));
                    }

                    if (gradeFilterCombo.SelectedItem != null && gradeFilterCombo.SelectedItem.ToString() != "Все классы")
                    {
                        query += " AND [Название] LIKE @grade";
                        parameters.Add(new System.Data.SQLite.SQLiteParameter("@grade", $"{gradeFilterCombo.SelectedItem}%"));
                    }

                    query += " ORDER BY [Название]";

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
                            classesDataGrid.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации классов: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGradeFilters()
        {
            gradeFilterCombo.Items.Clear();
            gradeFilterCombo.Items.Add("Все классы");
            
            for (int i = 1; i <= 11; i++)
            {
                gradeFilterCombo.Items.Add($"{i}А");
                gradeFilterCombo.Items.Add($"{i}Б");
            }
            
            gradeFilterCombo.SelectedIndex = 0;
        }
    }
}
