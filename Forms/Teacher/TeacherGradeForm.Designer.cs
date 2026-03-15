namespace dnevnik.Forms.Teacher
{
    partial class TeacherGradeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            classLabel = new Label();
            classCombo = new ComboBox();
            studentLabel = new Label();
            studentCombo = new ComboBox();
            subjectLabel = new Label();
            subjectCombo = new ComboBox();
            gradeLabel = new Label();
            gradeNumeric = new NumericUpDown();
            typeLabel = new Label();
            typeCombo = new ComboBox();
            dateLabel = new Label();
            datePicker = new DateTimePicker();
            commentLabel = new Label();
            commentTextBox = new TextBox();
            saveButton = new Button();
            cancelButton = new Button();
            ((System.ComponentModel.ISupportInitialize)gradeNumeric).BeginInit();
            SuspendLayout();
            // 
            // classLabel
            // 
            classLabel.AutoSize = true;
            classLabel.Location = new Point(20, 70);
            classLabel.Name = "classLabel";
            classLabel.Size = new Size(42, 15);
            classLabel.TabIndex = 0;
            classLabel.Text = "Класс:";
            // 
            // classCombo
            // 
            classCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            classCombo.Location = new Point(150, 68);
            classCombo.Name = "classCombo";
            classCombo.Size = new Size(200, 23);
            classCombo.TabIndex = 1;
            classCombo.SelectedIndexChanged += ClassCombo_SelectedIndexChanged;
            // 
            // studentLabel
            // 
            studentLabel.AutoSize = true;
            studentLabel.Location = new Point(20, 105);
            studentLabel.Name = "studentLabel";
            studentLabel.Size = new Size(50, 15);
            studentLabel.TabIndex = 2;
            studentLabel.Text = "Ученик:";
            // 
            // studentCombo
            // 
            studentCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            studentCombo.Location = new Point(150, 103);
            studentCombo.Name = "studentCombo";
            studentCombo.Size = new Size(200, 23);
            studentCombo.TabIndex = 3;
            // 
            // subjectLabel
            // 
            subjectLabel.AutoSize = true;
            subjectLabel.Location = new Point(20, 140);
            subjectLabel.Name = "subjectLabel";
            subjectLabel.Size = new Size(58, 15);
            subjectLabel.TabIndex = 4;
            subjectLabel.Text = "Предмет:";
            // 
            // subjectCombo
            // 
            subjectCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            subjectCombo.Location = new Point(150, 138);
            subjectCombo.Name = "subjectCombo";
            subjectCombo.Size = new Size(200, 23);
            subjectCombo.TabIndex = 5;
            // 
            // gradeLabel
            // 
            gradeLabel.AutoSize = true;
            gradeLabel.Location = new Point(20, 175);
            gradeLabel.Name = "gradeLabel";
            gradeLabel.Size = new Size(51, 15);
            gradeLabel.TabIndex = 6;
            gradeLabel.Text = "Оценка:";
            // 
            // gradeNumeric
            // 
            gradeNumeric.Location = new Point(150, 173);
            gradeNumeric.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            gradeNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            gradeNumeric.Name = "gradeNumeric";
            gradeNumeric.Size = new Size(80, 23);
            gradeNumeric.TabIndex = 7;
            gradeNumeric.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // typeLabel
            // 
            typeLabel.AutoSize = true;
            typeLabel.Location = new Point(20, 210);
            typeLabel.Name = "typeLabel";
            typeLabel.Size = new Size(73, 15);
            typeLabel.TabIndex = 8;
            typeLabel.Text = "Тип оценки:";
            // 
            // typeCombo
            // 
            typeCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            typeCombo.Location = new Point(150, 208);
            typeCombo.Name = "typeCombo";
            typeCombo.Size = new Size(200, 23);
            typeCombo.TabIndex = 9;
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Location = new Point(20, 245);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(35, 15);
            dateLabel.TabIndex = 10;
            dateLabel.Text = "Дата:";
            // 
            // datePicker
            // 
            datePicker.Format = DateTimePickerFormat.Short;
            datePicker.Location = new Point(150, 243);
            datePicker.Name = "datePicker";
            datePicker.Size = new Size(200, 23);
            datePicker.TabIndex = 11;
            // 
            // commentLabel
            // 
            commentLabel.AutoSize = true;
            commentLabel.Location = new Point(20, 280);
            commentLabel.Name = "commentLabel";
            commentLabel.Size = new Size(87, 15);
            commentLabel.TabIndex = 12;
            commentLabel.Text = "Комментарий:";
            // 
            // commentTextBox
            // 
            commentTextBox.Location = new Point(150, 278);
            commentTextBox.Multiline = true;
            commentTextBox.Name = "commentTextBox";
            commentTextBox.ScrollBars = ScrollBars.Vertical;
            commentTextBox.Size = new Size(200, 60);
            commentTextBox.TabIndex = 13;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.LightGreen;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.Location = new Point(150, 360);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(100, 30);
            saveButton.TabIndex = 14;
            saveButton.Text = "Сохранить";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += SaveButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.LightCoral;
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.Location = new Point(260, 360);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(100, 30);
            cancelButton.TabIndex = 15;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Click += CancelButton_Click;
            // 
            // TeacherGradeForm
            // 
            ClientSize = new Size(484, 398);
            Controls.Add(classLabel);
            Controls.Add(classCombo);
            Controls.Add(studentLabel);
            Controls.Add(studentCombo);
            Controls.Add(subjectLabel);
            Controls.Add(subjectCombo);
            Controls.Add(gradeLabel);
            Controls.Add(gradeNumeric);
            Controls.Add(typeLabel);
            Controls.Add(typeCombo);
            Controls.Add(dateLabel);
            Controls.Add(datePicker);
            Controls.Add(commentLabel);
            Controls.Add(commentTextBox);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TeacherGradeForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Оценка";
            ((System.ComponentModel.ISupportInitialize)gradeNumeric).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ComboBox classCombo;
        private System.Windows.Forms.ComboBox studentCombo;
        private System.Windows.Forms.ComboBox subjectCombo;
        private System.Windows.Forms.NumericUpDown gradeNumeric;
        private System.Windows.Forms.ComboBox typeCombo;
        private System.Windows.Forms.TextBox commentTextBox;
        private System.Windows.Forms.DateTimePicker datePicker;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;
        private Label classLabel;
        private Label studentLabel;
        private Label subjectLabel;
        private Label gradeLabel;
        private Label typeLabel;
        private Label dateLabel;
        private Label commentLabel;
    }
}
