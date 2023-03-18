using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Model__Business_layer_.Users;

namespace ZooBazaar.UserControls
{
    public partial class AdminSettings : UserControl
    {
        public AdminSettings()
        {
            InitializeComponent();
            addEmployeePN.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void addBT_Click(object sender, EventArgs e)
        {
            addEmployeePN.Show();
        }

        private void submitBT_Click(object sender, EventArgs e)
        {
            EmployeeManager mng = new EmployeeManager();
            mng.AddEmployee(emailTB.Text, passwordTB.Text, positionCB.SelectedText, nameTB.Text);
        }
    }
}
