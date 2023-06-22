using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Forms;
using ZooBazaar.ModelBusinesslayer.Animals;
using ZooBazaar.ModelBusinesslayer.Jobs;
using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaar.UserControls
{
    public partial class AnimalUC : UserControl
    {
        AnimalManager animalManager;
        EmployeeManager employeeManager;
        BindingSource animals = new BindingSource();
        List<Employee> employees = new List<Employee>();
        bool hasAccess = true;

        public AnimalUC()
        {
            InitializeComponent();
            animalManager = new AnimalManager();
            employeeManager = new EmployeeManager();
            deleteAnimalBT.FlatStyle = FlatStyle.Flat;
            deleteAnimalBT.FlatAppearance.BorderColor = Color.FromArgb(240, 92, 108);
            addAnimalBT.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatStyle = FlatStyle.Flat;

            dataGridView1.ColumnCount = 4;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns[0].DataPropertyName = "Tag";
            dataGridView1.Columns[0].HeaderText = "Tag";
            dataGridView1.Columns[1].DataPropertyName = "Name";
            dataGridView1.Columns[1].HeaderText = "Name";
            dataGridView1.Columns[2].DataPropertyName = "Age";
            dataGridView1.Columns[2].HeaderText = "Age";
            dataGridView1.Columns[3].DataPropertyName = "Species";
            dataGridView1.Columns[3].HeaderText = "Species";

            btnRefresh_Click_1(new object(), new EventArgs());

            if (hasAccess == false)
            {
                addAnimalBT.Hide();
                deleteAnimalBT.Hide();
            }
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        public void SetAccess(bool access)
        {
            hasAccess = access;
        }

        private void addAnimalBT_Click_1(object sender, EventArgs e)
        {
            AddAnimal addAnimal = new AddAnimal(this.animalManager);
            addAnimal.Show();
        }

        private void deleteAnimalBT_Click_1(object sender, EventArgs e)
        {
            Animal selectedAnimal = (Animal)dataGridView1.SelectedRows[0].DataBoundItem;
            animalManager.RemoveAnimal(selectedAnimal.Name);
            btnRefresh_Click_1(sender, e);
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            if (!checkBox1.Checked)
            {
                animals.DataSource = animalManager.GetAnimals();
            }
            else
            {
                animals.DataSource = animalManager.GetAnimals(LoginManager.loggedInEmployee);
            }
            dataGridView1.DataSource = animals;
        }

        private void btnRefresh_Click_1(string searchTerm)
        {
            if (!checkBox1.Checked)
            {
                animals.DataSource = animalManager.GetAnimals(searchTerm);
            }
            else
            {
                animals.DataSource = animalManager.GetAnimals(searchTerm, LoginManager.loggedInEmployee);
            }
            dataGridView1.DataSource = animals;
        }

        private void AnimalUC_Load(object sender, EventArgs e)
        {
            btnRefresh_Click_1(sender, e);
        }

        private void tbSearchBar_TextChanged(object sender, EventArgs e)
        {
            btnRefresh_Click_1(tbSearchBar.Text);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox1.Checked)
            {
                // Now showing all animals
                checkBox1.Text = "View assigned";
                checkBox1.BackColor = Color.Gainsboro;

                btnRefresh_Click_1(sender, e);
            }
            else
            {
                // Now showing assigned animals
                checkBox1.Text = "View all";
                checkBox1.BackColor = Color.White;

                btnRefresh_Click_1(sender, e);
            }
        }
    }
}
