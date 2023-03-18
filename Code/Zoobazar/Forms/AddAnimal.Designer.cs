namespace ZooBazaar.Forms
{
    partial class AddAnimal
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
			this.tbName = new System.Windows.Forms.TextBox();
			this.tbTag = new System.Windows.Forms.TextBox();
			this.tbAge = new System.Windows.Forms.TextBox();
			this.tbSpecies = new System.Windows.Forms.TextBox();
			this.tbDietaryInstructions = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.default1RB = new System.Windows.Forms.RadioButton();
			this.special1RB = new System.Windows.Forms.RadioButton();
			this.dietInstructionsLB = new System.Windows.Forms.Label();
			this.cbDomain = new System.Windows.Forms.ComboBox();
			this.submit1BT = new System.Windows.Forms.Button();
			this.label7 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// tbName
			// 
			this.tbName.Location = new System.Drawing.Point(92, 54);
			this.tbName.Name = "tbName";
			this.tbName.Size = new System.Drawing.Size(301, 27);
			this.tbName.TabIndex = 0;
			// 
			// tbTag
			// 
			this.tbTag.Location = new System.Drawing.Point(92, 87);
			this.tbTag.Name = "tbTag";
			this.tbTag.Size = new System.Drawing.Size(301, 27);
			this.tbTag.TabIndex = 1;
			// 
			// tbAge
			// 
			this.tbAge.Location = new System.Drawing.Point(92, 120);
			this.tbAge.Name = "tbAge";
			this.tbAge.Size = new System.Drawing.Size(301, 27);
			this.tbAge.TabIndex = 2;
			// 
			// tbSpecies
			// 
			this.tbSpecies.Location = new System.Drawing.Point(92, 153);
			this.tbSpecies.Name = "tbSpecies";
			this.tbSpecies.Size = new System.Drawing.Size(301, 27);
			this.tbSpecies.TabIndex = 3;
			// 
			// tbDietaryInstructions
			// 
			this.tbDietaryInstructions.Location = new System.Drawing.Point(12, 282);
			this.tbDietaryInstructions.Multiline = true;
			this.tbDietaryInstructions.Name = "tbDietaryInstructions";
			this.tbDietaryInstructions.Size = new System.Drawing.Size(381, 140);
			this.tbDietaryInstructions.TabIndex = 5;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.label1.Location = new System.Drawing.Point(12, 228);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(102, 20);
			this.label1.TabIndex = 6;
			this.label1.Text = "Diet settings:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.label2.Location = new System.Drawing.Point(12, 61);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(55, 20);
			this.label2.TabIndex = 7;
			this.label2.Text = "Name:";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.label3.Location = new System.Drawing.Point(12, 94);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(38, 20);
			this.label3.TabIndex = 8;
			this.label3.Text = "Tag:";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.label4.Location = new System.Drawing.Point(12, 127);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(41, 20);
			this.label4.TabIndex = 9;
			this.label4.Text = "Age:";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.label5.Location = new System.Drawing.Point(12, 160);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(64, 20);
			this.label5.TabIndex = 10;
			this.label5.Text = "Species:";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.label6.Location = new System.Drawing.Point(12, 193);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(68, 20);
			this.label6.TabIndex = 11;
			this.label6.Text = "Domain:";
			// 
			// default1RB
			// 
			this.default1RB.AutoSize = true;
			this.default1RB.Location = new System.Drawing.Point(120, 226);
			this.default1RB.Name = "default1RB";
			this.default1RB.Size = new System.Drawing.Size(79, 24);
			this.default1RB.TabIndex = 12;
			this.default1RB.TabStop = true;
			this.default1RB.Text = "Default";
			this.default1RB.UseVisualStyleBackColor = true;
			// 
			// special1RB
			// 
			this.special1RB.AutoSize = true;
			this.special1RB.Location = new System.Drawing.Point(205, 226);
			this.special1RB.Name = "special1RB";
			this.special1RB.Size = new System.Drawing.Size(78, 24);
			this.special1RB.TabIndex = 13;
			this.special1RB.TabStop = true;
			this.special1RB.Text = "Special";
			this.special1RB.UseVisualStyleBackColor = true;
			// 
			// dietInstructionsLB
			// 
			this.dietInstructionsLB.AutoSize = true;
			this.dietInstructionsLB.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.dietInstructionsLB.Location = new System.Drawing.Point(12, 259);
			this.dietInstructionsLB.Name = "dietInstructionsLB";
			this.dietInstructionsLB.Size = new System.Drawing.Size(152, 20);
			this.dietInstructionsLB.TabIndex = 14;
			this.dietInstructionsLB.Text = "Dietary instructions:";
			// 
			// cbDomain
			// 
			this.cbDomain.FormattingEnabled = true;
			this.cbDomain.Items.AddRange(new object[] {
            "Marine Mammals",
            "Marine Other",
            "Primates",
            "Cats",
            "Reptiles",
            "Birds",
            "Large Land Mammals",
            "Small land Mammals"});
			this.cbDomain.Location = new System.Drawing.Point(92, 185);
			this.cbDomain.Name = "cbDomain";
			this.cbDomain.Size = new System.Drawing.Size(301, 28);
			this.cbDomain.TabIndex = 15;
			// 
			// submit1BT
			// 
			this.submit1BT.Location = new System.Drawing.Point(268, 428);
			this.submit1BT.Name = "submit1BT";
			this.submit1BT.Size = new System.Drawing.Size(125, 29);
			this.submit1BT.TabIndex = 16;
			this.submit1BT.Text = "Submit";
			this.submit1BT.UseVisualStyleBackColor = true;
			this.submit1BT.Click += new System.EventHandler(this.submit1BT_Click);
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
			this.label7.Location = new System.Drawing.Point(12, 9);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(167, 28);
			this.label7.TabIndex = 17;
			this.label7.Text = "Add a new animal";
			// 
			// AddAnimal
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
			this.ClientSize = new System.Drawing.Size(405, 463);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.submit1BT);
			this.Controls.Add(this.cbDomain);
			this.Controls.Add(this.dietInstructionsLB);
			this.Controls.Add(this.special1RB);
			this.Controls.Add(this.default1RB);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.tbDietaryInstructions);
			this.Controls.Add(this.tbSpecies);
			this.Controls.Add(this.tbAge);
			this.Controls.Add(this.tbTag);
			this.Controls.Add(this.tbName);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "AddAnimal";
			this.ShowIcon = false;
			this.Text = "AddAnimal";
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private TextBox tbName;
        private TextBox tbTag;
        private TextBox tbAge;
        private TextBox tbSpecies;
        private TextBox tbDietaryInstructions;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private RadioButton default1RB;
        private RadioButton special1RB;
        private Label dietInstructionsLB;
        private ComboBox cbDomain;
        private Button submit1BT;
        private Label label7;
    }
}