namespace ZooBazaar.UserControls
{
    partial class AddTaskUC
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
            panel2 = new Panel();
            nudHours = new NumericUpDown();
            label1 = new Label();
            cbxPriority = new ComboBox();
            Priority = new Label();
            submitBtn = new Button();
            descriptionTB = new TextBox();
            titleTB = new TextBox();
            label9 = new Label();
            label7 = new Label();
            label6 = new Label();
            pictureBox1 = new PictureBox();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(113, 205, 86);
            panel2.Controls.Add(nudHours);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(cbxPriority);
            panel2.Controls.Add(Priority);
            panel2.Controls.Add(submitBtn);
            panel2.Controls.Add(descriptionTB);
            panel2.Controls.Add(titleTB);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(27, 27);
            panel2.Name = "panel2";
            panel2.Size = new Size(752, 355);
            panel2.TabIndex = 37;
            // 
            // nudHours
            // 
            nudHours.Location = new Point(105, 93);
            nudHours.Margin = new Padding(3, 4, 3, 4);
            nudHours.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            nudHours.Name = "nudHours";
            nudHours.Size = new Size(137, 27);
            nudHours.TabIndex = 20;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(46, 96);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 19;
            label1.Text = "Hours:";
            // 
            // cbxPriority
            // 
            cbxPriority.FormattingEnabled = true;
            cbxPriority.Items.AddRange(new object[] { "HIGH", "LOW" });
            cbxPriority.Location = new Point(105, 140);
            cbxPriority.Margin = new Padding(3, 4, 3, 4);
            cbxPriority.Name = "cbxPriority";
            cbxPriority.Size = new Size(250, 28);
            cbxPriority.TabIndex = 18;
            // 
            // Priority
            // 
            Priority.AutoSize = true;
            Priority.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Priority.Location = new Point(37, 144);
            Priority.Name = "Priority";
            Priority.Size = new Size(65, 20);
            Priority.TabIndex = 17;
            Priority.Text = "Priority:";
            // 
            // submitBtn
            // 
            submitBtn.Location = new Point(590, 319);
            submitBtn.Name = "submitBtn";
            submitBtn.Size = new Size(141, 29);
            submitBtn.TabIndex = 16;
            submitBtn.Text = "Submit";
            submitBtn.UseVisualStyleBackColor = true;
            submitBtn.Click += submitBtn_Click;
            // 
            // descriptionTB
            // 
            descriptionTB.Location = new Point(105, 217);
            descriptionTB.Multiline = true;
            descriptionTB.Name = "descriptionTB";
            descriptionTB.Size = new Size(626, 85);
            descriptionTB.TabIndex = 10;
            // 
            // titleTB
            // 
            titleTB.Location = new Point(105, 47);
            titleTB.Name = "titleTB";
            titleTB.Size = new Size(250, 27);
            titleTB.TabIndex = 9;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label9.Location = new Point(6, 220);
            label9.Name = "label9";
            label9.Size = new Size(93, 20);
            label9.TabIndex = 8;
            label9.Text = "Description:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(2, 3);
            label7.Name = "label7";
            label7.Size = new Size(163, 28);
            label7.TabIndex = 6;
            label7.Text = "Create a new task";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label6.Location = new Point(55, 51);
            label6.Name = "label6";
            label6.Size = new Size(44, 20);
            label6.TabIndex = 5;
            label6.Text = "Title:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.wood;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(808, 403);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 36;
            pictureBox1.TabStop = false;
            // 
            // AddTaskUC
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(pictureBox1);
            Name = "AddTaskUC";
            Size = new Size(808, 403);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private PictureBox pictureBox1;
        private Label label9;
        private Label label7;
        private Label label6;
        private TextBox descriptionTB;
        private TextBox titleTB;
        private Button submitBtn;
        private ComboBox cbxPriority;
        private Label Priority;
        private Label label1;
        private NumericUpDown nudHours;
    }
}
