using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.ModelBusinesslayer.Animals;
using ZooBazaar.ModelBusinesslayer.Jobs;
using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaar
{
    public partial class AssignTask : UserControl
    {
        JobManager jobManager = new JobManager();
        EmployeeManager employeeManager = new EmployeeManager();
        AnimalManager animalManager = new AnimalManager();
        Animal selectedAnimal;
        List<Employee> employees = new List<Employee>();
        List<Animal> animals = new List<Animal>();
        List<Job> jobs = new List<Job>();

        public AssignTask()
        {
            InitializeComponent();
            cbxPriority.Hide();
            label7.Hide();
        }

        public void SetInfo()
        {
            employees.Clear();
            jobs.Clear();
            animals.Clear();
            employees = employeeManager.GetEmployees();
            jobs = jobManager.GetUnclaimedJobs();
            animals = animalManager.GetAnimals();
            cbTasks.Items.Clear();
            cbEmployee.Items.Clear();
            cbxAnimal.Items.Clear();
            numericUpDown1.Value = 0;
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
                cbxAnimal.Items.Add(a.Name);
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            cbEmployee.Items.Clear();
            foreach (Employee em in employees)
            {
                if (em.Position == "Primary caregiver" || em.Position == "Veterinarian" || em.Position == "Dietitian" || em.Position == "Administration")
                {
                    cbEmployee.Items.Add(em);
                }
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            cbEmployee.Items.Clear();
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
            foreach (Employee em in employees)
            {
                cbEmployee.Items.Add(em);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            foreach (Animal animal in animals)
            {
                if (animal.Name == (string)cbxAnimal.SelectedItem)
                {
                    selectedAnimal = animal;
                }
            }

            if (cbEmployee.SelectedIndex == -1 || selectedAnimal == null || cbTasks.SelectedIndex == -1 || cbTasks.SelectedIndex == -1 || cbxPriority.Text == null || numericUpDown1.Value == 0)
            {
                MessageBox.Show("Not all mandatory fields are filled!");
            }
            else
            {
                jobManager.EditJob(deadline.Value, (Employee)cbEmployee.SelectedItem, selectedAnimal, cbTasks.Text, tbxNotes.Text, "Assigned", cbTasks.SelectedItem.ToString(), Convert.ToInt32(tbInterval.Text), (int)numericUpDown1.Value);
                MessageBox.Show("Successfully assigned task!");
                tbxNotes.Text = "";
            }
        }

        private void AssignTask_Load(object sender, EventArgs e)
        {

        }

        private void cbTasks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
