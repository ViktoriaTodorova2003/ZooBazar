using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Model__Business_layer_.Animals;

namespace ZooBazaar.Forms
{
    public partial class AnimalInfo : Form
    {
        AnimalManager animalManager;
        public AnimalInfo(bool hasAccess, AnimalManager animalManager)
        {
            InitializeComponent();
            this.animalManager = animalManager;

            if(hasAccess == false)
            {
                editAnimalBT.Visible = false;
            }
        }

        private void AnimalInfo_Load(object sender, EventArgs e)
        {
            editAnimalPanel.Hide();
            lbName.Text = animalManager.GetSelectedAnimal().GetName();
			lbTag.Text = animalManager.GetSelectedAnimal().GetTag().ToString();
			lbAge.Text = animalManager.GetSelectedAnimal().GetAge().ToString();
			lbSpecies.Text = animalManager.GetSelectedAnimal().GetSpecies().ToString();
			lbDomain.Text = animalManager.GetSelectedAnimal().GetDomain().ToString();
            lbDiet.Visible = false;
            tbDiet.Text = animalManager.GetSelectedAnimal().GetDiet().ToString();
		}

        private void editAnimalBT_Click(object sender, EventArgs e)
        {
            editAnimalPanel.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void submitBT_Click(object sender, EventArgs e)
        {
            editAnimalPanel.Hide();
        }

		private void panel5_Paint(object sender, PaintEventArgs e)
		{

		}
	}
}
