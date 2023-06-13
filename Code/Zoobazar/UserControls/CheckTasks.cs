using ZooBazaar.Forms;
using ZooBazaar.ModelBusinesslayer.Animals;
using ZooBazaar.ModelBusinesslayer.Jobs;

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
            dataGridView1.ColumnCount = 4;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns[0].DataPropertyName = "Name";
            dataGridView1.Columns[0].HeaderText = "Job";
            dataGridView1.Columns[1].DataPropertyName = "Animal.Name";
            dataGridView1.Columns[1].HeaderText = "Animal";
            dataGridView1.Columns[2].DataPropertyName = "Priority";
            dataGridView1.Columns[2].HeaderText = "Priority";
            dataGridView1.Columns[3].DataPropertyName = "Status";
            dataGridView1.Columns[3].HeaderText = "Status";
            dataGridView1.DataSource = jobs;
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            Job selectedJob = (Job)dataGridView1.CurrentRow.DataBoundItem;
            MyTasks taskInfo = new MyTasks(selectedJob);
            taskInfo.Show();
            taskInfo.Update();
        }
    }
}
