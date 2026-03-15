namespace dnevnik.Forms.Parent
{
    partial class ParentAttendanceForm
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
            this.attendanceDataGrid = new System.Windows.Forms.DataGridView();
            this.childCombo = new System.Windows.Forms.ComboBox();
            this.statusFilterCombo = new System.Windows.Forms.ComboBox();
            this.fromDatePicker = new System.Windows.Forms.DateTimePicker();
            this.toDatePicker = new System.Windows.Forms.DateTimePicker();
            this.refreshButton = new System.Windows.Forms.Button();
            this.childLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.fromLabel = new System.Windows.Forms.Label();
            this.toLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.attendanceDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // attendanceDataGrid
            // 
            this.attendanceDataGrid.AllowUserToAddRows = false;
            this.attendanceDataGrid.AllowUserToDeleteRows = false;
            this.attendanceDataGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.attendanceDataGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.attendanceDataGrid.BackgroundColor = System.Drawing.Color.White;
            this.attendanceDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.attendanceDataGrid.Location = new System.Drawing.Point(20, 120);
            this.attendanceDataGrid.MultiSelect = false;
            this.attendanceDataGrid.Name = "attendanceDataGrid";
            this.attendanceDataGrid.ReadOnly = true;
            this.attendanceDataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.attendanceDataGrid.Size = new System.Drawing.Size(800, 400);
            this.attendanceDataGrid.TabIndex = 0;
            // 
            // childCombo
            // 
            this.childCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.childCombo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.childCombo.FormattingEnabled = true;
            this.childCombo.Location = new System.Drawing.Point(20, 40);
            this.childCombo.Name = "childCombo";
            this.childCombo.Size = new System.Drawing.Size(200, 25);
            this.childCombo.TabIndex = 1;
            this.childCombo.SelectedIndexChanged += new System.EventHandler(this.ChildCombo_SelectedIndexChanged);
            // 
            // statusFilterCombo
            // 
            this.statusFilterCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusFilterCombo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.statusFilterCombo.FormattingEnabled = true;
            this.statusFilterCombo.Location = new System.Drawing.Point(240, 40);
            this.statusFilterCombo.Name = "statusFilterCombo";
            this.statusFilterCombo.Size = new System.Drawing.Size(150, 25);
            this.statusFilterCombo.TabIndex = 2;
            this.statusFilterCombo.SelectedIndexChanged += new System.EventHandler(this.FilterCombo_SelectedIndexChanged);
            // 
            // fromDatePicker
            // 
            this.fromDatePicker.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.fromDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.fromDatePicker.Location = new System.Drawing.Point(410, 40);
            this.fromDatePicker.Name = "fromDatePicker";
            this.fromDatePicker.Size = new System.Drawing.Size(120, 25);
            this.fromDatePicker.TabIndex = 3;
            this.fromDatePicker.ValueChanged += new System.EventHandler(this.DatePicker_ValueChanged);
            // 
            // toDatePicker
            // 
            this.toDatePicker.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.toDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.toDatePicker.Location = new System.Drawing.Point(550, 40);
            this.toDatePicker.Name = "toDatePicker";
            this.toDatePicker.Size = new System.Drawing.Size(120, 25);
            this.toDatePicker.TabIndex = 4;
            this.toDatePicker.Value = new System.DateTime(2024, 10, 25, 0, 0, 0, 0);
            this.toDatePicker.ValueChanged += new System.EventHandler(this.DatePicker_ValueChanged);
            // 
            // refreshButton
            // 
            this.refreshButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.refreshButton.FlatAppearance.BorderSize = 0;
            this.refreshButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.refreshButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.refreshButton.ForeColor = System.Drawing.Color.White;
            this.refreshButton.Location = new System.Drawing.Point(690, 40);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(80, 25);
            this.refreshButton.TabIndex = 5;
            this.refreshButton.Text = "Обновить";
            this.refreshButton.UseVisualStyleBackColor = false;
            this.refreshButton.Click += new System.EventHandler(this.RefreshButton_Click);
            // 
            // childLabel
            // 
            this.childLabel.AutoSize = true;
            this.childLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.childLabel.Location = new System.Drawing.Point(20, 20);
            this.childLabel.Name = "childLabel";
            this.childLabel.Size = new System.Drawing.Size(60, 19);
            this.childLabel.TabIndex = 6;
            this.childLabel.Text = "Ребенок:";
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.statusLabel.Location = new System.Drawing.Point(240, 20);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(60, 19);
            this.statusLabel.TabIndex = 7;
            this.statusLabel.Text = "Статус:";
            // 
            // fromLabel
            // 
            this.fromLabel.AutoSize = true;
            this.fromLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.fromLabel.Location = new System.Drawing.Point(410, 20);
            this.fromLabel.Name = "fromLabel";
            this.fromLabel.Size = new System.Drawing.Size(20, 19);
            this.fromLabel.TabIndex = 8;
            this.fromLabel.Text = "С:";
            // 
            // toLabel
            // 
            this.toLabel.AutoSize = true;
            this.toLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.toLabel.Location = new System.Drawing.Point(550, 20);
            this.toLabel.Name = "toLabel";
            this.toLabel.Size = new System.Drawing.Size(20, 19);
            this.toLabel.TabIndex = 9;
            this.toLabel.Text = "По:";
            // 
            // ParentAttendanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(840, 550);
            this.Controls.Add(this.toLabel);
            this.Controls.Add(this.fromLabel);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.childLabel);
            this.Controls.Add(this.refreshButton);
            this.Controls.Add(this.toDatePicker);
            this.Controls.Add(this.fromDatePicker);
            this.Controls.Add(this.statusFilterCombo);
            this.Controls.Add(this.childCombo);
            this.Controls.Add(this.attendanceDataGrid);
            this.Name = "ParentAttendanceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Посещаемость ребенка";
            this.Load += new System.EventHandler(this.ParentAttendanceForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.attendanceDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView attendanceDataGrid;
        private System.Windows.Forms.ComboBox childCombo;
        private System.Windows.Forms.ComboBox statusFilterCombo;
        private System.Windows.Forms.DateTimePicker fromDatePicker;
        private System.Windows.Forms.DateTimePicker toDatePicker;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Label childLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label fromLabel;
        private System.Windows.Forms.Label toLabel;
    }
}
