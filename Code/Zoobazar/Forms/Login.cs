using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Forms;
using ZooBazaar.Forms__Presentation_layer_;
using ZooBazaar.ModelBusinesslayer.Users;
using ZooBazaar.UserControls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaar
{
    public partial class Login : Form
    {
        public Employee employee { get; private set; }

        public Login()
        {
            InitializeComponent();
        }

        private void loginBT_Click(object sender, EventArgs e)
        {
            LoginManager loginManager = new LoginManager();
            EmployeeManager employeeManager = new EmployeeManager();
            Employee emp = null;

            try
            {
                using (Loading loading = new Loading())
                {
                    loading.Show();
                    loading.Refresh();
                    emp = loginManager.CheckLogin(emailTB.Text, passwordTB.Text);
                    employeeManager.SetLoggedInEmployee(emp);
                    

				}
            }
            catch (SqlException)
            {
                DialogResult result = MessageBox.Show("The server could not be found.\nCheck if you're connected to the vdi.fhict.nl VPN.", "Connection error", MessageBoxButtons.RetryCancel);
                if (result == DialogResult.Retry)
                {
                    this.loginBT_Click(sender, e);
                    return;
                }
                else
                {
                    return;
                }
            }

            if (emp == null)
            {
                MessageBox.Show("Wrong login details.");
            }
            else
            {
                this.employee = emp;
                MainForm mainForm = new MainForm(emp);
                mainForm.Show();
                this.Hide();
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
        }

		private void loginBT_Click_1(object sender, EventArgs e)
		{

		}
	}
}
