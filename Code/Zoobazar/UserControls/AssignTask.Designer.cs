namespace ZooBazaar
{
    partial class AssignTask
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
            btnSubmit = new Button();
            tbxNotes = new TextBox();
            label6 = new Label();
            label5 = new Label();
            tbInterval = new TextBox();
            label4 = new Label();
            label3 = new Label();
            cbEmployee = new ComboBox();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            label2 = new Label();
            label1 = new Label();
            cbTasks = new ComboBox();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            numericUpDown1 = new NumericUpDown();
            label9 = new Label();
            deadline = new DateTimePicker();
            label8 = new Label();
            cbxPriority = new ComboBox();
            label7 = new Label();
            cbxAnimal = new ComboBox();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(465, 310);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(253, 49);
            btnSubmit.TabIndex = 29;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // tbxNotes
            // 
            tbxNotes.Location = new Point(464, 207);
            tbxNotes.Multiline = true;
            tbxNotes.Name = "tbxNotes";
            tbxNotes.Size = new Size(254, 97);
            tbxNotes.TabIndex = 28;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(464, 179);
            label6.Name = "label6";
            label6.Size = new Size(192, 20);
            label6.TabIndex = 27;
            label6.Text = "Additional notes (optional):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(464, 60);
            label5.Name = "label5";
            label5.Size = new Size(59, 20);
            label5.TabIndex = 25;
            label5.Text = "Animal:";
            // 
            // tbInterval
            // 
            tbInterval.Location = new Point(232, 231);
            tbInterval.Name = "tbInterval";
            tbInterval.Size = new Size(87, 27);
            tbInterval.TabIndex = 24;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(85, 231);
            label4.Name = "label4";
            label4.Size = new Size(142, 20);
            label4.TabIndex = 23;
            label4.Text = "Time Interval (days):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(85, 188);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 22;
            label3.Text = "Employee:";
            // 
            // cbEmployee
            // 
            cbEmployee.FormattingEnabled = true;
            cbEmployee.Location = new Point(168, 185);
            cbEmployee.Name = "cbEmployee";
            cbEmployee.Size = new Size(151, 28);
            cbEmployee.TabIndex = 21;
            cbEmployee.Text = "Pick an Employee";
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(304, 152);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(61, 24);
            radioButton3.TabIndex = 20;
            radioButton3.TabStop = true;
            radioButton3.Text = "both";
            radioButton3.UseVisualStyleBackColor = true;
            radioButton3.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(201, 152);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(97, 24);
            radioButton2.TabIndex = 19;
            radioButton2.TabStop = true;
            radioButton2.Text = "secondary";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(85, 152);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(111, 24);
            radioButton1.TabIndex = 18;
            radioButton1.TabStop = true;
            radioButton1.Text = "professional";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(85, 124);
            label2.Name = "label2";
            label2.Size = new Size(126, 20);
            label2.TabIndex = 17;
            label2.Text = "Type of caregiver:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(85, 28);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 16;
            label1.Text = "Task:";
            // 
            // cbTasks
            // 
            cbTasks.FormattingEnabled = true;
            cbTasks.Location = new Point(168, 28);
            cbTasks.Name = "cbTasks";
            cbTasks.Size = new Size(179, 28);
            cbTasks.TabIndex = 15;
            cbTasks.Text = "Pick a Task";
            cbTasks.SelectedIndexChanged += cbTasks_SelectedIndexChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.wood;
            pictureBox1.Location = new Point(-5, -4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(808, 403);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 30;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(numericUpDown1);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(deadline);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(cbxPriority);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(tbInterval);
            panel1.Controls.Add(cbxAnimal);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cbTasks);
            panel1.Controls.Add(cbEmployee);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(radioButton3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(radioButton2);
            panel1.Controls.Add(radioButton1);
            panel1.Location = new Point(29, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(741, 347);
            panel1.TabIndex = 31;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(527, 84);
            numericUpDown1.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(150, 27);
            numericUpDown1.TabIndex = 39;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(374, 86);
            label9.Name = "label9";
            label9.Size = new Size(120, 20);
            label9.TabIndex = 38;
            label9.Text = "Duration (hours):";
            // 
            // deadline
            // 
            deadline.Location = new Point(168, 68);
            deadline.Name = "deadline";
            deadline.Size = new Size(179, 27);
            deadline.TabIndex = 37;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(85, 73);
            label8.Name = "label8";
            label8.Size = new Size(72, 20);
            label8.TabIndex = 36;
            label8.Text = "Deadline:";
            // 
            // cbxPriority
            // 
            cbxPriority.FormattingEnabled = true;
            cbxPriority.Items.AddRange(new object[] { "HIGH", "MEDIUM", "LOW" });
            cbxPriority.Location = new Point(168, 288);
            cbxPriority.Name = "cbxPriority";
            cbxPriority.Size = new Size(151, 28);
            cbxPriority.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(85, 288);
            label7.Name = "label7";
            label7.Size = new Size(59, 20);
            label7.TabIndex = 26;
            label7.Text = "Priority:";
            // 
            // cbxAnimal
            // 
            cbxAnimal.FormattingEnabled = true;
            cbxAnimal.Location = new Point(526, 28);
            cbxAnimal.Name = "cbxAnimal";
            cbxAnimal.Size = new Size(151, 28);
            cbxAnimal.TabIndex = 16;
            cbxAnimal.Text = "Pick an Animal";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(113, 205, 86);
            panel2.Location = new Point(21, 17);
            panel2.Name = "panel2";
            panel2.Size = new Size(758, 368);
            panel2.TabIndex = 35;
            // 
            // AssignTask
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnSubmit);
            Controls.Add(tbxNotes);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(pictureBox1);
            Name = "AssignTask";
            Size = new Size(801, 397);
            Load += AssignTask_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSubmit;
        private TextBox tbxNotes;
        private Label label6;
        private Label label5;
        private TextBox tbInterval;
        private Label label4;
        private Label label3;
        private ComboBox cbEmployee;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Label label2;
        private Label label1;
        private ComboBox cbTasks;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Panel panel2;
        private ComboBox cbxAnimal;
        private ComboBox cbxPriority;
        private Label label7;
        private DateTimePicker deadline;
        private Label label8;
        private Label label9;
        private NumericUpDown numericUpDown1;
    }
}
