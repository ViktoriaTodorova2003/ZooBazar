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
            lbTasks = new ListBox();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // radioButton1
            // 
            //  this.radioButton1.AutoSize = true;
            //   this.radioButton1.Location = new System.Drawing.Point(87, 80);
            //   this.radioButton1.Name = "radioButton1";
            //  this.radioButton1.Size = new System.Drawing.Size(106, 24);
            //  this.radioButton1.TabIndex = 0;
            //  this.radioButton1.TabStop = true;
            //   this.radioButton1.Text = "Unassigned";
            //  this.radioButton1.UseVisualStyleBackColor = true;
            //  this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton2
            // 
            //   this.radioButton2.AutoSize = true;
            //   this.radioButton2.Location = new System.Drawing.Point(342, 80);
            //   this.radioButton2.Name = "radioButton2";
            // this.radioButton2.Size = new System.Drawing.Size(103, 24);
            //  this.radioButton2.TabIndex = 1;
            //  this.radioButton2.TabStop = true;
            //  this.radioButton2.Text = "In progress";
            //  this.radioButton2.UseVisualStyleBackColor = true;
            //  this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioButton3
            // 
            //   this.radioButton3.AutoSize = true;
            //    this.radioButton3.Location = new System.Drawing.Point(620, 80);
            //    this.radioButton3.Name = "radioButton3";
            //     this.radioButton3.Size = new System.Drawing.Size(84, 24);
            //   this.radioButton3.TabIndex = 2;
            //     this.radioButton3.TabStop = true;
            //    this.radioButton3.Text = "Finished";
            //     this.radioButton3.UseVisualStyleBackColor = true;
            //   this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(87, 48);
            label1.Name = "label1";
            label1.Size = new Size(254, 20);
            label1.TabIndex = 3;
            label1.Text = "Double click a task to view more info";
            // 
            // lbTasks
            // 
            lbTasks.FormattingEnabled = true;
            lbTasks.ItemHeight = 20;
            lbTasks.Location = new Point(87, 90);
            lbTasks.MultiColumn = true;
            lbTasks.Name = "lbTasks";
            lbTasks.Size = new Size(628, 244);
            lbTasks.TabIndex = 4;
            lbTasks.DoubleClick += lbTasks_DoubleClick;
            // 
            // panel1
            // 
            panel1.Location = new Point(30, 29);
            panel1.Name = "panel1";
            panel1.Size = new Size(740, 346);
            panel1.TabIndex = 33;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ZooBazaar.Properties.Resources.wood;
            this.pictureBox1.Location = new System.Drawing.Point(-4, -2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(808, 402);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 32;
            this.pictureBox1.TabStop = false;
            // //         this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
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
            Controls.Add(lbTasks);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(pictureBox1);
            Name = "CheckTasks";
            Size = new Size(801, 398);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private ListBox lbTasks;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Panel panel2;
    }
}
