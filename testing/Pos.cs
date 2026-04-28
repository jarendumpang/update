using MySql.Data.MySqlClient;
using System.IO;
using System.Drawing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace testing
{
    public partial class Pos : Form
    {
       
        public Pos()
        {
            InitializeComponent();
        }


        private void Pos_Load(object sender, EventArgs e)
        {

            LoadProducts();

        }

        private void btnCompute_Click_1(object sender, EventArgs e)
        {
            decimal totalprice = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    decimal price = Convert.ToDecimal(row.Cells["colPrice"].Value);
                    decimal qty = Convert.ToDecimal(row.Cells["colQty"].Value);

                    decimal rowTotal = price * qty;

                    row.Cells["colTotal"].Value = rowTotal;

                    totalprice += rowTotal;
                }
            }
            lblTotalPrice.Text = $"₱{totalprice}";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (this.dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(this.dataGridView1.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Please Select Product to Delete");
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            lblTotalPrice.Text = "₱00.00";
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("ItemName");
            dt.Columns.Add("Price");
            dt.Columns.Add("Qty");
            dt.Columns.Add("Total");

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                dt.Rows.Add(
                    row.Cells["ColName"].Value,
                    row.Cells["colPrice"].Value,
                    row.Cells["colQty"].Value,
                    row.Cells["colTotal"].Value
                );
            }

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No data available for receipt.");
                return;
            }

            receipt receiptForm = new receipt(dt);
            receiptForm.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["colMinus"].Index && e.RowIndex >= 0)
            {
                int qty = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["colQty"].Value);

                if (qty > 1)
                {
                    dataGridView1.Rows[e.RowIndex].Cells["colQty"].Value = qty - 1;
                }
                else
                {
                    dataGridView1.Rows.RemoveAt(e.RowIndex);
                }
            }

            if (e.ColumnIndex == dataGridView1.Columns["colAdd"].Index && e.RowIndex >= 0)
            {
                int qty = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["colQty"].Value);

                if (qty > 0)
                {
                    dataGridView1.Rows[e.RowIndex].Cells["colQty"].Value = qty + 1;
                }
                else
                {
                    dataGridView1.Rows.RemoveAt(e.RowIndex);
                }
            }
        }

        private void LoadProducts()
        {
            string connStr = "server=localhost;user=root;password=;database=pos_db;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT id, name, price, image FROM images";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    flowLayoutPanel1.Controls.Clear();

                    while (reader.Read())
                    {
                        int id = reader.GetInt32("id");
                        string name = reader.GetString("name");
                        decimal price = reader.GetDecimal("price");
                        byte[] imgBytes = (byte[])reader["image"];

                        MemoryStream ms = new MemoryStream(imgBytes);
                        Image img = Image.FromStream(ms);

                        PictureBox pb = new PictureBox();
                        pb.Width = 110;
                        pb.Height = 60;
                        pb.SizeMode = PictureBoxSizeMode.Zoom;
                        pb.Image = img;

                        Label lblName = new Label();
                        lblName.Text = name;
                        lblName.TextAlign = ContentAlignment.MiddleCenter;
                        lblName.Dock = DockStyle.Top;

                        Label lblPrice = new Label();
                        lblPrice.Text = "₱" + price.ToString("0.00");
                        lblPrice.TextAlign = ContentAlignment.MiddleCenter;
                        lblPrice.Dock = DockStyle.Top;

                        Button btnAdd = new Button();
                        btnAdd.Text = "Add";
                        btnAdd.Dock = DockStyle.Bottom;
                        btnAdd.Height = 30;
                        btnAdd.BackColor = Color.Aquamarine;

                        btnAdd.Tag = new { Id = id, Name = name, Price = price };

                        btnAdd.Click += (s, e) =>
                        {
                            var data = (dynamic)((Button)s).Tag;
                            AddToCart(data.Id, data.Name, data.Price);
                        };

                        Panel container = new Panel();
                        container.Width = 102;
                        container.Height = 140;
                        container.BorderStyle = BorderStyle.FixedSingle;

                        pb.Dock = DockStyle.Top;

                        container.Controls.Add(btnAdd);
                        container.Controls.Add(lblPrice);
                        container.Controls.Add(lblName);
                        container.Controls.Add(pb);

                        flowLayoutPanel1.Controls.Add(container);
                    }
                }
            }
        }
        private void AddToCart(int id, string name, decimal price)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["ColName"].Value?.ToString() == name)
                {
                    int qty = Convert.ToInt32(row.Cells["colQty"].Value);
                    qty++;

                    row.Cells["colQty"].Value = qty;
                    row.Cells["colTotal"].Value = qty * price;
                    return;
                }
            }

            dataGridView1.Rows.Add(name, price, 1, price);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
        }

        
    }
}
