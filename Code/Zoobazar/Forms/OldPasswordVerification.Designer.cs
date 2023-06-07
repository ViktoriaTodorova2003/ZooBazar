namespace ZooBazaar.Forms
{
	partial class OldPasswordVerification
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
			this.tbOldPassword = new System.Windows.Forms.TextBox();
			this.btnVerify = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// tbOldPassword
			// 
			this.tbOldPassword.Location = new System.Drawing.Point(31, 24);
			this.tbOldPassword.Name = "tbOldPassword";
			this.tbOldPassword.Size = new System.Drawing.Size(304, 27);
			this.tbOldPassword.TabIndex = 0;
			// 
			// btnVerify
			// 
			this.btnVerify.Location = new System.Drawing.Point(31, 74);
			this.btnVerify.Name = "btnVerify";
			this.btnVerify.Size = new System.Drawing.Size(304, 29);
			this.btnVerify.TabIndex = 1;
			this.btnVerify.Text = "Verify";
			this.btnVerify.UseVisualStyleBackColor = true;
			this.btnVerify.Click += new System.EventHandler(this.btnVerify_Click);
			// 
			// OldPasswordVerification
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(373, 115);
			this.Controls.Add(this.btnVerify);
			this.Controls.Add(this.tbOldPassword);
			this.Name = "OldPasswordVerification";
			this.Text = "OldPasswordVerification";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private TextBox tbOldPassword;
		private Button btnVerify;
	}
}