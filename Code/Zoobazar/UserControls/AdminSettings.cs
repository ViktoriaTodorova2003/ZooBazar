using ZooBazaar.Forms;
using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaar.UserControls
{
    public partial class AdminSettings : UserControl
    {
        private List<Employee> employeesList = new List<Employee>();
        private EmployeeManager manager = new EmployeeManager();
        public Employee SelectedEmployee { get; private set; }

        public AdminSettings()
        {
            InitializeComponent();
            // Call method to get list of employees:
            SetEmployeeList();

            // Set datasource (employeeList) for the datagrid view:
            dataGridView1.DataSource = employeesList;

            // Set visibility of some columns to false:
            dataGridView1.Columns["Password"].Visible = false;
            dataGridView1.Columns["FirstLogin"].Visible = false;

            // Set shorter width for the id column:
            dataGridView1.Columns["Id"].Width = 67;
        }

        private void editBT_Click(object sender, EventArgs e)
        {
            // Get the selected row of the datagrid view:
            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            // Set the value of the id of the selected employee:
            int id = (int)selectedRow.Cells["Id"].Value;

            // Find the selected employee object:
            foreach (Employee employee in employeesList)
            {
                if (employee.Id == id)
                {
                    SelectedEmployee = employee;
                }
            }

            // Open the Add and edit employee form with the parameted Edit and the selected employee:
            AddandEditEmployee emp = new AddandEditEmployee("Edit", SelectedEmployee);
            emp.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Open the Add and edit employee form with the parameter Add, no selected employee data is needed for this:
            AddandEditEmployee emp = new AddandEditEmployee("Add", null);
            emp.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Set the value of the id of the selected employee:
            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            // Find the selected employee object:
            int id = (int)selectedRow.Cells["Id"].Value;

            // Find the selected employee object:
            foreach (Employee employee in employeesList)
            {
                if (employee.Id == id)
                {
                    SelectedEmployee = employee;
                }
            }
            
            // Delete the selected employee:
            manager.DeleteEmployee(SelectedEmployee);

            // Call method to reload list of employees:
            SetEmployeeList();
        }

        public void SetEmployeeList()
        {
            // Clear the list of employees:
            employeesList.Clear();

            // Get a list of all employees:
            employeesList = manager.GetEmployees();
        }
    }
}
