using System.Data.SqlClient;
using ZooBazaar.Forms;
using ZooBazaar.Forms__Presentation_layer_;
using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaar
{
    public partial class Login : Form
    {
        public Employee employee { get; private set; }

        public Login()
        {
            InitializeComponent();
        }

        private void loginBT_Click(object sender, EventArgs e)
        {
            LoginManager loginManager = new LoginManager();
            EmployeeManager employeeManager = new EmployeeManager();
            Employee emp = null;

            try
            {
                using (Loading loading = new Loading())
                {
                    loading.Show();
                    loading.Refresh();
                    emp = loginManager.CheckLogin(emailTB.Text, passwordTB.Text);
                    employeeManager.SetLoggedInEmployee(emp);
                }
            }
            catch (SqlException)
            {
                DialogResult result = MessageBox.Show("The server could not be found.\nCheck if you're connected to the vdi.fhict.nl VPN.", "Connection error", MessageBoxButtons.RetryCancel);
                if (result == DialogResult.Retry)
                {
                    this.loginBT_Click(sender, e);
                    return;
                }
                else
                {
                    return;
                }
            }

            if (emp == null)
            {
                MessageBox.Show("Wrong login details.");
            }
            else
            {
                this.employee = emp;

                #region First login prompt
                if (employeeManager.loggedInEmployee.FirstLogin)
                {
                    FirstLogin login = new FirstLogin(emp, employeeManager);
                    login.Show();
                    this.Hide();
                }
                else
                {
                    MainForm mainForm = new MainForm(emp, employeeManager);
                    mainForm.Show();
                    this.Hide();
                }
                #endregion
            }
        }
    }
}
