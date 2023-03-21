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
		List<Animal> animals;
		Animal selectedAnimal;

		public AssignTask()
		{
			InitializeComponent();

		}


		private void cbTasks_SelectedIndexChanged(object sender, EventArgs e)
		{

		}


		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
            cbEmployee.Items.Clear();
            List<Employee> employees = employeeManager.GetEmployees();
            foreach (Employee em in employees)
            {
				if(em.Position == "Primary caregiver" || em.Position == "Veterinarian" || em.Position == "Dietitian" || em.Position == "Administration")
				{
                    cbEmployee.Items.Add(em);
                }
            }
        }

		private void radioButton2_CheckedChanged(object sender, EventArgs e)
		{
            cbEmployee.Items.Clear();
            List<Employee> employees = employeeManager.GetEmployees();
            foreach (Employee em in employees)
            {
                if (em.Position == "Secondary caregiver")
                {
                    cbEmployee.Items.Add(em);
                }
            }
        }

		private void radioButton3_CheckedChanged(object sender, EventArgs e)
		{
			cbEmployee.Items.Clear();
            List<Employee> employees = employeeManager.GetEmployees();
            foreach (Employee em in employees)
            {
                cbEmployee.Items.Add(em);
            }
        }

		private void cbEmployee_SelectedIndexChanged(object sender, EventArgs e)
		{

		}


		private void btnSubmit_Click(object sender, EventArgs e)
		{


			foreach (Animal animal in animals)
			{
				if (animal.name == (string)cbxAnimal.SelectedItem)
				{
					selectedAnimal = animal;
				}
			}

			if (cbEmployee.SelectedIndex == -1 || selectedAnimal == null || cbTasks.SelectedIndex == -1 || tbxNotes.Text == "" || cbTasks.SelectedIndex == -1)
			{
				MessageBox.Show("Not all mandatory fields are filled!");
			}
			else
			{
                jobManager.EditJob(DateTime.Today, DateTime.Today, (Employee)cbEmployee.SelectedItem, selectedAnimal, cbTasks.Text, tbxNotes.Text, "ASSIGNED", (string)cbTasks.SelectedItem, Convert.ToInt32(tbInterval.Text));
				MessageBox.Show("Successfully assigned task!");
				tbxNotes.Text = "";

            }
			
			
        }

		private void pictureBox1_Click(object sender, EventArgs e)
		{

		}

		private void AssignTask_Load(object sender, EventArgs e)
		{
            List<Job> jobs = jobManager.GetJobs();
            List<Employee> employees = employeeManager.GetEmployees();
            animals = animalManager.GetAllAnimals();
            foreach (Job j in jobs)
            {
                cbTasks.Items.Add(j.Name);
            }
            foreach (Employee em in employees)
            {
                cbEmployee.Items.Add(em);
            }
            foreach (Animal a in animals)
            {
                cbxAnimal.Items.Add(a.name);
            }
        }
	}
}
