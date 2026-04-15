namespace ClinicDesctop
{
    partial class FormPets
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            listViewPets = new ListView();
            columnHeaderId = new ColumnHeader();
            columnHeaderNamePet = new ColumnHeader();
            columnHeaderFirstName = new ColumnHeader();
            columnHeaderSurName = new ColumnHeader();
            columnBirthDate = new ColumnHeader();
            deleteButton = new Button();
            process1 = new System.Diagnostics.Process();
            birthdateInput = new DateTimePicker();
            nameInput = new TextBox();
            addButton = new Button();
            nameLabel = new Label();
            birthdateLabel = new Label();
            clientLabel = new Label();
            comboBox1 = new ComboBox();
            clientBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)clientBindingSource).BeginInit();
            SuspendLayout();
            // 
            // listViewPets
            // 
            listViewPets.Columns.AddRange(new ColumnHeader[] { columnHeaderId, columnHeaderNamePet, columnBirthDate, columnHeaderFirstName, columnHeaderSurName });
            listViewPets.FullRowSelect = true;
            listViewPets.GridLines = true;
            listViewPets.Location = new Point(12, 12);
            listViewPets.MultiSelect = false;
            listViewPets.Name = "listViewPets";
            listViewPets.Size = new Size(888, 309);
            listViewPets.TabIndex = 1;
            listViewPets.UseCompatibleStateImageBehavior = false;
            listViewPets.View = View.Details;
            listViewPets.SelectedIndexChanged += listViewPets_SelectedIndexChanged;
            // 
            // columnHeaderId
            // 
            columnHeaderId.Text = "#";
            // 
            // columnHeaderNamePet
            // 
            columnHeaderNamePet.Text = "Кличка";
            columnHeaderNamePet.Width = 150;
            // 
            // columnHeaderFirstName
            // 
            columnHeaderFirstName.Text = "Имя";
            columnHeaderFirstName.Width = 150;
            // 
            // columnHeaderSurName
            // 
            columnHeaderSurName.Text = "Фамилия";
            columnHeaderSurName.Width = 150;
            // 
            // columnBirthDate
            // 
            columnBirthDate.Text = "Дата рождения";
            columnBirthDate.Width = 150;
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.Firebrick;
            deleteButton.Location = new Point(839, 328);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(61, 41);
            deleteButton.TabIndex = 5;
            deleteButton.Text = "Удалить";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // process1
            // 
            process1.StartInfo.CreateNewProcessGroup = false;
            process1.StartInfo.Domain = "";
            process1.StartInfo.LoadUserProfile = false;
            process1.StartInfo.Password = null;
            process1.StartInfo.StandardErrorEncoding = null;
            process1.StartInfo.StandardInputEncoding = null;
            process1.StartInfo.StandardOutputEncoding = null;
            process1.StartInfo.UseCredentialsForNetworkingOnly = false;
            process1.StartInfo.UserName = "";
            process1.SynchronizingObject = this;
            // 
            // birthdateInput
            // 
            birthdateInput.Location = new Point(472, 346);
            birthdateInput.Margin = new Padding(3, 2, 3, 2);
            birthdateInput.MinDate = new DateTime(1900, 1, 1, 0, 0, 0, 0);
            birthdateInput.Name = "birthdateInput";
            birthdateInput.Size = new Size(211, 23);
            birthdateInput.TabIndex = 6;
            // 
            // nameInput
            // 
            nameInput.Location = new Point(14, 346);
            nameInput.Margin = new Padding(3, 2, 3, 2);
            nameInput.Name = "nameInput";
            nameInput.Size = new Size(110, 23);
            nameInput.TabIndex = 7;
            // 
            // addButton
            // 
            addButton.BackColor = SystemColors.ActiveCaption;
            addButton.Location = new Point(689, 328);
            addButton.Name = "addButton";
            addButton.Size = new Size(144, 42);
            addButton.TabIndex = 10;
            addButton.Text = "Добавить";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_click;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(14, 328);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(47, 15);
            nameLabel.TabIndex = 13;
            nameLabel.Text = "Кличка";
            // 
            // birthdateLabel
            // 
            birthdateLabel.AutoSize = true;
            birthdateLabel.Location = new Point(472, 328);
            birthdateLabel.Name = "birthdateLabel";
            birthdateLabel.Size = new Size(90, 15);
            birthdateLabel.TabIndex = 16;
            birthdateLabel.Text = "Дата рождения";
            // 
            // clientLabel
            // 
            clientLabel.AutoSize = true;
            clientLabel.Location = new Point(130, 328);
            clientLabel.Name = "clientLabel";
            clientLabel.Size = new Size(46, 15);
            clientLabel.TabIndex = 18;
            clientLabel.Text = "Клиент";
            // 
            // comboBox1
            // 
            comboBox1.DataSource = clientBindingSource;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(130, 346);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(110, 23);
            comboBox1.TabIndex = 19;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // clientBindingSource
            // 
            clientBindingSource.DataSource = typeof(ClinicService.Models.Client);
            clientBindingSource.CurrentChanged += clientBindingSource_CurrentChanged;
            // 
            // FormPets
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(905, 373);
            Controls.Add(comboBox1);
            Controls.Add(clientLabel);
            Controls.Add(birthdateLabel);
            Controls.Add(nameLabel);
            Controls.Add(addButton);
            Controls.Add(nameInput);
            Controls.Add(birthdateInput);
            Controls.Add(deleteButton);
            Controls.Add(listViewPets);
            Name = "FormPets";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Животные";
            Load += formPets_Update;
            ((System.ComponentModel.ISupportInitialize)clientBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView listViewPets;
        private Button btnUpdate;
        private ColumnHeader columnHeaderId;
        private ColumnHeader columnHeaderNamePet;
        private ColumnHeader columnHeaderFirstName;
        private ColumnHeader columnHeaderSurName;
        private Button btnDelete;
        private Button deleteButton;
        private ColumnHeader columnBirthDate;
        private System.Diagnostics.Process process1;
        private TextBox nameInput;
        private DateTimePicker birthdateInput;
        private Button addButton;
        private Label nameLabel;
        private Label birthdateLabel;
        private Label clientLabel;
        private ComboBox comboBox1;
        private BindingSource clientBindingSource;
    }
}