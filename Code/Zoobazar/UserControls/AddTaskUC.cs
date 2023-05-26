using ZooBazaar.ModelBusinesslayer.Jobs;

namespace ZooBazaar.UserControls
{
    public partial class AddTaskUC : UserControl
    {
        JobManager jobMng;

        public AddTaskUC()
        {
            InitializeComponent();
            jobMng = new JobManager();
        }

        private void submitBtn_Click(object sender, EventArgs e)
        {
            if (titleTB.Text != null && descriptionTB.Text != null && cbxPriority.Text != null)
            {
                bool successfull = jobMng.AddJob(startDate.Value, Convert.ToInt32(nudHours.Value) ,titleTB.Text, descriptionTB.Text, "Unassigned", cbxPriority.Text);

                if (successfull)
                {
                    MessageBox.Show("Successfully added task!");
                    titleTB.Clear();
                    descriptionTB.Clear();
                }
            }
            else
            {
                MessageBox.Show("Not all mandatory fields are filled.");
            }
        }
    }
}
