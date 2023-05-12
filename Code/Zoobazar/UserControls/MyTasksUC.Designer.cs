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
            markCompleteBT = new Button();
            accountSettingsBT = new Button();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            label1 = new Label();
            tabControl1 = new TabControl();
            todayTasksTab = new TabPage();
            tomorrowTasksTab = new TabPage();
            thisWeeksTasksTab = new TabPage();
            allTasksTab = new TabPage();
            button1 = new Button();
            myTasksList = new ListBox();
            btnMoveTask = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            SuspendLayout();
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
            myTasksList.FormattingEnabled = true;
            myTasksList.ItemHeight = 20;
            myTasksList.Location = new Point(72, 87);
            myTasksList.Name = "myTasksList";
            myTasksList.Size = new Size(611, 184);
            myTasksList.TabIndex = 0;
            myTasksList.SelectedIndexChanged += myTasksList_SelectedIndexChanged;
            // 
            // btnMoveTask
            // 
            btnMoveTask.Location = new Point(139, 348);
            btnMoveTask.Name = "btnMoveTask";
            btnMoveTask.Size = new Size(473, 29);
            btnMoveTask.TabIndex = 36;
            btnMoveTask.Text = "Move task to next day";
            btnMoveTask.UseVisualStyleBackColor = true;
            btnMoveTask.Click += btnMoveTask_Click;
            // 
            // MyTasksUC
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnMoveTask);
            Controls.Add(myTasksList);
            Controls.Add(tabControl1);
            Controls.Add(button1);
            Controls.Add(accountSettingsBT);
            Controls.Add(markCompleteBT);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Name = "MyTasksUC";
            Size = new Size(803, 401);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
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
    }
}
