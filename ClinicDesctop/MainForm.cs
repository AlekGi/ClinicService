using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClinicDesctop
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void buttonClients_Click(object sender, EventArgs e)
        {
            FormClients newForm = new FormClients();
            newForm.ShowDialog();
        }

        private void buttonPets_Click(object sender, EventArgs e)
        {
            FormPets newForm = new FormPets();
            newForm.ShowDialog();
        }

        private void buttonConsultations_Click(object sender, EventArgs e)
        {
            FormConsultations newForm = new FormConsultations();
            newForm.ShowDialog();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
