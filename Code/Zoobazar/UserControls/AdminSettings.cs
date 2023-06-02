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
using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaar.UserControls
{
    public partial class AdminSettings : UserControl
    {
        private List<Employee> employeesList = new List<Employee>();
        EmployeeManager manager = new EmployeeManager();
        public Employee SelectedEmployee { get; private set; }

        public AdminSettings()
        {
            InitializeComponent();
            employeesList = manager.GetEmployees();
            dataGridView1.DataSource = employeesList;
            dataGridView1.Columns["Password"].Visible = false;
            dataGridView1.Columns["FirstLogin"].Visible = false;
            dataGridView1.Columns["Id"].Width = 67;
            dataGridView1.AllowUserToAddRows = false;
        }

        private void editBT_Click(object sender, EventArgs e)
        {
            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
            int id = (int)selectedRow.Cells["Id"].Value;
            foreach (Employee employee in employeesList)
            {
                if (employee.Id == id)
                {
                    SelectedEmployee = employee;
                }
            }
            AddEmployee emp = new AddEmployee("Edit", SelectedEmployee);
            emp.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            AddEmployee emp = new AddEmployee("Add", null);
            emp.Show();
        }
    }
}
