using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Model__Business_layer_.Animals;
using ZooBazaar.UserControls;
using ZooBazaar.Forms;

namespace ZooBazaar.Forms__Presentation_layer_
{
    public partial class MainForm : Form
    {
		AnimalManager animalManager = new AnimalManager();

        public MainForm()
        {
            InitializeComponent();
			btnHome.FlatStyle = FlatStyle.Flat;
			btnHome.FlatAppearance.BorderSize = 0;
			btnAnimals.FlatStyle = FlatStyle.Flat;
			btnAnimals.FlatAppearance.BorderSize = 0;
			btnCheckTasks.FlatStyle = FlatStyle.Flat;
			btnCheckTasks.FlatAppearance.BorderSize = 0;
			btnAssignTask.FlatStyle = FlatStyle.Flat;
			btnAssignTask.FlatAppearance.BorderSize = 0;

			animaluc1.Hide();
			assignTask1.Hide();
			checkTasks1.Hide();
			homeuc1.Show();
			homeuc1.BringToFront();

			//animaluc1.Hide();

		}

		private void btnAnimals_Click(object sender, EventArgs e)
		{
			/*checkTasks1.Hide();
			assignTask1.Hide();
			homeuc1.Hide();
			animaluc1.Show();
			animaluc1.BringToFront();*/
			panel.Controls.Clear();
			var uc = new AnimalInfo() { Dock = DockStyle.Fill };
			panel.Controls.Add(uc);
		}

		private void animaluc1_Load(object sender, EventArgs e)
		{

		}

		private void btnAssignTask_Click(object sender, EventArgs e)
		{
            animaluc1.Hide();
            checkTasks1.Hide();
            homeuc1.Hide();
            assignTask1.Show();
			assignTask1.BringToFront();

		}

		private void btnCheckTasks_Click(object sender, EventArgs e)
		{
            animaluc1.Hide();
            assignTask1.Hide();
			homeuc1.Hide();
            checkTasks1.Show();
            checkTasks1.BringToFront();
        }

		private void btnHome_Click(object sender, EventArgs e)
		{
			animaluc1.Hide();
			checkTasks1.Hide();
			assignTask1.Hide();
            homeuc1.Show();
            homeuc1.BringToFront();
        }

		private void MainForm_Load(object sender, EventArgs e)
		{

        }
	}
}
