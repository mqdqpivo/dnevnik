namespace dnevnik.Forms.Parent
{
    partial class ParentReportsForm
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
            this.reportsDataGrid = new System.Windows.Forms.DataGridView();
            this.childCombo = new System.Windows.Forms.ComboBox();
            this.typeFilterCombo = new System.Windows.Forms.ComboBox();
            this.refreshButton = new System.Windows.Forms.Button();
            this.viewReportButton = new System.Windows.Forms.Button();
            this.childLabel = new System.Windows.Forms.Label();
            this.typeLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.reportsDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // reportsDataGrid
            // 
            this.reportsDataGrid.AllowUserToAddRows = false;
            this.reportsDataGrid.AllowUserToDeleteRows = false;
            this.reportsDataGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.reportsDataGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.reportsDataGrid.BackgroundColor = System.Drawing.Color.White;
            this.reportsDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.reportsDataGrid.Location = new System.Drawing.Point(20, 120);
            this.reportsDataGrid.MultiSelect = false;
            this.reportsDataGrid.Name = "reportsDataGrid";
            this.reportsDataGrid.ReadOnly = true;
            this.reportsDataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.reportsDataGrid.Size = new System.Drawing.Size(800, 400);
            this.reportsDataGrid.TabIndex = 0;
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
            // typeFilterCombo
            // 
            this.typeFilterCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.typeFilterCombo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.typeFilterCombo.FormattingEnabled = true;
            this.typeFilterCombo.Location = new System.Drawing.Point(240, 40);
            this.typeFilterCombo.Name = "typeFilterCombo";
            this.typeFilterCombo.Size = new System.Drawing.Size(150, 25);
            this.typeFilterCombo.TabIndex = 2;
            this.typeFilterCombo.SelectedIndexChanged += new System.EventHandler(this.FilterCombo_SelectedIndexChanged);
            // 
            // refreshButton
            // 
            this.refreshButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.refreshButton.FlatAppearance.BorderSize = 0;
            this.refreshButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.refreshButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.refreshButton.ForeColor = System.Drawing.Color.White;
            this.refreshButton.Location = new System.Drawing.Point(410, 40);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(80, 25);
            this.refreshButton.TabIndex = 3;
            this.refreshButton.Text = "Обновить";
            this.refreshButton.UseVisualStyleBackColor = false;
            this.refreshButton.Click += new System.EventHandler(this.RefreshButton_Click);
            // 
            // viewReportButton
            // 
            this.viewReportButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.viewReportButton.FlatAppearance.BorderSize = 0;
            this.viewReportButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.viewReportButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.viewReportButton.ForeColor = System.Drawing.Color.White;
            this.viewReportButton.Location = new System.Drawing.Point(510, 40);
            this.viewReportButton.Name = "viewReportButton";
            this.viewReportButton.Size = new System.Drawing.Size(120, 25);
            this.viewReportButton.TabIndex = 4;
            this.viewReportButton.Text = "Просмотреть отчет";
            this.viewReportButton.UseVisualStyleBackColor = false;
            this.viewReportButton.Click += new System.EventHandler(this.ViewReportButton_Click);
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
            // typeLabel
            // 
            this.typeLabel.AutoSize = true;
            this.typeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.typeLabel.Location = new System.Drawing.Point(240, 20);
            this.typeLabel.Name = "typeLabel";
            this.typeLabel.Size = new System.Drawing.Size(40, 19);
            this.typeLabel.TabIndex = 6;
            this.typeLabel.Text = "Тип:";
            // 
            // ParentReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(840, 550);
            this.Controls.Add(this.typeLabel);
            this.Controls.Add(this.childLabel);
            this.Controls.Add(this.viewReportButton);
            this.Controls.Add(this.refreshButton);
            this.Controls.Add(this.typeFilterCombo);
            this.Controls.Add(this.childCombo);
            this.Controls.Add(this.reportsDataGrid);
            this.Name = "ParentReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Отчеты по ребенку";
            this.Load += new System.EventHandler(this.ParentReportsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.reportsDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView reportsDataGrid;
        private System.Windows.Forms.ComboBox childCombo;
        private System.Windows.Forms.ComboBox typeFilterCombo;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Button viewReportButton;
        private System.Windows.Forms.Label childLabel;
        private System.Windows.Forms.Label typeLabel;
    }
}
