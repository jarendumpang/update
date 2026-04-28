namespace testing
{
    partial class Pos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pos));
            panel4 = new Panel();
            btnReceipt = new Button();
            btnCompute = new Button();
            btnRemove = new Button();
            lblTotalPrice = new Label();
            label26 = new Label();
            panel18 = new Panel();
            pictureBox14 = new PictureBox();
            pictureBox13 = new PictureBox();
            button8 = new Button();
            button7 = new Button();
            dataGridView1 = new DataGridView();
            ColName = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colQty = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colMinus = new DataGridViewButtonColumn();
            colAdd = new DataGridViewButtonColumn();
            label27 = new Label();
            panel3 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            panel5 = new Panel();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            label1 = new Label();
            panel1 = new Panel();
            button1 = new Button();
            panel2 = new Panel();
            txtSearch = new TextBox();
            panel4.SuspendLayout();
            panel18.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox14).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox13).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel5.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(btnReceipt);
            panel4.Controls.Add(btnCompute);
            panel4.Controls.Add(btnRemove);
            panel4.Controls.Add(lblTotalPrice);
            panel4.Controls.Add(label26);
            panel4.Controls.Add(panel18);
            panel4.Controls.Add(dataGridView1);
            panel4.Controls.Add(label27);
            panel4.Location = new Point(464, 82);
            panel4.Name = "panel4";
            panel4.Size = new Size(458, 537);
            panel4.TabIndex = 9;
            // 
            // btnReceipt
            // 
            btnReceipt.BackColor = SystemColors.Highlight;
            btnReceipt.FlatStyle = FlatStyle.Flat;
            btnReceipt.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReceipt.ForeColor = Color.White;
            btnReceipt.Location = new Point(14, 492);
            btnReceipt.Name = "btnReceipt";
            btnReceipt.Size = new Size(437, 42);
            btnReceipt.TabIndex = 20;
            btnReceipt.Text = "Receipt";
            btnReceipt.UseVisualStyleBackColor = false;
            btnReceipt.Click += btnReceipt_Click;
            // 
            // btnCompute
            // 
            btnCompute.BackColor = SystemColors.Highlight;
            btnCompute.FlatStyle = FlatStyle.Flat;
            btnCompute.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCompute.ForeColor = Color.White;
            btnCompute.Location = new Point(242, 437);
            btnCompute.Name = "btnCompute";
            btnCompute.Size = new Size(209, 49);
            btnCompute.TabIndex = 19;
            btnCompute.Text = "Compute";
            btnCompute.UseVisualStyleBackColor = false;
            btnCompute.Click += btnCompute_Click_1;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.White;
            btnRemove.FlatAppearance.BorderColor = Color.Red;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemove.ForeColor = Color.Red;
            btnRemove.Location = new Point(14, 437);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(210, 49);
            btnRemove.TabIndex = 2;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Trebuchet MS", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPrice.Location = new Point(336, 390);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(110, 35);
            lblTotalPrice.TabIndex = 18;
            lblTotalPrice.Text = "₱00.00";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Trebuchet MS", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(14, 399);
            label26.Name = "label26";
            label26.Size = new Size(57, 26);
            label26.TabIndex = 17;
            label26.Text = "Total";
            // 
            // panel18
            // 
            panel18.Controls.Add(pictureBox14);
            panel18.Controls.Add(pictureBox13);
            panel18.Controls.Add(button8);
            panel18.Controls.Add(button7);
            panel18.Location = new Point(14, 317);
            panel18.Name = "panel18";
            panel18.Size = new Size(437, 39);
            panel18.TabIndex = 16;
            // 
            // pictureBox14
            // 
            pictureBox14.Image = (Image)resources.GetObject("pictureBox14.Image");
            pictureBox14.Location = new Point(275, 7);
            pictureBox14.Name = "pictureBox14";
            pictureBox14.Size = new Size(25, 24);
            pictureBox14.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox14.TabIndex = 22;
            pictureBox14.TabStop = false;
            // 
            // pictureBox13
            // 
            pictureBox13.Image = (Image)resources.GetObject("pictureBox13.Image");
            pictureBox13.Location = new Point(63, 7);
            pictureBox13.Name = "pictureBox13";
            pictureBox13.Size = new Size(25, 24);
            pictureBox13.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox13.TabIndex = 20;
            pictureBox13.TabStop = false;
            // 
            // button8
            // 
            button8.BackColor = Color.White;
            button8.FlatStyle = FlatStyle.System;
            button8.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ForeColor = SystemColors.ControlDarkDark;
            button8.Location = new Point(226, 1);
            button8.Name = "button8";
            button8.Size = new Size(211, 38);
            button8.TabIndex = 1;
            button8.Text = "Clear cart";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.White;
            button7.FlatStyle = FlatStyle.System;
            button7.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button7.ForeColor = SystemColors.ControlDarkDark;
            button7.Location = new Point(0, 0);
            button7.Name = "button7";
            button7.Size = new Size(230, 38);
            button7.TabIndex = 0;
            button7.Text = "Remove";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ColName, colPrice, colQty, colTotal, colMinus, colAdd });
            dataGridView1.Location = new Point(14, 45);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 25;
            dataGridView1.Size = new Size(437, 278);
            dataGridView1.TabIndex = 15;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // ColName
            // 
            ColName.HeaderText = "ProductName";
            ColName.Name = "ColName";
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Price";
            colPrice.Name = "colPrice";
            colPrice.Width = 75;
            // 
            // colQty
            // 
            colQty.HeaderText = "Quantity";
            colQty.Name = "colQty";
            colQty.Width = 75;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "Total";
            colTotal.Name = "colTotal";
            colTotal.Width = 70;
            // 
            // colMinus
            // 
            colMinus.FlatStyle = FlatStyle.System;
            colMinus.HeaderText = "";
            colMinus.Name = "colMinus";
            colMinus.Text = "-";
            colMinus.UseColumnTextForButtonValue = true;
            colMinus.Width = 50;
            // 
            // colAdd
            // 
            colAdd.FlatStyle = FlatStyle.System;
            colAdd.HeaderText = "";
            colAdd.Name = "colAdd";
            colAdd.Text = "+";
            colAdd.UseColumnTextForButtonValue = true;
            colAdd.Width = 45;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label27.ForeColor = SystemColors.ControlDarkDark;
            label27.Location = new Point(14, 13);
            label27.Name = "label27";
            label27.Size = new Size(44, 20);
            label27.TabIndex = 14;
            label27.Text = "CART";
            // 
            // panel3
            // 
            panel3.BackColor = Color.WhiteSmoke;
            panel3.Controls.Add(flowLayoutPanel1);
            panel3.Controls.Add(panel5);
            panel3.Controls.Add(label1);
            panel3.Location = new Point(3, 82);
            panel3.Name = "panel3";
            panel3.Size = new Size(455, 534);
            panel3.TabIndex = 8;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(pictureBox1);
            flowLayoutPanel1.Location = new Point(12, 86);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(440, 445);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 102);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.ControlLight;
            panel5.Controls.Add(button6);
            panel5.Controls.Add(button5);
            panel5.Controls.Add(button4);
            panel5.Controls.Add(button3);
            panel5.Controls.Add(button2);
            panel5.Location = new Point(12, 45);
            panel5.Name = "panel5";
            panel5.Size = new Size(428, 35);
            panel5.TabIndex = 1;
            // 
            // button6
            // 
            button6.BackColor = Color.White;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.System;
            button6.Font = new Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button6.ForeColor = SystemColors.ControlDarkDark;
            button6.Location = new Point(277, 3);
            button6.Name = "button6";
            button6.Size = new Size(55, 29);
            button6.TabIndex = 4;
            button6.Text = "Others";
            button6.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.White;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.System;
            button5.Font = new Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.ForeColor = SystemColors.ControlDarkDark;
            button5.Location = new Point(212, 3);
            button5.Name = "button5";
            button5.Size = new Size(59, 29);
            button5.TabIndex = 3;
            button5.Text = "Bread";
            button5.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.White;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.System;
            button4.Font = new Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = SystemColors.ControlDarkDark;
            button4.Location = new Point(140, 3);
            button4.Name = "button4";
            button4.Size = new Size(66, 29);
            button4.TabIndex = 2;
            button4.Text = "Snacks";
            button4.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.White;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.System;
            button3.Font = new Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = SystemColors.ControlDarkDark;
            button3.Location = new Point(56, 3);
            button3.Name = "button3";
            button3.Size = new Size(78, 29);
            button3.TabIndex = 1;
            button3.Text = "Beverages";
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.System;
            button2.Font = new Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ControlDarkDark;
            button2.Location = new Point(12, 3);
            button2.Name = "button2";
            button2.Size = new Size(38, 29);
            button2.TabIndex = 0;
            button2.Text = "All";
            button2.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(12, 13);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 0;
            label1.Text = "PRODUCTS";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(3, 2);
            panel1.Margin = new Padding(3, 3, 3, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(919, 76);
            panel1.TabIndex = 7;
            // 
            // button1
            // 
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Center;
            button1.Location = new Point(381, 22);
            button1.Name = "button1";
            button1.Size = new Size(45, 33);
            button1.TabIndex = 1;
            button1.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(txtSearch);
            panel2.Location = new Point(9, 22);
            panel2.Name = "panel2";
            panel2.Size = new Size(366, 33);
            panel2.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.WhiteSmoke;
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 12F);
            txtSearch.ForeColor = SystemColors.ControlDarkDark;
            txtSearch.Location = new Point(3, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search";
            txtSearch.Size = new Size(360, 22);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // Pos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(927, 620);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Pos";
            Text = "Pos";
            Load += Pos_Load;
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel18.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox14).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox13).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel5.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel4;
        private Button btnReceipt;
        private Button btnCompute;
        private Button btnRemove;
        private Label lblTotalPrice;
        private Label label26;
        private Panel panel18;
        private PictureBox pictureBox13;
        private Button button8;
        private Button button7;
        private DataGridView dataGridView1;
        private Label label27;
        private Panel panel3;
        private Panel panel5;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Label label1;
        private Panel panel1;
        private Button button1;
        private Panel panel2;
        private TextBox txtSearch;
        private FlowLayoutPanel flowLayoutPanel1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox14;
        private DataGridViewTextBoxColumn ColName;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewButtonColumn colMinus;
        private DataGridViewButtonColumn colAdd;
    }
}