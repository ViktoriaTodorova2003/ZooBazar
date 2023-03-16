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
using ZooBazaar.Model__Business_layer_.Users;

namespace ZooBazaar.UserControls
{
    public partial class AnimalUC : UserControl
    {
        public AnimalUC()
        {
            InitializeComponent();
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
            AddAnimal addAnimal = new AddAnimal();
            addAnimal.Show();
        }

        private void animalSearchBT_Click(object sender, EventArgs e)
        {

        }
        public Button addAnimalButton
        {
            get { return addAnimalBT; }
        }

        public Button deleteAnimalButton
        {
            get { return deleteAnimalBT; }
        }
    }
}
