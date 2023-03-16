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
            this.emailTB = new System.Windows.Forms.TextBox();
            this.passwordTB = new System.Windows.Forms.TextBox();
            this.loginBT = new System.Windows.Forms.Button();
            this.emailLB = new System.Windows.Forms.Label();
            this.passwordLB = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // emailTB
            // 
            this.emailTB.Location = new System.Drawing.Point(172, 70);
            this.emailTB.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.emailTB.Name = "emailTB";
            this.emailTB.Size = new System.Drawing.Size(263, 27);
            this.emailTB.TabIndex = 0;
            // 
            // passwordTB
            // 
            this.passwordTB.Location = new System.Drawing.Point(172, 153);
            this.passwordTB.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.passwordTB.Name = "passwordTB";
            this.passwordTB.Size = new System.Drawing.Size(263, 27);
            this.passwordTB.TabIndex = 1;
            // 
            // loginBT
            // 
            this.loginBT.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.loginBT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.loginBT.Location = new System.Drawing.Point(234, 221);
            this.loginBT.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.loginBT.Name = "loginBT";
            this.loginBT.Size = new System.Drawing.Size(119, 30);
            this.loginBT.TabIndex = 2;
            this.loginBT.Text = "Login";
            this.loginBT.UseVisualStyleBackColor = true;
            this.loginBT.Click += new System.EventHandler(this.loginBT_Click);
            // 
            // emailLB
            // 
            this.emailLB.AutoSize = true;
            this.emailLB.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.emailLB.ForeColor = System.Drawing.Color.White;
            this.emailLB.Location = new System.Drawing.Point(117, 73);
            this.emailLB.Name = "emailLB";
            this.emailLB.Size = new System.Drawing.Size(51, 20);
            this.emailLB.TabIndex = 3;
            this.emailLB.Text = "Email:";
            // 
            // passwordLB
            // 
            this.passwordLB.AutoSize = true;
            this.passwordLB.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.passwordLB.ForeColor = System.Drawing.Color.White;
            this.passwordLB.Location = new System.Drawing.Point(93, 156);
            this.passwordLB.Name = "passwordLB";
            this.passwordLB.Size = new System.Drawing.Size(80, 20);
            this.passwordLB.TabIndex = 4;
            this.passwordLB.Text = "Password:";
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.ClientSize = new System.Drawing.Size(599, 377);
            this.Controls.Add(this.passwordLB);
            this.Controls.Add(this.emailLB);
            this.Controls.Add(this.loginBT);
            this.Controls.Add(this.passwordTB);
            this.Controls.Add(this.emailTB);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Login";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Login_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox emailTB;
        private System.Windows.Forms.TextBox passwordTB;
        private System.Windows.Forms.Button loginBT;
        private System.Windows.Forms.Label emailLB;
        private System.Windows.Forms.Label passwordLB;
    }
}

