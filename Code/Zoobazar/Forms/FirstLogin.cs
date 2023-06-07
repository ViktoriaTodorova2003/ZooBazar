using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Forms__Presentation_layer_;
using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaar.Forms
{
    public partial class FirstLogin : Form
    {
        List<Panel> panels = new List<Panel>();
        Employee loggedInEmp;
        EmployeeManager manager;

        public FirstLogin(Employee employee, EmployeeManager employeeManager)
        {
            InitializeComponent();
            loggedInEmp = employee;
            manager = employeeManager;

            // Add all panels to the list
            panels.Add(introPanel);
            panels.Add(changePasswordPanel);
            panels.Add(personalInformationPanel);

            foreach (Panel panel in panels)
            {
                this.Controls.Add(panel);
            }

            switchPanelTo(introPanel);
        }

        private void switchPanelTo(Panel panel)
        {
            Debug.WriteLine($"Form contains {panel.Name}: {this.Controls.Contains(changePasswordPanel)}"); // Output should be true
            panel.Show();
            panel.Visible = true;
            panel.Enabled = true;

            int panelsHidden = 0;
            for (int i = 0; i < panels.Count; i++)
            {
                if (panels[i] != panel)
                {
                    panels[i].Hide();
                    panelsHidden++;
                }
                else
                {
                    Debug.WriteLine($"Found {panel.Name}");
                }
            }

            if (panelsHidden == panels.Count)
            {
                Debug.WriteLine($"Couldn't find {panel.Name}");
            }
        }

        private void startSetupButton_Click(object sender, EventArgs e)
        {
            switchPanelTo(changePasswordPanel);
        }

        private void confirmPasswordButton_Click(object sender, EventArgs e)
        {
            if (passwordTB.Text == repeatTB.Text && passwordTB.Text != string.Empty)
            {
                switchPanelTo(personalInformationPanel);
                personalInfoTB.Text = $"Name: {loggedInEmp.Name}\nEmail: {loggedInEmp.Email}\nPhone: {loggedInEmp.PhoneNumber}\nPosition: {loggedInEmp.Position}";
            }
            else if (passwordTB.Text != repeatTB.Text)
            {
                MessageBox.Show("Please enter the same password in both boxes", "Passwords do not match", MessageBoxButtons.OK);
            }
            else if (passwordTB.Text == string.Empty)
            {
                MessageBox.Show("Please enter a password", "No password entered", MessageBoxButtons.OK);
            }
        }

        private void continuePersonalInfo_Click(object sender, EventArgs e)
        {
            manager.EditEmployee(loggedInEmp.Id, loggedInEmp.Email, passwordTB.Text, loggedInEmp.Position, loggedInEmp.Name, loggedInEmp.PhoneNumber);
            manager.FirstLoginFinished(loggedInEmp);
            MainForm mainForm = new MainForm(loggedInEmp, manager);
            mainForm.Show();
            this.Hide();
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to cancel the setup of your account?\n\nAll changes will be lost.", "Are you sure?", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                Login login = new Login();
                login.Show();
                this.Hide();
            }
        }
    }
}
