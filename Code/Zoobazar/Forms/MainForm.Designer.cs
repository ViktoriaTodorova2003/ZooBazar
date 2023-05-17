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
            btnAnimals = new Button();
            btnAssignTask = new Button();
            btnHome = new Button();
            btnCheckTasks = new Button();
            plNavBar = new Panel();
            employeesBtn = new Button();
            addTasBtn = new Button();
            adminBT = new Button();
            plNavBar.SuspendLayout();
            SuspendLayout();
            // 
            // usercontrolPanel
            // 
            usercontrolPanel.Location = new Point(-1, 48);
            usercontrolPanel.Name = "usercontrolPanel";
            usercontrolPanel.Size = new Size(802, 404);
            usercontrolPanel.TabIndex = 1;
            usercontrolPanel.Paint += usercontrolPanel_Paint;
            // 
            // btnAnimals
            // 
            btnAnimals.BackColor = Color.FromArgb(113, 205, 86);
            btnAnimals.ForeColor = Color.White;
            btnAnimals.Location = new Point(101, -1);
            btnAnimals.Name = "btnAnimals";
            btnAnimals.Size = new Size(99, 56);
            btnAnimals.TabIndex = 1;
            btnAnimals.Text = "Animals";
            btnAnimals.UseVisualStyleBackColor = false;
            btnAnimals.Click += btnAnimals_Click;
            // 
            // btnAssignTask
            // 
            btnAssignTask.BackColor = Color.FromArgb(113, 205, 86);
            btnAssignTask.ForeColor = Color.White;
            btnAssignTask.Location = new Point(299, -2);
            btnAssignTask.Name = "btnAssignTask";
            btnAssignTask.Size = new Size(99, 57);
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
            btnHome.Size = new Size(99, 56);
            btnHome.TabIndex = 0;
            btnHome.Text = "My tasks";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // btnCheckTasks
            // 
            btnCheckTasks.BackColor = Color.FromArgb(113, 205, 86);
            btnCheckTasks.ForeColor = Color.White;
            btnCheckTasks.Location = new Point(200, -1);
            btnCheckTasks.Name = "btnCheckTasks";
            btnCheckTasks.Size = new Size(99, 56);
            btnCheckTasks.TabIndex = 2;
            btnCheckTasks.Text = "Check Tasks";
            btnCheckTasks.UseVisualStyleBackColor = false;
            btnCheckTasks.Click += btnCheckTasks_Click_1;
            // 
            // plNavBar
            // 
            plNavBar.BackColor = Color.FromArgb(113, 205, 86);
            plNavBar.Controls.Add(employeesBtn);
            plNavBar.Controls.Add(addTasBtn);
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
            // employeesBtn
            // 
            employeesBtn.BackColor = Color.FromArgb(113, 205, 86);
            employeesBtn.FlatAppearance.BorderSize = 0;
            employeesBtn.FlatStyle = FlatStyle.Flat;
            employeesBtn.ForeColor = Color.White;
            employeesBtn.Location = new Point(496, -2);
            employeesBtn.Name = "employeesBtn";
            employeesBtn.Size = new Size(99, 57);
            employeesBtn.TabIndex = 7;
            employeesBtn.Text = "Planning";
            employeesBtn.UseVisualStyleBackColor = false;
            employeesBtn.Click += employeesBtn_Click;
            // 
            // addTasBtn
            // 
            addTasBtn.BackColor = Color.FromArgb(113, 205, 86);
            addTasBtn.ForeColor = Color.White;
            addTasBtn.Location = new Point(397, -2);
            addTasBtn.Name = "addTasBtn";
            addTasBtn.Size = new Size(99, 57);
            addTasBtn.TabIndex = 6;
            addTasBtn.Text = "Add task";
            addTasBtn.UseVisualStyleBackColor = false;
            addTasBtn.Click += addTasBtn_Click_1;
            // 
            // adminBT
            // 
            adminBT.BackColor = Color.FromArgb(113, 205, 86);
            adminBT.ForeColor = Color.White;
            adminBT.Location = new Point(738, 0);
            adminBT.Name = "adminBT";
            adminBT.Size = new Size(65, 56);
            adminBT.TabIndex = 5;
            adminBT.Text = "Admin";
            adminBT.UseVisualStyleBackColor = false;
            adminBT.Click += adminBT_Click_1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 444);
            Controls.Add(plNavBar);
            Controls.Add(usercontrolPanel);
            Name = "MainForm";
            Text = "ZooBazar Desktop";
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load_1;
            plNavBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel usercontrolPanel;
        private CheckTasks checkTasks1;
        private AssignTask assignTask1;
        private UserControls.AnimalUC animaluc1;
        private Button btnAnimals;
        private Button btnAssignTask;
        private Button btnHome;
        private Button btnCheckTasks;
        private Panel plNavBar;
        private Button adminBT;
        private UserControls.MyTasksUC homeuc1;
        private Button addTasBtn;
        private UserControls.AddTaskUC addTaskuc1;
        private Button employeesBtn;
    }
}
