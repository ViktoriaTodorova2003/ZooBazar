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
            this.lbAnimals = new System.Windows.Forms.ListBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(374, 248);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(82, 22);
            this.btnRefresh.TabIndex = 43;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click_1);
            // 
            // deleteAnimalBT
            // 
            this.deleteAnimalBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.deleteAnimalBT.Location = new System.Drawing.Point(76, 248);
            this.deleteAnimalBT.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.deleteAnimalBT.Name = "deleteAnimalBT";
            this.deleteAnimalBT.Size = new System.Drawing.Size(119, 22);
            this.deleteAnimalBT.TabIndex = 41;
            this.deleteAnimalBT.Text = "Delete animal";
            this.deleteAnimalBT.UseVisualStyleBackColor = false;
            this.deleteAnimalBT.Click += new System.EventHandler(this.deleteAnimalBT_Click_1);
            // 
            // tbSearchBar
            // 
            this.tbSearchBar.BackColor = System.Drawing.Color.White;
            this.tbSearchBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbSearchBar.Location = new System.Drawing.Point(162, 35);
            this.tbSearchBar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbSearchBar.Name = "tbSearchBar";
            this.tbSearchBar.Size = new System.Drawing.Size(295, 23);
            this.tbSearchBar.TabIndex = 40;
            this.tbSearchBar.TextChanged += new System.EventHandler(this.tbSearchBar_TextChanged);
            // 
            // addAnimalBT
            // 
            this.addAnimalBT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.addAnimalBT.Location = new System.Drawing.Point(482, 68);
            this.addAnimalBT.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.addAnimalBT.Name = "addAnimalBT";
            this.addAnimalBT.Size = new System.Drawing.Size(135, 40);
            this.addAnimalBT.TabIndex = 39;
            this.addAnimalBT.Text = "Add a new animal";
            this.addAnimalBT.UseVisualStyleBackColor = false;
            this.addAnimalBT.Click += new System.EventHandler(this.addAnimalBT_Click_1);
            // 
            // lbAnimals
            // 
            this.lbAnimals.BackColor = System.Drawing.Color.White;
            this.lbAnimals.FormattingEnabled = true;
            this.lbAnimals.ItemHeight = 15;
            this.lbAnimals.Location = new System.Drawing.Point(76, 68);
            this.lbAnimals.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lbAnimals.Name = "lbAnimals";
            this.lbAnimals.Size = new System.Drawing.Size(376, 169);
            this.lbAnimals.TabIndex = 37;
            this.lbAnimals.SelectedIndexChanged += new System.EventHandler(this.lbAnimals_SelectedIndexChanged);
            this.lbAnimals.DoubleClick += new System.EventHandler(this.lbAnimals_DoubleClick);
            this.lbAnimals.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbAnimals_MouseDoubleClick_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ZooBazaar.Properties.Resources.wood;
            this.pictureBox1.Location = new System.Drawing.Point(-1, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(720, 301);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 42;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(205)))), ((int)(((byte)(86)))));
            this.panel2.Location = new System.Drawing.Point(72, 62);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(385, 178);
            this.panel2.TabIndex = 44;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(86, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 25);
            this.label1.TabIndex = 45;
            this.label1.Text = "Filter:";
            // 
            // AnimalUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.deleteAnimalBT);
            this.Controls.Add(this.tbSearchBar);
            this.Controls.Add(this.addAnimalBT);
            this.Controls.Add(this.lbAnimals);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "AnimalUC";
            this.Size = new System.Drawing.Size(719, 301);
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
        private ListBox lbAnimals;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label label1;
    }
}
