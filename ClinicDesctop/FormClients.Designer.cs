using System.Drawing.Printing;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace ClinicDesctop
{
    partial class FormClients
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
            listViewClients = new ListView();
            columnHeaderId = new ColumnHeader();
            columnHeaderSurName = new ColumnHeader();
            columnHeaderFirstName = new ColumnHeader();
            columnHeaderPatronymic = new ColumnHeader();
            columnBirthDate = new ColumnHeader();
            deleteButton = new Button();
            process1 = new System.Diagnostics.Process();
            birthdateInput = new DateTimePicker();
            nameInput = new TextBox();
            surnameInput = new TextBox();
            patronymicInput = new TextBox();
            addButton = new Button();
            documentInput = new TextBox();
            documentLabel = new Label();
            nameLabel = new Label();
            surnameLabel = new Label();
            patronomycLabel = new Label();
            birthdateLabel = new Label();
            SuspendLayout();
            // 
            // listViewClients
            // 
            listViewClients.Columns.AddRange(new ColumnHeader[] { columnHeaderId, columnHeaderSurName, columnHeaderFirstName, columnHeaderPatronymic, columnBirthDate });
            listViewClients.FullRowSelect = true;
            listViewClients.GridLines = true;
            listViewClients.Location = new Point(12, 12);
            listViewClients.MultiSelect = false;
            listViewClients.Name = "listViewClients";
            listViewClients.Size = new Size(888, 309);
            listViewClients.TabIndex = 1;
            listViewClients.UseCompatibleStateImageBehavior = false;
            listViewClients.View = View.Details;
            listViewClients.SelectedIndexChanged += listViewClients_SelectedIndexChanged;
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
            // columnHeaderPatronymic
            // 
            columnHeaderPatronymic.Text = "Отчество";
            columnHeaderPatronymic.Width = 150;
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
            nameInput.Location = new Point(128, 346);
            nameInput.Margin = new Padding(3, 2, 3, 2);
            nameInput.Name = "nameInput";
            nameInput.Size = new Size(110, 23);
            nameInput.TabIndex = 7;
            // 
            // surnameInput
            // 
            surnameInput.Location = new Point(242, 346);
            surnameInput.Margin = new Padding(3, 2, 3, 2);
            surnameInput.Name = "surnameInput";
            surnameInput.Size = new Size(110, 23);
            surnameInput.TabIndex = 8;
            // 
            // patronymicInput
            // 
            patronymicInput.Location = new Point(357, 346);
            patronymicInput.Margin = new Padding(3, 2, 3, 2);
            patronymicInput.Name = "patronymicInput";
            patronymicInput.Size = new Size(110, 23);
            patronymicInput.TabIndex = 9;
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
            // documentInput
            // 
            documentInput.Location = new Point(13, 346);
            documentInput.Margin = new Padding(3, 2, 3, 2);
            documentInput.Name = "documentInput";
            documentInput.Size = new Size(110, 23);
            documentInput.TabIndex = 11;
            // 
            // documentLabel
            // 
            documentLabel.AutoSize = true;
            documentLabel.Location = new Point(13, 328);
            documentLabel.Name = "documentLabel";
            documentLabel.Size = new Size(61, 15);
            documentLabel.TabIndex = 12;
            documentLabel.Text = "Документ";
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(128, 328);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(31, 15);
            nameLabel.TabIndex = 13;
            nameLabel.Text = "Имя";
            // 
            // surnameLabel
            // 
            surnameLabel.AutoSize = true;
            surnameLabel.Location = new Point(242, 328);
            surnameLabel.Name = "surnameLabel";
            surnameLabel.Size = new Size(58, 15);
            surnameLabel.TabIndex = 14;
            surnameLabel.Text = "Фамилия";
            // 
            // patronomycLabel
            // 
            patronomycLabel.AutoSize = true;
            patronomycLabel.Location = new Point(357, 328);
            patronomycLabel.Name = "patronomycLabel";
            patronomycLabel.Size = new Size(58, 15);
            patronomycLabel.TabIndex = 15;
            patronomycLabel.Text = "Отчество";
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
            // FormClients
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(905, 373);
            Controls.Add(birthdateLabel);
            Controls.Add(patronomycLabel);
            Controls.Add(surnameLabel);
            Controls.Add(nameLabel);
            Controls.Add(documentLabel);
            Controls.Add(documentInput);
            Controls.Add(addButton);
            Controls.Add(patronymicInput);
            Controls.Add(surnameInput);
            Controls.Add(nameInput);
            Controls.Add(birthdateInput);
            Controls.Add(deleteButton);
            Controls.Add(listViewClients);
            Name = "FormClients";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Клиенты";
            Load += formClients_Update;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView listViewClients;
        private Button btnUpdate;
        private ColumnHeader columnHeaderId;
        private ColumnHeader columnHeaderSurName;
        private ColumnHeader columnHeaderFirstName;
        private ColumnHeader columnHeaderPatronymic;
        private Button btnDelete;
        private Button deleteButton;
        private ColumnHeader columnBirthDate;
        private System.Diagnostics.Process process1;
        private TextBox surnameInput;
        private TextBox nameInput;
        private DateTimePicker birthdateInput;
        private TextBox patronymicInput;
        private Button addButton;
        private Label documentLabel;
        private TextBox documentInput;
        private Label nameLabel;
        private Label birthdateLabel;
        private Label patronomycLabel;
        private Label surnameLabel;
    }
}