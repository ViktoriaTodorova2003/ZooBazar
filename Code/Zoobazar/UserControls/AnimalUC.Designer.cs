namespace ZooBazaar.UserControls
{
    partial class AnimalUC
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
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.animalSearchBT = new System.Windows.Forms.Button();
            this.addAnimalBT = new System.Windows.Forms.Button();
            this.animalSearchTB = new System.Windows.Forms.TextBox();
            this.deleteAnimalBT = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 20;
            this.listBox1.Items.AddRange(new object[] {
            "TestAnimal1",
            "TestAnimal2"});
            this.listBox1.Location = new System.Drawing.Point(82, 90);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(429, 224);
            this.listBox1.TabIndex = 0;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            this.listBox1.DoubleClick += new System.EventHandler(this.listBox1_DoubleClick);
            // 
            // animalSearchBT
            // 
            this.animalSearchBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.animalSearchBT.Location = new System.Drawing.Point(417, 48);
            this.animalSearchBT.Name = "animalSearchBT";
            this.animalSearchBT.Size = new System.Drawing.Size(94, 29);
            this.animalSearchBT.TabIndex = 1;
            this.animalSearchBT.Text = "Search";
            this.animalSearchBT.UseVisualStyleBackColor = false;
            this.animalSearchBT.Click += new System.EventHandler(this.animalSearchBT_Click);
            // 
            // addAnimalBT
            // 
            this.addAnimalBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.addAnimalBT.Location = new System.Drawing.Point(546, 90);
            this.addAnimalBT.Name = "addAnimalBT";
            this.addAnimalBT.Size = new System.Drawing.Size(154, 53);
            this.addAnimalBT.TabIndex = 2;
            this.addAnimalBT.Text = "Add a new animal";
            this.addAnimalBT.UseVisualStyleBackColor = false;
            this.addAnimalBT.Click += new System.EventHandler(this.addAnimalBT_Click);
            // 
            // animalSearchTB
            // 
            this.animalSearchTB.BackColor = System.Drawing.Color.WhiteSmoke;
            this.animalSearchTB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.animalSearchTB.Location = new System.Drawing.Point(81, 50);
            this.animalSearchTB.Name = "animalSearchTB";
            this.animalSearchTB.Size = new System.Drawing.Size(333, 27);
            this.animalSearchTB.TabIndex = 3;
            // 
            // deleteAnimalBT
            // 
            this.deleteAnimalBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.deleteAnimalBT.Location = new System.Drawing.Point(82, 330);
            this.deleteAnimalBT.Name = "deleteAnimalBT";
            this.deleteAnimalBT.Size = new System.Drawing.Size(136, 29);
            this.deleteAnimalBT.TabIndex = 4;
            this.deleteAnimalBT.Text = "Delete animal";
            this.deleteAnimalBT.UseVisualStyleBackColor = false;
            this.deleteAnimalBT.Click += new System.EventHandler(this.deleteAnimalBT_Click);
            // 
            // AnimalUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.deleteAnimalBT);
            this.Controls.Add(this.animalSearchTB);
            this.Controls.Add(this.addAnimalBT);
            this.Controls.Add(this.animalSearchBT);
            this.Controls.Add(this.listBox1);
            this.Name = "AnimalUC";
            this.Size = new System.Drawing.Size(803, 401);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ListBox listBox1;
        private Button animalSearchBT;
        private Button addAnimalBT;
        private TextBox animalSearchTB;
        private Button deleteAnimalBT;
    }
}
