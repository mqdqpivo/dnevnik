namespace dnevnik.Forms.Admin
{
    partial class ReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI Controls
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.ComboBox typeCombo;
        private System.Windows.Forms.ComboBox classCombo;
        private System.Windows.Forms.DateTimePicker startDatePicker;
        private System.Windows.Forms.DateTimePicker endDatePicker;
        private System.Windows.Forms.CheckBox generatedCheckBox;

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
            this.Text = "Отчет";
            this.Size = new System.Drawing.Size(450, 400);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Заголовок
            var titleLabel = new System.Windows.Forms.Label();
            titleLabel.Text = "Отчет";
            titleLabel.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            titleLabel.Location = new System.Drawing.Point(20, 20);
            titleLabel.Size = new System.Drawing.Size(400, 30);
            titleLabel.ForeColor = System.Drawing.Color.DarkBlue;

            // Название отчета
            var nameLabel = new System.Windows.Forms.Label();
            nameLabel.Text = "Название отчета:";
            nameLabel.Location = new System.Drawing.Point(20, 70);
            nameLabel.Size = new System.Drawing.Size(120, 20);

            nameTextBox = new System.Windows.Forms.TextBox();
            nameTextBox.Location = new System.Drawing.Point(150, 68);
            nameTextBox.Size = new System.Drawing.Size(200, 25);
            nameTextBox.PlaceholderText = "Введите название отчета";

            // Тип отчета
            var typeLabel = new System.Windows.Forms.Label();
            typeLabel.Text = "Тип отчета:";
            typeLabel.Location = new System.Drawing.Point(20, 110);
            typeLabel.Size = new System.Drawing.Size(120, 20);

            typeCombo = new System.Windows.Forms.ComboBox();
            typeCombo.Location = new System.Drawing.Point(150, 108);
            typeCombo.Size = new System.Drawing.Size(200, 25);
            typeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Класс
            var classLabel = new System.Windows.Forms.Label();
            classLabel.Text = "Класс:";
            classLabel.Location = new System.Drawing.Point(20, 150);
            classLabel.Size = new System.Drawing.Size(120, 20);

            classCombo = new System.Windows.Forms.ComboBox();
            classCombo.Location = new System.Drawing.Point(150, 148);
            classCombo.Size = new System.Drawing.Size(200, 25);
            classCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Дата начала
            var startDateLabel = new System.Windows.Forms.Label();
            startDateLabel.Text = "Дата начала:";
            startDateLabel.Location = new System.Drawing.Point(20, 190);
            startDateLabel.Size = new System.Drawing.Size(120, 20);

            startDatePicker = new System.Windows.Forms.DateTimePicker();
            startDatePicker.Location = new System.Drawing.Point(150, 188);
            startDatePicker.Size = new System.Drawing.Size(200, 25);
            startDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // Дата окончания
            var endDateLabel = new System.Windows.Forms.Label();
            endDateLabel.Text = "Дата окончания:";
            endDateLabel.Location = new System.Drawing.Point(20, 230);
            endDateLabel.Size = new System.Drawing.Size(120, 20);

            endDatePicker = new System.Windows.Forms.DateTimePicker();
            endDatePicker.Location = new System.Drawing.Point(150, 228);
            endDatePicker.Size = new System.Drawing.Size(200, 25);
            endDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // Сгенерирован
            var generatedLabel = new System.Windows.Forms.Label();
            generatedLabel.Text = "Сгенерирован:";
            generatedLabel.Location = new System.Drawing.Point(20, 270);
            generatedLabel.Size = new System.Drawing.Size(120, 20);

            generatedCheckBox = new System.Windows.Forms.CheckBox();
            generatedCheckBox.Location = new System.Drawing.Point(150, 270);
            generatedCheckBox.Size = new System.Drawing.Size(100, 20);
            generatedCheckBox.Checked = false;

            // Кнопки
            var saveButton = new System.Windows.Forms.Button();
            saveButton.Text = "Сохранить";
            saveButton.Location = new System.Drawing.Point(150, 320);
            saveButton.Size = new System.Drawing.Size(100, 30);
            saveButton.BackColor = System.Drawing.Color.LightGreen;
            saveButton.ForeColor = System.Drawing.Color.Black;
            saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Click += SaveButton_Click;

            var cancelButton = new System.Windows.Forms.Button();
            cancelButton.Text = "Отмена";
            cancelButton.Location = new System.Drawing.Point(260, 320);
            cancelButton.Size = new System.Drawing.Size(100, 30);
            cancelButton.BackColor = System.Drawing.Color.LightCoral;
            cancelButton.ForeColor = System.Drawing.Color.Black;
            cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.Click += CancelButton_Click;

            // Добавляем все элементы
            this.Controls.Add(titleLabel);
            this.Controls.Add(nameLabel);
            this.Controls.Add(nameTextBox);
            this.Controls.Add(typeLabel);
            this.Controls.Add(typeCombo);
            this.Controls.Add(classLabel);
            this.Controls.Add(classCombo);
            this.Controls.Add(startDateLabel);
            this.Controls.Add(startDatePicker);
            this.Controls.Add(endDateLabel);
            this.Controls.Add(endDatePicker);
            this.Controls.Add(generatedLabel);
            this.Controls.Add(generatedCheckBox);
            this.Controls.Add(saveButton);
            this.Controls.Add(cancelButton);

            this.ResumeLayout(false);
        }

        #endregion
    }
}