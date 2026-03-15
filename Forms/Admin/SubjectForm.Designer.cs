namespace dnevnik.Forms.Admin
{
    partial class SubjectForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI Controls
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox descriptionTextBox;
        private System.Windows.Forms.NumericUpDown yearNumeric;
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
            nameLabel = new Label();
            nameTextBox = new TextBox();
            descriptionLabel = new Label();
            descriptionTextBox = new TextBox();
            yearLabel = new Label();
            yearNumeric = new NumericUpDown();
            activeLabel = new Label();
            activeCheckBox = new CheckBox();
            saveButton = new Button();
            cancelButton = new Button();
            ((System.ComponentModel.ISupportInitialize)yearNumeric).BeginInit();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.Location = new Point(20, 20);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(350, 30);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Предмет";
            // 
            // nameLabel
            // 
            nameLabel.Location = new Point(20, 70);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(120, 20);
            nameLabel.TabIndex = 1;
            nameLabel.Text = "Название предмета:";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(150, 68);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.PlaceholderText = "Введите название предмета";
            nameTextBox.Size = new Size(200, 23);
            nameTextBox.TabIndex = 2;
            // 
            // descriptionLabel
            // 
            descriptionLabel.Location = new Point(20, 110);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(120, 20);
            descriptionLabel.TabIndex = 3;
            descriptionLabel.Text = "Описание:";
            // 
            // descriptionTextBox
            // 
            descriptionTextBox.Location = new Point(150, 108);
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.PlaceholderText = "Введите описание (необязательно)";
            descriptionTextBox.Size = new Size(200, 23);
            descriptionTextBox.TabIndex = 4;
            // 
            // yearLabel
            // 
            yearLabel.Location = new Point(20, 150);
            yearLabel.Name = "yearLabel";
            yearLabel.Size = new Size(120, 20);
            yearLabel.TabIndex = 5;
            yearLabel.Text = "Учебный год:";
            // 
            // yearNumeric
            // 
            yearNumeric.Location = new Point(150, 148);
            yearNumeric.Maximum = new decimal(new int[] { 2030, 0, 0, 0 });
            yearNumeric.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            yearNumeric.Name = "yearNumeric";
            yearNumeric.Size = new Size(200, 23);
            yearNumeric.TabIndex = 6;
            yearNumeric.Value = new decimal(new int[] { 2025, 0, 0, 0 });
            // 
            // activeLabel
            // 
            activeLabel.Location = new Point(20, 190);
            activeLabel.Name = "activeLabel";
            activeLabel.Size = new Size(120, 20);
            activeLabel.TabIndex = 7;
            activeLabel.Text = "Активен:";
            // 
            // activeCheckBox
            // 
            activeCheckBox.Checked = true;
            activeCheckBox.CheckState = CheckState.Checked;
            activeCheckBox.Location = new Point(150, 190);
            activeCheckBox.Name = "activeCheckBox";
            activeCheckBox.Size = new Size(100, 20);
            activeCheckBox.TabIndex = 8;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.LightGreen;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.ForeColor = Color.Black;
            saveButton.Location = new Point(150, 230);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(100, 30);
            saveButton.TabIndex = 9;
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
            cancelButton.Location = new Point(260, 230);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(100, 30);
            cancelButton.TabIndex = 10;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Click += CancelButton_Click;
            // 
            // SubjectForm
            // 
            ClientSize = new Size(384, 268);
            Controls.Add(titleLabel);
            Controls.Add(nameLabel);
            Controls.Add(nameTextBox);
            Controls.Add(descriptionLabel);
            Controls.Add(descriptionTextBox);
            Controls.Add(yearLabel);
            Controls.Add(yearNumeric);
            Controls.Add(activeLabel);
            Controls.Add(activeCheckBox);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SubjectForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Предмет";
            ((System.ComponentModel.ISupportInitialize)yearNumeric).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Label nameLabel;
        private Label descriptionLabel;
        private Label yearLabel;
        private Label activeLabel;
        private Button saveButton;
        private Button cancelButton;
    }
}