namespace dnevnik.Forms.Parent
{
    partial class ParentDiaryForm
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
            this.gradesDataGrid = new System.Windows.Forms.DataGridView();
            this.childCombo = new System.Windows.Forms.ComboBox();
            this.subjectFilterCombo = new System.Windows.Forms.ComboBox();
            this.gradeFilterCombo = new System.Windows.Forms.ComboBox();
            this.refreshButton = new System.Windows.Forms.Button();
            this.childLabel = new System.Windows.Forms.Label();
            this.subjectLabel = new System.Windows.Forms.Label();
            this.gradeLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gradesDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // gradesDataGrid
            // 
            this.gradesDataGrid.AllowUserToAddRows = false;
            this.gradesDataGrid.AllowUserToDeleteRows = false;
            this.gradesDataGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gradesDataGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gradesDataGrid.BackgroundColor = System.Drawing.Color.White;
            this.gradesDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gradesDataGrid.Location = new System.Drawing.Point(20, 120);
            this.gradesDataGrid.MultiSelect = false;
            this.gradesDataGrid.Name = "gradesDataGrid";
            this.gradesDataGrid.ReadOnly = true;
            this.gradesDataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gradesDataGrid.Size = new System.Drawing.Size(800, 400);
            this.gradesDataGrid.TabIndex = 0;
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
            // subjectFilterCombo
            // 
            this.subjectFilterCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.subjectFilterCombo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.subjectFilterCombo.FormattingEnabled = true;
            this.subjectFilterCombo.Location = new System.Drawing.Point(240, 40);
            this.subjectFilterCombo.Name = "subjectFilterCombo";
            this.subjectFilterCombo.Size = new System.Drawing.Size(150, 25);
            this.subjectFilterCombo.TabIndex = 2;
            this.subjectFilterCombo.SelectedIndexChanged += new System.EventHandler(this.FilterCombo_SelectedIndexChanged);
            // 
            // gradeFilterCombo
            // 
            this.gradeFilterCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.gradeFilterCombo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.gradeFilterCombo.FormattingEnabled = true;
            this.gradeFilterCombo.Location = new System.Drawing.Point(410, 40);
            this.gradeFilterCombo.Name = "gradeFilterCombo";
            this.gradeFilterCombo.Size = new System.Drawing.Size(100, 25);
            this.gradeFilterCombo.TabIndex = 3;
            this.gradeFilterCombo.SelectedIndexChanged += new System.EventHandler(this.FilterCombo_SelectedIndexChanged);
            // 
            // refreshButton
            // 
            this.refreshButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.refreshButton.FlatAppearance.BorderSize = 0;
            this.refreshButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.refreshButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.refreshButton.ForeColor = System.Drawing.Color.White;
            this.refreshButton.Location = new System.Drawing.Point(530, 40);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(80, 25);
            this.refreshButton.TabIndex = 4;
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
            this.childLabel.TabIndex = 5;
            this.childLabel.Text = "Ребенок:";
            // 
            // subjectLabel
            // 
            this.subjectLabel.AutoSize = true;
            this.subjectLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.subjectLabel.Location = new System.Drawing.Point(240, 20);
            this.subjectLabel.Name = "subjectLabel";
            this.subjectLabel.Size = new System.Drawing.Size(60, 19);
            this.subjectLabel.TabIndex = 6;
            this.subjectLabel.Text = "Предмет:";
            // 
            // gradeLabel
            // 
            this.gradeLabel.AutoSize = true;
            this.gradeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.gradeLabel.Location = new System.Drawing.Point(410, 20);
            this.gradeLabel.Name = "gradeLabel";
            this.gradeLabel.Size = new System.Drawing.Size(60, 19);
            this.gradeLabel.TabIndex = 7;
            this.gradeLabel.Text = "Оценка:";
            // 
            // ParentDiaryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(840, 550);
            this.Controls.Add(this.gradeLabel);
            this.Controls.Add(this.subjectLabel);
            this.Controls.Add(this.childLabel);
            this.Controls.Add(this.refreshButton);
            this.Controls.Add(this.gradeFilterCombo);
            this.Controls.Add(this.subjectFilterCombo);
            this.Controls.Add(this.childCombo);
            this.Controls.Add(this.gradesDataGrid);
            this.Name = "ParentDiaryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Дневник ребенка";
            this.Load += new System.EventHandler(this.ParentDiaryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gradesDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gradesDataGrid;
        private System.Windows.Forms.ComboBox childCombo;
        private System.Windows.Forms.ComboBox subjectFilterCombo;
        private System.Windows.Forms.ComboBox gradeFilterCombo;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Label childLabel;
        private System.Windows.Forms.Label subjectLabel;
        private System.Windows.Forms.Label gradeLabel;
    }
}
