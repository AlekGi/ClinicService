namespace ClinicDesctop
{
    partial class FormConsultations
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
            listViewConsultations = new ListView();
            columnHeaderId = new ColumnHeader();
            columnHeaderSurName = new ColumnHeader();
            columnHeaderFirstName = new ColumnHeader();
            columnHeaderNamePet = new ColumnHeader();
            columnConsultationDate = new ColumnHeader();
            deleteButton = new Button();
            process1 = new System.Diagnostics.Process();
            nameInput = new TextBox();
            surnameInput = new TextBox();
            namePetInput = new TextBox();
            addButton = new Button();
            nameLabel = new Label();
            surnameLabel = new Label();
            namePetLabel = new Label();
            birthdateInput = new DateTimePicker();
            consultationDateLabel = new Label();
            SuspendLayout();
            // 
            // listViewConsultations
            // 
            listViewConsultations.Columns.AddRange(new ColumnHeader[] { columnHeaderId, columnHeaderSurName, columnHeaderFirstName, columnHeaderNamePet, columnConsultationDate });
            listViewConsultations.FullRowSelect = true;
            listViewConsultations.GridLines = true;
            listViewConsultations.Location = new Point(12, 12);
            listViewConsultations.MultiSelect = false;
            listViewConsultations.Name = "listViewConsultations";
            listViewConsultations.Size = new Size(888, 309);
            listViewConsultations.TabIndex = 1;
            listViewConsultations.UseCompatibleStateImageBehavior = false;
            listViewConsultations.View = View.Details;
            listViewConsultations.SelectedIndexChanged += listViewConsultations_SelectedIndexChanged;
            // 
            // columnHeaderId
            // 
            columnHeaderId.Text = "#";
            // 
            // columnHeaderSurName
            // 
            columnHeaderSurName.Text = "Фамилия";
            columnHeaderSurName.Width = 150;
            // 
            // columnHeaderFirstName
            // 
            columnHeaderFirstName.Text = "Имя";
            columnHeaderFirstName.Width = 150;
            // 
            // columnHeaderNamePet
            // 
            columnHeaderNamePet.Text = "Кличка животного";
            columnHeaderNamePet.Width = 150;
            // 
            // columnConsultationDate
            // 
            columnConsultationDate.Text = "Дата приема";
            columnConsultationDate.Width = 150;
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
            // nameInput
            // 
            nameInput.Location = new Point(12, 346);
            nameInput.Margin = new Padding(3, 2, 3, 2);
            nameInput.Name = "nameInput";
            nameInput.Size = new Size(110, 23);
            nameInput.TabIndex = 7;
            // 
            // surnameInput
            // 
            surnameInput.Location = new Point(127, 346);
            surnameInput.Margin = new Padding(3, 2, 3, 2);
            surnameInput.Name = "surnameInput";
            surnameInput.Size = new Size(110, 23);
            surnameInput.TabIndex = 8;
            // 
            // namePetInput
            // 
            namePetInput.Location = new Point(242, 346);
            namePetInput.Margin = new Padding(3, 2, 3, 2);
            namePetInput.Name = "namePetInput";
            namePetInput.Size = new Size(110, 23);
            namePetInput.TabIndex = 9;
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
            nameLabel.Location = new Point(12, 328);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(31, 15);
            nameLabel.TabIndex = 13;
            nameLabel.Text = "Имя";
            // 
            // surnameLabel
            // 
            surnameLabel.AutoSize = true;
            surnameLabel.Location = new Point(127, 328);
            surnameLabel.Name = "surnameLabel";
            surnameLabel.Size = new Size(58, 15);
            surnameLabel.TabIndex = 14;
            surnameLabel.Text = "Фамилия";
            // 
            // namePetLabel
            // 
            namePetLabel.AutoSize = true;
            namePetLabel.Location = new Point(242, 328);
            namePetLabel.Name = "namePetLabel";
            namePetLabel.Size = new Size(112, 15);
            namePetLabel.TabIndex = 15;
            namePetLabel.Text = "Кличка Животного";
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
            // consultationDateLabel
            // 
            consultationDateLabel.AutoSize = true;
            consultationDateLabel.Location = new Point(472, 328);
            consultationDateLabel.Name = "consultationDateLabel";
            consultationDateLabel.Size = new Size(77, 15);
            consultationDateLabel.TabIndex = 16;
            consultationDateLabel.Text = "Дата приема";
            // 
            // FormConsultations
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(905, 373);
            Controls.Add(consultationDateLabel);
            Controls.Add(namePetLabel);
            Controls.Add(surnameLabel);
            Controls.Add(nameLabel);
            Controls.Add(addButton);
            Controls.Add(namePetInput);
            Controls.Add(surnameInput);
            Controls.Add(nameInput);
            Controls.Add(birthdateInput);
            Controls.Add(deleteButton);
            Controls.Add(listViewConsultations);
            Name = "FormConsultations";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Консультации";
            Load += formConsultations_Update;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView listViewConsultations;
        private Button btnUpdate;
        private ColumnHeader columnHeaderId;
        private ColumnHeader columnHeaderSurName;
        private ColumnHeader columnHeaderFirstName;
        private ColumnHeader columnHeaderNamePet;
        private Button btnDelete;
        private Button deleteButton;
        private ColumnHeader columnConsultationDate;
        private System.Diagnostics.Process process1;
        private TextBox surnameInput;
        private TextBox nameInput;
        private TextBox namePetInput;
        private Button addButton;
        private Label nameLabel;
        private Label namePetLabel;
        private Label surnameLabel;
        private TextBox textBox1;
        private Label label1;
        private Label consultationDateLabel;
        private DateTimePicker birthdateInput;
    }
}