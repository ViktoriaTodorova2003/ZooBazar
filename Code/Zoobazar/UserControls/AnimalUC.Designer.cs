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
			this.animalSearchBT = new System.Windows.Forms.Button();
			this.addAnimalBT = new System.Windows.Forms.Button();
			this.tbSearchBar = new System.Windows.Forms.TextBox();
			this.deleteAnimalBT = new System.Windows.Forms.Button();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.panel2 = new System.Windows.Forms.Panel();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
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
			// tbSearchBar
			// 
			this.tbSearchBar.BackColor = System.Drawing.Color.White;
			this.tbSearchBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbSearchBar.Location = new System.Drawing.Point(81, 50);
			this.tbSearchBar.Name = "tbSearchBar";
			this.tbSearchBar.Size = new System.Drawing.Size(333, 27);
			this.tbSearchBar.TabIndex = 3;
			// 
			// deleteAnimalBT
			// 
			this.deleteAnimalBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
			this.deleteAnimalBT.Location = new System.Drawing.Point(81, 344);
			this.deleteAnimalBT.Name = "deleteAnimalBT";
			this.deleteAnimalBT.Size = new System.Drawing.Size(136, 29);
			this.deleteAnimalBT.TabIndex = 4;
			this.deleteAnimalBT.Text = "Delete animal";
			this.deleteAnimalBT.UseVisualStyleBackColor = false;
			this.deleteAnimalBT.Click += new System.EventHandler(this.deleteAnimalBT_Click);
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = global::ZooBazaar.Properties.Resources.wood;
			this.pictureBox1.Location = new System.Drawing.Point(-6, -3);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(823, 404);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 5;
			this.pictureBox1.TabStop = false;
			// 
			// panel2
			// 
			this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
			this.panel2.Location = new System.Drawing.Point(81, 90);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(440, 237);
			this.panel2.TabIndex = 35;
			// 
			// AnimalUC
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.WhiteSmoke;
			this.Controls.Add(this.deleteAnimalBT);
			this.Controls.Add(this.tbSearchBar);
			this.Controls.Add(this.addAnimalBT);
			this.Controls.Add(this.animalSearchBT);
			this.Controls.Add(this.panel2);
			this.Controls.Add(this.pictureBox1);
			this.Name = "AnimalUC";
			this.Size = new System.Drawing.Size(803, 401);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion
        private Button animalSearchBT;
        private Button addAnimalBT;
        private TextBox tbSearchBar;
        private Button deleteAnimalBT;
        private PictureBox pictureBox1;
        private Panel panel2;
	}
}
