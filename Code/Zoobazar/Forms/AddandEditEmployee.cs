using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaar.Forms
{
    public partial class AddandEditEmployee : Form
    {
        private EmployeeManager mng = new EmployeeManager();
        private LoginManager loginManager = new LoginManager();
        public string EditOrAdd { get; private set; }
        private Employee selectedEmp;

        public AddandEditEmployee(string editOrAdd, Employee emp)
        {
            InitializeComponent();
            // Set the selected employee:
            this.selectedEmp = emp;

            // Set if the form is for editing of adding employees:
            this.EditOrAdd = editOrAdd;

            if (editOrAdd == "Edit")
            {
                // If edit: Show the editEmployee panel and set values for selected employee:
                name1TB.Text = selectedEmp.Name;
                email1TB.Text = selectedEmp.Email;
                PhoneNumber1TB.Text = selectedEmp.PhoneNumber;
                positions1CB.Text = selectedEmp.Position;
                label13.Text = selectedEmp.Id.ToString();
                editEmployeePN.Show();
                editEmployeePN.BringToFront();
            }
            if (editOrAdd == "Add")
            {
                // If add: Show the addEmployee panel:
                addEmployeePN.Show();
                addEmployeePN.BringToFront();
            }
        }

        private void submitBT_Click(object sender, EventArgs e) // Add employee
        {
            // Check if all fields are filled:
            if (emailTB.Text == "" || passwordTB.Text == "" || positionCB.SelectedItem == null || nameTB.Text == "")
            {
                MessageBox.Show("Not all mandatory fields are filled in.");
            }
            else
            {
                // Add a new employee
                mng.AddEmployee(emailTB.Text, passwordTB.Text, (string)positionCB.SelectedItem, nameTB.Text, PhoneNumberTB.Text);

                // Send email to employee
                loginManager.SendEmail(emailTB.Text, passwordTB.Text);
                MessageBox.Show($"Successfully added new employee! \nAn email with details about the account is send to {emailTB.Text}.");
                emailTB.Clear();
                passwordTB.Clear();
                nameTB.Clear();
                PhoneNumberTB.Clear();
                positionCB.SelectedIndex = -1;
            }
        }

        private void button1_Click(object sender, EventArgs e) // Edit employee
        {
            // Check if all fields are filled:
            if (email1TB.Text == "" || password1TB.Text == "" || positions1CB.SelectedItem == null || name1TB.Text == "" || PhoneNumber1TB.Text == "")
            {
                MessageBox.Show("Not all mandatory fields are filled in.");
            }
            else
            {
                // Edit the selected employee:
                bool result = mng.EditEmployee(selectedEmp.Id, email1TB.Text, password1TB.Text, (string)positions1CB.SelectedItem, name1TB.Text, PhoneNumber1TB.Text);
                if (result)
                {
                    MessageBox.Show("Successfully updated employee data.");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
