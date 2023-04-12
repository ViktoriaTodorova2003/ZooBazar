using System.Diagnostics;
using ZooBazaar.Forms;
using ZooBazaar.Forms__Presentation_layer_;
using ZooBazaar.Model__Business_layer_.Jobs;
using ZooBazaar.Model__Business_layer_.Users;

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

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void accountSettingsBT_Click_1(object sender, EventArgs e)
        {
            Account account = new Account(employee);
            account.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // Log out:
            Login login = new Login();
            login.Show();
            main.Close();
        }

        private void markCompleteBT_Click_1(object sender, EventArgs e)
        {
            Job job = myTasksList.SelectedItem as Job;
            if (job != null)
            {
                job.Status = "Completed";
                jobManager.UpdateStatus(job);
                MyTasksUC_Load(sender, e);
                MessageBox.Show("Successfully completed task!");
            }
        }

        private void myTasksLB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void MyTasksUC_Load(object sender, EventArgs e)
        {
            myJobs.Clear();
            foreach (Job job in jobManager.GetJobs())
            {
                if (job.Assignee.Id == employee.Id && job.Status != "Completed")
                {
                    myJobs.Add(job);
                    Debug.WriteLine("Job added to list: " + job.Id);
                }
            }
            Debug.WriteLine("Number of tasks: " + myJobs.Count);
            myTasksList.DisplayMember = "ToString";
            myTasksList.DataSource = myJobs;
        }

        private void myTasksList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
