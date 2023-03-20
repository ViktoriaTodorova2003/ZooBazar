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
        Animal selectedAnimal;

        List<Employee> employeeList;
        List<Animal> animalList;

        public AddTaskUC()
        {
            InitializeComponent();
            jobMng = new JobManager();
            empMng = new EmployeeManager();
            animalMng = new AnimalManager();

            employeeList = empMng.GetEmployees();
            animalList = animalMng.GetAllAnimals();

            foreach(Employee employee in employeeList)
            {
                employeeCB.Items.Add(employee.Name);
            }

            foreach(Animal animal in animalList)
            {
                animalCB.Items.Add(animal.name);
            }
        }

        private void submitBtn_Click(object sender, EventArgs e)
        {
            foreach(Employee employee in employeeList)
            {
                if (employee.Name == employeeCB.SelectedItem.ToString())
                {
                    selectedEmployee = employee;
                }
            }

            foreach(Animal animal in animalList)
            {
                if (animal.name == employeeCB.SelectedItem.ToString())
                {
                    selectedAnimal = animal;
                }
            }

            if (titleTB.Text != null && descriptionTB.Text != null || statusCB.SelectedItem != null)
            {
                bool successfull = jobMng.AddJob(startDate.Value, endDate.Value, selectedEmployee,
                selectedAnimal, titleTB.Text, descriptionTB.Text, (string)statusCB.SelectedItem);

                if (successfull)
                {
                    MessageBox.Show("Successfully added task!");
                    titleTB.Clear();
                    descriptionTB.Clear();
                }
            }
            else
            {
                MessageBox.Show("Not all mandatory fields are filled.");
            }

        }

        private void animalCB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
