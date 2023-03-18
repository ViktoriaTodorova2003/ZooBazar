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
        public AnimalUC( AnimalManager animalManager)
        {
            InitializeComponent();
            this.animalManager = animalManager;
            //lbAnimals.Items.Clear();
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
            AnimalInfo animalInfo = new AnimalInfo();
            animalInfo.Show();
        }

        private void deleteAnimalBT_Click(object sender, EventArgs e)
        {

        }

        private void addAnimalBT_Click(object sender, EventArgs e)
        {
            AddAnimal addAnimal = new AddAnimal(this.animalManager);
            addAnimal.Show();
        }

        private void animalSearchBT_Click(object sender, EventArgs e)
        {
            //lbAnimals.Items.Clear();
            foreach (Animal a in animalManager.GetAllAnimals())
            { 
                if (a.GetInfo().ToLower().Contains(tbSearchBar.Text.ToLower()))
                {
                    //lbAnimals.Items.Add(a.GetInfo());
                }
            }

        }

        public Button addAnimalButton
        {
            get { return addAnimalBT; }
        }

        public Button deleteAnimalButton
        {
            get { return deleteAnimalBT; }
        }


		private void lbAnimals_MouseDoubleClick(object sender, MouseEventArgs e)
		{
            //animalManager.SetSelectedAnimal(lbAnimals.Text);
            AnimalInfo animalInfo = new AnimalInfo();
            animalInfo.Show();
		}

		/*private void lbAnimalsNo_SelectedIndexChanged(object sender, EventArgs e)
		{

		}*/
		/*		private void lbAnimals_SelectedIndexChanged(object sender, EventArgs e)
		{

		}*/
	}
}
