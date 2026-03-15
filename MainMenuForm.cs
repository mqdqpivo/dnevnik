using System.Windows.Forms;
using dnevnik.UserControls;

namespace dnevnik
{
    public partial class MainMenuForm : Form
    {
        private CurrentUser currentUser;
        private UserControl? currentControl;
        
        public static CurrentUser? CurrentUser { get; set; }

        public MainMenuForm(CurrentUser user)
        {
            currentUser = user;
            CurrentUser = user; // Устанавливаем статическое свойство
            InitializeComponent();
            SetupForm();
            
            // Настраиваем обработчик закрытия формы
            this.FormClosing += MainMenuForm_FormClosing;
        }

        private void SetupForm()
        {
            // Обновляем заголовок формы
            this.Text = $"Электронный дневник - {currentUser.КраткоеИмя} ({currentUser.Роль})";
            
            // Обновляем текст приветствия
            var safeFullName = string.IsNullOrEmpty(currentUser.ПолноеИмя) ? "Пользователь" : currentUser.ПолноеИмя;
            var safeRole = string.IsNullOrEmpty(currentUser.Роль) ? "Пользователь" : currentUser.Роль;
            var safeClass = string.IsNullOrEmpty(currentUser.Класс) ? "" : currentUser.Класс;

            welcomeLabel.Text = $"Добро пожаловать, {safeFullName}!";
            roleLabel.Text = $"Роль: {safeRole}" + (safeClass != "" ? $" | Класс: {safeClass}" : "");
            
            // Обновляем основной текст
            contentLabel.Text = GetWelcomeMessage();
            
            // Создаем кнопки меню
            CreateMenuButtons();
            
            // Добавляем кнопку "Назад" в заголовок
            AddBackButton();
        }

        private void AddBackButton()
        {
            var backButton = new Button
            {
                Text = "← Назад",
                Size = new Size(100, 30),
                Location = new Point(headerPanel.Width - 120, 20),
                BackColor = Color.White,
                ForeColor = Color.DarkBlue,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Visible = false
            };
            
            backButton.Click += BackButton_Click;
            headerPanel.Controls.Add(backButton);
        }

        private void BackButton_Click(object? sender, EventArgs e)
        {
            ShowWelcomeMessage();
        }

        private void ShowWelcomeMessage()
        {
            // Удаляем текущий контрол, если он есть
            if (currentControl != null)
            {
                contentPanel.Controls.Remove(currentControl);
                currentControl.Dispose();
                currentControl = null;
            }

            // Показываем приветственное сообщение
            contentLabel.Visible = true;
            contentLabel.Text = GetWelcomeMessage();
            
            // Скрываем кнопку "Назад"
            var backButton = headerPanel.Controls.OfType<Button>().FirstOrDefault();
            if (backButton != null)
                backButton.Visible = false;
        }

        private void CreateMenuButtons()
        {
            var buttons = new List<Button>();

            switch (currentUser.RoleId)
            {
                case 1: // Администратор
                    buttons.AddRange(new[]
                    {
                        CreateMenuButton("Пользователи", "Управление пользователями системы"),
                        CreateMenuButton("Классы", "Управление классами"),
                        CreateMenuButton("Предметы", "Управление предметами"),
                        CreateMenuButton("Расписание", "Просмотр и редактирование расписания"),
                        CreateMenuButton("Отчеты", "Генерация отчетов"),
                        CreateMenuButton("Резервные копии", "Управление резервными копиями"),
                        CreateMenuButton("Журнал действий", "Просмотр журнала действий пользователей"),
                        CreateMenuButton("Сброс БД", "Пересоздание базы данных")
                    });
                    break;

                case 2: // Преподаватель
                    buttons.AddRange(new[]
                    {
                        CreateMenuButton("Мои классы", "Просмотр моих классов"),
                        CreateMenuButton("Оценки", "Выставление и редактирование оценок"),
                        CreateMenuButton("Посещаемость", "Учет посещаемости"),
                        CreateMenuButton("Расписание", "Просмотр расписания"),
                        CreateMenuButton("Отчеты", "Генерация отчетов по классам")
                    });
                    break;

                case 3: // Студент
                    buttons.AddRange(new[]
                    {
                        CreateMenuButton("Мой дневник", "Просмотр оценок и расписания"),
                        CreateMenuButton("Посещаемость", "Просмотр посещаемости"),
                        CreateMenuButton("Расписание", "Просмотр расписания класса"),
                        CreateMenuButton("Уведомления", "Просмотр уведомлений")
                    });
                    break;

                case 4: // Родитель
                    buttons.AddRange(new[]
                    {
                        CreateMenuButton("Дневник ребенка", "Просмотр оценок и посещаемости"),
                        CreateMenuButton("Расписание", "Просмотр расписания класса"),
                        CreateMenuButton("Уведомления", "Просмотр уведомлений"),
                        CreateMenuButton("Отчеты", "Отчеты по успеваемости")
                    });
                    break;
            }

            // Размещаем кнопки
            int y = 50;
            foreach (var button in buttons)
            {
                button.Location = new Point(10, y);
                button.Width = 230;
                button.Height = 40;
                button.FlatStyle = FlatStyle.Flat;
                button.BackColor = Color.White;
                button.ForeColor = Color.DarkBlue;
                button.TextAlign = ContentAlignment.MiddleLeft;
                button.Padding = new Padding(10, 0, 0, 0);
                button.Font = new Font("Segoe UI", 9);
                button.FlatAppearance.BorderSize = 0;
                
                menuPanel.Controls.Add(button);
                y += 50;
            }
        }

