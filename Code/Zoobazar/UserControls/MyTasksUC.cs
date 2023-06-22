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

        int columnIndex;
        int rowIndex;

        public MyTasksUC(Employee employee)
        {
            InitializeComponent();
            this.employee = employee;
            this.employeeManager = employeeManager;

            markCompleteBT.FlatStyle = FlatStyle.Flat;
            markCompleteBT.FlatAppearance.BorderColor = Color.FromArgb(113, 205, 86);
            accountSettingsBT.FlatStyle = FlatStyle.Flat;
            button1.FlatStyle = FlatStyle.Flat;
            dgvMyTasks.DataSource = jobManager.GetJobs();
            dgvMyTasks.Columns["EndDate"].Visible = false;
            dgvMyTasks.Columns["Id"].Visible = false;
            //MyTasksUC_Load(null, null);
        }

        public void GetMain(MainForm mainform)
        {
            main = mainform;
        }

        private void markCompleteBT_Click_1(object sender, EventArgs e)
        {
             columnIndex = dgvMyTasks.CurrentCellAddress.X;
             rowIndex = dgvMyTasks.CurrentCellAddress.Y;
            if (columnIndex == 0)
            {
                MessageBox.Show("Please select a task name or Id");
            }
            else
            {
                string status = (string)dgvMyTasks.Rows[rowIndex].Cells[7].Value;
                int id = (int)dgvMyTasks.Rows[rowIndex].Cells[0].Value;
                if (status != "Done")
                {
                    var result = MessageBox.Show("Do you want to mark this task as Done?", "Are You Sure?", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        status = "Done";
                        jobManager.UpdateStatus(id, status);
                        dgvMyTasks.DataSource = jobManager.GetJobs();
                        dgvMyTasks.Update();
                        dgvMyTasks.Refresh();
                    }
                    
                }
            }
        }

        //private void MyTasksUC_Load(object sender, EventArgs e)
        //{
        //    tabControl1.SelectedTab = allTasksTab;
        //    myTasksList.Items.Clear();
        //    foreach (Job job in jobManager.GetJobs())
        //    {
        //        if (job.Assignee.Id == employee.Id && job.Status != "Done")
        //        {
        //            myTasksList.Items.Add(jobManager.GetInfo(job));
        //        }
        //    }
        //}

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
            //columnIndex = dgvMyTasks.CurrentCellAddress.X;
            //rowIndex = dgvMyTasks.CurrentCellAddress.Y;
            if (columnIndex != 2)
            {
                MessageBox.Show("Please select a Date");
            }
            else
            {
                try
                {
                    DateTime date = (DateTime)dgvMyTasks.Rows[rowIndex].Cells[2].Value;
                    string priority = (string)dgvMyTasks.Rows[rowIndex].Cells[8].Value;
                    int id = (int)dgvMyTasks.Rows[rowIndex].Cells[0].Value;
                    if (priority != "HIGH")
                    {
                        date = date.AddDays(Convert.ToDouble(nudDays.Value));
                        priority = "HIGH";
                        jobManager.UpdateDate(id, date, priority);
                        dgvMyTasks.DataSource = jobManager.GetJobs();
                        dgvMyTasks.Update();
                        dgvMyTasks.Refresh();
                    }
                    else
                    {
                        MessageBox.Show("You cannot move High priority tasks to a different date");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

               
            }
        }

        private void dgvMyTasks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (rowIndex >= 0)
            {
                columnIndex = dgvMyTasks.CurrentCellAddress.X;
                rowIndex = dgvMyTasks.CurrentCellAddress.Y;
            }

        }
    }
}

        //    private void tabControl1_SelectedIndexChanged_1(object sender, EventArgs e)
        //    {
        //        myTasksList.Items.Clear();
        //        foreach (Job job in jobManager.GetJobs())
        //        {
        //            if (job.Assignee.Id == employee.Id && job.Status != "Done")
        //            {
        //                if (tabControl1.SelectedTab == todayTasksTab)
        //                {
        //                    if (job.StartDate.Date == DateTime.Today)
        //                    {
        //                        myTasksList.Items.Add(jobManager.GetInfo(job));
        //                    }
        //                }
        //                if (tabControl1.SelectedTab == tomorrowTasksTab)
        //                {
        //                    DateTime tomorrow = DateTime.Today.AddDays(1);
        //                    if (job.StartDate.Date == tomorrow)
        //                    {
        //                        myTasksList.Items.Add(jobManager.GetInfo(job));
        //                    }
        //                }
        //                if (tabControl1.SelectedTab == thisWeeksTasksTab)
        //                {
        //                    if (job.StartDate.Date >= DateTime.Today && job.StartDate.Date <= DateTime.Today.AddDays(7))
        //                    {
        //                        myTasksList.Items.Add(jobManager.GetInfo(job));
        //                    }
        //                }
        //                if (tabControl1.SelectedTab == allTasksTab)
        //                {
        //                    myTasksList.Items.Add(jobManager.GetInfo(job));
        //                }
        //            }
        //        }
        //    }
        //}
    

