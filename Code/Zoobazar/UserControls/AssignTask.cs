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

namespace ZooBazaar
{
	public partial class AssignTask : UserControl
	{
		JobManager jobManager = new JobManager();
		EmployeeManager employeeManager = new EmployeeManager();
		AnimalManager animalManager = new AnimalManager();
		public AssignTask()
		{
			InitializeComponent();
			List<Job> jobs = jobManager.GetJobs();
			List<Employee> employees = employeeManager.GetEmployees();
			List<Animal> animals = animalManager.GetAllAnimals();
			foreach (Job j in jobs) 
			{
                cbTasks.Items.Add(j.Name);
            }
			foreach(Employee em in employees)
			{
				cbEmployee.Items.Add(em);
			}
			foreach(Animal a in animals)
			{
				cbxAnimal.Items.Add(a.name);
			}
		}

		
		private void cbTasks_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		
		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{

		}

		private void radioButton2_CheckedChanged(object sender, EventArgs e)
		{

		}

		private void radioButton3_CheckedChanged(object sender, EventArgs e)
		{

		}

		private void cbEmployee_SelectedIndexChanged(object sender, EventArgs e)
		{

		}


        private void btnSubmit_Click(object sender, EventArgs e)
        {
			jobManager.AddJob(DateTime.Today, DateTime.Today, (Employee)cbEmployee.SelectedItem,(Animal)cbxAnimal.SelectedItem, cbTasks.Text, tbxNotes.Text, "UNASSIGNED"); //change to correct inputs
        }
    }
}
