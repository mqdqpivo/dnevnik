namespace dnevnik.Forms.Admin
{
    partial class BackupForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI Controls
        private System.Windows.Forms.TextBox fileNameTextBox;
        private System.Windows.Forms.ComboBox typeCombo;
        private System.Windows.Forms.CheckBox activeCheckBox;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Настройка формы
            this.Text = "Резервная копия";
            this.Size = new System.Drawing.Size(400, 300);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Заголовок
            var titleLabel = new System.Windows.Forms.Label();
            titleLabel.Text = "Резервная копия";
            titleLabel.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            titleLabel.Location = new System.Drawing.Point(20, 20);
            titleLabel.Size = new System.Drawing.Size(350, 30);
            titleLabel.ForeColor = System.Drawing.Color.DarkBlue;

            // Имя файла
            var fileNameLabel = new System.Windows.Forms.Label();
            fileNameLabel.Text = "Имя файла:";
            fileNameLabel.Location = new System.Drawing.Point(20, 70);
            fileNameLabel.Size = new System.Drawing.Size(120, 20);

            fileNameTextBox = new System.Windows.Forms.TextBox();
            fileNameTextBox.Location = new System.Drawing.Point(150, 68);
            fileNameTextBox.Size = new System.Drawing.Size(200, 25);
            fileNameTextBox.PlaceholderText = "Введите имя файла";

            // Тип копии
            var typeLabel = new System.Windows.Forms.Label();
            typeLabel.Text = "Тип копии:";
            typeLabel.Location = new System.Drawing.Point(20, 110);
            typeLabel.Size = new System.Drawing.Size(120, 20);

            typeCombo = new System.Windows.Forms.ComboBox();
            typeCombo.Location = new System.Drawing.Point(150, 108);
            typeCombo.Size = new System.Drawing.Size(200, 25);
            typeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Активна
            var activeLabel = new System.Windows.Forms.Label();
            activeLabel.Text = "Активна:";
            activeLabel.Location = new System.Drawing.Point(20, 150);
            activeLabel.Size = new System.Drawing.Size(120, 20);

            activeCheckBox = new System.Windows.Forms.CheckBox();
            activeCheckBox.Location = new System.Drawing.Point(150, 150);
            activeCheckBox.Size = new System.Drawing.Size(100, 20);
            activeCheckBox.Checked = true;

            // Кнопки
            var saveButton = new System.Windows.Forms.Button();
            saveButton.Text = "Сохранить";
            saveButton.Location = new System.Drawing.Point(150, 200);
            saveButton.Size = new System.Drawing.Size(100, 30);
            saveButton.BackColor = System.Drawing.Color.LightGreen;
            saveButton.ForeColor = System.Drawing.Color.Black;
            saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Click += SaveButton_Click;

            var cancelButton = new System.Windows.Forms.Button();
            cancelButton.Text = "Отмена";
            cancelButton.Location = new System.Drawing.Point(260, 200);
            cancelButton.Size = new System.Drawing.Size(100, 30);
            cancelButton.BackColor = System.Drawing.Color.LightCoral;
            cancelButton.ForeColor = System.Drawing.Color.Black;
            cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.Click += CancelButton_Click;

            // Добавляем все элементы
            this.Controls.Add(titleLabel);
            this.Controls.Add(fileNameLabel);
            this.Controls.Add(fileNameTextBox);
            this.Controls.Add(typeLabel);
            this.Controls.Add(typeCombo);
            this.Controls.Add(activeLabel);
            this.Controls.Add(activeCheckBox);
            this.Controls.Add(saveButton);
            this.Controls.Add(cancelButton);

            this.ResumeLayout(false);
        }

        #endregion
    }
}