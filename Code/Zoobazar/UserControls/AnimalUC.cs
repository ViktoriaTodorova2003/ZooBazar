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

namespace ZooBazaar.UserControls
{
    public partial class AnimalUC : UserControl
    {
        AnimalManager animalManager;
        bool hasAccess;

        public AnimalUC()
        {
            InitializeComponent();
           // this.animalManager = animalmanager;

            animalSearchBT.FlatStyle = FlatStyle.Flat;
            deleteAnimalBT.FlatStyle = FlatStyle.Flat;
            deleteAnimalBT.FlatAppearance.BorderColor = Color.FromArgb(240, 92, 108);
            addAnimalBT.FlatStyle = FlatStyle.Flat;
        }


        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            AnimalInfo animalInfo = new AnimalInfo(hasAccess, this.animalManager);
            animalInfo.Show();
        }

        private void deleteAnimalBT_Click(object sender, EventArgs e)
        {
            animalManager.RemoveAnimal(lbAnimals.Text);
            lbAnimals.Items.Clear();
            if (animalManager.GetAllAnimals() != null)
            {
                foreach (Animal a in animalManager.GetAllAnimals())
                {
                    lbAnimals.Items.Add(a.GetInfo());
                }
            }
        }

        private void addAnimalBT_Click(object sender, EventArgs e)
        {
            AddAnimal addAnimal = new AddAnimal(this.animalManager);
            addAnimal.Show();
        }

        private void animalSearchBT_Click(object sender, EventArgs e)
        {
            lbAnimals.Items.Clear();
            foreach (string s in animalManager.SearchAnimal(tbSearchBar.Text))
            {
                lbAnimals.Items.Add(s);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        public void SetAccess(bool access)
        {
            hasAccess = access;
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

        private void btnRefresh_Click(object sender, EventArgs e)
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

        private void lbAnimals_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            animalManager.SetSelectedAnimal(lbAnimals.Text);
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void tbSearchBar_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
