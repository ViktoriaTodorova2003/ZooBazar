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
using ZooBazaar.Model__Business_layer_.Users;

namespace ZooBazaar
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void loginBT_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Close();
            LoginManager loginManager = new LoginManager();
          /*  Employee employee = loginManager.CheckLogin(emailTB.Text, passwordTB.Text);

            if(employee == null)
            {
                MessageBox.Show("Wrong login details.");
            }
            else
            {
                switch (employee.Position)
                {
                    case "ProfessionalCaregiver":
                        // redirect to + give access to..
                        break;
                    case "SecondaryCaregiver":
                        // redirect to + give access to..
                        break;
                    case "Admin":
                        // redirect to + give access to..
                        break;
                }
            }*/
        }

        private void Login_Load(object sender, EventArgs e)
        {
            LoginManager loginmanager = new LoginManager();
            EmployeeManager emp = new EmployeeManager();
            emp.AddEmployee("employee@test.com", "password123", loginmanager.positions[0]);
            emp.AddEmployee("employee2@test.com", "123456", loginmanager.positions[1]);
            emp.AddEmployee("admin@test.com", "password321", loginmanager.positions[2]);
        }
    }
}
