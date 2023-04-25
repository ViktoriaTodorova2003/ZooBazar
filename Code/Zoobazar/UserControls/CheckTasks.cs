using ZooBazaar.Forms;
using ZooBazaar.Model__Business_layer_.Jobs;

namespace ZooBazaar
{
    public partial class CheckTasks : UserControl
    {
        JobManager jobManager = new JobManager();
        List<Job> jobs;

        public CheckTasks()
        {
            InitializeComponent();
            jobs = jobManager.GetJobs();
            foreach (Job job in jobs)
            {
                lbTasks.Items.Add($"{job.Name} | Status: {job.Status} | Assigned To: {job.Assignee.Name}");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            // Filter tasks results
            if (comboBox1.SelectedIndex > -1)
            {
                foreach (Job job in jobManager.GetJobs())
                {
                    if (job.Status == comboBox1.SelectedItem.ToString())
                    {
                        lbTasks.Items.Clear();
                        lbTasks.Items.Add($"{job.Name} | Status: {job.Status} | Assigned To: {job.Assignee.Name}");
                    }
                }
            }
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void lbTasks_DoubleClick_1(object sender, EventArgs e)
        {
            if (lbTasks.SelectedItem != null)
            {
                string jobString = "";
                Job selectedJob = new Job();

                foreach (char c in lbTasks.SelectedItem.ToString())
                {
                    if (c == 124 && jobString.Count() > 0)
                    {
                        jobString = jobString.Remove(jobString.Count() - 1);
                        break;
                    }
                    else
                    {
                        jobString += c;
                    }
                }

                foreach (Job job in jobManager.GetJobs())
                {
                    if (jobString == job.Name)
                    {
                        selectedJob = job;
                    }
                }

                if (selectedJob != null)
                {
                    MyTasks taskInfo = new MyTasks(selectedJob);
                    taskInfo.Show();
                    taskInfo.Update();
                }
            }
        }
    }
}
