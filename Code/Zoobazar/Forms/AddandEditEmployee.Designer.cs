namespace ZooBazaar.Forms
{
    partial class AddandEditEmployee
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            addEmployeePN = new Panel();
            PhoneNumberTB = new TextBox();
            label12 = new Label();
            nameTB = new TextBox();
            nameLB = new Label();
            submitBT = new Button();
            label4 = new Label();
            positionCB = new ComboBox();
            passwordTB = new TextBox();
            emailTB = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            editEmployeePN = new Panel();
            label13 = new Label();
            password1TB = new TextBox();
            label8 = new Label();
            button1 = new Button();
            PhoneNumber1TB = new TextBox();
            phoneLabel = new Label();
            label11 = new Label();
            name1TB = new TextBox();
            positions1CB = new ComboBox();
            email1TB = new TextBox();
            position1LB = new Label();
            password1LB = new Label();
            email1LB = new Label();
            name1LB = new Label();
            idLB = new Label();
            label10 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label9 = new Label();
            phoneLB = new Label();
            button2 = new Button();
            addEmployeePN.SuspendLayout();
            editEmployeePN.SuspendLayout();
            SuspendLayout();
            // 
            // addEmployeePN
            // 
            addEmployeePN.BackColor = SystemColors.Control;
            addEmployeePN.Controls.Add(PhoneNumberTB);
            addEmployeePN.Controls.Add(label12);
            addEmployeePN.Controls.Add(nameTB);
            addEmployeePN.Controls.Add(nameLB);
            addEmployeePN.Controls.Add(submitBT);
            addEmployeePN.Controls.Add(label4);
            addEmployeePN.Controls.Add(positionCB);
            addEmployeePN.Controls.Add(passwordTB);
            addEmployeePN.Controls.Add(emailTB);
            addEmployeePN.Controls.Add(label3);
            addEmployeePN.Controls.Add(label2);
            addEmployeePN.Controls.Add(label1);
            addEmployeePN.Location = new Point(24, 12);
            addEmployeePN.Name = "addEmployeePN";
            addEmployeePN.Size = new Size(352, 420);
            addEmployeePN.TabIndex = 33;
            // 
            // PhoneNumberTB
            // 
            PhoneNumberTB.Location = new Point(94, 206);
            PhoneNumberTB.Name = "PhoneNumberTB";
            PhoneNumberTB.Size = new Size(235, 27);
            PhoneNumberTB.TabIndex = 21;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label12.Location = new Point(31, 210);
            label12.Name = "label12";
            label12.Size = new Size(57, 20);
            label12.TabIndex = 20;
            label12.Text = "Phone:";
            // 
            // nameTB
            // 
            nameTB.Location = new Point(94, 77);
            nameTB.Name = "nameTB";
            nameTB.Size = new Size(235, 27);
            nameTB.TabIndex = 9;
            // 
            // nameLB
            // 
            nameLB.AutoSize = true;
            nameLB.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            nameLB.Location = new Point(33, 79);
            nameLB.Name = "nameLB";
            nameLB.Size = new Size(55, 20);
            nameLB.TabIndex = 8;
            nameLB.Text = "Name:";
            // 
            // submitBT
            // 
            submitBT.Location = new Point(18, 359);
            submitBT.Name = "submitBT";
            submitBT.Size = new Size(314, 44);
            submitBT.TabIndex = 7;
            submitBT.Text = "Submit";
            submitBT.UseVisualStyleBackColor = true;
            submitBT.Click += submitBT_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(5, 5);
            label4.Name = "label4";
            label4.Size = new Size(140, 28);
            label4.TabIndex = 6;
            label4.Text = "Add employee";
            // 
            // positionCB
            // 
            positionCB.FormattingEnabled = true;
            positionCB.Items.AddRange(new object[] { "Primary caregiver", "Veterinarian", "Dietitian", "Secondary caregiver", "Administration" });
            positionCB.Location = new Point(94, 251);
            positionCB.Name = "positionCB";
            positionCB.Size = new Size(235, 28);
            positionCB.TabIndex = 5;
            // 
            // passwordTB
            // 
            passwordTB.Location = new Point(94, 163);
            passwordTB.Name = "passwordTB";
            passwordTB.Size = new Size(235, 27);
            passwordTB.TabIndex = 4;
            // 
            // emailTB
            // 
            emailTB.Location = new Point(94, 119);
            emailTB.Name = "emailTB";
            emailTB.Size = new Size(235, 27);
            emailTB.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(18, 254);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 2;
            label3.Text = "Position:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(8, 166);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 1;
            label2.Text = "Password:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(37, 122);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 0;
            label1.Text = "Email:";
            // 
            // editEmployeePN
            // 
            editEmployeePN.BackColor = SystemColors.Control;
            editEmployeePN.Controls.Add(button2);
            editEmployeePN.Controls.Add(label13);
            editEmployeePN.Controls.Add(password1TB);
            editEmployeePN.Controls.Add(label8);
            editEmployeePN.Controls.Add(button1);
            editEmployeePN.Controls.Add(PhoneNumber1TB);
            editEmployeePN.Controls.Add(phoneLabel);
            editEmployeePN.Controls.Add(label11);
            editEmployeePN.Controls.Add(name1TB);
            editEmployeePN.Controls.Add(positions1CB);
            editEmployeePN.Controls.Add(email1TB);
            editEmployeePN.Controls.Add(position1LB);
            editEmployeePN.Controls.Add(password1LB);
            editEmployeePN.Controls.Add(email1LB);
            editEmployeePN.Controls.Add(name1LB);
            editEmployeePN.Controls.Add(idLB);
            editEmployeePN.Controls.Add(label10);
            editEmployeePN.Controls.Add(label5);
            editEmployeePN.Controls.Add(label6);
            editEmployeePN.Controls.Add(label7);
            editEmployeePN.Controls.Add(label9);
            editEmployeePN.Controls.Add(phoneLB);
            editEmployeePN.Location = new Point(25, 12);
            editEmployeePN.Name = "editEmployeePN";
            editEmployeePN.Size = new Size(352, 420);
            editEmployeePN.TabIndex = 33;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(94, 74);
            label13.Name = "label13";
            label13.Size = new Size(58, 20);
            label13.TabIndex = 25;
            label13.Text = "label13";
            // 
            // password1TB
            // 
            password1TB.Location = new Point(94, 290);
            password1TB.Name = "password1TB";
            password1TB.Size = new Size(235, 27);
            password1TB.TabIndex = 24;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label8.Location = new Point(9, 294);
            label8.Name = "label8";
            label8.Size = new Size(80, 20);
            label8.TabIndex = 23;
            label8.Text = "Password:";
            // 
            // button1
            // 
            button1.Location = new Point(194, 359);
            button1.Name = "button1";
            button1.Size = new Size(140, 44);
            button1.TabIndex = 22;
            button1.Text = "Submit";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // PhoneNumber1TB
            // 
            PhoneNumber1TB.Location = new Point(94, 200);
            PhoneNumber1TB.Name = "PhoneNumber1TB";
            PhoneNumber1TB.Size = new Size(235, 27);
            PhoneNumber1TB.TabIndex = 19;
            // 
            // phoneLabel
            // 
            phoneLabel.AutoSize = true;
            phoneLabel.Location = new Point(93, 205);
            phoneLabel.Name = "phoneLabel";
            phoneLabel.Size = new Size(0, 20);
            phoneLabel.TabIndex = 21;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label11.Location = new Point(31, 204);
            label11.Name = "label11";
            label11.Size = new Size(57, 20);
            label11.TabIndex = 18;
            label11.Text = "Phone:";
            // 
            // name1TB
            // 
            name1TB.Location = new Point(93, 113);
            name1TB.Name = "name1TB";
            name1TB.Size = new Size(235, 27);
            name1TB.TabIndex = 9;
            // 
            // positions1CB
            // 
            positions1CB.FormattingEnabled = true;
            positions1CB.Items.AddRange(new object[] { "Primary caregiver", "Veterinarian", "Dietitian", "Secondary caregiver", "Administration" });
            positions1CB.Location = new Point(93, 243);
            positions1CB.Name = "positions1CB";
            positions1CB.Size = new Size(235, 28);
            positions1CB.TabIndex = 5;
            // 
            // email1TB
            // 
            email1TB.Location = new Point(94, 156);
            email1TB.Name = "email1TB";
            email1TB.Size = new Size(235, 27);
            email1TB.TabIndex = 3;
            // 
            // position1LB
            // 
            position1LB.AutoSize = true;
            position1LB.Location = new Point(94, 239);
            position1LB.Name = "position1LB";
            position1LB.Size = new Size(0, 20);
            position1LB.TabIndex = 15;
            // 
            // password1LB
            // 
            password1LB.AutoSize = true;
            password1LB.Location = new Point(94, 172);
            password1LB.Name = "password1LB";
            password1LB.Size = new Size(0, 20);
            password1LB.TabIndex = 14;
            // 
            // email1LB
            // 
            email1LB.AutoSize = true;
            email1LB.Location = new Point(94, 139);
            email1LB.Name = "email1LB";
            email1LB.Size = new Size(0, 20);
            email1LB.TabIndex = 13;
            // 
            // name1LB
            // 
            name1LB.AutoSize = true;
            name1LB.Location = new Point(94, 105);
            name1LB.Name = "name1LB";
            name1LB.Size = new Size(0, 20);
            name1LB.TabIndex = 12;
            // 
            // idLB
            // 
            idLB.AutoSize = true;
            idLB.Location = new Point(94, 74);
            idLB.Name = "idLB";
            idLB.Size = new Size(0, 20);
            idLB.TabIndex = 11;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label10.Location = new Point(59, 74);
            label10.Name = "label10";
            label10.Size = new Size(29, 20);
            label10.TabIndex = 10;
            label10.Text = "ID:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(32, 116);
            label5.Name = "label5";
            label5.Size = new Size(55, 20);
            label5.TabIndex = 8;
            label5.Text = "Name:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(5, 5);
            label6.Name = "label6";
            label6.Size = new Size(137, 28);
            label6.TabIndex = 6;
            label6.Text = "Edit employee";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label7.Location = new Point(19, 248);
            label7.Name = "label7";
            label7.Size = new Size(70, 20);
            label7.TabIndex = 2;
            label7.Text = "Position:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label9.Location = new Point(37, 160);
            label9.Name = "label9";
            label9.Size = new Size(51, 20);
            label9.TabIndex = 0;
            label9.Text = "Email:";
            // 
            // phoneLB
            // 
            phoneLB.AutoSize = true;
            phoneLB.Location = new Point(93, 206);
            phoneLB.Name = "phoneLB";
            phoneLB.Size = new Size(0, 20);
            phoneLB.TabIndex = 20;
            // 
            // button2
            // 
            button2.BackColor = Color.RosyBrown;
            button2.Location = new Point(19, 359);
            button2.Name = "button2";
            button2.Size = new Size(140, 44);
            button2.TabIndex = 26;
            button2.Text = "Cancel";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // AddandEditEmployee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(113, 205, 86);
            ClientSize = new Size(401, 449);
            Controls.Add(editEmployeePN);
            Controls.Add(addEmployeePN);
            Name = "AddandEditEmployee";
            Text = "AddEmployee";
            addEmployeePN.ResumeLayout(false);
            addEmployeePN.PerformLayout();
            editEmployeePN.ResumeLayout(false);
            editEmployeePN.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel addEmployeePN;
        private TextBox PhoneNumberTB;
        private Label label12;
        private TextBox nameTB;
        private Label nameLB;
        private Button submitBT;
        private Label label4;
        private ComboBox positionCB;
        private TextBox passwordTB;
        private TextBox emailTB;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel editEmployeePN;
        private TextBox PhoneNumber1TB;
        private Label phoneLabel;
        private Label label11;
        private TextBox name1TB;
        private ComboBox positions1CB;
        private TextBox email1TB;
        private Label position1LB;
        private Label password1LB;
        private Label email1LB;
        private Label name1LB;
        private Label idLB;
        private Label label10;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label9;
        private Label phoneLB;
        private Button button1;
        private TextBox password1TB;
        private Label label8;
        private Label label13;
        private Button button2;
    }
}