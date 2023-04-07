using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using ZooBazaar.Model__Business_layer_.Animals;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ZooBazaar.Forms
{
    public partial class AddAnimal : Form
    {
        AnimalManager animalManager;
        string type;
        public AddAnimal(AnimalManager animalManager)
        {
            InitializeComponent();
            this.animalManager = animalManager;
        }

        private void submit1BT_Click(object sender, EventArgs e)
        {
            if (special1RB.Checked)
            {
                type = "Special";
            }
            else
            {
                type = "Default";
            }

            if (tbName.Text == "" || tbAge.Text == "" || tbTag.Text == "" || tbSpecies.Text == "" || cbDomain.Text == ""|| tbDiet.Text == "" || type == "")
            {
                MessageBox.Show("Not all mandatory fields are filled in!");
            }
            else
            {
                animalManager.AddAnimal(tbName.Text, int.Parse(tbAge.Text), tbTag.Text, tbSpecies.Text, cbDomain.Text, tbDiet.Text, type, "normal");
                MessageBox.Show("Successfully added a new animal. \nRefresh to view information.");
                this.Close();
            }
            
        }
    }
}
