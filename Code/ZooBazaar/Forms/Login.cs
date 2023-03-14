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
            LoginManager loginManager = new LoginManager();
            Employee employee = loginManager.CheckLogin(emailTB.Text, passwordTB.Text);

            if(employee == null)
            {
                MessageBox.Show("Wrong login details.");
            }
            else
            {
                switch (employee.Position)
                {
                    case "ProfessionalCaregiver":
                        //redirect to 
                        break;
                    case "SecondaryCaregiver":
                        //redirect to
                        break;
                    case "Admin":
                        //Redirect to
                        break;
                }
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            LoginManager loginmanager = new LoginManager();
            EmployeeManager emp = new EmployeeManager();
            emp.AddEmployee(1, "employee@test.com", "password123", loginmanager.positions[0]);
            emp.AddEmployee(2, "employee2@test.com", "123456", loginmanager.positions[1]);
            emp.AddEmployee(3, "admin@test.com", "password321", loginmanager.positions[2]);
        }
    }
}
