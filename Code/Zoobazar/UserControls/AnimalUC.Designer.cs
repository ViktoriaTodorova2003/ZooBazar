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
            btnRefresh = new Button();
            deleteAnimalBT = new Button();
            tbSearchBar = new TextBox();
            addAnimalBT = new Button();
            lbAnimals = new ListBox();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            checkBox1 = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(525, 326);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(118, 29);
            btnRefresh.TabIndex = 43;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // deleteAnimalBT
            // 
            deleteAnimalBT.BackColor = Color.FromArgb(255, 192, 192);
            deleteAnimalBT.Location = new Point(185, 326);
            deleteAnimalBT.Name = "deleteAnimalBT";
            deleteAnimalBT.Size = new Size(118, 29);
            deleteAnimalBT.TabIndex = 41;
            deleteAnimalBT.Text = "Delete animal";
            deleteAnimalBT.UseVisualStyleBackColor = false;
            deleteAnimalBT.Click += deleteAnimalBT_Click_1;
            // 
            // tbSearchBar
            // 
            tbSearchBar.BackColor = Color.White;
            tbSearchBar.BorderStyle = BorderStyle.FixedSingle;
            tbSearchBar.Location = new Point(87, 51);
            tbSearchBar.Name = "tbSearchBar";
            tbSearchBar.Size = new Size(476, 27);
            tbSearchBar.TabIndex = 40;
            tbSearchBar.Text = " Search";
            tbSearchBar.TextChanged += tbSearchBar_TextChanged;
            // 
            // addAnimalBT
            // 
            addAnimalBT.BackColor = Color.FromArgb(113, 205, 86);
            addAnimalBT.Location = new Point(318, 326);
            addAnimalBT.Name = "addAnimalBT";
            addAnimalBT.Size = new Size(192, 29);
            addAnimalBT.TabIndex = 39;
            addAnimalBT.Text = "Add a new animal";
            addAnimalBT.UseVisualStyleBackColor = false;
            addAnimalBT.Click += addAnimalBT_Click_1;
            // 
            // lbAnimals
            // 
            lbAnimals.BackColor = Color.White;
            lbAnimals.FormattingEnabled = true;
            lbAnimals.ItemHeight = 20;
            lbAnimals.Location = new Point(87, 91);
            lbAnimals.Name = "lbAnimals";
            lbAnimals.Size = new Size(647, 224);
            lbAnimals.TabIndex = 37;
            lbAnimals.SelectedIndexChanged += lbAnimals_SelectedIndexChanged;
            lbAnimals.DoubleClick += lbAnimals_DoubleClick;
            lbAnimals.MouseDoubleClick += lbAnimals_MouseDoubleClick_1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.wood;
            pictureBox1.Location = new Point(-1, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(823, 401);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 42;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(113, 205, 86);
            panel2.Location = new Point(82, 83);
            panel2.Name = "panel2";
            panel2.Size = new Size(658, 237);
            panel2.TabIndex = 44;
            // 
            // checkBox1
            // 
            checkBox1.Appearance = Appearance.Button;
            checkBox1.BackColor = Color.Gainsboro;
            checkBox1.FlatStyle = FlatStyle.Popup;
            checkBox1.Location = new Point(569, 50);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(165, 27);
            checkBox1.TabIndex = 45;
            checkBox1.Text = "View assigned";
            checkBox1.TextAlign = ContentAlignment.MiddleCenter;
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // AnimalUC
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(checkBox1);
            Controls.Add(btnRefresh);
            Controls.Add(deleteAnimalBT);
            Controls.Add(tbSearchBar);
            Controls.Add(addAnimalBT);
            Controls.Add(lbAnimals);
            Controls.Add(panel2);
            Controls.Add(pictureBox1);
            Name = "AnimalUC";
            Size = new Size(822, 401);
            Load += AnimalUC_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRefresh;
        public Button deleteAnimalBT;
        private TextBox tbSearchBar;
        public Button addAnimalBT;
        private ListBox lbAnimals;
        private PictureBox pictureBox1;
        private Panel panel2;
        private CheckBox checkBox1;
    }
}
