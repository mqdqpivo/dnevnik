using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using dnevnik.Models;

namespace dnevnik.Forms.Parent
{
    public partial class ParentAttendanceForm : Form
    {

        public ParentAttendanceForm()
        {
            InitializeComponent();
        }

        private void ParentAttendanceForm_Load(object sender, EventArgs e)
        {
            InitializeStatusFilter();
            LoadChildren();
            LoadAttendance();
        }

        private void LoadChildren()
        {
            try
            {
                var currentUser = MainMenuForm.CurrentUser;
                if (currentUser == null) return;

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

        private void LoadAttendance()
        {
            try
            {
                if (childCombo?.SelectedItem == null || attendanceDataGrid == null) return;

                var selectedChild = (ComboBoxItem)childCombo.SelectedItem;
                var childId = selectedChild.Value;

                var query = @"
                    SELECT 
                        a.[Id],
                        strftime('%d.%m.%Y', a.[Дата]) as 'Дата',
                        s.[Название] as 'Предмет',
                        CASE 
                            WHEN a.[Статус] = 1 THEN 'Присутствовал'
                            WHEN a.[Статус] = 2 THEN 'Отсутствовал'
                            WHEN a.[Статус] = 3 THEN 'Опоздал'
                            ELSE 'Неизвестно'
                        END as 'Статус',
                        a.[Причина],
                        t.[Имя] || ' ' || t.[Фамилия] as 'Преподаватель'
                    FROM [Посещаемость] a
                    INNER JOIN [Предметы] s ON a.[SubjectId] = s.[Id]
                    INNER JOIN [Пользователи] t ON a.[TeacherId] = t.[Id]
                    WHERE a.[StudentId] = @childId 
                        AND a.[Активна] = 1
                        AND date(a.[Дата]) >= date(@fromDate)
                        AND date(a.[Дата]) <= date(@toDate)
                ";

                // Применяем фильтр по статусу
                if (statusFilterCombo?.SelectedItem is ComboBoxItem selectedStatusFilter && selectedStatusFilter.Value > 0)
                {
                    query += " AND a.[Статус] = @status";
                }

                query += " ORDER BY a.[Дата] DESC";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@childId", childId);
                        command.Parameters.AddWithValue("@fromDate", fromDatePicker?.Value.Date ?? DateTime.Now.AddDays(-30));
                        command.Parameters.AddWithValue("@toDate", toDatePicker?.Value.Date ?? DateTime.Now);
                        
                        if (statusFilterCombo?.SelectedItem is ComboBoxItem statusFilterItem && statusFilterItem.Value > 0)
                        {
                            command.Parameters.AddWithValue("@status", statusFilterItem.Value);
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            attendanceDataGrid.DataSource = dataTable;
                        }
                    }
                }

                // Настройка отображения
                if (attendanceDataGrid != null && attendanceDataGrid.Columns != null)
                {
                    if (attendanceDataGrid.Columns.Contains("Дата"))
                    {
                        attendanceDataGrid.Columns["Дата"].Width = 100;
                    }

                    if (attendanceDataGrid.Columns.Contains("Статус"))
                    {
                        attendanceDataGrid.Columns["Статус"].Width = 120;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки посещаемости: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeStatusFilter()
        {
            statusFilterCombo.Items.Clear();
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Все статусы", Value = 0 });
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Присутствовал", Value = 1 });
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Отсутствовал", Value = 2 });
            statusFilterCombo.Items.Add(new ComboBoxItem { Text = "Опоздал", Value = 3 });
            statusFilterCombo.SelectedIndex = 0;
        }

        private void ChildCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAttendance();
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAttendance();
        }

        private void DatePicker_ValueChanged(object sender, EventArgs e)
        {
            LoadAttendance();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadChildren();
            LoadAttendance();
        }
    }
}
