namespace dnevnik.Forms.Parent
{
    partial class ParentNotificationsForm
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
            this.notificationsDataGrid = new System.Windows.Forms.DataGridView();
            this.childCombo = new System.Windows.Forms.ComboBox();
            this.typeFilterCombo = new System.Windows.Forms.ComboBox();
            this.statusFilterCombo = new System.Windows.Forms.ComboBox();
            this.markAsReadButton = new System.Windows.Forms.Button();
            this.childLabel = new System.Windows.Forms.Label();
            this.typeLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.notificationsDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // notificationsDataGrid
            // 
            this.notificationsDataGrid.AllowUserToAddRows = false;
            this.notificationsDataGrid.AllowUserToDeleteRows = false;
            this.notificationsDataGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.notificationsDataGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.notificationsDataGrid.BackgroundColor = System.Drawing.Color.White;
            this.notificationsDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.notificationsDataGrid.Location = new System.Drawing.Point(20, 120);
            this.notificationsDataGrid.MultiSelect = false;
            this.notificationsDataGrid.Name = "notificationsDataGrid";
            this.notificationsDataGrid.ReadOnly = true;
            this.notificationsDataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.notificationsDataGrid.Size = new System.Drawing.Size(800, 400);
            this.notificationsDataGrid.TabIndex = 0;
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
            // statusFilterCombo
            // 
            this.statusFilterCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusFilterCombo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.statusFilterCombo.FormattingEnabled = true;
            this.statusFilterCombo.Location = new System.Drawing.Point(410, 40);
            this.statusFilterCombo.Name = "statusFilterCombo";
            this.statusFilterCombo.Size = new System.Drawing.Size(150, 25);
            this.statusFilterCombo.TabIndex = 3;
            this.statusFilterCombo.SelectedIndexChanged += new System.EventHandler(this.FilterCombo_SelectedIndexChanged);
            // 
            // markAsReadButton
            // 
            this.markAsReadButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.markAsReadButton.FlatAppearance.BorderSize = 0;
            this.markAsReadButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.markAsReadButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.markAsReadButton.ForeColor = System.Drawing.Color.White;
            this.markAsReadButton.Location = new System.Drawing.Point(580, 40);
            this.markAsReadButton.Name = "markAsReadButton";
            this.markAsReadButton.Size = new System.Drawing.Size(180, 25);
            this.markAsReadButton.TabIndex = 4;
            this.markAsReadButton.Text = "Отметить как прочитанное";
            this.markAsReadButton.UseVisualStyleBackColor = false;
            this.markAsReadButton.Click += new System.EventHandler(this.MarkAsReadButton_Click);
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
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.statusLabel.Location = new System.Drawing.Point(410, 20);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(60, 19);
            this.statusLabel.TabIndex = 7;
            this.statusLabel.Text = "Статус:";
            // 
            // ParentNotificationsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(840, 550);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.typeLabel);
            this.Controls.Add(this.childLabel);
            this.Controls.Add(this.markAsReadButton);
            this.Controls.Add(this.statusFilterCombo);
            this.Controls.Add(this.typeFilterCombo);
            this.Controls.Add(this.childCombo);
            this.Controls.Add(this.notificationsDataGrid);
            this.Name = "ParentNotificationsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Уведомления ребенка";
            this.Load += new System.EventHandler(this.ParentNotificationsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.notificationsDataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView notificationsDataGrid;
        private System.Windows.Forms.ComboBox childCombo;
        private System.Windows.Forms.ComboBox typeFilterCombo;
        private System.Windows.Forms.ComboBox statusFilterCombo;
        private System.Windows.Forms.Button markAsReadButton;
        private System.Windows.Forms.Label childLabel;
        private System.Windows.Forms.Label typeLabel;
        private System.Windows.Forms.Label statusLabel;
    }
}
