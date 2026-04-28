namespace Point_Of_Sale
{
    partial class SalesReport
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
            label3 = new Label();
            panel1 = new Panel();
            lblTotal = new Label();
            label4 = new Label();
            panel2 = new Panel();
            lblTotalTransactions = new Label();
            label1 = new Label();
            panel3 = new Panel();
            lblAverageSales = new Label();
            label2 = new Label();
            panel4 = new Panel();
            lblTotalItems = new Label();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            dateTimePicker1 = new DateTimePicker();
            label10 = new Label();
            btnFilter = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Trebuchet MS", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Highlight;
            label3.Location = new Point(34, 34);
            label3.Name = "label3";
            label3.Size = new Size(234, 40);
            label3.TabIndex = 12;
            label3.Text = "SALES REPORT";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblTotal);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(34, 102);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(252, 106);
            panel1.TabIndex = 13;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Trebuchet MS", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.Black;
            lblTotal.Location = new Point(16, 46);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(110, 35);
            lblTotal.TabIndex = 13;
            lblTotal.Text = "₱00.00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlDarkDark;
            label4.Location = new Point(16, 19);
            label4.Name = "label4";
            label4.Size = new Size(86, 18);
            label4.TabIndex = 1;
            label4.Text = "TOTAL SALES";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(lblTotalTransactions);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(314, 102);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(252, 106);
            panel2.TabIndex = 14;
            // 
            // lblTotalTransactions
            // 
            lblTotalTransactions.AutoSize = true;
            lblTotalTransactions.Font = new Font("Trebuchet MS", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalTransactions.ForeColor = Color.Black;
            lblTotalTransactions.Location = new Point(17, 46);
            lblTotalTransactions.Name = "lblTotalTransactions";
            lblTotalTransactions.Size = new Size(89, 35);
            lblTotalTransactions.TabIndex = 15;
            lblTotalTransactions.Text = "00.00";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(17, 19);
            label1.Name = "label1";
            label1.Size = new Size(136, 18);
            label1.TabIndex = 2;
            label1.Text = "TOTAL TRANSACTION";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(lblAverageSales);
            panel3.Controls.Add(label2);
            panel3.Location = new Point(587, 102);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(252, 106);
            panel3.TabIndex = 14;
            // 
            // lblAverageSales
            // 
            lblAverageSales.AutoSize = true;
            lblAverageSales.Font = new Font("Trebuchet MS", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAverageSales.ForeColor = Color.Black;
            lblAverageSales.Location = new Point(17, 46);
            lblAverageSales.Name = "lblAverageSales";
            lblAverageSales.Size = new Size(110, 35);
            lblAverageSales.TabIndex = 15;
            lblAverageSales.Text = "₱00.00";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.Location = new Point(17, 19);
            label2.Name = "label2";
            label2.Size = new Size(102, 18);
            label2.TabIndex = 3;
            label2.Text = "AVERAGE SALES";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(lblTotalItems);
            panel4.Controls.Add(label5);
            panel4.Location = new Point(861, 102);
            panel4.Margin = new Padding(3, 4, 3, 4);
            panel4.Name = "panel4";
            panel4.Size = new Size(252, 106);
            panel4.TabIndex = 14;
            // 
            // lblTotalItems
            // 
            lblTotalItems.AutoSize = true;
            lblTotalItems.Font = new Font("Trebuchet MS", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalItems.ForeColor = Color.Black;
            lblTotalItems.Location = new Point(18, 46);
            lblTotalItems.Name = "lblTotalItems";
            lblTotalItems.Size = new Size(63, 35);
            lblTotalItems.TabIndex = 16;
            lblTotalItems.Text = "325";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlDarkDark;
            label5.Location = new Point(18, 19);
            label5.Name = "label5";
            label5.Size = new Size(121, 18);
            label5.TabIndex = 4;
            label5.Text = "TOTAL ITEMS SOLD";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(34, 246);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1079, 319);
            dataGridView1.TabIndex = 15;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Trebuchet MS", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(851, 40);
            dateTimePicker1.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(135, 32);
            dateTimePicker1.TabIndex = 16;
            dateTimePicker1.TabStop = false;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Red;
            label10.Location = new Point(1107, 9);
            label10.Name = "label10";
            label10.Size = new Size(28, 21);
            label10.TabIndex = 21;
            label10.Text = " X ";
            label10.Click += label10_Click;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = SystemColors.Highlight;
            btnFilter.FlatAppearance.BorderColor = SystemColors.ControlDarkDark;
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(992, 39);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(97, 35);
            btnFilter.TabIndex = 22;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // SalesReport
            // 
            AutoScaleDimensions = new SizeF(7F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1147, 611);
            Controls.Add(btnFilter);
            Controls.Add(label10);
            Controls.Add(dateTimePicker1);
            Controls.Add(dataGridView1);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label3);
            Font = new Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "SalesReport";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SalesReport";
            Load += SalesReport_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private DataGridView dataGridView1;
        private Label label4;
        private Label label1;
        private Label label2;
        private Label label5;
        private Label lblTotal;
        private Label lblAverageSales;
        private Label lblTotalItems;
        private DateTimePicker dateTimePicker1;
        private Label label10;
        private Label lblTotalTransactions;
        private Button btnFilter;
    }
}