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
using ZooBazaar.Model__Business_layer_.Animals;
using ZooBazaar.Model__Business_layer_.Users;

namespace ZooBazaar.UserControls
{
    public partial class AnimalUC : UserControl
    {
        AnimalManager animalManager;
        EmployeeManager employeeManager;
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
            assignedToCB.DisplayMember = "Name";

            if (hasAccess == false)
            {
                addAnimalBT.Hide();
                deleteAnimalBT.Hide();
            }

            assignedToCB.Items.Add("Everyone");
            assignedToCB.Items.Add("No one");
            foreach (Employee employee in employeeManager.GetEmployees())
            {
                assignedToCB.Items.Add(employee);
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
            animalManager.RemoveAnimal(lbAnimals.Text);
            btnRefresh_Click_1(sender, e);
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            lbAnimals.Items.Clear();
            tbSearchBar.Text = "";
            if (animalManager.GetAllAnimals() != null)
            {
                foreach (Animal a in animalManager.GetAllAnimals())
                {
                    lbAnimals.Items.Add(a.GetInfo());
                }
            }
        }

        private void lbAnimals_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lbAnimals_DoubleClick(object sender, EventArgs e)
        {

        }

        private void lbAnimals_MouseDoubleClick_1(object sender, MouseEventArgs e)
        {
            animalManager.SetSelectedAnimal(lbAnimals.Text);
            AnimalInfo animalInfo = new AnimalInfo(hasAccess, this.animalManager);
            animalInfo.Show();
        }

        private void AnimalUC_Load(object sender, EventArgs e)
        {
            lbAnimals.Items.Clear();
            if (animalManager.GetAllAnimals() != null)
            {
                foreach (Animal a in animalManager.GetAllAnimals())
                {
                    lbAnimals.Items.Add(a.GetInfo());
                }
            }
        }

        private void tbSearchBar_TextChanged(object sender, EventArgs e)
        {
            lbAnimals.Items.Clear();
            foreach (string s in animalManager.SearchAnimal(tbSearchBar.Text))
            {
                lbAnimals.Items.Add(s);
            }
        }

        private void assignedToCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Employee employee = (Employee)assignedToCB.SelectedItem;
                lbAnimals.Items.Clear();
                tbSearchBar.Text = "";
                if (animalManager.GetAllAnimals() != null)
                {
                    foreach (Animal a in animalManager.GetAssignedAnimals(employee))
                    {
                        lbAnimals.Items.Add(a.GetInfo());
                    }
                }
            }
            catch (InvalidCastException)
            {
                if ((string)assignedToCB.SelectedItem == "Everyone")
                {
                    lbAnimals.Items.Clear();
                    btnRefresh_Click_1(sender, e);
                }
                else if ((string)assignedToCB.SelectedItem == "No one")
                {
                    lbAnimals.Items.Clear();
                    tbSearchBar.Text = "";
                    if (animalManager.GetAllAnimals() != null)
                    {
                        foreach (Animal a in animalManager.GetUnassignedAnimals())
                        {
                            lbAnimals.Items.Add(a.GetInfo());
                        }
                    }
                }
            }

        }
    }
}
