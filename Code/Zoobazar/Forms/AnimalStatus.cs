using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Model__Business_layer_.Animals;

namespace ZooBazaar.Forms
{
	public partial class AnimalStatus : Form
	{
		AnimalManager animalManager;
		public AnimalStatus(AnimalManager animalManager)
		{
			InitializeComponent();
			this.animalManager = animalManager;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (tbStatus.Text == string.Empty)
			{
				MessageBox.Show("Please, input the status");
			}
			else
			{
				animalManager.ChangeStatus(tbStatus.Text);
				MessageBox.Show("Status has been successfully updates!");
				this.Close();
			}
		}
	}
}
