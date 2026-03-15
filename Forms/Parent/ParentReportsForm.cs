using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using dnevnik.Models;

namespace dnevnik.Forms.Parent
{
    public partial class ParentReportsForm : Form
    {

        public ParentReportsForm()
        {
            InitializeComponent();
        }

        private void ParentReportsForm_Load(object sender, EventArgs e)
        {
            InitializeTypeFilter();
            LoadChildren();
            LoadReports();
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

        private void LoadReports()
        {
            try
            {
                if (childCombo?.SelectedItem == null || reportsDataGrid == null) return;

                var selectedChild = (ComboBoxItem)childCombo.SelectedItem;
                var childId = selectedChild.Value;

                var query = @"
                    SELECT 
                        r.[Id],
                        r.[Название] as 'Название отчета',
                        r.[Тип] as 'Тип',
                        r.[Описание] as 'Описание',
                        r.[Дата_создания] as 'Дата создания',
                        CASE 
                            WHEN r.[Сгенерирован] = 1 THEN 'Сгенерирован'
                            ELSE 'Не сгенерирован'
                        END as 'Статус',
                        u.[Имя] || ' ' || u.[Фамилия] as 'Создатель'
                    FROM [Отчеты] r
                    INNER JOIN [Пользователи] u ON r.[CreatedById] = u.[Id]
                    WHERE r.[StudentId] = @childId AND r.[Активен] = 1
                ";

                // Применяем фильтр по типу
                if (typeFilterCombo?.SelectedItem is ComboBoxItem selectedTypeFilter && selectedTypeFilter.Value > 0)
                {
                    query += " AND r.[Тип] = @type";
                }

                query += " ORDER BY r.[Дата_создания] DESC";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@childId", childId);
                        
                        if (typeFilterCombo?.SelectedItem is ComboBoxItem typeFilterItem && typeFilterItem.Value > 0)
                        {
                            command.Parameters.AddWithValue("@type", typeFilterItem.Text);
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            reportsDataGrid.DataSource = dataTable;
                        }
                    }
                }

                // Настройка отображения
                if (reportsDataGrid != null && reportsDataGrid.Columns != null)
                {
                    if (reportsDataGrid.Columns.Contains("Дата создания"))
                    {
                        reportsDataGrid.Columns["Дата создания"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                        reportsDataGrid.Columns["Дата создания"].Width = 120;
                    }

                    if (reportsDataGrid.Columns.Contains("Статус"))
                    {
                        reportsDataGrid.Columns["Статус"].Width = 120;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчетов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeTypeFilter()
        {
            typeFilterCombo.Items.Clear();
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Все типы", Value = 0 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Успеваемость", Value = 1 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Посещаемость", Value = 2 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Поведение", Value = 3 });
            typeFilterCombo.Items.Add(new ComboBoxItem { Text = "Общий", Value = 4 });
            typeFilterCombo.SelectedIndex = 0;
        }

        private void ChildCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadChildren();
            LoadReports();
        }

        private void ViewReportButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (reportsDataGrid?.SelectedRows == null || reportsDataGrid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите отчет для просмотра.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var selectedRow = reportsDataGrid.SelectedRows[0];
                var reportName = selectedRow.Cells["Название отчета"].Value.ToString();
                var reportDescription = selectedRow.Cells["Описание"].Value.ToString();
                var reportStatus = selectedRow.Cells["Статус"].Value.ToString();

                var message = $"Отчет: {reportName}\n\nОписание: {reportDescription}\n\nСтатус: {reportStatus}";
                MessageBox.Show(message, "Информация об отчете", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при просмотре отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
