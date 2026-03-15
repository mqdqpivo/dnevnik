namespace dnevnik.Forms.Admin
{
    partial class ScheduleForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI Controls
        private System.Windows.Forms.ComboBox classCombo;
        private System.Windows.Forms.ComboBox subjectCombo;
        private System.Windows.Forms.ComboBox teacherCombo;
        private System.Windows.Forms.ComboBox dayCombo;
        private System.Windows.Forms.DateTimePicker startTimePicker;
        private System.Windows.Forms.DateTimePicker endTimePicker;
        private System.Windows.Forms.TextBox classroomTextBox;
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
            titleLabel = new Label();
            classLabel = new Label();
            classCombo = new ComboBox();
            subjectLabel = new Label();
            subjectCombo = new ComboBox();
            teacherLabel = new Label();
            teacherCombo = new ComboBox();
            dayLabel = new Label();
            dayCombo = new ComboBox();
            startTimeLabel = new Label();
            startTimePicker = new DateTimePicker();
            endTimeLabel = new Label();
            endTimePicker = new DateTimePicker();
            classroomLabel = new Label();
            classroomTextBox = new TextBox();
            activeLabel = new Label();
            activeCheckBox = new CheckBox();
            saveButton = new Button();
            cancelButton = new Button();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.Location = new Point(20, 20);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(400, 30);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Расписание";
            // 
            // classLabel
            // 
            classLabel.Location = new Point(20, 70);
            classLabel.Name = "classLabel";
            classLabel.Size = new Size(120, 20);
            classLabel.TabIndex = 1;
            classLabel.Text = "Класс:";
            // 
            // classCombo
            // 
            classCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            classCombo.Location = new Point(150, 68);
            classCombo.Name = "classCombo";
            classCombo.Size = new Size(200, 23);
            classCombo.TabIndex = 2;
            // 
            // subjectLabel
            // 
            subjectLabel.Location = new Point(20, 110);
            subjectLabel.Name = "subjectLabel";
            subjectLabel.Size = new Size(120, 20);
            subjectLabel.TabIndex = 3;
            subjectLabel.Text = "Предмет:";
            // 
            // subjectCombo
            // 
            subjectCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            subjectCombo.Location = new Point(150, 108);
            subjectCombo.Name = "subjectCombo";
            subjectCombo.Size = new Size(200, 23);
            subjectCombo.TabIndex = 4;
            // 
            // teacherLabel
            // 
            teacherLabel.Location = new Point(20, 150);
            teacherLabel.Name = "teacherLabel";
            teacherLabel.Size = new Size(120, 20);
            teacherLabel.TabIndex = 5;
            teacherLabel.Text = "Преподаватель:";
            // 
            // teacherCombo
            // 
            teacherCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            teacherCombo.Location = new Point(150, 148);
            teacherCombo.Name = "teacherCombo";
            teacherCombo.Size = new Size(200, 23);
            teacherCombo.TabIndex = 6;
            // 
            // dayLabel
            // 
            dayLabel.Location = new Point(20, 190);
            dayLabel.Name = "dayLabel";
            dayLabel.Size = new Size(120, 20);
            dayLabel.TabIndex = 7;
            dayLabel.Text = "День недели:";
            // 
            // dayCombo
            // 
            dayCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            dayCombo.Location = new Point(150, 188);
            dayCombo.Name = "dayCombo";
            dayCombo.Size = new Size(200, 23);
            dayCombo.TabIndex = 8;
            // 
            // startTimeLabel
            // 
            startTimeLabel.Location = new Point(20, 230);
            startTimeLabel.Name = "startTimeLabel";
            startTimeLabel.Size = new Size(120, 20);
            startTimeLabel.TabIndex = 9;
            startTimeLabel.Text = "Время начала:";
            // 
            // startTimePicker
            // 
            startTimePicker.Format = DateTimePickerFormat.Time;
            startTimePicker.Location = new Point(150, 228);
            startTimePicker.Name = "startTimePicker";
            startTimePicker.ShowUpDown = true;
            startTimePicker.Size = new Size(200, 23);
            startTimePicker.TabIndex = 10;
            // 
            // endTimeLabel
            // 
            endTimeLabel.Location = new Point(20, 270);
            endTimeLabel.Name = "endTimeLabel";
            endTimeLabel.Size = new Size(120, 20);
            endTimeLabel.TabIndex = 11;
            endTimeLabel.Text = "Время окончания:";
            // 
            // endTimePicker
            // 
            endTimePicker.Format = DateTimePickerFormat.Time;
            endTimePicker.Location = new Point(150, 268);
            endTimePicker.Name = "endTimePicker";
            endTimePicker.ShowUpDown = true;
            endTimePicker.Size = new Size(200, 23);
            endTimePicker.TabIndex = 12;
            // 
            // classroomLabel
            // 
            classroomLabel.Location = new Point(20, 310);
            classroomLabel.Name = "classroomLabel";
            classroomLabel.Size = new Size(120, 20);
            classroomLabel.TabIndex = 13;
            classroomLabel.Text = "Аудитория:";
            // 
            // classroomTextBox
            // 
            classroomTextBox.Location = new Point(150, 308);
            classroomTextBox.Name = "classroomTextBox";
            classroomTextBox.PlaceholderText = "Введите номер аудитории";
            classroomTextBox.Size = new Size(200, 23);
            classroomTextBox.TabIndex = 14;
            // 
            // activeLabel
            // 
            activeLabel.Location = new Point(20, 350);
            activeLabel.Name = "activeLabel";
            activeLabel.Size = new Size(120, 20);
            activeLabel.TabIndex = 15;
            activeLabel.Text = "Активен:";
            // 
            // activeCheckBox
            // 
            activeCheckBox.Checked = true;
            activeCheckBox.CheckState = CheckState.Checked;
            activeCheckBox.Location = new Point(150, 350);
            activeCheckBox.Name = "activeCheckBox";
            activeCheckBox.Size = new Size(100, 20);
            activeCheckBox.TabIndex = 16;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.LightGreen;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.ForeColor = Color.Black;
            saveButton.Location = new Point(150, 380);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(100, 30);
            saveButton.TabIndex = 17;
            saveButton.Text = "Сохранить";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += SaveButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.LightCoral;
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.ForeColor = Color.Black;
            cancelButton.Location = new Point(260, 380);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(100, 30);
            cancelButton.TabIndex = 18;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Click += CancelButton_Click;
            // 
            // ScheduleForm
            // 
            ClientSize = new Size(434, 423);
            Controls.Add(titleLabel);
            Controls.Add(classLabel);
            Controls.Add(classCombo);
            Controls.Add(subjectLabel);
            Controls.Add(subjectCombo);
            Controls.Add(teacherLabel);
            Controls.Add(teacherCombo);
            Controls.Add(dayLabel);
            Controls.Add(dayCombo);
            Controls.Add(startTimeLabel);
            Controls.Add(startTimePicker);
            Controls.Add(endTimeLabel);
            Controls.Add(endTimePicker);
            Controls.Add(classroomLabel);
            Controls.Add(classroomTextBox);
            Controls.Add(activeLabel);
            Controls.Add(activeCheckBox);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ScheduleForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Расписание";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Label classLabel;
        private Label subjectLabel;
        private Label teacherLabel;
        private Label dayLabel;
        private Label startTimeLabel;
        private Label endTimeLabel;
        private Label classroomLabel;
        private Label activeLabel;
        private Button saveButton;
        private Button cancelButton;
    }
}