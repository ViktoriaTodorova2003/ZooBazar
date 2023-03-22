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
using ZooBazaar.Model__Business_layer_.Users;

namespace ZooBazaar.Forms
{
    public partial class AnimalInfo : Form
    {
        AnimalManager animalManager;
        public AnimalInfo(bool hasAccess, AnimalManager animalManager)
        {
            InitializeComponent();
            editAnimalPanel.Hide();
            panel.Show();
            panel.BringToFront();
            this.animalManager = animalManager;

            /*if(hasAccess == false)
            {
                editAnimalBT.Visible = false;
            */

            string animalLog = "";
            foreach (AnimalLog log in animalManager.GetLogs(animalManager.GetSelectedAnimal()))
            {
                animalLog += $"{log.notes}\n-----------------------------------\n";
            }

            logTB.Text = animalLog;
            textBox2.Text = animalLog;
            panel7.Controls.Add(logTB);

        }

        private void AnimalInfo_Load(object sender, EventArgs e)
        {


        }

        private void editAnimalBT_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void submitBT_Click(object sender, EventArgs e)
        {
            editAnimalPanel.Hide();
        }

        private void editAnimalPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            animalManager.AddLog(animalManager.GetSelectedAnimal(), textBox1.Text, LoginManager.loggedInEmployee);
            this.Close();
        }

        private void logTB_TextChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void AnimalInfo_Load_1(object sender, EventArgs e)
        {
            List<Animal> animalList = animalManager.GetAllAnimals();
            int totalItems = animalList.Count;

            lb1Name.Text = animalManager.GetSelectedAnimal().GetName();
            lbTag.Text = animalManager.GetSelectedAnimal().GetTag().ToString();
            lbAge.Text = animalManager.GetSelectedAnimal().GetAge().ToString();
            lbDomain.Text = animalManager.GetSelectedAnimal().GetDomain().ToString();
            label2.Text = animalManager.GetSelectedAnimal().GetDiet().ToString();
            lbDiet.Text = animalManager.GetSelectedAnimal().GetDietType().ToString();
            totalAnimalsLB.Text = totalItems.ToString();
            string species = animalManager.GetSelectedAnimal().GetSpecies().ToString();
            lbSpecies.Text = species;
            int totalSpecies = animalList.Count(a => a.species == species);
            totalSpeciesLB.Text = totalSpecies.ToString();
        }

        private void editAnimalBT_Click_1(object sender, EventArgs e)
        {
            editAnimalPanel.Show();
            editAnimalPanel.BringToFront();
        }

        private void lbName_Click(object sender, EventArgs e)
        {

        }
    }
}
