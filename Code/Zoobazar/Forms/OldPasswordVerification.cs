using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaar.Forms
{
	public partial class OldPasswordVerification : Form
	{
		public EventHandler OldPasswordVerified;
		LoginManager loginManager = new LoginManager();
		EmployeeManager employeeManager;
		Employee emp;
		public OldPasswordVerification( EmployeeManager employeeManager)
		{
			InitializeComponent();
			this.employeeManager = employeeManager;
		}

		private void btnVerify_Click(object sender, EventArgs e)
		{
			//emp = loginManager.CheckLogin(employeeManager.GetLoggedInEmployee().Email, tbOldPassword.Text);
			if (employeeManager.GetLoggedInEmployee().password == loginManager.HashPassword(tbOldPassword.Text))
			{
				OldPasswordVerified?.Invoke(this, EventArgs.Empty);
				this.Close();
			}
			else
			{
				MessageBox.Show("Wrong password, please try again");
			}
		}
	}
}
