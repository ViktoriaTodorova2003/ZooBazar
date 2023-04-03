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
        private List<Employee> employeesList = new List<Employee>();
        private Employee selectedEmp;
        private string selectedEmployeeName;

        public AdminSettings()
        {
            InitializeComponent();
            addBT.FlatStyle = FlatStyle.Flat;
            editBT.FlatStyle = FlatStyle.Flat;
            submit1BT.FlatStyle = FlatStyle.Flat;
            deleteBT.FlatStyle = FlatStyle.Flat;
            button1.FlatStyle = FlatStyle.Flat;

            addEmployeePN.Hide();
            editEmployeePN.Hide();
            employeeLB.Hide();
            name1TB.Hide();
            email1TB.Hide();
            password1TB.Hide();
            positions1CB.Hide();
            submit1BT.Hide();
            p2.Hide();
            p3.Hide();


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void addBT_Click(object sender, EventArgs e)
        {
            editEmployeePN.Hide();
            addEmployeePN.Show();
            p2.Show();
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

        private void editBT_Click(object sender, EventArgs e)
        {
            EmployeeManager mng = new EmployeeManager();
            employeesList = mng.GetEmployees();
            foreach (Employee emp in employeesList)
            {
                if (!employeeLB.Items.Contains(emp.Name))
                {
                    employeeLB.Items.Add(emp.Name);
                }             
            }
            PhoneNumber1TB.Hide();
            addEmployeePN.Hide();
            editEmployeePN.Show();
            p3.Show();
            employeeLB.Show();

        }

        private void employeeLB_DoubleClick(object sender, EventArgs e)
        {
            PhoneNumber1TB.Hide();
            p2.Show();
            editEmployeePN.Show();
            selectedEmployeeName = (string)employeeLB.SelectedItem;
            foreach(Employee emp in employeesList)
            {
                if(emp.Name == selectedEmployeeName)
                {
                    selectedEmp = emp;
                    idLB.Text = Convert.ToString(emp.Id);
                    name1LB.Text = emp.Name;
                    name1TB.Text = emp.Name;
                    email1LB.Text = emp.Email;
                    email1TB.Text = emp.Email;
                    password1LB.Text = "************";
                    position1LB.Text = emp.Position;
                    positions1CB.Text = emp.Position;
                    phoneLabel.Text = emp.PhoneNumber;
                    PhoneNumber1TB.Text = emp.PhoneNumber;
                }
            }
        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            name1TB.Show();
            email1TB.Show();
            password1TB.Show();
            positions1CB.Show();
            button1.Hide();
            deleteBT.Hide();
            submit1BT.Show();
            PhoneNumber1TB.Show();
        }

        private void submit1BT_Click(object sender, EventArgs e)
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
                employeeLB.Items.Clear();
                employeesList = mng.GetEmployees();
                foreach (Employee emp in employeesList)
                {
                    if (!employeeLB.Items.Contains(emp.Name))
                    {
                        employeeLB.Items.Add(emp.Name);
                    }
                }

                selectedEmployeeName = (string)employeeLB.SelectedItem;
                foreach (Employee emp in employeesList)
                {
                    if (emp.Name == selectedEmployeeName)
                    {
                        idLB.Text = Convert.ToString(emp.Id);
                        name1LB.Text = emp.Name;
                        name1TB.Text = emp.Name;
                        email1LB.Text = emp.Email;
                        email1TB.Text = emp.Email;
                        password1LB.Text = "************";
                        PhoneNumber1TB.Text = emp.PhoneNumber;
                        position1LB.Text = emp.Position;
                        positions1CB.Text = emp.Position;
                    }
                }

                submit1BT.Hide();
                deleteBT.Show();
                button1.Show();
                name1TB.Hide();
                email1TB.Hide();
                password1TB.Hide();
                positions1CB.Hide();
                PhoneNumberTB.Hide();
                password1TB.Clear();
            }
        }

        private void deleteBT_Click_1(object sender, EventArgs e)
        {
            EmployeeManager mng = new EmployeeManager();
            DialogResult dialogResult = MessageBox.Show("Are you sure?", "Delete employee", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                mng.DeleteEmployee(selectedEmp);
            }
        }

        private void employeeLB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void position1LB_Click(object sender, EventArgs e)
        {

        }

        private void password1TB_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
