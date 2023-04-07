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
        bool hasAccess = true;

        public AnimalUC()
        {
            InitializeComponent();
            animalManager = new AnimalManager();
            deleteAnimalBT.FlatStyle = FlatStyle.Flat;
            deleteAnimalBT.FlatAppearance.BorderColor = Color.FromArgb(240, 92, 108);
            addAnimalBT.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatStyle = FlatStyle.Flat;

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

		private void btnStatus_Click(object sender, EventArgs e)
		{
            animalManager.SetSelectedAnimal(lbAnimals.Text);
			AnimalStatus animalStatus = new AnimalStatus(this.animalManager);
			animalStatus.Show();

		}
	}
}
