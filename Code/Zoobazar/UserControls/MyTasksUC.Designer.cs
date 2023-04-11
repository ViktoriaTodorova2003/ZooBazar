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
            this.button1 = new System.Windows.Forms.Button();
            this.myTasksList = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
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
            this.accountSettingsBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.accountSettingsBT.Location = new System.Drawing.Point(644, 329);
            this.accountSettingsBT.Name = "accountSettingsBT";
            this.accountSettingsBT.Size = new System.Drawing.Size(148, 29);
            this.accountSettingsBT.TabIndex = 3;
            this.accountSettingsBT.Text = "My account";
            this.accountSettingsBT.UseVisualStyleBackColor = false;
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
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(136, 26);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(481, 223);
            this.panel1.TabIndex = 34;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(4, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "My tasks";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.button1.Location = new System.Drawing.Point(644, 361);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(148, 29);
            this.button1.TabIndex = 35;
            this.button1.Text = "Log out";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // myTasksList
            // 
            this.myTasksList.FormattingEnabled = true;
            this.myTasksList.ItemHeight = 20;
            this.myTasksList.Location = new System.Drawing.Point(140, 60);
            this.myTasksList.Name = "myTasksList";
            this.myTasksList.Size = new System.Drawing.Size(473, 184);
            this.myTasksList.TabIndex = 0;
            this.myTasksList.SelectedIndexChanged += new System.EventHandler(this.myTasksList_SelectedIndexChanged);
            // 
            // MyTasksUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.accountSettingsBT);
            this.Controls.Add(this.markCompleteBT);
            this.Controls.Add(this.myTasksList);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "MyTasksUC";
            this.Size = new System.Drawing.Size(803, 401);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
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
    }
}
