using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Forms;

namespace ZooBazaar.UserControls
{
    public partial class MyTasks : UserControl
    {
        public MyTasks()
        {
            InitializeComponent();
            markCompleteBT.FlatStyle = FlatStyle.Flat;
            markCompleteBT.FlatAppearance.BorderColor = Color.FromArgb(113, 205, 86);
            accountSettingsBT.FlatStyle = FlatStyle.Flat;
        }

        private void markCompleteBT_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            /*Forms.MyTasks myTasks = new Forms.MyTasks();
            myTasks.Show();*/
        }

        private void accountSettingsBT_Click(object sender, EventArgs e)
        {

        }
    }
}
