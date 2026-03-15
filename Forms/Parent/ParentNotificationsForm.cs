using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using dnevnik.Models;

namespace dnevnik.Forms.Parent
{
    public partial class ParentNotificationsForm : Form
    {

        public ParentNotificationsForm()
        {
            InitializeComponent();
        }

        private void ParentNotificationsForm_Load(object sender, EventArgs e)
        {
            InitializeFilters();
            LoadChildren();
            LoadNotifications();
        }

        private void LoadChildren()
        {
            try
            {
                var currentUser = MainMenuForm.CurrentUser;
                if (currentUser == null) return;

                var query = @"
                    SELECT c.Id, c.Имя || ' ' || c.Фамилия || ' (' || cl.Название || ')' as DisplayName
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
                            while (reader.Read())
                            {
                                var item = new ComboBoxItem
                                {
                                    Text = reader.GetString("DisplayName"),
                                    Value = reader.GetInt32("Id")
                                };
                                childCombo.Items.Add(item);
                            }
                        }
                    }
                }

                if (childCombo.Items.Count > 0)
                {
                    childCombo.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки детей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNotifications()
        {
            try
            {
                if (childCombo?.SelectedItem == null || notificationsDataGrid == null) return;

                var selectedChild = (ComboBoxItem)childCombo.SelectedItem;
                var childId = selectedChild.Value;

                var query = @"
                    SELECT 
                        n.[Id],
                        n.[Заголовок] as 'Заголовок',
                        n.[Сообщение] as 'Содержание',
                        CASE 
                            WHEN n.[Тип] = 1 THEN 'Оценка'
                            WHEN n.[Тип] = 2 THEN 'Посещаемость'
                            WHEN n.[Тип] = 3 THEN 'Общее'
                            ELSE 'Неизвестно'
                        END as 'Тип',
                        n.[Дата_создания] as 'Дата',
                        CASE 
                            WHEN n.[Прочитано] = 1 THEN 'Прочитано'
                            ELSE 'Непрочитано'
                        END as 'Статус',
                        n.[Прочитано]
                    FROM [Уведомления] n
                    WHERE n.[UserId] = @childId
                ";

                // Применяем фильтры
                if (typeFilterCombo?.SelectedItem is ComboBoxItem selectedTypeFilter && selectedTypeFilter.Value > 0)
                {
                    query += " AND n.[Тип] = @type";
                }

                if (statusFilterCombo?.SelectedItem is ComboBoxItem selectedStatusFilter && selectedStatusFilter.Value >= 0)
                {
                    query += " AND n.[Прочитано] = @status";
                }

                query += " ORDER BY n.[Дата_создания] DESC";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@childId", childId);
                        
                        if (typeFilterCombo?.SelectedItem is ComboBoxItem typeFilterItem && typeFilterItem.Value > 0)
                        {
                            command.Parameters.AddWithValue("@type", typeFilterItem.Value);
                        }
                        
                        if (statusFilterCombo?.SelectedItem is ComboBoxItem statusFilterItem && statusFilterItem.Value >= 0)
                        {
                            command.Parameters.AddWithValue("@status", statusFilterItem.Value);
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            notificationsDataGrid.DataSource = dataTable;
                        }
                    }
                }

                // Настройка отображения
                if (notificationsDataGrid != null && notificationsDataGrid.Columns != null)
                {
                    if (notificationsDataGrid.Columns.Contains("Дата"))
                    {
                        notificationsDataGrid.Columns["Дата"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                        notificationsDataGrid.Columns["Дата"].Width = 120;
                    }

                    if (notificationsDataGrid.Columns.Contains("Статус"))
                    {
                        notificationsDataGrid.Columns["Статус"].Width = 100;
                    }

                    if (notificationsDataGrid.Columns.Contains("Тип"))
                    {
                        notificationsDataGrid.Columns["Тип"].Width = 100;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки уведомлений: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeFilters()
        {
            typeFilterCombo.Items.Clear();
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Все типы", Value = 0 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Оценка", Value = 1 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Посещаемость", Value = 2 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Общее", Value = 3 });
            typeFilterCombo.SelectedIndex = 0;

            statusFilterCombo.Items.Clear();
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Все статусы", Value = -1 });
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Непрочитано", Value = 0 });
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Прочитано", Value = 1 });
            statusFilterCombo.SelectedIndex = 0;
        }

        private void ChildCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void MarkAsReadButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (notificationsDataGrid?.SelectedRows == null || notificationsDataGrid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите уведомление для отметки как прочитанное.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var selectedRow = notificationsDataGrid.SelectedRows[0];
                var notificationId = Convert.ToInt32(selectedRow.Cells["Id"].Value);

                var query = "UPDATE [Уведомления] SET [Прочитано] = 1 WHERE [Id] = @id";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", notificationId);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Уведомление отмечено как прочитанное.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNotifications();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при отметке уведомления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
