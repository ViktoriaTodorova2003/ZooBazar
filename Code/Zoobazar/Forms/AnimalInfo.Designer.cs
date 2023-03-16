namespace ZooBazaar.Forms
{
    partial class AnimalInfo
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
            this.logPanel = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.addLogLabel = new System.Windows.Forms.Label();
            this.newLogTB = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.speciesLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tagLabel = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.domainLabel = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dietPanel = new System.Windows.Forms.Panel();
            this.dietTB = new System.Windows.Forms.TextBox();
            this.dietLabel = new System.Windows.Forms.Label();
            this.editAnimalBT = new System.Windows.Forms.Button();
            this.ageLabel = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nameTB = new System.Windows.Forms.TextBox();
            this.tagTB = new System.Windows.Forms.TextBox();
            this.ageTB = new System.Windows.Forms.TextBox();
            this.speciesTB = new System.Windows.Forms.TextBox();
            this.domainTB = new System.Windows.Forms.TextBox();
            this.defaultDietRB = new System.Windows.Forms.RadioButton();
            this.specialDietRB = new System.Windows.Forms.RadioButton();
            this.submitAnimalBT = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.dietPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // logPanel
            // 
            this.logPanel.AutoScroll = true;
            this.logPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.logPanel.Location = new System.Drawing.Point(3, 3);
            this.logPanel.Name = "logPanel";
            this.logPanel.Size = new System.Drawing.Size(283, 321);
            this.logPanel.TabIndex = 0;
            this.logPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.panel2.Controls.Add(this.logPanel);
            this.panel2.Controls.Add(this.addLogLabel);
            this.panel2.Controls.Add(this.newLogTB);
            this.panel2.Location = new System.Drawing.Point(404, 16);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(289, 327);
            this.panel2.TabIndex = 1;
            // 
            // addLogLabel
            // 
            this.addLogLabel.AutoSize = true;
            this.addLogLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.addLogLabel.Location = new System.Drawing.Point(3, 7);
            this.addLogLabel.Name = "addLogLabel";
            this.addLogLabel.Size = new System.Drawing.Size(113, 20);
            this.addLogLabel.TabIndex = 1;
            this.addLogLabel.Text = "Add a new log:";
            // 
            // newLogTB
            // 
            this.newLogTB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.newLogTB.Location = new System.Drawing.Point(3, 30);
            this.newLogTB.Multiline = true;
            this.newLogTB.Name = "newLogTB";
            this.newLogTB.Size = new System.Drawing.Size(283, 294);
            this.newLogTB.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Name:";
            // 
            // speciesLabel
            // 
            this.speciesLabel.AutoSize = true;
            this.speciesLabel.Location = new System.Drawing.Point(112, 118);
            this.speciesLabel.Name = "speciesLabel";
            this.speciesLabel.Size = new System.Drawing.Size(50, 20);
            this.speciesLabel.TabIndex = 3;
            this.speciesLabel.Text = "label2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(12, 52);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Tag:";
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(112, 19);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(50, 20);
            this.nameLabel.TabIndex = 5;
            this.nameLabel.Text = "label4";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label5.Location = new System.Drawing.Point(12, 118);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 20);
            this.label5.TabIndex = 6;
            this.label5.Text = "Species:";
            // 
            // tagLabel
            // 
            this.tagLabel.AutoSize = true;
            this.tagLabel.Location = new System.Drawing.Point(112, 52);
            this.tagLabel.Name = "tagLabel";
            this.tagLabel.Size = new System.Drawing.Size(50, 20);
            this.tagLabel.TabIndex = 7;
            this.tagLabel.Text = "label6";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label7.Location = new System.Drawing.Point(12, 151);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 20);
            this.label7.TabIndex = 8;
            this.label7.Text = "Domain:";
            // 
            // domainLabel
            // 
            this.domainLabel.AutoSize = true;
            this.domainLabel.Location = new System.Drawing.Point(112, 151);
            this.domainLabel.Name = "domainLabel";
            this.domainLabel.Size = new System.Drawing.Size(50, 20);
            this.domainLabel.TabIndex = 9;
            this.domainLabel.Text = "label8";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label9.Location = new System.Drawing.Point(12, 219);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(97, 20);
            this.label9.TabIndex = 10;
            this.label9.Text = "Current diet:";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.panel3.Controls.Add(this.dietPanel);
            this.panel3.Location = new System.Drawing.Point(12, 242);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(364, 140);
            this.panel3.TabIndex = 11;
            // 
            // dietPanel
            // 
            this.dietPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dietPanel.Controls.Add(this.dietTB);
            this.dietPanel.Location = new System.Drawing.Point(3, 3);
            this.dietPanel.Name = "dietPanel";
            this.dietPanel.Size = new System.Drawing.Size(358, 134);
            this.dietPanel.TabIndex = 0;
            // 
            // dietTB
            // 
            this.dietTB.Location = new System.Drawing.Point(0, 0);
            this.dietTB.Multiline = true;
            this.dietTB.Name = "dietTB";
            this.dietTB.Size = new System.Drawing.Size(358, 134);
            this.dietTB.TabIndex = 0;
            // 
            // dietLabel
            // 
            this.dietLabel.AutoSize = true;
            this.dietLabel.Location = new System.Drawing.Point(108, 219);
            this.dietLabel.Name = "dietLabel";
            this.dietLabel.Size = new System.Drawing.Size(58, 20);
            this.dietLabel.TabIndex = 12;
            this.dietLabel.Text = "label10";
            // 
            // editAnimalBT
            // 
            this.editAnimalBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.editAnimalBT.Location = new System.Drawing.Point(404, 354);
            this.editAnimalBT.Name = "editAnimalBT";
            this.editAnimalBT.Size = new System.Drawing.Size(289, 28);
            this.editAnimalBT.TabIndex = 13;
            this.editAnimalBT.Text = "Edit animal";
            this.editAnimalBT.UseVisualStyleBackColor = false;
            this.editAnimalBT.Click += new System.EventHandler(this.editAnimalBT_Click);
            // 
            // ageLabel
            // 
            this.ageLabel.AutoSize = true;
            this.ageLabel.Location = new System.Drawing.Point(112, 85);
            this.ageLabel.Name = "ageLabel";
            this.ageLabel.Size = new System.Drawing.Size(50, 20);
            this.ageLabel.TabIndex = 14;
            this.ageLabel.Text = "label2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(12, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 20);
            this.label4.TabIndex = 15;
            this.label4.Text = "Age:";
            // 
            // nameTB
            // 
            this.nameTB.Location = new System.Drawing.Point(84, 16);
            this.nameTB.Name = "nameTB";
            this.nameTB.Size = new System.Drawing.Size(155, 27);
            this.nameTB.TabIndex = 16;
            // 
            // tagTB
            // 
            this.tagTB.Location = new System.Drawing.Point(84, 49);
            this.tagTB.Name = "tagTB";
            this.tagTB.Size = new System.Drawing.Size(155, 27);
            this.tagTB.TabIndex = 17;
            // 
            // ageTB
            // 
            this.ageTB.Location = new System.Drawing.Point(84, 82);
            this.ageTB.Name = "ageTB";
            this.ageTB.Size = new System.Drawing.Size(155, 27);
            this.ageTB.TabIndex = 18;
            // 
            // speciesTB
            // 
            this.speciesTB.Location = new System.Drawing.Point(84, 115);
            this.speciesTB.Name = "speciesTB";
            this.speciesTB.Size = new System.Drawing.Size(155, 27);
            this.speciesTB.TabIndex = 19;
            // 
            // domainTB
            // 
            this.domainTB.Location = new System.Drawing.Point(84, 148);
            this.domainTB.Name = "domainTB";
            this.domainTB.Size = new System.Drawing.Size(155, 27);
            this.domainTB.TabIndex = 20;
            // 
            // defaultDietRB
            // 
            this.defaultDietRB.AutoSize = true;
            this.defaultDietRB.Location = new System.Drawing.Point(124, 217);
            this.defaultDietRB.Name = "defaultDietRB";
            this.defaultDietRB.Size = new System.Drawing.Size(79, 24);
            this.defaultDietRB.TabIndex = 21;
            this.defaultDietRB.TabStop = true;
            this.defaultDietRB.Text = "Default";
            this.defaultDietRB.UseVisualStyleBackColor = true;
            // 
            // specialDietRB
            // 
            this.specialDietRB.AutoSize = true;
            this.specialDietRB.Location = new System.Drawing.Point(209, 217);
            this.specialDietRB.Name = "specialDietRB";
            this.specialDietRB.Size = new System.Drawing.Size(78, 24);
            this.specialDietRB.TabIndex = 22;
            this.specialDietRB.TabStop = true;
            this.specialDietRB.Text = "Special";
            this.specialDietRB.UseVisualStyleBackColor = true;
            // 
            // submitAnimalBT
            // 
            this.submitAnimalBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.submitAnimalBT.Location = new System.Drawing.Point(404, 354);
            this.submitAnimalBT.Name = "submitAnimalBT";
            this.submitAnimalBT.Size = new System.Drawing.Size(289, 28);
            this.submitAnimalBT.TabIndex = 23;
            this.submitAnimalBT.Text = "Submit";
            this.submitAnimalBT.UseVisualStyleBackColor = false;
            this.submitAnimalBT.Click += new System.EventHandler(this.submitAnimalBT_Click);
            // 
            // AnimalInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(715, 394);
            this.Controls.Add(this.submitAnimalBT);
            this.Controls.Add(this.specialDietRB);
            this.Controls.Add(this.defaultDietRB);
            this.Controls.Add(this.domainTB);
            this.Controls.Add(this.speciesTB);
            this.Controls.Add(this.ageTB);
            this.Controls.Add(this.tagTB);
            this.Controls.Add(this.nameTB);
            this.Controls.Add(this.ageLabel);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.editAnimalBT);
            this.Controls.Add(this.speciesLabel);
            this.Controls.Add(this.dietLabel);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.domainLabel);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.tagLabel);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel2);
            this.Name = "AnimalInfo";
            this.Text = "AnimalInfo";
            this.Load += new System.EventHandler(this.AnimalInfo_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.dietPanel.ResumeLayout(false);
            this.dietPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Panel logPanel;
        private Panel panel2;
        private Label label1;
        private Label speciesLabel;
        private Label label3;
        private Label nameLabel;
        private Label label5;
        private Label tagLabel;
        private Label label7;
        private Label domainLabel;
        private Label label9;
        private Panel panel3;
        private Panel dietPanel;
        private Label dietLabel;
        private Button editAnimalBT;
        private Label ageLabel;
        private Label label4;
        private TextBox nameTB;
        private TextBox tagTB;
        private TextBox ageTB;
        private TextBox speciesTB;
        private TextBox domainTB;
        private TextBox dietTB;
        private RadioButton defaultDietRB;
        private RadioButton specialDietRB;
        private Button submitAnimalBT;
        private Label addLogLabel;
        private TextBox newLogTB;
    }
}