namespace ZooBazaar
{
    partial class CheckTasks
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
            label1 = new Label();
            panel1 = new Panel();
            panel3 = new Panel();
            dataGridView1 = new DataGridView();
            label2 = new Label();
            tabControl1 = new TabControl();
            todayTasksTab = new TabPage();
            tomorrowTasksTab = new TabPage();
            thisWeeksTasksTab = new TabPage();
            allTasksTab = new TabPage();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(61, 11);
            label1.Name = "label1";
            label1.Size = new Size(254, 20);
            label1.TabIndex = 3;
            label1.Text = "Double click a task to view more info";
            // 
            // panel1
            // 
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(30, 29);
            panel1.Name = "panel1";
            panel1.Size = new Size(740, 346);
            panel1.TabIndex = 33;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(113, 205, 86);
            panel3.Controls.Add(dataGridView1);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(tabControl1);
            panel3.Location = new Point(61, 49);
            panel3.Name = "panel3";
            panel3.Size = new Size(619, 248);
            panel3.TabIndex = 35;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(7, 60);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 29;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ShowCellErrors = false;
            dataGridView1.ShowCellToolTips = false;
            dataGridView1.ShowEditingIcon = false;
            dataGridView1.ShowRowErrors = false;
            dataGridView1.Size = new Size(598, 185);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            dataGridView1.Click += dataGridView1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(262, 3);
            label2.Name = "label2";
            label2.Size = new Size(83, 25);
            label2.TabIndex = 0;
            label2.Text = "All tasks";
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
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // todayTasksTab
            // 
            todayTasksTab.Location = new Point(4, 29);
            todayTasksTab.Name = "todayTasksTab";
            todayTasksTab.Padding = new Padding(3);
            todayTasksTab.Size = new Size(597, 0);
            todayTasksTab.TabIndex = 0;
            todayTasksTab.Text = "Today";
            todayTasksTab.UseVisualStyleBackColor = true;
            // 
            // tomorrowTasksTab
            // 
            tomorrowTasksTab.Location = new Point(4, 29);
            tomorrowTasksTab.Name = "tomorrowTasksTab";
            tomorrowTasksTab.Padding = new Padding(3);
            tomorrowTasksTab.Size = new Size(597, 0);
            tomorrowTasksTab.TabIndex = 1;
            tomorrowTasksTab.Text = "Tomorrow";
            tomorrowTasksTab.UseVisualStyleBackColor = true;
            // 
            // thisWeeksTasksTab
            // 
            thisWeeksTasksTab.Location = new Point(4, 29);
            thisWeeksTasksTab.Name = "thisWeeksTasksTab";
            thisWeeksTasksTab.Padding = new Padding(3);
            thisWeeksTasksTab.Size = new Size(597, 0);
            thisWeeksTasksTab.TabIndex = 2;
            thisWeeksTasksTab.Text = "This week";
            thisWeeksTasksTab.UseVisualStyleBackColor = true;
            // 
            // allTasksTab
            // 
            allTasksTab.Location = new Point(4, 29);
            allTasksTab.Name = "allTasksTab";
            allTasksTab.Padding = new Padding(3);
            allTasksTab.Size = new Size(597, 0);
            allTasksTab.TabIndex = 3;
            allTasksTab.Text = "All";
            allTasksTab.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.wood;
            pictureBox1.Location = new Point(-4, -2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(808, 402);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 32;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(113, 205, 86);
            panel2.Location = new Point(27, 25);
            panel2.Name = "panel2";
            panel2.Size = new Size(747, 355);
            panel2.TabIndex = 34;
            // 
            // CheckTasks
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(pictureBox1);
            Name = "CheckTasks";
            Size = new Size(801, 398);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Panel panel3;
        private DataGridView dataGridView1;
        private Label label2;
        private TabControl tabControl1;
        private TabPage todayTasksTab;
        private TabPage tomorrowTasksTab;
        private TabPage thisWeeksTasksTab;
        private TabPage allTasksTab;
    }
}
