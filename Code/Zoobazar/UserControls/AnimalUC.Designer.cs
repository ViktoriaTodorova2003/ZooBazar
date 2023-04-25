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
            label1 = new Label();
            assignedToCB = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(427, 331);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 43;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // deleteAnimalBT
            // 
            deleteAnimalBT.BackColor = Color.FromArgb(255, 192, 192);
            deleteAnimalBT.Location = new Point(87, 331);
            deleteAnimalBT.Name = "deleteAnimalBT";
            deleteAnimalBT.Size = new Size(136, 29);
            deleteAnimalBT.TabIndex = 41;
            deleteAnimalBT.Text = "Delete animal";
            deleteAnimalBT.UseVisualStyleBackColor = false;
            deleteAnimalBT.Click += deleteAnimalBT_Click_1;
            // 
            // tbSearchBar
            // 
            tbSearchBar.BackColor = Color.White;
            tbSearchBar.BorderStyle = BorderStyle.FixedSingle;
            tbSearchBar.Location = new Point(82, 47);
            tbSearchBar.Name = "tbSearchBar";
            tbSearchBar.Size = new Size(440, 27);
            tbSearchBar.TabIndex = 40;
            tbSearchBar.Text = " Search";
            tbSearchBar.TextChanged += tbSearchBar_TextChanged;
            // 
            // addAnimalBT
            // 
            addAnimalBT.BackColor = Color.FromArgb(113, 205, 86);
            addAnimalBT.Location = new Point(653, 91);
            addAnimalBT.Name = "addAnimalBT";
            addAnimalBT.Size = new Size(154, 53);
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
            lbAnimals.Size = new Size(429, 224);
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
            panel2.Size = new Size(440, 237);
            panel2.TabIndex = 44;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(541, 91);
            label1.Name = "label1";
            label1.Size = new Size(90, 20);
            label1.TabIndex = 45;
            label1.Text = "Assigned to:";
            // 
            // assignedToCB
            // 
            assignedToCB.FormattingEnabled = true;
            assignedToCB.Location = new Point(528, 114);
            assignedToCB.Name = "assignedToCB";
            assignedToCB.Size = new Size(119, 28);
            assignedToCB.TabIndex = 46;
            assignedToCB.SelectedIndexChanged += assignedToCB_SelectedIndexChanged;
            // 
            // AnimalUC
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(assignedToCB);
            Controls.Add(label1);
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
        private Label label1;
        private ComboBox assignedToCB;
    }
}
