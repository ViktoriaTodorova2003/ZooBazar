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
            usercontrolPanel = new Panel();
            panel = new Panel();
            checkTasks2 = new CheckTasks();
            assignTask1 = new AssignTask();
            animaluc2 = new UserControls.AnimalUC();
            adminSettings1 = new UserControls.AdminSettings();
            homeuc1 = new UserControls.MyTasksUC();
            btnAnimals = new Button();
            btnAssignTask = new Button();
            btnHome = new Button();
            btnCheckTasks = new Button();
            plNavBar = new Panel();
            adminBT = new Button();
            usercontrolPanel.SuspendLayout();
            panel.SuspendLayout();
            plNavBar.SuspendLayout();
            SuspendLayout();
            // 
            // usercontrolPanel
            // 
            usercontrolPanel.Controls.Add(panel);
            usercontrolPanel.Location = new Point(-1, 48);
            usercontrolPanel.Name = "usercontrolPanel";
            usercontrolPanel.Size = new Size(802, 404);
            usercontrolPanel.TabIndex = 1;
            // 
            // panel
            // 
            panel.Controls.Add(checkTasks2);
            panel.Controls.Add(assignTask1);
            panel.Controls.Add(animaluc2);
            panel.Controls.Add(adminSettings1);
            panel.Controls.Add(homeuc1);
            panel.Location = new Point(1, 6);
            panel.Name = "panel";
            panel.Size = new Size(801, 398);
            panel.TabIndex = 0;
            // 
            // checkTasks2
            // 
            checkTasks2.Location = new Point(-2, 0);
            checkTasks2.Name = "checkTasks2";
            checkTasks2.Size = new Size(803, 398);
            checkTasks2.TabIndex = 6;
            // 
            // assignTask1
            // 
            assignTask1.Location = new Point(-2, -1);
            assignTask1.Name = "assignTask1";
            assignTask1.Size = new Size(802, 398);
            assignTask1.TabIndex = 5;
            // 
            // animaluc2
            // 
            animaluc2.Location = new Point(3, 0);
            animaluc2.Name = "animaluc2";
            animaluc2.Size = new Size(798, 398);
            animaluc2.TabIndex = 2;
            // 
            // adminSettings1
            // 
            adminSettings1.Location = new Point(-3, -2);
            adminSettings1.Name = "adminSettings1";
            adminSettings1.Size = new Size(804, 400);
            adminSettings1.TabIndex = 4;
            // 
            // homeuc1
            // 
            homeuc1.Location = new Point(0, 0);
            homeuc1.Name = "homeuc1";
            homeuc1.Size = new Size(801, 398);
            homeuc1.TabIndex = 3;
            // 
            // btnAnimals
            // 
            btnAnimals.BackColor = Color.FromArgb(113, 205, 86);
            btnAnimals.ForeColor = Color.White;
            btnAnimals.Location = new Point(145, -1);
            btnAnimals.Name = "btnAnimals";
            btnAnimals.Size = new Size(144, 56);
            btnAnimals.TabIndex = 1;
            btnAnimals.Text = "Animals";
            btnAnimals.UseVisualStyleBackColor = false;
            btnAnimals.Click += btnAnimals_Click;
            // 
            // btnAssignTask
            // 
            btnAssignTask.BackColor = Color.FromArgb(113, 205, 86);
            btnAssignTask.ForeColor = Color.White;
            btnAssignTask.Location = new Point(286, -1);
            btnAssignTask.Name = "btnAssignTask";
            btnAssignTask.Size = new Size(144, 57);
            btnAssignTask.TabIndex = 4;
            btnAssignTask.Text = "Assign Task";
            btnAssignTask.UseVisualStyleBackColor = false;
            btnAssignTask.Click += btnAssignTask_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.FromArgb(113, 205, 86);
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(2, -1);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(144, 56);
            btnHome.TabIndex = 0;
            btnHome.Text = "My tasks";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // btnCheckTasks
            // 
            btnCheckTasks.BackColor = Color.FromArgb(113, 205, 86);
            btnCheckTasks.ForeColor = Color.White;
            btnCheckTasks.Location = new Point(428, 0);
            btnCheckTasks.Name = "btnCheckTasks";
            btnCheckTasks.Size = new Size(144, 56);
            btnCheckTasks.TabIndex = 2;
            btnCheckTasks.Text = "Check Tasks";
            btnCheckTasks.UseVisualStyleBackColor = false;
            btnCheckTasks.Click += btnCheckTasks_Click;
            // 
            // plNavBar
            // 
            plNavBar.BackColor = Color.FromArgb(113, 205, 86);
            plNavBar.Controls.Add(adminBT);
            plNavBar.Controls.Add(btnCheckTasks);
            plNavBar.Controls.Add(btnHome);
            plNavBar.Controls.Add(btnAssignTask);
            plNavBar.Controls.Add(btnAnimals);
            plNavBar.Location = new Point(-2, 0);
            plNavBar.Name = "plNavBar";
            plNavBar.Size = new Size(803, 56);
            plNavBar.TabIndex = 0;
            // 
            // adminBT
            // 
            adminBT.BackColor = Color.FromArgb(113, 205, 86);
            adminBT.ForeColor = Color.White;
            adminBT.Location = new Point(722, 0);
            adminBT.Name = "adminBT";
            adminBT.Size = new Size(81, 56);
            adminBT.TabIndex = 5;
            adminBT.Text = "Admin";
            adminBT.UseVisualStyleBackColor = false;
            adminBT.Click += settingsBT_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(plNavBar);
            Controls.Add(usercontrolPanel);
            Name = "MainForm";
            Text = "Main form";
            Load += MainForm_Load;
            usercontrolPanel.ResumeLayout(false);
            panel.ResumeLayout(false);
            plNavBar.ResumeLayout(false);
            ResumeLayout(false);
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
    }
}