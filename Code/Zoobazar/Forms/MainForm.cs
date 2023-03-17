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
using ZooBazaar.UserControls;

namespace ZooBazaar.Forms__Presentation_layer_
{
    public partial class MainForm : Form
    {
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
			//animaluc1.Hide();

		}

		private void btnAnimals_Click(object sender, EventArgs e)
		{
            panel.Controls.Clear();
            panel.Controls.Add(new AnimalUC { Dock = DockStyle.Fill });
        }

		private void animaluc1_Load(object sender, EventArgs e)
		{

		}

		private void btnAssignTask_Click(object sender, EventArgs e)
		{
			panel.Controls.Clear();	
			panel.Controls.Add(new AssignTask { Dock = DockStyle.Fill });
		}

		private void btnCheckTasks_Click(object sender, EventArgs e)
		{
			panel.Controls.Clear();
			panel.Controls.Add(new CheckTasks { Dock = DockStyle.Fill });
		}

		private void btnHome_Click(object sender, EventArgs e)
		{
            panel.Controls.Clear();
            panel.Controls.Add(new HomeUC { Dock = DockStyle.Fill });
        }

		private void MainForm_Load(object sender, EventArgs e)
		{
            panel.Controls.Clear();
            panel.Controls.Add(new HomeUC { Dock = DockStyle.Fill });
        }
	}
}
