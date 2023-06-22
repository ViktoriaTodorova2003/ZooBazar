namespace ZooBazaar.UserControls
{
    partial class MyTasksUC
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.markCompleteBT = new System.Windows.Forms.Button();
            this.accountSettingsBT = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvMyTasks = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.todayTasksTab = new System.Windows.Forms.TabPage();
            this.tomorrowTasksTab = new System.Windows.Forms.TabPage();
            this.thisWeeksTasksTab = new System.Windows.Forms.TabPage();
            this.allTasksTab = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.btnMoveTask = new System.Windows.Forms.Button();
            this.nudDays = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyTasks)).BeginInit();
            this.tabControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // markCompleteBT
            // 
            this.markCompleteBT.BackColor = System.Drawing.Color.White;
            this.markCompleteBT.Location = new System.Drawing.Point(190, 8);
            this.markCompleteBT.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.markCompleteBT.Name = "markCompleteBT";
            this.markCompleteBT.Size = new System.Drawing.Size(231, 22);
            this.markCompleteBT.TabIndex = 1;
            this.markCompleteBT.Text = "Complete";
            this.markCompleteBT.UseVisualStyleBackColor = false;
            this.markCompleteBT.Click += new System.EventHandler(this.markCompleteBT_Click_1);
            // 
            // accountSettingsBT
            // 
            this.accountSettingsBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.accountSettingsBT.Location = new System.Drawing.Point(564, 247);
            this.accountSettingsBT.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.accountSettingsBT.Name = "accountSettingsBT";
            this.accountSettingsBT.Size = new System.Drawing.Size(130, 22);
            this.accountSettingsBT.TabIndex = 3;
            this.accountSettingsBT.Text = "My account";
            this.accountSettingsBT.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ZooBazaar.Properties.Resources.wood;
            this.pictureBox1.Location = new System.Drawing.Point(-3, -1);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(719, 311);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 33;
            this.pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.panel1.Controls.Add(this.dgvMyTasks);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Location = new System.Drawing.Point(60, 20);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(542, 186);
            this.panel1.TabIndex = 34;
            // 
            // dgvMyTasks
            // 
            this.dgvMyTasks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyTasks.Location = new System.Drawing.Point(6, 50);
            this.dgvMyTasks.Name = "dgvMyTasks";
            this.dgvMyTasks.ReadOnly = true;
            this.dgvMyTasks.RowTemplate.Height = 25;
            this.dgvMyTasks.Size = new System.Drawing.Size(529, 133);
            this.dgvMyTasks.TabIndex = 2;
            this.dgvMyTasks.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMyTasks_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(229, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "My tasks";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.todayTasksTab);
            this.tabControl1.Controls.Add(this.tomorrowTasksTab);
            this.tabControl1.Controls.Add(this.thisWeeksTasksTab);
            this.tabControl1.Controls.Add(this.allTasksTab);
            this.tabControl1.ItemSize = new System.Drawing.Size(150, 25);
            this.tabControl1.Location = new System.Drawing.Point(6, 22);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(529, 23);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl1.TabIndex = 1;
            // 
            // todayTasksTab
            // 
            this.todayTasksTab.Location = new System.Drawing.Point(4, 29);
            this.todayTasksTab.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.todayTasksTab.Name = "todayTasksTab";
            this.todayTasksTab.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.todayTasksTab.Size = new System.Drawing.Size(521, 0);
            this.todayTasksTab.TabIndex = 0;
            this.todayTasksTab.Text = "Today";
            this.todayTasksTab.UseVisualStyleBackColor = true;
            // 
            // tomorrowTasksTab
            // 
            this.tomorrowTasksTab.Location = new System.Drawing.Point(4, 29);
            this.tomorrowTasksTab.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tomorrowTasksTab.Name = "tomorrowTasksTab";
            this.tomorrowTasksTab.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tomorrowTasksTab.Size = new System.Drawing.Size(521, 0);
            this.tomorrowTasksTab.TabIndex = 1;
            this.tomorrowTasksTab.Text = "Tomorrow";
            this.tomorrowTasksTab.UseVisualStyleBackColor = true;
            // 
            // thisWeeksTasksTab
            // 
            this.thisWeeksTasksTab.Location = new System.Drawing.Point(4, 29);
            this.thisWeeksTasksTab.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.thisWeeksTasksTab.Name = "thisWeeksTasksTab";
            this.thisWeeksTasksTab.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.thisWeeksTasksTab.Size = new System.Drawing.Size(521, 0);
            this.thisWeeksTasksTab.TabIndex = 2;
            this.thisWeeksTasksTab.Text = "This week";
            this.thisWeeksTasksTab.UseVisualStyleBackColor = true;
            // 
            // allTasksTab
            // 
            this.allTasksTab.Location = new System.Drawing.Point(4, 29);
            this.allTasksTab.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.allTasksTab.Name = "allTasksTab";
            this.allTasksTab.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.allTasksTab.Size = new System.Drawing.Size(521, 0);
            this.allTasksTab.TabIndex = 3;
            this.allTasksTab.Text = "All";
            this.allTasksTab.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.button1.Location = new System.Drawing.Point(564, 271);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(130, 22);
            this.button1.TabIndex = 35;
            this.button1.Text = "Log out";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnMoveTask
            // 
            this.btnMoveTask.Location = new System.Drawing.Point(187, 4);
            this.btnMoveTask.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnMoveTask.Name = "btnMoveTask";
            this.btnMoveTask.Size = new System.Drawing.Size(234, 22);
            this.btnMoveTask.TabIndex = 36;
            this.btnMoveTask.Text = "Move task to different day";
            this.btnMoveTask.UseVisualStyleBackColor = true;
            this.btnMoveTask.Click += new System.EventHandler(this.btnMoveTask_Click);
            // 
            // nudDays
            // 
            this.nudDays.Location = new System.Drawing.Point(47, 4);
            this.nudDays.Maximum = new decimal(new int[] {
            7,
            0,
            0,
            0});
            this.nudDays.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDays.Name = "nudDays";
            this.nudDays.Size = new System.Drawing.Size(137, 23);
            this.nudDays.TabIndex = 37;
            this.nudDays.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(3, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 21);
            this.label2.TabIndex = 38;
            this.label2.Text = "Days:";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.btnMoveTask);
            this.panel2.Controls.Add(this.nudDays);
            this.panel2.Location = new System.Drawing.Point(47, 259);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(424, 34);
            this.panel2.TabIndex = 39;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.markCompleteBT);
            this.panel3.Location = new System.Drawing.Point(47, 222);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(424, 32);
            this.panel3.TabIndex = 40;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(3, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(181, 21);
            this.label3.TabIndex = 39;
            this.label3.Text = "Mark Task  As Complete::";
            // 
            // MyTasksUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.accountSettingsBT);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MyTasksUC";
            this.Size = new System.Drawing.Size(703, 301);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyTasks)).EndInit();
            this.tabControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private Button markCompleteBT;
        private Button accountSettingsBT;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Label label1;
        private Button button1;
        private TabControl tabControl1;
        private TabPage todayTasksTab;
        private TabPage tomorrowTasksTab;
        private TabPage thisWeeksTasksTab;
        private TabPage allTasksTab;
        private Button btnMoveTask;
        private NumericUpDown nudDays;
        private Label label2;
        private Panel panel2;
        private DataGridView dgvMyTasks;
        private Panel panel3;
        private Label label3;
    }
}

