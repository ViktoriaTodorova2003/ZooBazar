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
            button1 = new Button();
            myTasksList = new ListBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // markCompleteBT
            // 
            this.markCompleteBT.Location = new System.Drawing.Point(140, 268);
            this.markCompleteBT.Name = "markCompleteBT";
            this.markCompleteBT.Size = new System.Drawing.Size(473, 29);
            this.markCompleteBT.TabIndex = 1;
            this.markCompleteBT.Text = "Mark task as complete";
            this.markCompleteBT.UseVisualStyleBackColor = true;
            this.markCompleteBT.Click += new System.EventHandler(this.markCompleteBT_Click_1);
            // 
            // accountSettingsBT
            // 
            accountSettingsBT.BackColor = Color.FromArgb(113, 205, 86);
            accountSettingsBT.Location = new Point(644, 329);
            accountSettingsBT.Name = "accountSettingsBT";
            accountSettingsBT.Size = new Size(148, 29);
            accountSettingsBT.TabIndex = 3;
            accountSettingsBT.Text = "My account";
            accountSettingsBT.UseVisualStyleBackColor = false;
            accountSettingsBT.Click += accountSettingsBT_Click_1;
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
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(136, 26);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(481, 223);
            this.panel1.TabIndex = 34;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(4, 6);
            label1.Name = "label1";
            label1.Size = new Size(89, 25);
            label1.TabIndex = 0;
            label1.Text = "My tasks";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 128, 128);
            button1.Location = new Point(644, 361);
            button1.Name = "button1";
            button1.Size = new Size(148, 29);
            button1.TabIndex = 35;
            button1.Text = "Log out";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // myTasksLB
            // 
            myTasksList.FormattingEnabled = true;
            myTasksList.ItemHeight = 20;
            myTasksList.Location = new Point(140, 60);
            myTasksList.Name = "myTasksLB";
            myTasksList.Size = new Size(473, 184);
            myTasksList.TabIndex = 0;
            myTasksList.SelectedIndexChanged += myTasksLB_SelectedIndexChanged;
            // 
            // MyTasksUC
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button1);
            Controls.Add(accountSettingsBT);
            Controls.Add(markCompleteBT);
            Controls.Add(myTasksList);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Name = "MyTasksUC";
            Size = new Size(803, 401);
            Load += MyTasksUC_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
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
    }
}
