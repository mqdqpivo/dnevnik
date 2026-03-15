namespace dnevnik.Forms.Parent
{
    partial class ParentScheduleForm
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
            this.scheduleDataGrid = new System.Windows.Forms.DataGridView();
            this.childCombo = new System.Windows.Forms.ComboBox();
            this.dayFilterCombo = new System.Windows.Forms.ComboBox();
            this.refreshButton = new System.Windows.Forms.Button();
            this.childLabel = new System.Windows.Forms.Label();
            this.dayLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.scheduleDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // scheduleDataGrid
            // 
            this.scheduleDataGrid.AllowUserToAddRows = false;
            this.scheduleDataGrid.AllowUserToDeleteRows = false;
            this.scheduleDataGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.scheduleDataGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.scheduleDataGrid.BackgroundColor = System.Drawing.Color.White;
            this.scheduleDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.scheduleDataGrid.Location = new System.Drawing.Point(20, 120);
            this.scheduleDataGrid.MultiSelect = false;
            this.scheduleDataGrid.Name = "scheduleDataGrid";
            this.scheduleDataGrid.ReadOnly = true;
            this.scheduleDataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.scheduleDataGrid.Size = new System.Drawing.Size(800, 400);
            this.scheduleDataGrid.TabIndex = 0;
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
            // dayFilterCombo
            // 
            this.dayFilterCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.dayFilterCombo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dayFilterCombo.FormattingEnabled = true;
            this.dayFilterCombo.Location = new System.Drawing.Point(240, 40);
            this.dayFilterCombo.Name = "dayFilterCombo";
            this.dayFilterCombo.Size = new System.Drawing.Size(150, 25);
            this.dayFilterCombo.TabIndex = 2;
            this.dayFilterCombo.SelectedIndexChanged += new System.EventHandler(this.FilterCombo_SelectedIndexChanged);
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
            // childLabel
            // 
            this.childLabel.AutoSize = true;
            this.childLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.childLabel.Location = new System.Drawing.Point(20, 20);
            this.childLabel.Name = "childLabel";
            this.childLabel.Size = new System.Drawing.Size(60, 19);
            this.childLabel.TabIndex = 4;
            this.childLabel.Text = "Ребенок:";
            // 
            // dayLabel
            // 
            this.dayLabel.AutoSize = true;
            this.dayLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dayLabel.Location = new System.Drawing.Point(240, 20);
            this.dayLabel.Name = "dayLabel";
            this.dayLabel.Size = new System.Drawing.Size(80, 19);
            this.dayLabel.TabIndex = 5;
            this.dayLabel.Text = "День недели:";
            // 
            // ParentScheduleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(840, 550);
            this.Controls.Add(this.dayLabel);
            this.Controls.Add(this.childLabel);
            this.Controls.Add(this.refreshButton);
            this.Controls.Add(this.dayFilterCombo);
            this.Controls.Add(this.childCombo);
            this.Controls.Add(this.scheduleDataGrid);
            this.Name = "ParentScheduleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Расписание ребенка";
            this.Load += new System.EventHandler(this.ParentScheduleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.scheduleDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView scheduleDataGrid;
        private System.Windows.Forms.ComboBox childCombo;
        private System.Windows.Forms.ComboBox dayFilterCombo;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Label childLabel;
        private System.Windows.Forms.Label dayLabel;
    }
}
