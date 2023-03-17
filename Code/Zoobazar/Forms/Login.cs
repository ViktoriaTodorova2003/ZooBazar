using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZooBazaar.Forms__Presentation_layer_;
using ZooBazaar.Model__Business_layer_.Users;
using ZooBazaar.UserControls;

namespace ZooBazaar
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void loginBT_Click(object sender, EventArgs e)
        {
        
        
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Close();
            /*            MainForm mainForm = new MainForm();
                        AnimalUC animalUC = new AnimalUC();
                        LoginManager loginManager = new LoginManager();

                        bool result = loginManager.CheckLogin(emailTB.Text, passwordTB.Text);

                        if (result)
                        {
                            switch (loginManager.CurrentEmployeePosition)
                            {
                                case "ProfessionalCaregiver":
                                    mainForm.Show();
                                    this.Close();
                                    break;
                                case "SecondaryCaregiver":
                                    animalUC.addAnimalButton.Hide();
                                    animalUC.deleteAnimalButton.Hide();
                                    mainForm.Show();
                                    this.Close();
                                    break;
                                case "Admin":
                                    mainForm.Show();
                                    this.Close();
                                    break;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Wrong login details.");
                        }*/
        }

        private void Login_Load(object sender, EventArgs e)
        {
        }
    }
}
