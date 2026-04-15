using ClinicServiceNamespace;

namespace ClinicDesctop
{
    public partial class FormPets : Form
    {
        public FormPets()
        {
            InitializeComponent();
        }
        private void formPets_Update(object sender, EventArgs e)
        {
            Form_Update();

        }

        private void listViewPets_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClinicClient clinicClient = new ClinicClient("http://localhost:5027/", new HttpClient());
            ListViewItem item = listViewPets.FocusedItem;
            // Реализация отображения списка животных
        }


        private void deleteButton_Click(object sender, EventArgs e)
        {
            ClinicClient clinicClient = new ClinicClient("http://localhost:5027/", new HttpClient());
            ListViewItem item = listViewPets.FocusedItem;
            // Реализация удаления животного из базы

        }



        private void Form_Update()
        {
            ClinicClient clinicClient = new ClinicClient("http://localhost:5027/", new HttpClient());
            ICollection<Client> clients = clinicClient.ClientGetAllAsync().Result;

            listViewPets.Items.Clear();
            // Реализация обновления животного в базе
        }

        private void addButton_click(object sender, EventArgs e)
        {
            ClinicClient clinicClient = new ClinicClient("http://localhost:5027/", new HttpClient());
            ListViewItem focusedItem = listViewPets.FocusedItem;
            // Реализация добавления животного в базу
        }

        private void buttonPets_Click(object sender, EventArgs e)
        {
            FormPets newForm = new FormPets();
            newForm.ShowDialog();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void clientBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            ClinicClient client = (ClinicClient)sender;
            client.ClientGetAllAsync().Wait();
        }
    }
}

