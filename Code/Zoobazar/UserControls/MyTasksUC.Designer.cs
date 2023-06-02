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
            listBox1 = new ListBox();
            label1 = new Label();
            tabControl1 = new TabControl();
            todayTasksTab = new TabPage();
            tomorrowTasksTab = new TabPage();
            thisWeeksTasksTab = new TabPage();
            allTasksTab = new TabPage();
            button1 = new Button();
            btnMoveTask = new Button();
            nudDays = new NumericUpDown();
            label2 = new Label();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDays).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // markCompleteBT
            // 
            markCompleteBT.BackColor = Color.White;
            markCompleteBT.Location = new Point(282, 5);
            markCompleteBT.Name = "markCompleteBT";
            markCompleteBT.Size = new Size(197, 29);
            markCompleteBT.TabIndex = 1;
            markCompleteBT.Text = "Mark task as complete";
            markCompleteBT.UseVisualStyleBackColor = false;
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
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(113, 205, 86);
            panel1.Controls.Add(listBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(tabControl1);
            panel1.Location = new Point(69, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(619, 248);
            panel1.TabIndex = 34;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 20;
            listBox1.Location = new Point(4, 59);
            listBox1.Margin = new Padding(3, 4, 3, 4);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(609, 184);
            listBox1.TabIndex = 2;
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
            tabControl1.Location = new Point(7, 29);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(605, 31);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.TabIndex = 1;
            // 
            // todayTasksTab
            // 
            todayTasksTab.Location = new Point(4, 29);
            todayTasksTab.Name = "todayTasksTab";
            todayTasksTab.Padding = new Padding(3, 3, 3, 3);
            todayTasksTab.Size = new Size(597, 0);
            todayTasksTab.TabIndex = 0;
            todayTasksTab.Text = "Today";
            todayTasksTab.UseVisualStyleBackColor = true;
            // 
            // tomorrowTasksTab
            // 
            tomorrowTasksTab.Location = new Point(4, 29);
            tomorrowTasksTab.Name = "tomorrowTasksTab";
            tomorrowTasksTab.Padding = new Padding(3, 3, 3, 3);
            tomorrowTasksTab.Size = new Size(597, 0);
            tomorrowTasksTab.TabIndex = 1;
            tomorrowTasksTab.Text = "Tomorrow";
            tomorrowTasksTab.UseVisualStyleBackColor = true;
            // 
            // thisWeeksTasksTab
            // 
            thisWeeksTasksTab.Location = new Point(4, 29);
            thisWeeksTasksTab.Name = "thisWeeksTasksTab";
            thisWeeksTasksTab.Padding = new Padding(3, 3, 3, 3);
            thisWeeksTasksTab.Size = new Size(597, 0);
            thisWeeksTasksTab.TabIndex = 2;
            thisWeeksTasksTab.Text = "This week";
            thisWeeksTasksTab.UseVisualStyleBackColor = true;
            // 
            // allTasksTab
            // 
            allTasksTab.Location = new Point(4, 29);
            allTasksTab.Name = "allTasksTab";
            allTasksTab.Padding = new Padding(3, 3, 3, 3);
            allTasksTab.Size = new Size(597, 0);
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
            // 
            // btnMoveTask
            // 
            btnMoveTask.Location = new Point(213, 41);
            btnMoveTask.Name = "btnMoveTask";
            btnMoveTask.Size = new Size(267, 29);
            btnMoveTask.TabIndex = 36;
            btnMoveTask.Text = "Move task to different day";
            btnMoveTask.UseVisualStyleBackColor = true;
            // 
            // nudDays
            // 
            nudDays.Location = new Point(69, 43);
            nudDays.Margin = new Padding(3, 4, 3, 4);
            nudDays.Maximum = new decimal(new int[] { 7, 0, 0, 0 });
            nudDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDays.Name = "nudDays";
            nudDays.Size = new Size(137, 27);
            nudDays.TabIndex = 37;
            nudDays.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(6, 40);
            label2.Name = "label2";
            label2.Size = new Size(58, 28);
            label2.TabIndex = 38;
            label2.Text = "Days:";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(113, 205, 86);
            panel2.Controls.Add(markCompleteBT);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnMoveTask);
            panel2.Controls.Add(nudDays);
            panel2.Location = new Point(69, 308);
            panel2.Name = "panel2";
            panel2.Size = new Size(485, 77);
            panel2.TabIndex = 39;
            // 
            // MyTasksUC
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(button1);
            Controls.Add(accountSettingsBT);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Name = "MyTasksUC";
            Size = new Size(803, 401);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudDays).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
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

