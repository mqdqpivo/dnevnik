using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using dnevnik.Models;

namespace dnevnik.Forms.Parent
{
    public partial class ParentScheduleForm : Form
    {

        public ParentScheduleForm()
        {
            InitializeComponent();
        }

        private void ParentScheduleForm_Load(object sender, EventArgs e)
        {
            InitializeDayFilter();
            LoadChildren();
            LoadSchedule();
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

        private void LoadSchedule()
        {
            try
            {
                if (childCombo?.SelectedItem == null || scheduleDataGrid == null) return;

                var selectedChild = (ComboBoxItem)childCombo.SelectedItem;
                var childId = selectedChild.Value;

                // Получаем класс ребенка
                int classId;
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand("SELECT ClassId FROM [Пользователи] WHERE Id = @childId", connection))
                    {
                        command.Parameters.AddWithValue("@childId", childId);
                        classId = Convert.ToInt32(command.ExecuteScalar());
                    }
                }

                var query = @"
                    SELECT 
                        s.[Id],
                        CASE s.[День_недели]
                            WHEN 1 THEN 'Понедельник'
                            WHEN 2 THEN 'Вторник'
                            WHEN 3 THEN 'Среда'
                            WHEN 4 THEN 'Четверг'
                            WHEN 5 THEN 'Пятница'
                            WHEN 6 THEN 'Суббота'
                            WHEN 7 THEN 'Воскресенье'
                            ELSE 'Неизвестно'
                        END as 'День недели',
                        s.[Время_начала] as 'Начало',
                        s.[Время_окончания] as 'Конец',
                        sub.[Название] as 'Предмет',
                        t.[Имя] + ' ' + t.[Фамилия] as 'Преподаватель',
                        s.[Аудитория]
                    FROM [Расписание] s
                    INNER JOIN [Предметы] sub ON s.[SubjectId] = sub.[Id]
                    INNER JOIN [Пользователи] t ON s.[TeacherId] = t.[Id]
                    WHERE s.[ClassId] = @classId AND s.[Активен] = 1
                ";

                // Применяем фильтр по дню недели
                if (dayFilterCombo?.SelectedItem is ComboBoxItem selectedDayFilter && selectedDayFilter.Value > 0)
                {
                    query += " AND s.[День_недели] = @day";
                }

                query += " ORDER BY s.[День_недели], s.[Время_начала]";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@classId", classId);
                        
                        if (dayFilterCombo?.SelectedItem is ComboBoxItem dayFilterItem && dayFilterItem.Value > 0)
                        {
                            command.Parameters.AddWithValue("@day", dayFilterItem.Value);
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            scheduleDataGrid.DataSource = dataTable;
                        }
                    }
                }

                // Настройка отображения времени
                if (scheduleDataGrid != null && scheduleDataGrid.Columns != null)
                {
                    if (scheduleDataGrid.Columns.Contains("Начало"))
                    {
                        scheduleDataGrid.Columns["Начало"].Width = 80;
                    }

                    if (scheduleDataGrid.Columns.Contains("Конец"))
                    {
                        scheduleDataGrid.Columns["Конец"].Width = 80;
                    }

                    if (scheduleDataGrid.Columns.Contains("День недели"))
                    {
                        scheduleDataGrid.Columns["День недели"].Width = 120;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки расписания: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeDayFilter()
        {
            dayFilterCombo.Items.Clear();
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Все дни", Value = 0 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Понедельник", Value = 1 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Вторник", Value = 2 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Среда", Value = 3 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Четверг", Value = 4 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Пятница", Value = 5 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Суббота", Value = 6 });
            dayFilterCombo.Items.Add(new ComboBoxItem { Text = "Воскресенье", Value = 7 });
            dayFilterCombo.SelectedIndex = 0;
        }

        private void ChildCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadChildren();
            LoadSchedule();
        }
    }
}
