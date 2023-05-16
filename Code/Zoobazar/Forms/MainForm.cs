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
using ZooBazaar.ModelBusinesslayer.Animals;
using ZooBazaar.ModelBusinesslayer.Users;
using ZooBazaar.UserControls;

namespace ZooBazaar.Forms__Presentation_layer_
{
    public partial class MainForm : Form
    {
        protected Employee employee;
        AnimalUC animaluc2;
        AssignTask assignTask2;
        CheckTasks checkTasks2;
        AddTaskUC addTaskuc2;
        EmployeesUC employeesuc1;
        AdminSettings adminSettings1;
        MyTasksUC myTasksuc1;
        public MainForm(Employee employee)
        {
            this.employee = employee;
            myTasksuc1 = new MyTasksUC(employee);
            animaluc2 = new AnimalUC();
            assignTask2 = new AssignTask();
            checkTasks2 = new CheckTasks();
            addTaskuc2 = new AddTaskUC();
            employeesuc1 = new EmployeesUC();
            adminSettings1 = new AdminSettings();
            InitializeComponent();

            AnimalUC animalUc;

            Employee currentEmployee = employee;
            switch (currentEmployee.Position)
            {
                case "Primary caregiver":
                    adminBT.Visible = false;
                    btnAssignTask.Visible = false;
                    addTasBtn.Visible = false;
                    btnAssignTask.Visible = false;
                    employeesBtn.Visible = false;
                    break;
                case "Dietitian":
                    adminBT.Visible = false;
                    btnAssignTask.Visible = false;
                    addTasBtn.Visible = false;
                    btnAssignTask.Visible = false;
                    employeesBtn.Visible = false;
                    break;
                case "Veterinarian":
                    adminBT.Visible = false;
                    btnAssignTask.Visible = false;
                    addTasBtn.Visible = false;
                    btnAssignTask.Visible = false;
                    employeesBtn.Visible = false;
                    break;
                case "Secondary caregiver":
                    adminBT.Visible = false;
                    animalUc = this.Controls.Find("animaluc2", true).FirstOrDefault() as AnimalUC;
                    animalUc.SetAccess(false);
                    animaluc2.addAnimalBT.Visible = false;
                    animaluc2.deleteAnimalBT.Visible = false;
                    btnAssignTask.Visible = false;
                    addTasBtn.Visible = false;
                    btnAssignTask.Visible = false;
                    employeesBtn.Visible = false;
                    break;
                case "Administration":
                    break;
            }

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

            usercontrolPanel.Controls.Add(animaluc2);
            usercontrolPanel.Controls.Add(assignTask2);
            usercontrolPanel.Controls.Add(checkTasks2);
            usercontrolPanel.Controls.Add(addTaskuc2);
            usercontrolPanel.Controls.Add(employeesuc1);
            usercontrolPanel.Controls.Add(myTasksuc1);
            usercontrolPanel.Controls.Add(adminSettings1);

            /*  MyTasksUC uc = this.Controls.Find("myTasksuc1", true).FirstOrDefault() as MyTasksUC;
              uc.GetMain(this);*/
            myTasksuc1.GetMain(this);

            animaluc2.Hide();
            assignTask2.Hide();
            checkTasks2.Hide();
            addTaskuc2.Hide();
            employeesuc1.Hide();
            myTasksuc1.Show();
            myTasksuc1.BringToFront();
        }

        private void MainForm_Load_1(object sender, EventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            SetMenuColors(btnHome);
            animaluc2.Hide();
            checkTasks2.Hide();
            assignTask2.Hide();
            //  employeesuc1.Hide();
            myTasksuc1.Show();
            myTasksuc1.BringToFront();
        }

        private void btnAnimals_Click(object sender, EventArgs e)
        {
            SetMenuColors(btnAnimals);
            checkTasks2.Hide();
            assignTask2.Hide();
            myTasksuc1.Hide();
            animaluc2.Show();
            //  employeesuc1.Hide();
            animaluc2.BringToFront();
        }

        private void btnCheckTasks_Click_1(object sender, EventArgs e)
        {
            SetMenuColors(btnCheckTasks);
            animaluc2.Hide();
            assignTask2.Hide();
            myTasksuc1.Hide();
            checkTasks2.Show();
            // employeesuc1.Hide();
            checkTasks2.BringToFront();
        }

        private void btnAssignTask_Click(object sender, EventArgs e)
        {
            SetMenuColors(btnAssignTask);
            animaluc2.Hide();
            checkTasks2.Hide();
            myTasksuc1.Hide();
            //   employeesuc1.Hide();
            assignTask2.Show();
            assignTask2.BringToFront();
        }

        private void addTasBtn_Click_1(object sender, EventArgs e)
        {
            SetMenuColors(addTasBtn);
            animaluc2.Hide();
            assignTask2.Hide();
            checkTasks2.Hide();
            myTasksuc1.Hide();
            //  employeesuc1.Hide();
            addTaskuc2.Show();
            addTaskuc2.BringToFront();
        }

        private void adminBT_Click_1(object sender, EventArgs e)
        {
            SetMenuColors(adminBT);
            animaluc2.Hide();
            checkTasks2.Hide();
            assignTask2.Hide();
            myTasksuc1.Hide();
            //   employeesuc1.Hide();
            adminSettings1.Show();
            adminSettings1.BringToFront();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(Environment.ExitCode);
        }

        public void SetMenuColors(Button selectedButton)
        {
            selectedButton.BackColor = Color.FromArgb(0, 192, 0);
            foreach (Button button in plNavBar.Controls)
            {
                if (button != selectedButton)
                {
                    button.BackColor = Color.FromArgb(113, 205, 86);
                }
            }
        }


        private void usercontrolPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void employeesBtn_Click(object sender, EventArgs e)
        {
            SetMenuColors(employeesBtn);
            animaluc2.Hide();
            checkTasks2.Hide();
            assignTask2.Hide();
            myTasksuc1.Hide();
            employeesuc1.Show();
            employeesuc1.BringToFront();
        }
    }
}
