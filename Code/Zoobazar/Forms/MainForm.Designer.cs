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
            this.plNavBar = new System.Windows.Forms.Panel();
            this.btnAssignTask = new System.Windows.Forms.Button();
            this.btnCheckTasks = new System.Windows.Forms.Button();
            this.btnAnimals = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.usercontrolPanel = new System.Windows.Forms.Panel();
            this.panel = new System.Windows.Forms.Panel();
            this.plNavBar.SuspendLayout();
            this.usercontrolPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // plNavBar
            // 
            this.plNavBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.plNavBar.Controls.Add(this.btnAssignTask);
            this.plNavBar.Controls.Add(this.btnCheckTasks);
            this.plNavBar.Controls.Add(this.btnAnimals);
            this.plNavBar.Controls.Add(this.btnHome);
            this.plNavBar.Location = new System.Drawing.Point(-2, 0);
            this.plNavBar.Name = "plNavBar";
            this.plNavBar.Size = new System.Drawing.Size(803, 56);
            this.plNavBar.TabIndex = 0;
            // 
            // btnAssignTask
            // 
            this.btnAssignTask.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.btnAssignTask.ForeColor = System.Drawing.Color.White;
            this.btnAssignTask.Location = new System.Drawing.Point(337, -1);
            this.btnAssignTask.Name = "btnAssignTask";
            this.btnAssignTask.Size = new System.Drawing.Size(144, 57);
            this.btnAssignTask.TabIndex = 4;
            this.btnAssignTask.Text = "Assign Task";
            this.btnAssignTask.UseVisualStyleBackColor = false;
            this.btnAssignTask.Click += new System.EventHandler(this.btnAssignTask_Click);
            // 
            // btnCheckTasks
            // 
            this.btnCheckTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.btnCheckTasks.ForeColor = System.Drawing.Color.White;
            this.btnCheckTasks.Location = new System.Drawing.Point(202, 0);
            this.btnCheckTasks.Name = "btnCheckTasks";
            this.btnCheckTasks.Size = new System.Drawing.Size(140, 56);
            this.btnCheckTasks.TabIndex = 2;
            this.btnCheckTasks.Text = "Check Tasks";
            this.btnCheckTasks.UseVisualStyleBackColor = false;
            this.btnCheckTasks.Click += new System.EventHandler(this.btnCheckTasks_Click);
            // 
            // btnAnimals
            // 
            this.btnAnimals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.btnAnimals.ForeColor = System.Drawing.Color.White;
            this.btnAnimals.Location = new System.Drawing.Point(93, 0);
            this.btnAnimals.Name = "btnAnimals";
            this.btnAnimals.Size = new System.Drawing.Size(113, 56);
            this.btnAnimals.TabIndex = 1;
            this.btnAnimals.Text = "Animals";
            this.btnAnimals.UseVisualStyleBackColor = false;
            this.btnAnimals.Click += new System.EventHandler(this.btnAnimals_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(0, 0);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(96, 56);
            this.btnHome.TabIndex = 0;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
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
            this.panel.Location = new System.Drawing.Point(1, 6);
            this.panel.Name = "panel";
            this.panel.Size = new System.Drawing.Size(801, 398);
            this.panel.TabIndex = 0;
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
            this.plNavBar.ResumeLayout(false);
            this.usercontrolPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

		#endregion

		private Panel plNavBar;
		private Button btnAssignTask;
		private Button btnCheckTasks;
		private Button btnAnimals;
		private Button btnHome;
        private UserControls.AnimalUC animaluc1;
        private Panel usercontrolPanel;
        private Panel panel;
    }
}