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
            animal1LB.Text = job.Animal.GetName();
            species1LB.Text = job.Animal.GetSpecies();
            domain1LB.Text = job.Animal.GetDomain();
            start1LB.Text = DateOnly.FromDateTime(job.StartDate).ToString();
            end1LB.Text = DateOnly.FromDateTime(job.EndDate).ToString();
            status1LB.Text = job.Status.ToString();
            description1LB.Text = job.Description.ToString();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MyTasks_Load(object sender, EventArgs e)
        {

        }
    }
}
