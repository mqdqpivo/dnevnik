using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Data.SQLite;

namespace dnevnik.Forms.Admin
{
    public partial class BackupForm : Form
    {
        private int? backupId;
        private bool isEditMode;

        public BackupForm(int? id = null)
        {
            backupId = id;
            isEditMode = id.HasValue;
            InitializeComponent();
            
            // Устанавливаем заголовок после инициализации
            this.Text = isEditMode ? "Редактирование резервной копии" : "Создание резервной копии";
            
            LoadComboBoxes();
            if (isEditMode)
            {
                LoadData();
            }
        }

        private void LoadComboBoxes()
        {
            typeCombo.Items.Clear();
            typeCombo.Items.AddRange(new string[] { 
                "Полная копия", 
                "Инкрементальная копия", 
                "Дифференциальная копия",
                "Архивная копия"
            });
        }

        private void LoadData()
        {
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    var query = "SELECT [Имя_файла], [Тип_копии], [Активна] FROM [Резервные_копии] WHERE [Id] = @id";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", backupId);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                fileNameTextBox.Text = reader["Имя_файла"].ToString();
                                typeCombo.SelectedItem = reader["Тип_копии"].ToString();
                                
                                var activeValue = reader["Активна"];
                                activeCheckBox.Checked = activeValue != DBNull.Value && Convert.ToBoolean(activeValue);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных резервной копии: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(fileNameTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите имя файла.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fileNameTextBox.Focus();
                return;
            }

            // Валидация имени файла (только буквы, цифры, дефисы, подчеркивания и точки)
            if (!System.Text.RegularExpressions.Regex.IsMatch(fileNameTextBox.Text.Trim(), @"^[а-яА-ЯёЁa-zA-Z0-9\-\_\.]+$"))
            {
                MessageBox.Show("Имя файла может содержать только буквы, цифры, дефисы, подчеркивания и точки.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fileNameTextBox.Focus();
                return;
            }

            // Валидация расширения файла (должно быть .bak)
            if (!fileNameTextBox.Text.Trim().EndsWith(".bak", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Имя файла должно иметь расширение .bak", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fileNameTextBox.Focus();
                return;
            }

            if (typeCombo.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите тип копии.", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                typeCombo.Focus();
                return;
            }

            try
            {
                if (isEditMode)
                {
                    UpdateBackup();
                }
                else
                {
                    CreateBackup();
                }

                MessageBox.Show(isEditMode ? "Резервная копия успешно обновлена!" : "Резервная копия успешно создана!", 
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения резервной копии: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateBackup()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = @"
                    INSERT INTO [Резервные_копии] ([CreatedById], [Имя_файла], [Путь_к_файлу], [Тип_копии], [Размер_файла_байт], [Активна], [Дата_создания])
                    VALUES (@createdById, @fileName, @filePath, @type, @fileSize, @active, CURRENT_TIMESTAMP)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    var currentUserForBackup = MainMenuForm.CurrentUser;
                    if (currentUserForBackup == null)
                    {
                        MessageBox.Show("Сессия истекла. Выполните вход снова.", "Сессия", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.Close();
                        return;
                    }

                    // Готовим каталог и ZIP
                    var baseDir = @"C:\\Backups";
                    Directory.CreateDirectory(baseDir);
                    var tmpDir = Path.Combine(baseDir, $"tmp_{Guid.NewGuid():N}");
                    Directory.CreateDirectory(tmpDir);

                    // Сохраняем таблицы в CSV
                    ExportTableToCsv("Роли", tmpDir, connection);
                    ExportTableToCsv("Классы", tmpDir, connection);
                    ExportTableToCsv("Предметы", tmpDir, connection);
                    ExportTableToCsv("Пользователи", tmpDir, connection);
                    ExportTableToCsv("Предметы_Преподаватели", tmpDir, connection);
                    ExportTableToCsv("Расписание", tmpDir, connection);
                    ExportTableToCsv("Оценки", tmpDir, connection);
                    ExportTableToCsv("Посещаемость", tmpDir, connection);
                    ExportTableToCsv("Уведомления", tmpDir, connection);
                    ExportTableToCsv("Родители_Дети", tmpDir, connection);
                    ExportTableToCsv("Журнал_действий", tmpDir, connection);
                    ExportTableToCsv("Отчеты", tmpDir, connection);

                    var zipPath = Path.Combine(baseDir, fileNameTextBox.Text.Trim());
                    if (!zipPath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                        zipPath += ".zip";

                    if (File.Exists(zipPath)) File.Delete(zipPath);
                    ZipFile.CreateFromDirectory(tmpDir, zipPath, CompressionLevel.Optimal, false);
                    Directory.Delete(tmpDir, true);

                    var fileInfo = new FileInfo(zipPath);

                    command.Parameters.AddWithValue("@createdById", currentUserForBackup.Id);
                    command.Parameters.AddWithValue("@fileName", Path.GetFileName(zipPath));
                    command.Parameters.AddWithValue("@filePath", zipPath);
                    command.Parameters.AddWithValue("@type", typeCombo.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@fileSize", fileInfo.Length);
                    command.Parameters.AddWithValue("@active", activeCheckBox.Checked);

                    command.ExecuteNonQuery();
                }
            }

            // Логируем действие
            var currentUser = MainMenuForm.CurrentUser;
            if (currentUser != null)
            {
                var fileName = fileNameTextBox.Text.Trim();
                var backupType = typeCombo.SelectedItem?.ToString() ?? "Неизвестный тип";
                DbHelper.LogAction(currentUser.Id, "Создание", $"Создана новая резервная копия: {fileName} (Тип: {backupType})", "Резервная копия");
            }
        }

        private void UpdateBackup()
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                var query = @"
                    UPDATE [Резервные_копии] 
                    SET [Имя_файла] = @fileName, [Тип_копии] = @type, [Активна] = @active, 
                        [Дата_обновления] = CURRENT_TIMESTAMP
                    WHERE [Id] = @id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@fileName", fileNameTextBox.Text.Trim());
                    command.Parameters.AddWithValue("@type", typeCombo.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@active", activeCheckBox.Checked);
                    command.Parameters.AddWithValue("@id", backupId.Value);

                    command.ExecuteNonQuery();
                }
            }

            // Логируем действие
            var currentUser = MainMenuForm.CurrentUser;
            if (currentUser != null)
            {
                var fileName = fileNameTextBox.Text.Trim();
                var backupType = typeCombo.SelectedItem?.ToString() ?? "Неизвестный тип";
                DbHelper.LogAction(currentUser.Id, "Редактирование", $"Обновлена резервная копия: {fileName} (Тип: {backupType})", "Резервная копия", backupId);
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ExportTableToCsv(string tableName, string dir, SQLiteConnection connection)
        {
            var query = $"SELECT * FROM [{tableName}]";
            using (var adapter = new SQLiteDataAdapter(query, connection))
            {
                var dt = new DataTable();
                adapter.Fill(dt);
                var path = Path.Combine(dir, $"{tableName}.csv");
                dnevnik.Utils.CsvUtils.ExportDataTableToCsv(dt, path);
            }
        }
    }
}
