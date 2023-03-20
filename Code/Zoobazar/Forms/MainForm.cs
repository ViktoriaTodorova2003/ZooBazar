using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Forms;
using ZooBazaar.Model__Business_layer_.Animals;
using ZooBazaar.Model__Business_layer_.Users;
using ZooBazaar.UserControls;

namespace ZooBazaar.Forms__Presentation_layer_
{
    public partial class MainForm : Form
    {
        bool HasAccess;

        public MainForm(Employee employee)
        {
            InitializeComponent();

            Employee currentEmployee = employee;
            switch (currentEmployee.Position)
            {
                case "Primary caregiver":
                    adminBT.Visible = false;              
                    btnAssignTask.Visible = false;
                    addTasBtn.Visible = false;
                    btnAssignTask.Visible = false;
                    break;
                case "Dietitian":
                    adminBT.Visible = false;
                    btnAssignTask.Visible = false;
                    addTasBtn.Visible = false;
                    btnAssignTask.Visible = false;
                    break;
                case "Veterinarian":
                    adminBT.Visible = false;
                    btnAssignTask.Visible = false;
                    addTasBtn.Visible = false;
                    btnAssignTask.Visible = false;
                    break;
                case "Secondary caregiver":
                    adminBT.Visible = false;
                    HasAccess = false;
                    animaluc2.addAnimalBT.Visible = false;
                    animaluc2.deleteAnimalBT.Visible = false;
                    btnAssignTask.Visible = false;
                    addTasBtn.Visible = false;
                    btnAssignTask.Visible = false;
                    break;
                case "Administration":
                    break;
            }

            MyTasksUC uc = this.Controls.Find("homeuc1", true).FirstOrDefault() as MyTasksUC;

            uc.LogOut(this);

            uc.GetEmployee(employee);

            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.FlatAppearance.BorderSize = 0;
            btnAnimals.FlatStyle = FlatStyle.Flat;
            btnAnimals.FlatAppearance.BorderSize = 0;
            btnCheckTasks.FlatStyle = FlatStyle.Flat;
            btnCheckTasks.FlatAppearance.BorderSize = 0;
            btnAssignTask.FlatStyle = FlatStyle.Flat;
            btnAssignTask.FlatAppearance.BorderSize = 0;
            addTasBtn.FlatStyle = FlatStyle.Flat;
            addTasBtn.FlatAppearance.BorderSize = 0;
            adminBT.FlatStyle = FlatStyle.Flat;
            adminBT.FlatAppearance.BorderSize = 0;


            animaluc2.Hide();
            assignTask2.Hide();
            checkTasks2.Hide();
            addTaskuc2.Hide();
            homeuc1.Show();
            homeuc1.BringToFront();
        }

        private void addTasBtn_Click(object sender, EventArgs e)
        {
            animaluc2.Hide();
            assignTask2.Hide();
            checkTasks2.Hide();
            homeuc1.Hide();
            addTaskuc2.Show();
            addTaskuc2.BringToFront();
        }

        private void btnHome_Click_1(object sender, EventArgs e)
        {
            animaluc2.Hide();
            checkTasks2.Hide();
            assignTask2.Hide();
            homeuc1.Show();
            homeuc1.BringToFront();
        }

        private void btnCheckTasks_Click_1(object sender, EventArgs e)
        {
            animaluc2.Hide();
            assignTask2.Hide();
            homeuc1.Hide();
            checkTasks2.Show();
            checkTasks2.BringToFront();
        }

        private void btnAnimals_Click_1(object sender, EventArgs e)
        {
            checkTasks2.Hide();
            assignTask2.Hide();
            homeuc1.Hide();
            AnimalUC uc = this.Controls.Find("animaluc2", true).FirstOrDefault() as AnimalUC;
            uc.SetAccess(HasAccess);
            animaluc2.Show();
            animaluc2.BringToFront();
        }

        private void btnAssignTask_Click_1(object sender, EventArgs e)
        {
            animaluc2.Hide();
            checkTasks2.Hide();
            homeuc1.Hide();
            assignTask2.Show();
            assignTask2.BringToFront();
        }

        private void adminBT_Click(object sender, EventArgs e)
        {
            animaluc2.Hide();
            checkTasks2.Hide();
            assignTask2.Hide();
            homeuc1.Hide();
            adminSettings1.Show();
            adminSettings1.BringToFront();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void checkTasks2_Load(object sender, EventArgs e)
        {

        }

        private void addTaskuc2_Load(object sender, EventArgs e)
        {

        }
    }
}
