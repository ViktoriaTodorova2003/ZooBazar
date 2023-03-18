namespace ZooBazaar.Forms__Presentation_layer_
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.usercontrolPanel = new System.Windows.Forms.Panel();
            this.panel = new System.Windows.Forms.Panel();
            this.homeuc1 = new ZooBazaar.UserControls.MyTasks();
            this.checkTasks1 = new ZooBazaar.CheckTasks();
            this.assignTask1 = new ZooBazaar.AssignTask();
            this.animaluc1 = new ZooBazaar.UserControls.AnimalUC();
            this.btnAnimals = new System.Windows.Forms.Button();
            this.btnAssignTask = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnCheckTasks = new System.Windows.Forms.Button();
            this.plNavBar = new System.Windows.Forms.Panel();
            this.settingsBT = new System.Windows.Forms.Button();
            this.adminSettings1 = new ZooBazaar.UserControls.AdminSettings();
            this.usercontrolPanel.SuspendLayout();
            this.panel.SuspendLayout();
            this.plNavBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // usercontrolPanel
            // 
            this.usercontrolPanel.Controls.Add(this.panel);
            this.usercontrolPanel.Location = new System.Drawing.Point(-1, 48);
            this.usercontrolPanel.Name = "usercontrolPanel";
            this.usercontrolPanel.Size = new System.Drawing.Size(802, 404);
            this.usercontrolPanel.TabIndex = 1;
            // 
            // panel
            // 
            this.panel.Controls.Add(this.adminSettings1);
            this.panel.Controls.Add(this.homeuc1);
            this.panel.Controls.Add(this.checkTasks1);
            this.panel.Controls.Add(this.assignTask1);
            this.panel.Controls.Add(this.animaluc1);
            this.panel.Location = new System.Drawing.Point(1, 6);
            this.panel.Name = "panel";
            this.panel.Size = new System.Drawing.Size(801, 398);
            this.panel.TabIndex = 0;
            // 
            // homeuc1
            // 
            this.homeuc1.Location = new System.Drawing.Point(0, 0);
            this.homeuc1.Name = "homeuc1";
            this.homeuc1.Size = new System.Drawing.Size(1004, 501);
            this.homeuc1.TabIndex = 3;
            // 
            // checkTasks1
            // 
            this.checkTasks1.Location = new System.Drawing.Point(-2, -1);
            this.checkTasks1.Name = "checkTasks1";
            this.checkTasks1.Size = new System.Drawing.Size(1001, 498);
            this.checkTasks1.TabIndex = 2;
            // 
            // assignTask1
            // 
            this.assignTask1.Location = new System.Drawing.Point(-2, 0);
            this.assignTask1.Name = "assignTask1";
            this.assignTask1.Size = new System.Drawing.Size(1001, 498);
            this.assignTask1.TabIndex = 1;
            // 
            // animaluc1
            // 
            this.animaluc1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.animaluc1.Location = new System.Drawing.Point(-2, -5);
            this.animaluc1.Name = "animaluc1";
            this.animaluc1.Size = new System.Drawing.Size(1004, 501);
            this.animaluc1.TabIndex = 0;
            // 
            // btnAnimals
            // 
            this.btnAnimals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.btnAnimals.ForeColor = System.Drawing.Color.White;
            this.btnAnimals.Location = new System.Drawing.Point(2, -1);
            this.btnAnimals.Name = "btnAnimals";
            this.btnAnimals.Size = new System.Drawing.Size(144, 56);
            this.btnAnimals.TabIndex = 1;
            this.btnAnimals.Text = "Animals";
            this.btnAnimals.UseVisualStyleBackColor = false;
            this.btnAnimals.Click += new System.EventHandler(this.btnAnimals_Click);
            // 
            // btnAssignTask
            // 
            this.btnAssignTask.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.btnAssignTask.ForeColor = System.Drawing.Color.White;
            this.btnAssignTask.Location = new System.Drawing.Point(286, -1);
            this.btnAssignTask.Name = "btnAssignTask";
            this.btnAssignTask.Size = new System.Drawing.Size(144, 57);
            this.btnAssignTask.TabIndex = 4;
            this.btnAssignTask.Text = "Assign Task";
            this.btnAssignTask.UseVisualStyleBackColor = false;
            this.btnAssignTask.Click += new System.EventHandler(this.btnAssignTask_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(143, -1);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(144, 56);
            this.btnHome.TabIndex = 0;
            this.btnHome.Text = "My tasks";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnCheckTasks
            // 
            this.btnCheckTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.btnCheckTasks.ForeColor = System.Drawing.Color.White;
            this.btnCheckTasks.Location = new System.Drawing.Point(428, 0);
            this.btnCheckTasks.Name = "btnCheckTasks";
            this.btnCheckTasks.Size = new System.Drawing.Size(144, 56);
            this.btnCheckTasks.TabIndex = 2;
            this.btnCheckTasks.Text = "Check Tasks";
            this.btnCheckTasks.UseVisualStyleBackColor = false;
            this.btnCheckTasks.Click += new System.EventHandler(this.btnCheckTasks_Click);
            // 
            // plNavBar
            // 
            this.plNavBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.plNavBar.Controls.Add(this.settingsBT);
            this.plNavBar.Controls.Add(this.btnCheckTasks);
            this.plNavBar.Controls.Add(this.btnHome);
            this.plNavBar.Controls.Add(this.btnAssignTask);
            this.plNavBar.Controls.Add(this.btnAnimals);
            this.plNavBar.Location = new System.Drawing.Point(-2, 0);
            this.plNavBar.Name = "plNavBar";
            this.plNavBar.Size = new System.Drawing.Size(803, 56);
            this.plNavBar.TabIndex = 0;
            // 
            // settingsBT
            // 
            this.settingsBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.settingsBT.ForeColor = System.Drawing.Color.White;
            this.settingsBT.Location = new System.Drawing.Point(722, 0);
            this.settingsBT.Name = "settingsBT";
            this.settingsBT.Size = new System.Drawing.Size(81, 56);
            this.settingsBT.TabIndex = 5;
            this.settingsBT.Text = "Admin";
            this.settingsBT.UseVisualStyleBackColor = false;
            this.settingsBT.Click += new System.EventHandler(this.settingsBT_Click);
            // 
            // adminSettings1
            // 
            this.adminSettings1.Location = new System.Drawing.Point(-3, -2);
            this.adminSettings1.Name = "adminSettings1";
            this.adminSettings1.Size = new System.Drawing.Size(804, 400);
            this.adminSettings1.TabIndex = 4;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.plNavBar);
            this.Controls.Add(this.usercontrolPanel);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.usercontrolPanel.ResumeLayout(false);
            this.panel.ResumeLayout(false);
            this.plNavBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

		#endregion
        private Panel usercontrolPanel;
        private Panel panel;
        private UserControls.MyTasks homeuc1;
        private CheckTasks checkTasks1;
        private AssignTask assignTask1;
        private UserControls.AnimalUC animaluc1;
        private Button btnAnimals;
        private Button btnAssignTask;
        private Button btnHome;
        private Button btnCheckTasks;
        private Panel plNavBar;
        private Button settingsBT;
        private UserControls.AdminSettings adminSettings1;
    }
}