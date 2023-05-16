using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaar.Forms
{
    public partial class Account : Form
    {
        EmployeeManager mng = new EmployeeManager();
        LoginManager loginManager = new LoginManager();
        public Account(Employee employee)
        {
            InitializeComponent();

            idLB.Text = employee.Id.ToString();
            nameLB.Text = employee.Name;
            emailLB.Text = employee.Email;
            positionLB.Text = employee.Position;
            phoneLB.Text = employee.PhoneNumber;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Account_Load(object sender, EventArgs e)
        {
            passwordTB.Hide();
            submitBT.Hide();
        }

        private void editBT_Click(object sender, EventArgs e)
        {
            /*passwordTB.Show();
            submitBT.Show();*/
            


		}

        private void submitBT_Click(object sender, EventArgs e)
        {
            // Update employee password
            if(passwordTB.Text == "")
            {
                MessageBox.Show("Please fill in a new password.");
            }
            else
            {
                bool result = mng.EditEmployee(Convert.ToInt32(idLB.Text), emailLB.Text, passwordTB.Text, positionLB.Text, nameLB.Text, phoneLB.Text);
                if (result)
                {
                    MessageBox.Show("Successfully updated password.");
                }
                submitBT.Hide();
                passwordTB.Hide();
            }
        }

        private void phoneLB_Click(object sender, EventArgs e)
        {

        }
    }
}
