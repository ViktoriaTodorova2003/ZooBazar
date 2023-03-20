namespace ZooBazaar
{
    partial class Login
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
            emailTB = new TextBox();
            passwordTB = new TextBox();
            loginBT = new Button();
            emailLB = new Label();
            passwordLB = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // emailTB
            // 
            emailTB.Location = new Point(171, 69);
            emailTB.Margin = new Padding(3, 4, 3, 4);
            emailTB.Name = "emailTB";
            emailTB.Size = new Size(263, 27);
            emailTB.TabIndex = 0;
            // 
            // passwordTB
            // 
            passwordTB.Location = new Point(171, 153);
            passwordTB.Margin = new Padding(3, 4, 3, 4);
            passwordTB.Name = "passwordTB";
            passwordTB.PasswordChar = '*';
            passwordTB.Size = new Size(263, 27);
            passwordTB.TabIndex = 1;
            passwordTB.UseSystemPasswordChar = true;
            // 
            // loginBT
            // 
            loginBT.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            loginBT.ForeColor = Color.FromArgb(113, 205, 86);
            loginBT.Location = new Point(234, 221);
            loginBT.Margin = new Padding(3, 4, 3, 4);
            loginBT.Name = "loginBT";
            loginBT.Size = new Size(119, 29);
            loginBT.TabIndex = 2;
            loginBT.Text = "Login";
            loginBT.UseVisualStyleBackColor = true;
            loginBT.Click += loginBT_Click;
            // 
            // emailLB
            // 
            emailLB.AutoSize = true;
            emailLB.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            emailLB.ForeColor = Color.White;
            emailLB.Location = new Point(117, 73);
            emailLB.Name = "emailLB";
            emailLB.Size = new Size(51, 20);
            emailLB.TabIndex = 3;
            emailLB.Text = "Email:";
            // 
            // passwordLB
            // 
            passwordLB.AutoSize = true;
            passwordLB.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            passwordLB.ForeColor = Color.White;
            passwordLB.Location = new Point(93, 156);
            passwordLB.Name = "passwordLB";
            passwordLB.Size = new Size(80, 20);
            passwordLB.TabIndex = 4;
            passwordLB.Text = "Password:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.annie_spratt_hX_hf2lPpUU_unsplash_removebg_preview1;
            pictureBox1.Location = new Point(-6, 69);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(581, 187);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(113, 205, 86);
            ClientSize = new Size(602, 321);
            Controls.Add(passwordLB);
            Controls.Add(emailLB);
            Controls.Add(loginBT);
            Controls.Add(passwordTB);
            Controls.Add(emailTB);
            Controls.Add(pictureBox1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Login";
            Text = "Login";
            Load += Login_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox emailTB;
        private System.Windows.Forms.TextBox passwordTB;
        private System.Windows.Forms.Button loginBT;
        private System.Windows.Forms.Label emailLB;
        private System.Windows.Forms.Label passwordLB;
        private PictureBox pictureBox1;
    }
}

