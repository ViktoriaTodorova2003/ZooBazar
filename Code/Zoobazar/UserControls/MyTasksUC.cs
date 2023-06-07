using System.Diagnostics;
using System.Windows.Forms;
using ZooBazaar.Forms;
using ZooBazaar.Forms__Presentation_layer_;
using ZooBazaar.ModelBusinesslayer.Jobs;
using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaar.UserControls
{
    public partial class MyTasksUC : UserControl
    {
        MainForm main;
        Employee employee;
        JobManager jobManager = new JobManager();
        List<Job> myJobs = new List<Job>();
        EmployeeManager employeeManager;

        public MyTasksUC(Employee employee, EmployeeManager employeeManager)
        {
            InitializeComponent();
            this.employee = employee;
            this.employeeManager = employeeManager;

            markCompleteBT.FlatStyle = FlatStyle.Flat;
            markCompleteBT.FlatAppearance.BorderColor = Color.FromArgb(113, 205, 86);
            accountSettingsBT.FlatStyle = FlatStyle.Flat;
            button1.FlatStyle = FlatStyle.Flat;
            MyTasksUC_Load(null, null);
        }

        public void GetMain(MainForm mainform)
        {
            main = mainform;
        }

        private void markCompleteBT_Click_1(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                foreach (Job job in jobManager.GetJobs())
                {
                    if (listBox1.SelectedItem.ToString() == jobManager.GetInfo(job))
                    {
                        job.Status = "Done";
                        jobManager.UpdateStatus(job);
                        MyTasksUC_Load(sender, e);
                        MessageBox.Show("Successfully completed task!");
                        break;
                    }
                }
            }
        }

        private void MyTasksUC_Load(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = allTasksTab;
            listBox1.Items.Clear();
            foreach (Job job in jobManager.GetJobs())
            {
                if (job.Assignee.Id == employee.Id && job.Status != "Done")
                {
                    listBox1.Items.Add(jobManager.GetInfo(job));
                }
            }
        }

        private void accountSettingsBT_Click(object sender, EventArgs e)
        {
            Account account = new Account(employee, employeeManager);
            account.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Log out:
            Login login = new Login();
            login.Show();
            main.Close();
        }

        private void btnMoveTask_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                foreach (Job job in jobManager.GetJobs())
                {
                    if (listBox1.SelectedItem != null)
                    {
                        if (listBox1.SelectedItem.ToString() == jobManager.GetInfo(job))
                        {
                            if (job.Priority != "HIGH")
                            {
                                job.StartDate = job.StartDate.AddDays(Convert.ToDouble(nudDays.Value));
                                job.Priority = "HIGH";
                                jobManager.UpdateDate(job);
                                MyTasksUC_Load(sender, e);
                                MessageBox.Show($"Task has been moved to {job.StartDate}");
                            }
                            else
                            {
                                MessageBox.Show("You can't move high priority Tasks");
                            }
                        }
                    }
                }
            }
        }

        private void tabControl1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (Job job in jobManager.GetJobs())
            {
                if (job.Assignee.Id == employee.Id && job.Status != "Done")
                {
                    if (tabControl1.SelectedTab == todayTasksTab)
                    {
                        if (job.StartDate.Date == DateTime.Today)
                        {
                            listBox1.Items.Add(jobManager.GetInfo(job));
                        }
                    }
                    if (tabControl1.SelectedTab == tomorrowTasksTab)
                    {
                        DateTime tomorrow = DateTime.Today.AddDays(1);
                        if (job.StartDate.Date == tomorrow)
                        {
                            listBox1.Items.Add(jobManager.GetInfo(job));
                        }
                    }
                    if (tabControl1.SelectedTab == thisWeeksTasksTab)
                    {
                        if (job.StartDate.Date >= DateTime.Today && job.StartDate.Date <= DateTime.Today.AddDays(7))
                        {
                            listBox1.Items.Add(jobManager.GetInfo(job));
                        }
                    }
                    if (tabControl1.SelectedTab == allTasksTab)
                    {
                        listBox1.Items.Add(jobManager.GetInfo(job));
                    }
                }
            }
        }

		private void accountSettingsBT_Click_1(object sender, EventArgs e)
		{
			Account account = new Account(employee, employeeManager);
			account.Show();
		}
	}
}

