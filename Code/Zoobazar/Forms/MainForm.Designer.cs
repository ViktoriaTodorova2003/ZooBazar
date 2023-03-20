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
            this.addTaskuc2 = new ZooBazaar.UserControls.AddTaskUC();
            this.assignTask2 = new ZooBazaar.AssignTask();
            this.checkTasks2 = new ZooBazaar.CheckTasks();
            this.animaluc2 = new ZooBazaar.UserControls.AnimalUC();
            this.adminSettings1 = new ZooBazaar.UserControls.AdminSettings();
            this.homeuc1 = new ZooBazaar.UserControls.MyTasksUC();
            this.btnAnimals = new System.Windows.Forms.Button();
            this.btnAssignTask = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnCheckTasks = new System.Windows.Forms.Button();
            this.plNavBar = new System.Windows.Forms.Panel();
            this.addTasBtn = new System.Windows.Forms.Button();
            this.adminBT = new System.Windows.Forms.Button();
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
            this.panel.Controls.Add(this.addTaskuc2);
            this.panel.Controls.Add(this.assignTask2);
            this.panel.Controls.Add(this.checkTasks2);
            this.panel.Controls.Add(this.animaluc2);
            this.panel.Controls.Add(this.adminSettings1);
            this.panel.Controls.Add(this.homeuc1);
            this.panel.Location = new System.Drawing.Point(1, 6);
            this.panel.Name = "panel";
            this.panel.Size = new System.Drawing.Size(801, 398);
            this.panel.TabIndex = 0;
            // 
            // addTaskuc2
            // 
            this.addTaskuc2.Location = new System.Drawing.Point(-5, -3);
            this.addTaskuc2.Name = "addTaskuc2";
            this.addTaskuc2.Size = new System.Drawing.Size(1010, 502);
            this.addTaskuc2.TabIndex = 8;
            this.addTaskuc2.Load += new System.EventHandler(this.addTaskuc2_Load);
            // 
            // assignTask2
            // 
            this.assignTask2.Location = new System.Drawing.Point(-2, 0);
            this.assignTask2.Name = "assignTask2";
            this.assignTask2.Size = new System.Drawing.Size(1001, 496);
            this.assignTask2.TabIndex = 7;
            // 
            // checkTasks2
            // 
            this.checkTasks2.Location = new System.Drawing.Point(-2, 0);
            this.checkTasks2.Name = "checkTasks2";
            this.checkTasks2.Size = new System.Drawing.Size(803, 398);
            this.checkTasks2.TabIndex = 6;
            this.checkTasks2.Load += new System.EventHandler(this.checkTasks2_Load);
            // 
            // animaluc2
            // 
            this.animaluc2.Location = new System.Drawing.Point(3, 0);
            this.animaluc2.Name = "animaluc2";
            this.animaluc2.Size = new System.Drawing.Size(798, 398);
            this.animaluc2.TabIndex = 2;
            // 
            // adminSettings1
            // 
            this.adminSettings1.Location = new System.Drawing.Point(-3, -2);
            this.adminSettings1.Name = "adminSettings1";
            this.adminSettings1.Size = new System.Drawing.Size(804, 400);
            this.adminSettings1.TabIndex = 4;
            // 
            // homeuc1
            // 
            this.homeuc1.Location = new System.Drawing.Point(0, 0);
            this.homeuc1.Name = "homeuc1";
            this.homeuc1.Size = new System.Drawing.Size(801, 398);
            this.homeuc1.TabIndex = 3;
            // 
            // btnAnimals
            // 
            this.btnAnimals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.btnAnimals.ForeColor = System.Drawing.Color.White;
            this.btnAnimals.Location = new System.Drawing.Point(132, -1);
            this.btnAnimals.Name = "btnAnimals";
            this.btnAnimals.Size = new System.Drawing.Size(132, 56);
            this.btnAnimals.TabIndex = 1;
            this.btnAnimals.Text = "Animals";
            this.btnAnimals.UseVisualStyleBackColor = false;
            this.btnAnimals.Click += new System.EventHandler(this.btnAnimals_Click_1);
            // 
            // btnAssignTask
            // 
            this.btnAssignTask.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.btnAssignTask.ForeColor = System.Drawing.Color.White;
            this.btnAssignTask.Location = new System.Drawing.Point(395, -1);
            this.btnAssignTask.Name = "btnAssignTask";
            this.btnAssignTask.Size = new System.Drawing.Size(132, 57);
            this.btnAssignTask.TabIndex = 4;
            this.btnAssignTask.Text = "Assign Task";
            this.btnAssignTask.UseVisualStyleBackColor = false;
            this.btnAssignTask.Click += new System.EventHandler(this.btnAssignTask_Click_1);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(2, -1);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(132, 56);
            this.btnHome.TabIndex = 0;
            this.btnHome.Text = "My tasks";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click_1);
            // 
            // btnCheckTasks
            // 
            this.btnCheckTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.btnCheckTasks.ForeColor = System.Drawing.Color.White;
            this.btnCheckTasks.Location = new System.Drawing.Point(263, -1);
            this.btnCheckTasks.Name = "btnCheckTasks";
            this.btnCheckTasks.Size = new System.Drawing.Size(132, 56);
            this.btnCheckTasks.TabIndex = 2;
            this.btnCheckTasks.Text = "Check Tasks";
            this.btnCheckTasks.UseVisualStyleBackColor = false;
            this.btnCheckTasks.Click += new System.EventHandler(this.btnCheckTasks_Click_1);
            // 
            // plNavBar
            // 
            this.plNavBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.plNavBar.Controls.Add(this.addTasBtn);
            this.plNavBar.Controls.Add(this.adminBT);
            this.plNavBar.Controls.Add(this.btnCheckTasks);
            this.plNavBar.Controls.Add(this.btnHome);
            this.plNavBar.Controls.Add(this.btnAssignTask);
            this.plNavBar.Controls.Add(this.btnAnimals);
            this.plNavBar.Location = new System.Drawing.Point(-2, 0);
            this.plNavBar.Name = "plNavBar";
            this.plNavBar.Size = new System.Drawing.Size(803, 56);
            this.plNavBar.TabIndex = 0;
            // 
            // addTasBtn
            // 
            this.addTasBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.addTasBtn.ForeColor = System.Drawing.Color.White;
            this.addTasBtn.Location = new System.Drawing.Point(526, -1);
            this.addTasBtn.Name = "addTasBtn";
            this.addTasBtn.Size = new System.Drawing.Size(132, 57);
            this.addTasBtn.TabIndex = 6;
            this.addTasBtn.Text = "Add task";
            this.addTasBtn.UseVisualStyleBackColor = false;
            this.addTasBtn.Click += new System.EventHandler(this.addTasBtn_Click);
            // 
            // adminBT
            // 
            this.adminBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.adminBT.ForeColor = System.Drawing.Color.White;
            this.adminBT.Location = new System.Drawing.Point(738, 0);
            this.adminBT.Name = "adminBT";
            this.adminBT.Size = new System.Drawing.Size(65, 56);
            this.adminBT.TabIndex = 5;
            this.adminBT.Text = "Admin";
            this.adminBT.UseVisualStyleBackColor = false;
            this.adminBT.Click += new System.EventHandler(this.adminBT_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.plNavBar);
            this.Controls.Add(this.usercontrolPanel);
            this.Name = "MainForm";
            this.Text = "Main form";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.usercontrolPanel.ResumeLayout(false);
            this.panel.ResumeLayout(false);
            this.plNavBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Panel usercontrolPanel;
        private Panel panel;
        private CheckTasks checkTasks1;
        private AssignTask assignTask1;
        private UserControls.AnimalUC animaluc1;
        private Button btnAnimals;
        private Button btnAssignTask;
        private Button btnHome;
        private Button btnCheckTasks;
        private Panel plNavBar;
        private Button adminBT;
        private UserControls.AdminSettings adminSettings1;
        private UserControls.MyTasksUC homeuc1;
        private UserControls.AnimalUC animaluc2;
        private CheckTasks checkTasks2;
        private Button addTasBtn;
        private UserControls.AddTaskUC addTaskuc1;
        private AssignTask assignTask2;
        private UserControls.AddTaskUC addTaskuc2;
    }
}