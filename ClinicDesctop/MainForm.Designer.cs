namespace ClinicDesctop
{
    partial class MainForm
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
            buttonClients = new Button();
            buttonPets = new Button();
            buttonConsultations = new Button();
            buttonExit = new Button();
            SuspendLayout();
            // 
            // buttonClients
            // 
            buttonClients.AutoSize = true;
            buttonClients.BackColor = SystemColors.ActiveCaption;
            buttonClients.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonClients.Location = new Point(125, 15);
            buttonClients.Name = "buttonClients";
            buttonClients.Size = new Size(338, 76);
            buttonClients.TabIndex = 2;
            buttonClients.Text = "Клиенты";
            buttonClients.UseVisualStyleBackColor = false;
            buttonClients.Click += buttonClients_Click;
            // 
            // buttonPets
            // 
            buttonPets.AutoSize = true;
            buttonPets.BackColor = SystemColors.ActiveCaption;
            buttonPets.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonPets.Location = new Point(125, 97);
            buttonPets.Name = "buttonPets";
            buttonPets.Size = new Size(338, 76);
            buttonPets.TabIndex = 3;
            buttonPets.Text = "Животные";
            buttonPets.UseVisualStyleBackColor = false;
            buttonPets.Click += buttonPets_Click;
            // 
            // buttonConsultations
            // 
            buttonConsultations.AutoSize = true;
            buttonConsultations.BackColor = SystemColors.ActiveCaption;
            buttonConsultations.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonConsultations.Location = new Point(125, 179);
            buttonConsultations.Name = "buttonConsultations";
            buttonConsultations.Size = new Size(338, 76);
            buttonConsultations.TabIndex = 4;
            buttonConsultations.Text = "Консультации";
            buttonConsultations.UseVisualStyleBackColor = false;
            buttonConsultations.Click += buttonConsultations_Click;
            // 
            // buttonExit
            // 
            buttonExit.AutoSize = true;
            buttonExit.BackColor = SystemColors.ActiveCaption;
            buttonExit.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonExit.Location = new Point(185, 261);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(220, 50);
            buttonExit.TabIndex = 5;
            buttonExit.Text = "Выход";
            buttonExit.UseVisualStyleBackColor = false;
            buttonExit.Click += buttonExit_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(584, 322);
            Controls.Add(buttonExit);
            Controls.Add(buttonConsultations);
            Controls.Add(buttonPets);
            Controls.Add(buttonClients);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Моя Клиника";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonClients;
        private Button buttonPets;
        private Button buttonConsultations;
        private Button buttonExit;
    }
}