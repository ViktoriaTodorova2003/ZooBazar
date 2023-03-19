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
using ZooBazaar.Forms;
using ZooBazaar.Model__Business_layer_.Animals;
using ZooBazaar.Model__Business_layer_.Users;
using ZooBazaar.UserControls;

namespace ZooBazaar.Forms__Presentation_layer_
{
    public partial class MainForm : Form
    {
        AnimalManager animalManager = new AnimalManager();
        bool HasAccess;
        public MainForm(Employee employee)
        {
            InitializeComponent();
			Employee currentEmployee = employee;
            switch (currentEmployee.Position)
            {
                case "Primary caregiver":
                    //adminBT.Visible = false;
                    break;
                case "Dietitian":
                    adminBT.Visible = false;
                    break;
                case "Veterinarian":
                    adminBT.Visible = false;
                    break;
                case "Secondary caregiver":
                    adminBT.Visible = false;
                    HasAccess = false;
                    animaluc1.addAnimalBT.Visible = false;
                    break;
                case "Administration":
                    break;
            }

            btnHome.FlatStyle = FlatStyle.Flat;
			btnHome.FlatAppearance.BorderSize = 0;
			btnAnimals.FlatStyle = FlatStyle.Flat;
			btnAnimals.FlatAppearance.BorderSize = 0;
			btnCheckTasks.FlatStyle = FlatStyle.Flat;
			btnCheckTasks.FlatAppearance.BorderSize = 0;
			btnAssignTask.FlatStyle = FlatStyle.Flat;
			btnAssignTask.FlatAppearance.BorderSize = 0;
            adminBT.FlatStyle = FlatStyle.Flat;
            adminBT.FlatAppearance.BorderSize = 0;

            /*animaluc1.Hide();
			assignTask1.Hide();
			checkTasks1.Hide();*/
            panel.Controls.Clear();
			homeuc1.Show();
			homeuc1.BringToFront();
		}

		private void btnAnimals_Click(object sender, EventArgs e)
		{

            panel.Controls.Clear();
			var uc = new AnimalUC(this.animalManager) { Dock = DockStyle.Fill };
			panel.Controls.Add(uc);
			/*checkTasks1.Hide();
			assignTask1.Hide();
			homeuc1.Hide();
            AnimalUC uc = this.Controls.Find("animaluc1", true).FirstOrDefault() as AnimalUC;
            uc.SetAccess(HasAccess);
            animaluc1.Show();
			animaluc1.BringToFront();*/
		}

		private void animaluc1_Load(object sender, EventArgs e)
		{

		}

		private void btnAssignTask_Click(object sender, EventArgs e)
		{
			panel.Controls.Clear();
			var uc = new AssignTask() { Dock = DockStyle.Fill };
			panel.Controls.Add(uc);
			/*animaluc1.Hide();
            checkTasks1.Hide();
            homeuc1.Hide();
            assignTask1.Show();
			assignTask1.BringToFront();*/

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

		private void settingsBT_Click(object sender, EventArgs e)
		{
            animaluc1.Hide();
            checkTasks1.Hide();
            assignTask1.Hide();
			homeuc1.Hide();
			adminSettings1.Show();
            adminSettings1.BringToFront();
        }
	}
}
