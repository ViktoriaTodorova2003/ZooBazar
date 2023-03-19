using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Forms__Presentation_layer_;
using ZooBazaar.Model__Business_layer_.Jobs;
using ZooBazaar.Model__Business_layer_.Users;

namespace ZooBazaar.Forms
{
    public partial class MyTasks : Form
    {
        public MyTasks(Job job)
        {
            InitializeComponent();
            // No access to Animal properties
            /*animal1LB.Text = job.Animal.Name;
            species1LB.Text = job.Animal.Species;
            domain1LB.Text = job.Animal.Domain;*/
            start1LB.Text = job.StartDate.ToString();
            end1LB.Text = job.EndDate.ToString();
            status1LB.Text = job.Status.ToString();
            description1LB.Text = job.Description.ToString();
        }

        private void MyTasks_Load(object sender, EventArgs e)
        {

        }
    }
}
