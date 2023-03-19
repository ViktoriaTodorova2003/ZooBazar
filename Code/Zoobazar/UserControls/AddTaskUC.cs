using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Model__Business_layer_.Animals;
using ZooBazaar.Model__Business_layer_.Jobs;
using ZooBazaar.Model__Business_layer_.Users;

namespace ZooBazaar.UserControls
{
    public partial class AddTaskUC : UserControl
    {
        JobManager jobMng;
        EmployeeManager empMng;
        AnimalManager animalMng;

        Employee selectedEmployee;
        List<Employee> employeeList;

        public AddTaskUC()
        {
            InitializeComponent();
        }

        private void submitBtn_Click(object sender, EventArgs e)
        {
            jobMng = new JobManager();
            empMng = new EmployeeManager();
            animalMng = new AnimalManager();

            

            employeeList = empMng.GetEmployees();
            foreach(Employee employee in employeeList)
            {
                if (employee.Name == employeeCB.SelectedItem.ToString())
                {
                    selectedEmployee = employee;
                }
            }

            animalMng.SetSelectedAnimal((string)animalCB.SelectedItem);

            jobMng.AddJob(Convert.ToDateTime(startDate), Convert.ToDateTime(endDate), selectedEmployee, 
                animalMng.GetSelectedAnimal(), titleTB.Text, descriptionTB.Text, (string)statusCB.SelectedItem);
        }
    }
}
