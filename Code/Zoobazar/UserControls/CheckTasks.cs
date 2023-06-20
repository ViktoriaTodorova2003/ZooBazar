using System.Data;
using System.Windows.Forms;
using ZooBazaar.Forms;
using ZooBazaar.ModelBusinesslayer.Jobs;

namespace ZooBazaar
{
    public partial class CheckTasks : UserControl
    {
        JobManager jobManager = new JobManager();
        BindingSource jobs = new();

        public CheckTasks()
        {
            InitializeComponent();
            jobs.DataSource = jobManager.GetJobs();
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

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridViewColumn column = dataGridView1.Columns[e.ColumnIndex];
            if (column.DataPropertyName.Contains("."))
            {
                object data = dataGridView1.Rows[e.RowIndex].DataBoundItem;
                string[] properties = column.DataPropertyName.Split('.');
                for (int i = 0; i < properties.Length && data != null; i++)
                    data = data.GetType().GetProperty(properties[i]).GetValue(data);
                dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = data;
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            jobs.Clear();
            foreach (Job job in jobManager.GetJobs())
            {
                if (tabControl1.SelectedTab == todayTasksTab)
                {
                    if (job.StartDate.Date == DateTime.Today)
                    {
                        jobs.Add(job);
                    }
                }
                else if (tabControl1.SelectedTab == tomorrowTasksTab)
                {
                    DateTime tomorrow = DateTime.Today.AddDays(1);
                    if (job.StartDate.Date == tomorrow)
                    {
                        jobs.Add(job);
                    }
                }
                else if (tabControl1.SelectedTab == thisWeeksTasksTab)
                {
                    if (job.StartDate.Date >= DateTime.Today && job.StartDate.Date <= DateTime.Today.AddDays(7))
                    {
                        jobs.Add(job);
                    }
                }
                else if (tabControl1.SelectedTab == allTasksTab)
                {
                    jobs.Add(job);
                }
            }
            dataGridView1.Refresh();
            dataGridView1.Update();
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            Job? selectedJob = (Job)dataGridView1.CurrentRow.DataBoundItem;
            if (selectedJob != null)
            {
                MyTasks taskInfo = new MyTasks(selectedJob);
                taskInfo.Show();
                taskInfo.Update();
            }
        }
    }
}
