using ClinicServiceNamespace;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClinicDesctop
{
    public partial class FormConsultations : Form
    {
        public FormConsultations()
        {
            InitializeComponent();
        }
        private void formConsultations_Update(object sender, EventArgs e)
        {
            Form_Update();

        }

        private void listViewConsultations_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClinicClient clinicClient = new ClinicClient("http://localhost:5027/", new HttpClient());
            ListViewItem item = listViewConsultations.FocusedItem;
            // Реализация отображения консультаций
        }


        private void deleteButton_Click(object sender, EventArgs e)
        {
            ClinicClient clinicClient = new ClinicClient("http://localhost:5027/", new HttpClient());
            ListViewItem item = listViewConsultations.FocusedItem;
            // Реализация удаления консультации

        }



        private void Form_Update()
        {
            ClinicClient clinicClient = new ClinicClient("http://localhost:5027/", new HttpClient());
            ICollection<Client> clients = clinicClient.ClientGetAllAsync().Result;

            listViewConsultations.Items.Clear();
            // Реализация обновления формы консультаций
        }

        private void addButton_click(object sender, EventArgs e)
        {
            ClinicClient clinicClient = new ClinicClient("http://localhost:5027/", new HttpClient());
            ListViewItem focusedItem = listViewConsultations.FocusedItem;
            // Реализаци добавления консультации
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

