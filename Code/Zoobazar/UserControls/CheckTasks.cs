using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Model__Business_layer_.Jobs;

namespace ZooBazaar
{
	public partial class CheckTasks : UserControl
	{
		JobManager jobManager = new JobManager();
		
		public CheckTasks()
		{
			InitializeComponent();
            List<Job> jobs = jobManager.GetJobs();
            foreach (Job j in jobs)
			{
                lbTasks.Items.Add(j);
            }
			
		}
	}
}
