namespace ZooBazaar.UserControls
{
    partial class AdminSettings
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.addEmployeePN = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.addBT = new System.Windows.Forms.Button();
            this.editBT = new System.Windows.Forms.Button();
            this.employeeLB = new System.Windows.Forms.ListBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.emailTB = new System.Windows.Forms.TextBox();
            this.passwordTB = new System.Windows.Forms.TextBox();
            this.positionCB = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.submitBT = new System.Windows.Forms.Button();
            this.nameLB = new System.Windows.Forms.Label();
            this.nameTB = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.addEmployeePN.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ZooBazaar.Properties.Resources.wood;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(804, 400);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 31;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // addEmployeePN
            // 
            this.addEmployeePN.BackColor = System.Drawing.SystemColors.Control;
            this.addEmployeePN.Controls.Add(this.nameTB);
            this.addEmployeePN.Controls.Add(this.nameLB);
            this.addEmployeePN.Controls.Add(this.submitBT);
            this.addEmployeePN.Controls.Add(this.label4);
            this.addEmployeePN.Controls.Add(this.positionCB);
            this.addEmployeePN.Controls.Add(this.passwordTB);
            this.addEmployeePN.Controls.Add(this.emailTB);
            this.addEmployeePN.Controls.Add(this.label3);
            this.addEmployeePN.Controls.Add(this.label2);
            this.addEmployeePN.Controls.Add(this.label1);
            this.addEmployeePN.Location = new System.Drawing.Point(4, 4);
            this.addEmployeePN.Name = "addEmployeePN";
            this.addEmployeePN.Size = new System.Drawing.Size(352, 341);
            this.addEmployeePN.TabIndex = 32;
            this.addEmployeePN.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.panel2.Controls.Add(this.addEmployeePN);
            this.panel2.Location = new System.Drawing.Point(389, 32);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(361, 350);
            this.panel2.TabIndex = 0;
            // 
            // addBT
            // 
            this.addBT.Location = new System.Drawing.Point(71, 67);
            this.addBT.Name = "addBT";
            this.addBT.Size = new System.Drawing.Size(205, 29);
            this.addBT.TabIndex = 32;
            this.addBT.Text = "Add new employee";
            this.addBT.UseVisualStyleBackColor = true;
            this.addBT.Click += new System.EventHandler(this.addBT_Click);
            // 
            // editBT
            // 
            this.editBT.Location = new System.Drawing.Point(71, 140);
            this.editBT.Name = "editBT";
            this.editBT.Size = new System.Drawing.Size(205, 29);
            this.editBT.TabIndex = 33;
            this.editBT.Text = "Edit employee";
            this.editBT.UseVisualStyleBackColor = true;
            // 
            // employeeLB
            // 
            this.employeeLB.FormattingEnabled = true;
            this.employeeLB.ItemHeight = 20;
            this.employeeLB.Location = new System.Drawing.Point(71, 205);
            this.employeeLB.Name = "employeeLB";
            this.employeeLB.Size = new System.Drawing.Size(205, 104);
            this.employeeLB.TabIndex = 34;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.panel3.Location = new System.Drawing.Point(66, 199);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(217, 116);
            this.panel3.TabIndex = 33;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(37, 113);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Email:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(8, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Password:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(18, 179);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Position:";
            // 
            // emailTB
            // 
            this.emailTB.Location = new System.Drawing.Point(94, 110);
            this.emailTB.Name = "emailTB";
            this.emailTB.Size = new System.Drawing.Size(235, 27);
            this.emailTB.TabIndex = 3;
            // 
            // passwordTB
            // 
            this.passwordTB.Location = new System.Drawing.Point(94, 143);
            this.passwordTB.Name = "passwordTB";
            this.passwordTB.Size = new System.Drawing.Size(235, 27);
            this.passwordTB.TabIndex = 4;
            // 
            // positionCB
            // 
            this.positionCB.FormattingEnabled = true;
            this.positionCB.Items.AddRange(new object[] {
            "Primary caregiver",
            "Veterinarian",
            "Dietitian",
            "Secondary caregiver",
            "Administration"});
            this.positionCB.Location = new System.Drawing.Point(94, 176);
            this.positionCB.Name = "positionCB";
            this.positionCB.Size = new System.Drawing.Size(235, 28);
            this.positionCB.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(5, 5);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(140, 28);
            this.label4.TabIndex = 6;
            this.label4.Text = "Add employee";
            // 
            // submitBT
            // 
            this.submitBT.Location = new System.Drawing.Point(108, 280);
            this.submitBT.Name = "submitBT";
            this.submitBT.Size = new System.Drawing.Size(151, 41);
            this.submitBT.TabIndex = 7;
            this.submitBT.Text = "Submit";
            this.submitBT.UseVisualStyleBackColor = true;
            this.submitBT.Click += new System.EventHandler(this.submitBT_Click);
            // 
            // nameLB
            // 
            this.nameLB.AutoSize = true;
            this.nameLB.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.nameLB.Location = new System.Drawing.Point(33, 79);
            this.nameLB.Name = "nameLB";
            this.nameLB.Size = new System.Drawing.Size(55, 20);
            this.nameLB.TabIndex = 8;
            this.nameLB.Text = "Name:";
            // 
            // nameTB
            // 
            this.nameTB.Location = new System.Drawing.Point(94, 77);
            this.nameTB.Name = "nameTB";
            this.nameTB.Size = new System.Drawing.Size(235, 27);
            this.nameTB.TabIndex = 9;
            // 
            // AdminSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.employeeLB);
            this.Controls.Add(this.editBT);
            this.Controls.Add(this.addBT);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.pictureBox1);
            this.Name = "AdminSettings";
            this.Size = new System.Drawing.Size(804, 400);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.addEmployeePN.ResumeLayout(false);
            this.addEmployeePN.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private PictureBox pictureBox1;
        private Panel addEmployeePN;
        private Panel panel2;
        private Button addBT;
        private Button editBT;
        private ListBox employeeLB;
        private Panel panel3;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox positionCB;
        private TextBox passwordTB;
        private TextBox emailTB;
        private Label label4;
        private Button submitBT;
        private TextBox nameTB;
        private Label nameLB;
    }
}
