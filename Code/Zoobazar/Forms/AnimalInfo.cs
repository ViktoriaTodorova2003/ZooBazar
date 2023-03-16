using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZooBazaar.Forms
{
    public partial class AnimalInfo : Form
    {
        public AnimalInfo()
        {
            InitializeComponent();
        }

        private void AnimalInfo_Load(object sender, EventArgs e)
        {
            nameTB.Hide();
            tagTB.Hide();
            ageTB.Hide();
            speciesTB.Hide();
            domainTB.Hide();       
            defaultDietRB.Hide();
            specialDietRB.Hide();
            dietTB.Hide();
            submitAnimalBT.Hide();
            addLogLabel.Hide();
            newLogTB.Hide();
        }

        private void editAnimalBT_Click(object sender, EventArgs e)
        {
            nameLabel.Hide();
            tagLabel.Hide();
            ageLabel.Hide();
            speciesLabel.Hide();
            domainLabel.Hide();
            dietLabel.Hide();
            editAnimalBT.Hide();
            logPanel.Hide();

            nameTB.Show();
            tagTB.Show();
            ageTB.Show();
            speciesTB.Show();
            domainTB.Show();
            defaultDietRB.Show();
            specialDietRB.Show();
            dietTB.Show();
            submitAnimalBT.Show();
            addLogLabel.Show();
            newLogTB.Show();
        }

        private void submitAnimalBT_Click(object sender, EventArgs e)
        {
            nameTB.Hide();
            tagTB.Hide();
            ageTB.Hide();
            speciesTB.Hide();
            domainTB.Hide();
            defaultDietRB.Hide();
            specialDietRB.Hide();
            submitAnimalBT.Hide();
            dietTB.Hide();
            addLogLabel.Hide();
            newLogTB.Hide();
            // if employee has access:
            editAnimalBT.Show();

            nameLabel.Show();
            tagLabel.Show();
            ageLabel.Show();
            speciesLabel.Show();
            domainLabel.Show();
            dietLabel.Show();
            logPanel.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
