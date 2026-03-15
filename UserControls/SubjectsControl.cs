using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace dnevnik.UserControls
{
    public partial class SubjectsControl : UserControl
    {
        private DataGridView subjectsDataGrid = null!;
        private Button addButton = null!;
        private Button editButton = null!;
        private Button deleteButton = null!;
        private Button refreshButton = null!;
        private TextBox searchTextBox = null!;

        public SubjectsControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Управление предметами",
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
                Text = "Добавить предмет",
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

            // Панель поиска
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
                PlaceholderText = "Введите название предмета..."
            };

            searchPanel.Controls.AddRange(new Control[] { searchLabel, searchTextBox });

            // DataGridView для предметов
            subjectsDataGrid = new DataGridView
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
                subjectsDataGrid
            });

            // Обработчики событий
            addButton.Click += AddButton_Click;
            editButton.Click += EditButton_Click;
            deleteButton.Click += DeleteButton_Click;
            refreshButton.Click += RefreshButton_Click;
            searchTextBox.TextChanged += SearchTextBox_TextChanged;
            subjectsDataGrid.SelectionChanged += SubjectsDataGrid_SelectionChanged;

            this.Size = new Size(850, 600);
            this.ResumeLayout(false);

            // Загружаем данные
            LoadSubjects();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            var subjectForm = new Forms.Admin.SubjectForm();
            if (subjectForm.ShowDialog() == DialogResult.OK)
            {
                LoadSubjects(); // Обновляем список после добавления
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (subjectsDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите предмет для редактирования.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = subjectsDataGrid.SelectedRows[0];
            var subjectId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            
            var subjectForm = new Forms.Admin.SubjectForm(subjectId);
            if (subjectForm.ShowDialog() == DialogResult.OK)
            {
                LoadSubjects(); // Обновляем список после редактирования
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (subjectsDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите предмет для удаления.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = subjectsDataGrid.SelectedRows[0];
            var subjectId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            var subjectName = selectedRow.Cells["Название предмета"].Value.ToString();

            var result = MessageBox.Show($"Вы уверены, что хотите удалить предмет '{subjectName}'?\n\nЭто действие нельзя отменить!", 
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var connection = DbHelper.GetConnection())
                    {
                        connection.Open();
                        var query = "DELETE FROM [Предметы] WHERE [Id] = @subjectId";
                        using (var command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@subjectId", subjectId);
                            command.ExecuteNonQuery();
                        }
                    }

                    // Логируем действие
                    var currentUser = MainMenuForm.CurrentUser;
                    if (currentUser != null)
                    {
                        DbHelper.LogAction(currentUser.Id, "Удаление", $"Удален предмет: {subjectName}", "Предмет", subjectId);
                    }

                    MessageBox.Show("Предмет успешно удален!", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSubjects(); // Обновляем список после удаления
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления предмета: {ex.Message}", "Ошибка", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadSubjects();
        }

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            LoadSubjectsWithFilters();
        }

        private void SubjectsDataGrid_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = subjectsDataGrid.SelectedRows.Count > 0;
            editButton.Enabled = hasSelection;
            deleteButton.Enabled = hasSelection;
        }

        private void LoadSubjects()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            [Id],
                            [Название] as 'Название предмета',
                            [Описание] as 'Описание',
                            [Дата_создания] as 'Дата создания'
                        FROM [Предметы]
                        ORDER BY [Название]";

                    using (var adapter = new SQLiteDataAdapter(query, connection))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        subjectsDataGrid.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки предметов: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSubjectsWithFilters()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            [Id],
                            [Название] as 'Название предмета',
                            [Описание] as 'Описание',
                            [Дата_создания] as 'Дата создания'
                        FROM [Предметы]
                        WHERE 1=1";

                    var parameters = new List<SQLiteParameter>();

                    if (!string.IsNullOrWhiteSpace(searchTextBox.Text))
                    {
                        query += " AND [Название] LIKE @search";
                        parameters.Add(new SQLiteParameter("@search", $"%{searchTextBox.Text}%"));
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
                            subjectsDataGrid.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации предметов: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
