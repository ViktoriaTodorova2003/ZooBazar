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
		Animal selectedAnimal;

		public AssignTask()
		{
			InitializeComponent();
            cbxPriority.Hide();
            label7.Hide();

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


		private void btnSubmit_Click(object sender, EventArgs e)
		{
			foreach (Animal animal in animalManager.GetAllAnimals())
			{
				if (animal.name == (string)cbxAnimal.SelectedItem)
				{
					selectedAnimal = animal;
				}
			}

			if (cbEmployee.SelectedIndex == -1 || selectedAnimal == null || cbTasks.SelectedIndex == -1 || tbxNotes.Text == "" || cbTasks.SelectedIndex == -1 /*|| cbxPriority.Text == null*/)
			{
				MessageBox.Show("Not all mandatory fields are filled!");
			}
			else
			{
                jobManager.EditJob(DateTime.Today, DateTime.Today, (Employee)cbEmployee.SelectedItem, selectedAnimal, cbTasks.Text, tbxNotes.Text, "Assigned", (string)cbTasks.SelectedItem, Convert.ToInt32(tbInterval.Text));
				MessageBox.Show("Successfully assigned task!");
				tbxNotes.Text = "";
            }					
        }

		private void AssignTask_Load(object sender, EventArgs e)
		{
            List<Job> jobs = jobManager.GetUnclaimedJobs();
            List<Employee> employees = employeeManager.GetEmployees();
            List<Animal> animals = animalManager.GetAllAnimals();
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

        private void cbTasks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
