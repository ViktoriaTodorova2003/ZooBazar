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
    public partial class AddEmployee : Form
    {
        public string EditOrAdd { get; private set; }
        private Employee selectedEmp;
        public AddEmployee(string editOrAdd, Employee emp)
        {
            InitializeComponent();
            selectedEmp = emp;
            editEmployeePN.Hide();
            addEmployeePN.Hide();
            this.EditOrAdd = editOrAdd;
            if (editOrAdd == "Edit")
            {
                name1TB.Text = selectedEmp.Name;
                email1TB.Text = selectedEmp.Email;
                PhoneNumber1TB.Text = selectedEmp.PhoneNumber;
                positions1CB.Text = selectedEmp.Position;
                label13.Text = selectedEmp.Id.ToString();
                editEmployeePN.Show();
                editEmployeePN.BringToFront();
            }
            if (editOrAdd == "Add")
            {
                addEmployeePN.Show();
                addEmployeePN.BringToFront();
            }
        }

        private void submitBT_Click(object sender, EventArgs e)
        {
            EmployeeManager mng = new EmployeeManager();
            if (emailTB.Text == "" || passwordTB.Text == "" || positionCB.SelectedItem == null || nameTB.Text == "")
            {
                MessageBox.Show("Not all mandatory fields are filled in.");
            }
            else
            {
                mng.AddEmployee(emailTB.Text, passwordTB.Text, (string)positionCB.SelectedItem, nameTB.Text, PhoneNumberTB.Text);
                MessageBox.Show("Successfully added new employee!");
                emailTB.Clear();
                passwordTB.Clear();
                nameTB.Clear();
                PhoneNumberTB.Clear();
                positionCB.SelectedIndex = -1;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EmployeeManager mng = new EmployeeManager();
            if (email1TB.Text == "" || password1TB.Text == "" || positions1CB.SelectedItem == null || name1TB.Text == "" || PhoneNumber1TB.Text == "")
            {
                MessageBox.Show("Not all mandatory fields are filled in.");
            }
            else
            {
                bool result = mng.EditEmployee(selectedEmp.Id, email1TB.Text, password1TB.Text, (string)positions1CB.SelectedItem, name1TB.Text, PhoneNumber1TB.Text);
                if (result)
                {
                    MessageBox.Show("Successfully updated employee data.");
                }
            }
        }

        private void editEmployeePN_Paint(object sender, PaintEventArgs e)
        {

        }

        private void positions1CB_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void PhoneNumber1TB_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
