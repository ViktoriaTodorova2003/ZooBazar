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
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.todayTasksTab = new System.Windows.Forms.TabPage();
            this.tomorrowTasksTab = new System.Windows.Forms.TabPage();
            this.thisWeeksTasksTab = new System.Windows.Forms.TabPage();
            this.allTasksTab = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.myTasksList = new System.Windows.Forms.ListBox();
            this.btnMoveTask = new System.Windows.Forms.Button();
            this.nudDays = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).BeginInit();
            this.SuspendLayout();
            // 
            // markCompleteBT
            // 
            markCompleteBT.Location = new Point(139, 313);
            markCompleteBT.Name = "markCompleteBT";
            markCompleteBT.Size = new Size(473, 29);
            markCompleteBT.TabIndex = 1;
            markCompleteBT.Text = "Mark task as complete";
            markCompleteBT.UseVisualStyleBackColor = true;
            markCompleteBT.Click += markCompleteBT_Click_1;
            // 
            // accountSettingsBT
            // 
            accountSettingsBT.BackColor = Color.FromArgb(113, 205, 86);
            accountSettingsBT.Location = new Point(645, 329);
            accountSettingsBT.Name = "accountSettingsBT";
            accountSettingsBT.Size = new Size(149, 29);
            accountSettingsBT.TabIndex = 3;
            accountSettingsBT.Text = "My account";
            accountSettingsBT.UseVisualStyleBackColor = false;
            accountSettingsBT.Click += accountSettingsBT_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.wood;
            pictureBox1.Location = new Point(-3, -1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(822, 415);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 33;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click_1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(113, 205, 86);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(69, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(619, 248);
            panel1.TabIndex = 34;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(262, 3);
            label1.Name = "label1";
            label1.Size = new Size(87, 25);
            label1.TabIndex = 0;
            label1.Text = "My tasks";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(todayTasksTab);
            tabControl1.Controls.Add(tomorrowTasksTab);
            tabControl1.Controls.Add(thisWeeksTasksTab);
            tabControl1.Controls.Add(allTasksTab);
            tabControl1.ItemSize = new Size(150, 25);
            tabControl1.Location = new Point(75, 59);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(605, 36);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.TabIndex = 1;
            // 
            // todayTasksTab
            // 
            todayTasksTab.Location = new Point(4, 29);
            todayTasksTab.Name = "todayTasksTab";
            todayTasksTab.Padding = new Padding(3, 3, 3, 3);
            todayTasksTab.Size = new Size(597, 3);
            todayTasksTab.TabIndex = 0;
            todayTasksTab.Text = "Today";
            todayTasksTab.UseVisualStyleBackColor = true;
            // 
            // tomorrowTasksTab
            // 
            tomorrowTasksTab.Location = new Point(4, 29);
            tomorrowTasksTab.Name = "tomorrowTasksTab";
            tomorrowTasksTab.Padding = new Padding(3, 3, 3, 3);
            tomorrowTasksTab.Size = new Size(597, 3);
            tomorrowTasksTab.TabIndex = 1;
            tomorrowTasksTab.Text = "Tomorrow";
            tomorrowTasksTab.UseVisualStyleBackColor = true;
            // 
            // thisWeeksTasksTab
            // 
            thisWeeksTasksTab.Location = new Point(4, 29);
            thisWeeksTasksTab.Name = "thisWeeksTasksTab";
            thisWeeksTasksTab.Padding = new Padding(3, 3, 3, 3);
            thisWeeksTasksTab.Size = new Size(597, 3);
            thisWeeksTasksTab.TabIndex = 2;
            thisWeeksTasksTab.Text = "This week";
            thisWeeksTasksTab.UseVisualStyleBackColor = true;
            // 
            // allTasksTab
            // 
            allTasksTab.Location = new Point(4, 29);
            allTasksTab.Name = "allTasksTab";
            allTasksTab.Padding = new Padding(3, 3, 3, 3);
            allTasksTab.Size = new Size(597, 3);
            allTasksTab.TabIndex = 3;
            allTasksTab.Text = "All";
            allTasksTab.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 128, 128);
            button1.Location = new Point(645, 361);
            button1.Name = "button1";
            button1.Size = new Size(149, 29);
            button1.TabIndex = 35;
            button1.Text = "Log out";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // myTasksList
            // 
            this.myTasksList.FormattingEnabled = true;
            this.myTasksList.ItemHeight = 15;
            this.myTasksList.Location = new System.Drawing.Point(63, 65);
            this.myTasksList.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.myTasksList.Name = "myTasksList";
            this.myTasksList.Size = new System.Drawing.Size(535, 139);
            this.myTasksList.TabIndex = 0;
            this.myTasksList.SelectedIndexChanged += new System.EventHandler(this.myTasksList_SelectedIndexChanged);
            // 
            // btnMoveTask
            // 
            this.btnMoveTask.Location = new System.Drawing.Point(122, 261);
            this.btnMoveTask.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnMoveTask.Name = "btnMoveTask";
            this.btnMoveTask.Size = new System.Drawing.Size(414, 22);
            this.btnMoveTask.TabIndex = 36;
            this.btnMoveTask.Text = "Move task to next day";
            this.btnMoveTask.UseVisualStyleBackColor = true;
            this.btnMoveTask.Click += new System.EventHandler(this.btnMoveTask_Click);
            // 
            // nudDays
            // 
            this.nudDays.Location = new System.Drawing.Point(176, 261);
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
            this.nudDays.Size = new System.Drawing.Size(120, 23);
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
            this.label2.Location = new System.Drawing.Point(122, 263);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 21);
            this.label2.TabIndex = 38;
            this.label2.Text = "Days:";
            // 
            // MyTasksUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnMoveTask);
            this.Controls.Add(this.myTasksList);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.accountSettingsBT);
            this.Controls.Add(this.markCompleteBT);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MyTasksUC";
            this.Size = new System.Drawing.Size(703, 301);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Button markCompleteBT;
        private Button accountSettingsBT;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Label label1;
        private Button button1;
        private ListBox myTasksList;
        private TabControl tabControl1;
        private TabPage todayTasksTab;
        private TabPage tomorrowTasksTab;
        private TabPage thisWeeksTasksTab;
        private TabPage allTasksTab;
        private Button btnMoveTask;
        private NumericUpDown nudDays;
        private Label label2;
    }
}
