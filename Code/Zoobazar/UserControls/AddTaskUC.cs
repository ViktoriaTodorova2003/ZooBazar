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
using ZooBazaar.Model__Business_layer_.Jobs;
using ZooBazaar.Model__Business_layer_.Users;

namespace ZooBazaar.UserControls
{
    public partial class AddTaskUC : UserControl
    {
        JobManager jobMng;

        public AddTaskUC()
        {
            InitializeComponent();
            jobMng = new JobManager();
        }

        private void submitBtn_Click(object sender, EventArgs e)
        {


            if (titleTB.Text != null && descriptionTB.Text != null)
            {
                bool successfull = jobMng.AddJob(startDate.Value, endDate.Value, titleTB.Text, descriptionTB.Text, "Unassigned");

                if (successfull)
                {
                    MessageBox.Show("Successfully added task!");
                    titleTB.Clear();
                    descriptionTB.Clear();
                }
            }
            else
            {
                MessageBox.Show("Not all mandatory fields are filled.");
            }

        }

        private void animalCB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