        private Button CreateMenuButton(string text, string tooltip)
        {
            var button = new Button
            {
                Text = text,
                Tag = text
            };

            var toolTip = new ToolTip();
            toolTip.SetToolTip(button, tooltip);

            button.Click += MenuButton_Click;
            return button;
        }

        private void MenuButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button button)
            {
                string menuItem = button.Tag?.ToString() ?? "";
                
                switch (menuItem)
                {
                    case "Пользователи":
                        ShowControl(new UserControls.UsersControl());
                        break;
                    case "Классы":
                        ShowControl(new UserControls.ClassesControl());
                        break;
                    case "Предметы":
                        ShowControl(new UserControls.SubjectsControl());
                        break;
                    case "Расписание":
                        if (currentUser.RoleId == 2) // Преподаватель
                        {
                            ShowControl(new UserControls.TeacherScheduleControl());
                        }
                        else if (currentUser.RoleId == 3) // Студент
                        {
                            ShowControl(new UserControls.StudentScheduleControl());
                        }
                        else if (currentUser.RoleId == 4) // Родитель
                        {
                            ShowControl(new UserControls.ParentScheduleControl());
                        }
                        else
                        {
                            ShowControl(new UserControls.ScheduleControl());
                        }
                        break;
                    case "Оценки":
                        ShowControl(new UserControls.TeacherGradesControl());
                        break;
                    case "Посещаемость":
                        if (currentUser.RoleId == 2) // Преподаватель
                        {
                            ShowControl(new UserControls.TeacherAttendanceControl());
                        }
                        else if (currentUser.RoleId == 3) // Студент
                        {
                            ShowControl(new UserControls.StudentAttendanceControl());
                        }
                        else if (currentUser.RoleId == 4) // Родитель
                        {
                            ShowControl(new UserControls.ParentAttendanceControl());
                        }
                        break;
                    case "Мой дневник":
                        ShowControl(new UserControls.StudentDiaryControl());
                        break;
                    case "Дневник ребенка":
                        ShowControl(new UserControls.ParentDiaryControl());
                        break;
                    case "Отчеты":
                        if (currentUser.RoleId == 2) // Преподаватель
                        {
                            ShowControl(new UserControls.TeacherReportsControl());
                        }
                        else if (currentUser.RoleId == 4) // Родитель
                        {
                            ShowControl(new UserControls.ParentReportsControl());
                        }
                        else
                        {
                            ShowControl(new UserControls.ReportsControl());
                        }
                        break;
                    case "Сброс БД":
                        var confirm = MessageBox.Show(
                            "Вы уверены, что хотите пересоздать базу данных? Все данные будут утеряны.",
                            "Сброс базы данных",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);
                        if (confirm == DialogResult.Yes)
                        {
                            try
                            {
                                DbHelper.ForceResetDatabase();
                                MessageBox.Show("База данных пересоздана.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Ошибка сброса базы данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        break;
                    case "Уведомления":
                        if (currentUser.RoleId == 3) // Студент
                        {
                            ShowControl(new UserControls.StudentNotificationsControl());
                        }
                        else if (currentUser.RoleId == 4) // Родитель
                        {
                            ShowControl(new UserControls.ParentNotificationsControl());
                        }
                        else
                        {
                            ShowControl(new UserControls.NotificationsControl());
                        }
                        break;
                    case "Резервные копии":
                        ShowControl(new UserControls.BackupsControl());
                        break;
                    case "Журнал действий":
                        ShowControl(new UserControls.ActionLogControl());
                        break;
                    case "Мои классы":
                        ShowControl(new UserControls.TeacherClassesControl());
                        break;
                    default:
                        MessageBox.Show($"Функция '{menuItem}' недоступна.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                }
            }
        }

        private void ShowControl(UserControl control)
        {
            // Удаляем текущий контрол, если он есть
            if (currentControl != null)
            {
                contentPanel.Controls.Remove(currentControl);
                currentControl.Dispose();
            }

            // Скрываем приветственное сообщение
            contentLabel.Visible = false;

            // Добавляем новый контрол
            currentControl = control;
            currentControl.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(currentControl);

            // Показываем кнопку "Назад"
            var backButton = headerPanel.Controls.OfType<Button>().FirstOrDefault();
            if (backButton != null)
                backButton.Visible = true;
        }


        private string GetWelcomeMessage()
        {
            return currentUser.RoleId switch
            {
                1 => "Добро пожаловать в панель администратора!\n\n" +
                      "Здесь вы можете управлять всей системой электронного дневника:\n\n" +
                      "• Управлять пользователями, классами и предметами\n" +
                      "• Просматривать и редактировать расписание\n" +
                      "• Генерировать отчеты по всей школе\n" +
                      "• Управлять резервными копиями\n" +
                      "• Просматривать журнал действий пользователей\n\n" +
                      "Выберите нужную функцию в меню слева.",

                2 => $"Добро пожаловать, {currentUser.КраткоеИмя}!\n\n" +
                      "Как преподаватель, вы можете:\n" +
                      "• Просматривать свои классы и учеников\n" +
                      "• Выставлять и редактировать оценки\n" +
                      "• Вести учет посещаемости\n" +
                      "• Просматривать расписание занятий\n" +
                      "• Генерировать отчеты по своим классам\n\n" +
                      "Выберите нужную функцию в меню слева.",

                3 => $"Привет, {currentUser.КраткоеИмя}!\n\n" +
                      "Как ученик, вы можете:\n" +
                      "• Просматривать свой дневник с оценками\n" +
                      "• Проверять посещаемость\n" +
                      "• Смотреть расписание своего класса\n" +
                      "• Читать уведомления от учителей\n\n" +
                      "Выберите нужную функцию в меню слева.",

                4 => $"Добро пожаловать, {currentUser.КраткоеИмя}!\n\n" +
                      "Как родитель, вы можете:\n" +
                      "• Просматривать дневник своего ребенка\n" +
                      "• Проверять посещаемость\n" +
                      "• Смотреть расписание класса\n" +
                      "• Читать уведомления от школы\n" +
                      "• Получать отчеты об успеваемости\n\n" +
                      "Выберите нужную функцию в меню слева.",

                _ => "Добро пожаловать в электронный дневник!"
            };
        }

        private void LogoutButton_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти из системы?", "Выход", 
                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                // Логируем выход из системы
                if (currentUser != null)
                {
                    DbHelper.LogAction(currentUser.Id, "Выход", $"Пользователь {currentUser.Имя} {currentUser.Фамилия} вышел из системы");
                }
                
                // Очищаем текущего пользователя
                CurrentUser = null;
                
                // Возвращаемся к форме авторизации
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void MainMenuForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Если форма закрывается через крестик (X), а не через кнопку "Выйти"
            if (e.CloseReason == CloseReason.UserClosing && this.DialogResult != DialogResult.Cancel)
            {
                // Логируем выход из системы
                if (currentUser != null)
                {
                    DbHelper.LogAction(currentUser.Id, "Закрытие приложения", $"Пользователь {currentUser.Имя} {currentUser.Фамилия} закрыл приложение");
                }
                
                // Очищаем текущего пользователя
                CurrentUser = null;
                
                // Устанавливаем DialogResult.OK, чтобы приложение закрылось
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}