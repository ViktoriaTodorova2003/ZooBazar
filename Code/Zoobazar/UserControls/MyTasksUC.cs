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

           
        public MyTasksUC()
        {
            InitializeComponent();
            markCompleteBT.FlatStyle = FlatStyle.Flat;
            markCompleteBT.FlatAppearance.BorderColor = Color.FromArgb(113, 205, 86);
            accountSettingsBT.FlatStyle = FlatStyle.Flat;
            button1.FlatStyle = FlatStyle.Flat;
        }

        private void MyTasksUC_Shown(object sender, EventArgs e)
        {
            myTasksLB.Items.Clear();
            foreach (Job job in jobManager.GetJobs())
            {
                if (job.Assignee.Id == employee.Id && job.Status != "Completed")
                {
                    myTasksLB.Items.Add(job);
                }
            }
        }

        public void LogOut(MainForm mainform)
        {
            main = mainform;
        }

        public void GetEmployee(Employee emp)
        {
            employee = emp;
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
            Job job = myTasksLB.SelectedItem as Job;
            if (job != null)
            {
                job.Status = "Completed";
                jobManager.UpdateStatus(job);
                MyTasksUC_Shown(sender, e);
                MessageBox.Show("Successfully completed task!");
            }
        }

        private void myTasksLB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void MyTasksUC_Load(object sender, EventArgs e)
        {
            myTasksLB.Items.Clear();
            foreach (Job job in jobManager.GetJobs())
            {
                if (job.Assignee.Id == employee.Id && job.Status != "Completed")
                {
                    myTasksLB.Items.Add(job);
                }
            }
        }
    }
}
