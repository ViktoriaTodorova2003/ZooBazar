using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZooBazaar.Forms
{
    public partial class AnimalInfo : Form
    {
        public AnimalInfo(bool hasAccess)
        {
            InitializeComponent();
            if(hasAccess == false)
            {
                editAnimalBT.Visible = false;
            }
        }

        private void AnimalInfo_Load(object sender, EventArgs e)
        {
            editAnimalPanel.Hide();
        }

        private void editAnimalBT_Click(object sender, EventArgs e)
        {
            editAnimalPanel.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void submitBT_Click(object sender, EventArgs e)
        {
            editAnimalPanel.Hide();
        }
    }
}
