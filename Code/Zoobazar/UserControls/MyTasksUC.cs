using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Forms;
using ZooBazaar.Forms__Presentation_layer_;
using ZooBazaar.Model__Business_layer_.Users;

namespace ZooBazaar.UserControls
{
    public partial class MyTasksUC : UserControl
    {
        MainForm main;
        Employee employee;

        public MyTasksUC()
        {
            InitializeComponent();
            markCompleteBT.FlatStyle = FlatStyle.Flat;
            markCompleteBT.FlatAppearance.BorderColor = Color.FromArgb(113, 205, 86);
            accountSettingsBT.FlatStyle = FlatStyle.Flat;
            button1.FlatStyle = FlatStyle.Flat;
        }

        private void markCompleteBT_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            /*Forms.MyTasks myTasks = new Forms.MyTasks();
            myTasks.Show();*/
        }

        private void accountSettingsBT_Click(object sender, EventArgs e)
        {
            Account account = new Account(employee);
            account.Show();         
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Log out:
            Login login = new Login();
            login.Show();    
            main.Close();
        }
        public void LogOut(MainForm mainform)
        {
            main = mainform;
        }

        public void GetEmployee(Employee emp)
        {
            employee = emp;
        }
    }
}
