using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace dnevnik.UserControls
{
    public partial class NotificationsControl : UserControl
    {
        private DataGridView grid = null!;
        private Button markReadButton = null!;
        private Button refreshButton = null!;

        public NotificationsControl()
        {
            InitializeComponent();
            LoadNotifications();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Size = new Size(800, 600);
            this.BackColor = Color.White;

            var title = new Label
            {
                Text = "Мои уведомления",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(20, 20),
                Size = new Size(300, 30)
            };

            markReadButton = new Button
            {
                Text = "Отметить прочитанными",
                Location = new Point(20, 60),
                Size = new Size(180, 30),
                BackColor = Color.LightGreen,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            markReadButton.Click += MarkReadButton_Click;

            refreshButton = new Button
            {
                Text = "Обновить",
                Location = new Point(210, 60),
                Size = new Size(100, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            refreshButton.Click += (s, e) => LoadNotifications();

            grid = new DataGridView
            {
                Location = new Point(20, 100),
                Size = new Size(740, 460),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D
            };

            this.Controls.Add(title);
            this.Controls.Add(markReadButton);
            this.Controls.Add(refreshButton);
            this.Controls.Add(grid);

            this.ResumeLayout(false);
        }

        private void LoadNotifications()
        {
            try
            {
                var current = MainMenuForm.CurrentUser;
                if (current == null)
                {
                    MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"
                        SELECT 
                            n.[Id],
                            n.[Заголовок] as 'Заголовок',
                            n.[Сообщение] as 'Сообщение',
                            n.[Тип] as 'Тип',
                            n.[Дата_создания] as 'Создано',
                            CASE WHEN n.[Прочитано] = 1 THEN 'Да' ELSE 'Нет' END as 'Прочитано'
                        FROM [Уведомления] n
                        WHERE n.[UserId] = @userId
                        ORDER BY n.[Дата_создания] DESC";

                    using (var cmd = new SQLiteCommand(query, connection))
                    using (var adapter = new SQLiteDataAdapter(cmd))
                    {
                        cmd.Parameters.AddWithValue("@userId", current.Id);
                        var table = new DataTable();
                        adapter.Fill(table);
                        grid.DataSource = table;
                        if (grid.Columns.Contains("Id")) grid.Columns["Id"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки уведомлений: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MarkReadButton_Click(object? sender, EventArgs e)
        {
            try
            {
                var current = MainMenuForm.CurrentUser;
                if (current == null)
                {
                    MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = @"UPDATE [Уведомления] SET [Прочитано] = 1, [Дата_прочтения] = CURRENT_TIMESTAMP WHERE [UserId] = @userId AND [Прочитано] = 0";
                    using (var cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@userId", current.Id);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadNotifications();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления уведомлений: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}



