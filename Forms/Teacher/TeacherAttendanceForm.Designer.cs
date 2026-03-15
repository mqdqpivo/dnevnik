namespace dnevnik.Forms.Teacher
{
    partial class TeacherAttendanceForm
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
            this.SuspendLayout();

            // Настройка формы
            this.Size = new System.Drawing.Size(600, 500);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Отметка посещаемости";

            // Заголовок
            var titleLabel = new System.Windows.Forms.Label();
            titleLabel.Text = "Отметка посещаемости";
            titleLabel.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            titleLabel.ForeColor = System.Drawing.Color.DarkBlue;
            titleLabel.Location = new System.Drawing.Point(20, 20);
            titleLabel.Size = new System.Drawing.Size(400, 30);
            titleLabel.AutoSize = true;

            // DataGridView для учеников
            studentsDataGrid = new System.Windows.Forms.DataGridView();
            studentsDataGrid.Location = new System.Drawing.Point(20, 60);
            studentsDataGrid.Size = new System.Drawing.Size(540, 350);
            studentsDataGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            studentsDataGrid.AllowUserToAddRows = false;
            studentsDataGrid.AllowUserToDeleteRows = false;
            studentsDataGrid.ReadOnly = false;
            studentsDataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            studentsDataGrid.BackgroundColor = System.Drawing.Color.White;
            studentsDataGrid.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            studentsDataGrid.RowHeadersVisible = false;

            // Добавляем колонки
            studentsDataGrid.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                Name = "StudentId",
                HeaderText = "ID",
                Visible = false
            });

            studentsDataGrid.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                Name = "StudentName",
                HeaderText = "Ученик",
                ReadOnly = true,
                Width = 200
            });

            studentsDataGrid.Columns.Add(new System.Windows.Forms.DataGridViewComboBoxColumn
            {
                Name = "Status",
                HeaderText = "Статус",
                DataSource = new[] { "Присутствовал", "Отсутствовал", "Опоздал" },
                Width = 120
            });

            studentsDataGrid.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                Name = "Reason",
                HeaderText = "Причина отсутствия",
                Width = 200
            });

            // Кнопки
            saveButton = new System.Windows.Forms.Button();
            saveButton.Text = "Сохранить";
            saveButton.Location = new System.Drawing.Point(200, 420);
            saveButton.Size = new System.Drawing.Size(100, 30);
            saveButton.BackColor = System.Drawing.Color.LightGreen;
            saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Click += SaveButton_Click;

            cancelButton = new System.Windows.Forms.Button();
            cancelButton.Text = "Отмена";
            cancelButton.Location = new System.Drawing.Point(310, 420);
            cancelButton.Size = new System.Drawing.Size(100, 30);
            cancelButton.BackColor = System.Drawing.Color.LightCoral;
            cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.Click += CancelButton_Click;

            // Добавляем элементы
            this.Controls.Add(titleLabel);
            this.Controls.Add(studentsDataGrid);
            this.Controls.Add(saveButton);
            this.Controls.Add(cancelButton);

            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView studentsDataGrid;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;
    }
}
