using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using dnevnik.Models;

namespace dnevnik.Forms.Parent
{
    public partial class ParentDiaryForm : Form
    {

        public ParentDiaryForm()
        {
            InitializeComponent();
        }

        private void ParentDiaryForm_Load(object sender, EventArgs e)
        {
            InitializeGradeFilter();
            LoadChildren();
            LoadSubjects();
            LoadGrades();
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

        private void LoadSubjects()
        {
            try
            {
                var query = @"
                    SELECT DISTINCT s.Id, s.Название
                    FROM [Предметы] s
                    INNER JOIN [Оценки] g ON s.Id = g.SubjectId
                    WHERE g.Активна = 1
                    ORDER BY s.Название
                ";

                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            subjectFilterCombo.Items.Clear();
                            subjectFilterCombo.Items.Add(new ComboBoxItem { Text = "Все предметы", Value = 0 });
                            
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
            LoadSubjects();
            LoadGrades();
        }
    }
}
