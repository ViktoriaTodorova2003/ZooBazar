namespace ZooBazaar.Forms
{
    partial class FirstLogin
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
            welcomeMessage = new Label();
            introPanel = new Panel();
            changePasswordPanel = new Panel();
            personalInformationPanel = new Panel();
            label7 = new Label();
            personalInfoTB = new Label();
            continuePersonalInfo = new Button();
            label6 = new Label();
            label9 = new Label();
            confirmPasswordButton = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            repeatTB = new TextBox();
            passwordTB = new TextBox();
            label2 = new Label();
            startSetupButton = new Button();
            label1 = new Label();
            cancelBtn = new Button();
            introPanel.SuspendLayout();
            changePasswordPanel.SuspendLayout();
            personalInformationPanel.SuspendLayout();
            SuspendLayout();
            // 
            // welcomeMessage
            // 
            welcomeMessage.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            welcomeMessage.Location = new Point(-2, -3);
            welcomeMessage.Name = "welcomeMessage";
            welcomeMessage.Size = new Size(624, 98);
            welcomeMessage.TabIndex = 0;
            welcomeMessage.Text = "Welcome to ZooBazar";
            welcomeMessage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // introPanel
            // 
            introPanel.Controls.Add(changePasswordPanel);
            introPanel.Controls.Add(startSetupButton);
            introPanel.Controls.Add(label1);
            introPanel.Location = new Point(-2, 98);
            introPanel.Name = "introPanel";
            introPanel.Size = new Size(624, 352);
            introPanel.TabIndex = 1;
            // 
            // changePasswordPanel
            // 
            changePasswordPanel.Controls.Add(personalInformationPanel);
            changePasswordPanel.Controls.Add(confirmPasswordButton);
            changePasswordPanel.Controls.Add(label5);
            changePasswordPanel.Controls.Add(label4);
            changePasswordPanel.Controls.Add(label3);
            changePasswordPanel.Controls.Add(repeatTB);
            changePasswordPanel.Controls.Add(passwordTB);
            changePasswordPanel.Controls.Add(label2);
            changePasswordPanel.Location = new Point(3, 0);
            changePasswordPanel.Name = "changePasswordPanel";
            changePasswordPanel.Size = new Size(624, 352);
            changePasswordPanel.TabIndex = 4;
            // 
            // personalInformationPanel
            // 
            personalInformationPanel.Controls.Add(label7);
            personalInformationPanel.Controls.Add(personalInfoTB);
            personalInformationPanel.Controls.Add(continuePersonalInfo);
            personalInformationPanel.Controls.Add(label6);
            personalInformationPanel.Controls.Add(label9);
            personalInformationPanel.Location = new Point(0, 0);
            personalInformationPanel.Name = "personalInformationPanel";
            personalInformationPanel.Size = new Size(624, 352);
            personalInformationPanel.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(128, 265);
            label7.Name = "label7";
            label7.Size = new Size(378, 20);
            label7.TabIndex = 7;
            label7.Text = "If your info doesn't match please contact your employer";
            // 
            // personalInfoTB
            // 
            personalInfoTB.Location = new Point(128, 55);
            personalInfoTB.Name = "personalInfoTB";
            personalInfoTB.Size = new Size(378, 207);
            personalInfoTB.TabIndex = 6;
            personalInfoTB.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // continuePersonalInfo
            // 
            continuePersonalInfo.Location = new Point(240, 291);
            continuePersonalInfo.Name = "continuePersonalInfo";
            continuePersonalInfo.Size = new Size(146, 29);
            continuePersonalInfo.TabIndex = 3;
            continuePersonalInfo.Text = "Continue";
            continuePersonalInfo.UseVisualStyleBackColor = true;
            continuePersonalInfo.Click += continuePersonalInfo_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(274, 323);
            label6.Name = "label6";
            label6.Size = new Size(69, 20);
            label6.TabIndex = 5;
            label6.Text = "page 2/2";
            // 
            // label9
            // 
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(3, 14);
            label9.Name = "label9";
            label9.Size = new Size(621, 26);
            label9.TabIndex = 0;
            label9.Text = "Your personal information";
            label9.TextAlign = ContentAlignment.TopCenter;
            // 
            // confirmPasswordButton
            // 
            confirmPasswordButton.Location = new Point(240, 233);
            confirmPasswordButton.Name = "confirmPasswordButton";
            confirmPasswordButton.Size = new Size(146, 29);
            confirmPasswordButton.TabIndex = 3;
            confirmPasswordButton.Text = "Confirm";
            confirmPasswordButton.UseVisualStyleBackColor = true;
            confirmPasswordButton.Click += confirmPasswordButton_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(274, 323);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 5;
            label5.Text = "page 1/2";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(72, 180);
            label4.Name = "label4";
            label4.Size = new Size(126, 20);
            label4.TabIndex = 4;
            label4.Text = "Repeat password:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(89, 132);
            label3.Name = "label3";
            label3.Size = new Size(109, 20);
            label3.TabIndex = 3;
            label3.Text = "New password:";
            // 
            // repeatTB
            // 
            repeatTB.Location = new Point(204, 180);
            repeatTB.Name = "repeatTB";
            repeatTB.Size = new Size(218, 27);
            repeatTB.TabIndex = 2;
            // 
            // passwordTB
            // 
            passwordTB.Location = new Point(204, 129);
            passwordTB.Name = "passwordTB";
            passwordTB.Size = new Size(218, 27);
            passwordTB.TabIndex = 1;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(3, 40);
            label2.Name = "label2";
            label2.Size = new Size(621, 26);
            label2.TabIndex = 0;
            label2.Text = "Choose a new password";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // startSetupButton
            // 
            startSetupButton.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            startSetupButton.Location = new Point(243, 177);
            startSetupButton.Name = "startSetupButton";
            startSetupButton.Size = new Size(120, 34);
            startSetupButton.TabIndex = 3;
            startSetupButton.Text = "Start setup";
            startSetupButton.UseVisualStyleBackColor = true;
            startSetupButton.Click += startSetupButton_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(3, 129);
            label1.Name = "label1";
            label1.Size = new Size(621, 33);
            label1.TabIndex = 2;
            label1.Text = "Let's set up your account";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // cancelBtn
            // 
            cancelBtn.BackColor = Color.Firebrick;
            cancelBtn.ForeColor = SystemColors.ButtonHighlight;
            cancelBtn.Location = new Point(486, 456);
            cancelBtn.Name = "cancelBtn";
            cancelBtn.Size = new Size(125, 29);
            cancelBtn.TabIndex = 2;
            cancelBtn.Text = "Cancel";
            cancelBtn.UseVisualStyleBackColor = false;
            cancelBtn.Click += cancelBtn_Click;
            // 
            // FirstLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(623, 491);
            Controls.Add(cancelBtn);
            Controls.Add(introPanel);
            Controls.Add(welcomeMessage);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FirstLogin";
            Text = "FirstLogin";
            introPanel.ResumeLayout(false);
            changePasswordPanel.ResumeLayout(false);
            changePasswordPanel.PerformLayout();
            personalInformationPanel.ResumeLayout(false);
            personalInformationPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label welcomeMessage;
        private Panel introPanel;
        private Button startSetupButton;
        private Label label1;
        private Panel changePasswordPanel;
        private Label label2;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox repeatTB;
        private TextBox passwordTB;
        private Button confirmPasswordButton;
        private Panel personalInformationPanel;
        private Label personalInfoTB;
        private Button continuePersonalInfo;
        private Label label6;
        private Label label9;
        private Label label7;
        private Button cancelBtn;
    }
}