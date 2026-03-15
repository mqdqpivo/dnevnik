namespace dnevnik.Forms.Admin
{
    partial class UserForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI Controls
        private System.Windows.Forms.ComboBox roleCombo;
        private System.Windows.Forms.ComboBox classCombo;
        private System.Windows.Forms.TextBox firstNameTextBox;
        private System.Windows.Forms.TextBox lastNameTextBox;
        private System.Windows.Forms.TextBox middleNameTextBox;
        private System.Windows.Forms.TextBox loginTextBox;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.TextBox phoneTextBox;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.CheckBox isActiveCheckBox;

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
            firstNameLabel = new Label();
            firstNameTextBox = new TextBox();
            lastNameLabel = new Label();
            lastNameTextBox = new TextBox();
            middleNameLabel = new Label();
            middleNameTextBox = new TextBox();
            loginLabel = new Label();
            loginTextBox = new TextBox();
            emailLabel = new Label();
            emailTextBox = new TextBox();
            phoneLabel = new Label();
            phoneTextBox = new TextBox();
            passwordLabel = new Label();
            passwordTextBox = new TextBox();
            roleLabel = new Label();
            roleCombo = new ComboBox();
            classLabel = new Label();
            classCombo = new ComboBox();
            isActiveLabel = new Label();
            isActiveCheckBox = new CheckBox();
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
            titleLabel.Size = new Size(350, 30);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Пользователь";
            // 
            // firstNameLabel
            // 
            firstNameLabel.Location = new Point(20, 70);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(120, 20);
            firstNameLabel.TabIndex = 1;
            firstNameLabel.Text = "Имя:";
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Location = new Point(150, 68);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.PlaceholderText = "Введите имя";
            firstNameTextBox.Size = new Size(200, 23);
            firstNameTextBox.TabIndex = 2;
            // 
            // lastNameLabel
            // 
            lastNameLabel.Location = new Point(20, 110);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(120, 20);
            lastNameLabel.TabIndex = 3;
            lastNameLabel.Text = "Фамилия:";
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Location = new Point(150, 108);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.PlaceholderText = "Введите фамилию";
            lastNameTextBox.Size = new Size(200, 23);
            lastNameTextBox.TabIndex = 4;
            // 
            // middleNameLabel
            // 
            middleNameLabel.Location = new Point(20, 150);
            middleNameLabel.Name = "middleNameLabel";
            middleNameLabel.Size = new Size(120, 20);
            middleNameLabel.TabIndex = 5;
            middleNameLabel.Text = "Отчество:";
            // 
            // middleNameTextBox
            // 
            middleNameTextBox.Location = new Point(150, 148);
            middleNameTextBox.Name = "middleNameTextBox";
            middleNameTextBox.PlaceholderText = "Введите отчество";
            middleNameTextBox.Size = new Size(200, 23);
            middleNameTextBox.TabIndex = 6;
            // 
            // loginLabel
            // 
            loginLabel.Location = new Point(20, 190);
            loginLabel.Name = "loginLabel";
            loginLabel.Size = new Size(120, 20);
            loginLabel.TabIndex = 7;
            loginLabel.Text = "Логин:";
            // 
            // loginTextBox
            // 
            loginTextBox.Location = new Point(150, 188);
            loginTextBox.Name = "loginTextBox";
            loginTextBox.PlaceholderText = "Введите логин";
            loginTextBox.Size = new Size(200, 23);
            loginTextBox.TabIndex = 8;
            // 
            // emailLabel
            // 
            emailLabel.Location = new Point(20, 230);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(120, 20);
            emailLabel.TabIndex = 9;
            emailLabel.Text = "Email:";
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(150, 228);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.PlaceholderText = "Введите email";
            emailTextBox.Size = new Size(200, 23);
            emailTextBox.TabIndex = 10;
            // 
            // phoneLabel
            // 
            phoneLabel.Location = new Point(20, 270);
            phoneLabel.Name = "phoneLabel";
            phoneLabel.Size = new Size(120, 20);
            phoneLabel.TabIndex = 11;
            phoneLabel.Text = "Телефон:";
            // 
            // phoneTextBox
            // 
            phoneTextBox.Location = new Point(150, 268);
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.PlaceholderText = "Введите телефон";
            phoneTextBox.Size = new Size(200, 23);
            phoneTextBox.TabIndex = 12;
            // 
            // passwordLabel
            // 
            passwordLabel.Location = new Point(20, 310);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(120, 20);
            passwordLabel.TabIndex = 13;
            passwordLabel.Text = "Пароль:";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(150, 308);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PasswordChar = '*';
            passwordTextBox.PlaceholderText = "Введите пароль";
            passwordTextBox.Size = new Size(200, 23);
            passwordTextBox.TabIndex = 14;
            // 
            // roleLabel
            // 
            roleLabel.Location = new Point(20, 350);
            roleLabel.Name = "roleLabel";
            roleLabel.Size = new Size(120, 20);
            roleLabel.TabIndex = 15;
            roleLabel.Text = "Роль:";
            // 
            // roleCombo
            // 
            roleCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            roleCombo.Location = new Point(150, 348);
            roleCombo.Name = "roleCombo";
            roleCombo.Size = new Size(200, 23);
            roleCombo.TabIndex = 16;
            // 
            // classLabel
            // 
            classLabel.Location = new Point(20, 390);
            classLabel.Name = "classLabel";
            classLabel.Size = new Size(120, 20);
            classLabel.TabIndex = 17;
            classLabel.Text = "Класс:";
            // 
            // classCombo
            // 
            classCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            classCombo.Location = new Point(150, 388);
            classCombo.Name = "classCombo";
            classCombo.Size = new Size(200, 23);
            classCombo.TabIndex = 18;
            // 
            // isActiveLabel
            // 
            isActiveLabel.Location = new Point(20, 430);
            isActiveLabel.Name = "isActiveLabel";
            isActiveLabel.Size = new Size(120, 20);
            isActiveLabel.TabIndex = 19;
            isActiveLabel.Text = "Активен:";
            // 
            // isActiveCheckBox
            // 
            isActiveCheckBox.Checked = true;
            isActiveCheckBox.CheckState = CheckState.Checked;
            isActiveCheckBox.Location = new Point(150, 430);
            isActiveCheckBox.Name = "isActiveCheckBox";
            isActiveCheckBox.Size = new Size(100, 20);
            isActiveCheckBox.TabIndex = 20;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.LightGreen;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.ForeColor = Color.Black;
            saveButton.Location = new Point(150, 480);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(100, 30);
            saveButton.TabIndex = 21;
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
            cancelButton.Location = new Point(260, 480);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(100, 30);
            cancelButton.TabIndex = 22;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Click += CancelButton_Click;
            // 
            // UserForm
            // 
            ClientSize = new Size(484, 533);
            Controls.Add(titleLabel);
            Controls.Add(firstNameLabel);
            Controls.Add(firstNameTextBox);
            Controls.Add(lastNameLabel);
            Controls.Add(lastNameTextBox);
            Controls.Add(middleNameLabel);
            Controls.Add(middleNameTextBox);
            Controls.Add(loginLabel);
            Controls.Add(loginTextBox);
            Controls.Add(emailLabel);
            Controls.Add(emailTextBox);
            Controls.Add(phoneLabel);
            Controls.Add(phoneTextBox);
            Controls.Add(passwordLabel);
            Controls.Add(passwordTextBox);
            Controls.Add(roleLabel);
            Controls.Add(roleCombo);
            Controls.Add(classLabel);
            Controls.Add(classCombo);
            Controls.Add(isActiveLabel);
            Controls.Add(isActiveCheckBox);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UserForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Пользователь";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Label firstNameLabel;
        private Label lastNameLabel;
        private Label middleNameLabel;
        private Label loginLabel;
        private Label emailLabel;
        private Label phoneLabel;
        private Label passwordLabel;
        private Label roleLabel;
        private Label classLabel;
        private Label isActiveLabel;
        private Button saveButton;
        private Button cancelButton;
    }
}