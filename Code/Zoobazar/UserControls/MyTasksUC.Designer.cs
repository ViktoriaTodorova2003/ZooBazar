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
			this.listBox1 = new System.Windows.Forms.ListBox();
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
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.panel1.SuspendLayout();
			this.tabControl1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.nudDays)).BeginInit();
			this.panel2.SuspendLayout();
			this.SuspendLayout();
			// 
			// markCompleteBT
			// 
			this.markCompleteBT.BackColor = System.Drawing.Color.White;
			this.markCompleteBT.Location = new System.Drawing.Point(282, 5);
			this.markCompleteBT.Name = "markCompleteBT";
			this.markCompleteBT.Size = new System.Drawing.Size(197, 29);
			this.markCompleteBT.TabIndex = 1;
			this.markCompleteBT.Text = "Mark task as complete";
			this.markCompleteBT.UseVisualStyleBackColor = false;
			// 
			// accountSettingsBT
			// 
			this.accountSettingsBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
			this.accountSettingsBT.Location = new System.Drawing.Point(645, 329);
			this.accountSettingsBT.Name = "accountSettingsBT";
			this.accountSettingsBT.Size = new System.Drawing.Size(149, 29);
			this.accountSettingsBT.TabIndex = 3;
			this.accountSettingsBT.Text = "My account";
			this.accountSettingsBT.UseVisualStyleBackColor = false;
			this.accountSettingsBT.Click += new System.EventHandler(this.accountSettingsBT_Click_1);
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = global::ZooBazaar.Properties.Resources.wood;
			this.pictureBox1.Location = new System.Drawing.Point(-3, -1);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(822, 415);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 33;
			this.pictureBox1.TabStop = false;
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
			this.panel1.Controls.Add(this.listBox1);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.tabControl1);
			this.panel1.Location = new System.Drawing.Point(69, 27);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(619, 248);
			this.panel1.TabIndex = 34;
			// 
			// listBox1
			// 
			this.listBox1.FormattingEnabled = true;
			this.listBox1.ItemHeight = 20;
			this.listBox1.Location = new System.Drawing.Point(4, 59);
			this.listBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.listBox1.Name = "listBox1";
			this.listBox1.Size = new System.Drawing.Size(609, 184);
			this.listBox1.TabIndex = 2;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.label1.Location = new System.Drawing.Point(262, 3);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(87, 25);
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
			this.tabControl1.Location = new System.Drawing.Point(7, 29);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new System.Drawing.Size(605, 31);
			this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
			this.tabControl1.TabIndex = 1;
			// 
			// todayTasksTab
			// 
			this.todayTasksTab.Location = new System.Drawing.Point(4, 29);
			this.todayTasksTab.Name = "todayTasksTab";
			this.todayTasksTab.Padding = new System.Windows.Forms.Padding(3);
			this.todayTasksTab.Size = new System.Drawing.Size(597, 0);
			this.todayTasksTab.TabIndex = 0;
			this.todayTasksTab.Text = "Today";
			this.todayTasksTab.UseVisualStyleBackColor = true;
			// 
			// tomorrowTasksTab
			// 
			this.tomorrowTasksTab.Location = new System.Drawing.Point(4, 29);
			this.tomorrowTasksTab.Name = "tomorrowTasksTab";
			this.tomorrowTasksTab.Padding = new System.Windows.Forms.Padding(3);
			this.tomorrowTasksTab.Size = new System.Drawing.Size(597, 0);
			this.tomorrowTasksTab.TabIndex = 1;
			this.tomorrowTasksTab.Text = "Tomorrow";
			this.tomorrowTasksTab.UseVisualStyleBackColor = true;
			// 
			// thisWeeksTasksTab
			// 
			this.thisWeeksTasksTab.Location = new System.Drawing.Point(4, 29);
			this.thisWeeksTasksTab.Name = "thisWeeksTasksTab";
			this.thisWeeksTasksTab.Padding = new System.Windows.Forms.Padding(3);
			this.thisWeeksTasksTab.Size = new System.Drawing.Size(597, 0);
			this.thisWeeksTasksTab.TabIndex = 2;
			this.thisWeeksTasksTab.Text = "This week";
			this.thisWeeksTasksTab.UseVisualStyleBackColor = true;
			// 
			// allTasksTab
			// 
			this.allTasksTab.Location = new System.Drawing.Point(4, 29);
			this.allTasksTab.Name = "allTasksTab";
			this.allTasksTab.Padding = new System.Windows.Forms.Padding(3);
			this.allTasksTab.Size = new System.Drawing.Size(597, 0);
			this.allTasksTab.TabIndex = 3;
			this.allTasksTab.Text = "All";
			this.allTasksTab.UseVisualStyleBackColor = true;
			// 
			// button1
			// 
			this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
			this.button1.Location = new System.Drawing.Point(645, 361);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(149, 29);
			this.button1.TabIndex = 35;
			this.button1.Text = "Log out";
			this.button1.UseVisualStyleBackColor = false;
			// 
			// btnMoveTask
			// 
			this.btnMoveTask.Location = new System.Drawing.Point(213, 41);
			this.btnMoveTask.Name = "btnMoveTask";
			this.btnMoveTask.Size = new System.Drawing.Size(267, 29);
			this.btnMoveTask.TabIndex = 36;
			this.btnMoveTask.Text = "Move task to different day";
			this.btnMoveTask.UseVisualStyleBackColor = true;
			// 
			// nudDays
			// 
			this.nudDays.Location = new System.Drawing.Point(69, 43);
			this.nudDays.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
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
			this.nudDays.Size = new System.Drawing.Size(137, 27);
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
			this.label2.Location = new System.Drawing.Point(6, 40);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(58, 28);
			this.label2.TabIndex = 38;
			this.label2.Text = "Days:";
			// 
			// panel2
			// 
			this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
			this.panel2.Controls.Add(this.markCompleteBT);
			this.panel2.Controls.Add(this.label2);
			this.panel2.Controls.Add(this.btnMoveTask);
			this.panel2.Controls.Add(this.nudDays);
			this.panel2.Location = new System.Drawing.Point(69, 308);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(485, 77);
			this.panel2.TabIndex = 39;
			// 
			// MyTasksUC
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.panel2);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.accountSettingsBT);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.pictureBox1);
			this.Name = "MyTasksUC";
			this.Size = new System.Drawing.Size(803, 401);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.tabControl1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.nudDays)).EndInit();
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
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
        private ListBox listBox1;
    }
}

