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
            this.btnRefresh = new System.Windows.Forms.Button();
            this.deleteAnimalBT = new System.Windows.Forms.Button();
            this.tbSearchBar = new System.Windows.Forms.TextBox();
            this.addAnimalBT = new System.Windows.Forms.Button();
            this.animalSearchBT = new System.Windows.Forms.Button();
            this.lbAnimals = new System.Windows.Forms.ListBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(428, 330);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(94, 29);
            this.btnRefresh.TabIndex = 43;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click_1);
            // 
            // deleteAnimalBT
            // 
            this.deleteAnimalBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.deleteAnimalBT.Location = new System.Drawing.Point(87, 330);
            this.deleteAnimalBT.Name = "deleteAnimalBT";
            this.deleteAnimalBT.Size = new System.Drawing.Size(136, 29);
            this.deleteAnimalBT.TabIndex = 41;
            this.deleteAnimalBT.Text = "Delete animal";
            this.deleteAnimalBT.UseVisualStyleBackColor = false;
            this.deleteAnimalBT.Click += new System.EventHandler(this.deleteAnimalBT_Click_1);
            // 
            // tbSearchBar
            // 
            this.tbSearchBar.BackColor = System.Drawing.Color.White;
            this.tbSearchBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbSearchBar.Location = new System.Drawing.Point(82, 50);
            this.tbSearchBar.Name = "tbSearchBar";
            this.tbSearchBar.Size = new System.Drawing.Size(337, 27);
            this.tbSearchBar.TabIndex = 40;
            // 
            // addAnimalBT
            // 
            this.addAnimalBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.addAnimalBT.Location = new System.Drawing.Point(551, 90);
            this.addAnimalBT.Name = "addAnimalBT";
            this.addAnimalBT.Size = new System.Drawing.Size(154, 53);
            this.addAnimalBT.TabIndex = 39;
            this.addAnimalBT.Text = "Add a new animal";
            this.addAnimalBT.UseVisualStyleBackColor = false;
            this.addAnimalBT.Click += new System.EventHandler(this.addAnimalBT_Click_1);
            // 
            // animalSearchBT
            // 
            this.animalSearchBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.animalSearchBT.Location = new System.Drawing.Point(422, 48);
            this.animalSearchBT.Name = "animalSearchBT";
            this.animalSearchBT.Size = new System.Drawing.Size(94, 29);
            this.animalSearchBT.TabIndex = 38;
            this.animalSearchBT.Text = "Search";
            this.animalSearchBT.UseVisualStyleBackColor = false;
            this.animalSearchBT.Click += new System.EventHandler(this.animalSearchBT_Click_1);
            // 
            // lbAnimals
            // 
            this.lbAnimals.BackColor = System.Drawing.Color.White;
            this.lbAnimals.FormattingEnabled = true;
            this.lbAnimals.ItemHeight = 20;
            this.lbAnimals.Location = new System.Drawing.Point(87, 90);
            this.lbAnimals.Name = "lbAnimals";
            this.lbAnimals.Size = new System.Drawing.Size(429, 224);
            this.lbAnimals.TabIndex = 37;
            this.lbAnimals.SelectedIndexChanged += new System.EventHandler(this.lbAnimals_SelectedIndexChanged);
            this.lbAnimals.DoubleClick += new System.EventHandler(this.lbAnimals_DoubleClick);
            this.lbAnimals.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbAnimals_MouseDoubleClick_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ZooBazaar.Properties.Resources.wood;
            this.pictureBox1.Location = new System.Drawing.Point(-1, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(823, 401);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 42;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.panel2.Location = new System.Drawing.Point(82, 83);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(440, 237);
            this.panel2.TabIndex = 44;
            // 
            // AnimalUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.deleteAnimalBT);
            this.Controls.Add(this.tbSearchBar);
            this.Controls.Add(this.addAnimalBT);
            this.Controls.Add(this.animalSearchBT);
            this.Controls.Add(this.lbAnimals);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pictureBox1);
            this.Name = "AnimalUC";
            this.Size = new System.Drawing.Size(822, 401);
            this.Load += new System.EventHandler(this.AnimalUC_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button btnRefresh;
        public Button deleteAnimalBT;
        private TextBox tbSearchBar;
        public Button addAnimalBT;
        private Button animalSearchBT;
        private ListBox lbAnimals;
        private PictureBox pictureBox1;
        private Panel panel2;
    }
}
