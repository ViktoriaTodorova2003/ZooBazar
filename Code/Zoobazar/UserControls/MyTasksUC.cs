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

        public MyTasksUC(Employee employee)
        {
            InitializeComponent();
            this.employee = employee;

            markCompleteBT.FlatStyle = FlatStyle.Flat;
            markCompleteBT.FlatAppearance.BorderColor = Color.FromArgb(113, 205, 86);
            accountSettingsBT.FlatStyle = FlatStyle.Flat;
            button1.FlatStyle = FlatStyle.Flat;
            MyTasksUC_Load(null, null);
        }

        public void LogOut(MainForm mainform)
        {
            main = mainform;
        }

        private void markCompleteBT_Click_1(object sender, EventArgs e)
        {
            if (myTasksList.SelectedItem != null)
            {
                foreach (Job job in jobManager.GetJobs())
                {
                    if (myTasksList.SelectedItem.ToString() == jobManager.GetInfo(job))
                    {
                        job.Status = "Completed";
                        jobManager.UpdateStatus(job);
                        MyTasksUC_Load(sender, e);
                        MessageBox.Show("Successfully completed task!");
                    }
                }
            }
        }

        private void MyTasksUC_Load(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = allTasksTab;
            myTasksList.Items.Clear();
            foreach (Job job in jobManager.GetJobs())
            {
                if (job.Assignee.Id == employee.Id && job.Status != "Completed")
                {
                    myTasksList.Items.Add(jobManager.GetInfo(job));
                }
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            myTasksList.Items.Clear();
            foreach (Job job in jobManager.GetJobs())
            {
                if (job.Assignee.Id == employee.Id && job.Status != "Completed")
                {
                    if (tabControl1.SelectedTab == todayTasksTab)
                    {
                        if (job.EndDate.Date == DateTime.Today)
                        {
                            myTasksList.Items.Add(jobManager.GetInfo(job));
                        }
                    }
                    if (tabControl1.SelectedTab == tomorrowTasksTab)
                    {
                        DateTime tomorrow = DateTime.Today.AddDays(1);
                        if (job.EndDate.Date == tomorrow)
                        {
                            myTasksList.Items.Add(jobManager.GetInfo(job));
                        }
                    }
                    if (tabControl1.SelectedTab == thisWeeksTasksTab)
                    {
                        if (job.EndDate.Date >= DateTime.Today && job.EndDate.Date <= DateTime.Today.AddDays(7))
                        {
                            myTasksList.Items.Add(jobManager.GetInfo(job));
                        }
                    }
                    if (tabControl1.SelectedTab == allTasksTab)
                    {
                        myTasksList.Items.Add(jobManager.GetInfo(job));
                    }
                }
            }
        }

        private void accountSettingsBT_Click(object sender, EventArgs e)
        {
            Account account = new Account(employee);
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
            if (myTasksList.SelectedItem != null)
            {
                foreach (Job job in jobManager.GetJobs())
                {
                    if (myTasksList.SelectedItem != null)
                    {
                        if (myTasksList.SelectedItem.ToString() == jobManager.GetInfo(job))
                        {
                            if (job.Priority != "HIGH")
                            {
                                job.StartDate = job.StartDate.AddDays(Convert.ToDouble(nudDays.Value));
                                jobManager.UpdateDate(job);
                                MyTasksUC_Load(sender, e);
                                MessageBox.Show($"Task has been moved to {job.StartDate}");
                            }
                            else
                            {
                                string message = "This is a High Priority task, Are you sure you want to move it to a different date?";
                                string title = "Move Task";
                                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                                MessageBoxIcon icon = MessageBoxIcon.Warning;
                                DialogResult result = MessageBox.Show(message, title, buttons, icon);

                                if (result == DialogResult.Yes)
                                {
                                    job.StartDate = job.StartDate.AddDays(Convert.ToDouble(nudDays.Value));

                                    //if (job.StartDate > job.EndDate)
                                    //{
                                    //     job.EndDate = job.EndDate.AddDays(Convert.ToDouble(nudDays.Value));
                                    //}
                                    jobManager.UpdateDate(job);
                                    MyTasksUC_Load(sender, e);
                                    MessageBox.Show($"Task has been moved to {job.StartDate}");
                                }
                            }
                        }
                    }
                }
            }
        }

        private void todayTasksTab_Click(object sender, EventArgs e)
        {

        }

        private void tomorrowTasksTab_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}

