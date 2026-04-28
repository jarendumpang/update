using MySql.Data.MySqlClient;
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
    public partial class receipt : Form
    {

        private DataTable receiptData;

        public receipt(DataTable dt)
        {
            InitializeComponent();
            receiptData = dt;
        }

        private decimal GetTotalAmount()
        {
            decimal total = 0;

            foreach (DataRow row in receiptData.Rows)
            {
                decimal price = Convert.ToDecimal(row["Price"]);
                int qty = Convert.ToInt32(row["Qty"]);

                total += price * qty;
            }

            return total;
        }



        private void receipt_Load(object sender, EventArgs e)
        {

            lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            int yOffset = 3;
            int finaltotal = 0;

            foreach (DataRow row in receiptData.Rows)
            {

                Label lblItem = new Label();
                lblItem.Text = row["ItemName"].ToString();
                lblItem.Location = new Point(0, yOffset);
                lblItem.AutoSize = true;

                Label lblQty = new Label();
                lblQty.Text = row["Qty"].ToString();
                lblQty.Location = new Point(110, yOffset);
                lblQty.AutoSize = true;

                Label lblPrice = new Label();
                lblPrice.Text = $"₱{row["Price"]}";
                lblPrice.Location = new Point(170, yOffset);
                lblPrice.AutoSize = true;

                Label lblTotal = new Label();
                lblTotal.Text = $"₱{row["Total"]}";
                lblTotal.Location = new Point(225, yOffset);
                lblTotal.AutoSize = true;

                panel1.Controls.Add(lblItem);
                panel1.Controls.Add(lblQty);
                panel1.Controls.Add(lblPrice);
                panel1.Controls.Add(lblTotal);

                yOffset += 15;

                decimal price = Convert.ToDecimal(row["Price"]);
                decimal qty = Convert.ToDecimal(row["Qty"]);

                decimal rowTotal = price * qty;

                row["Total"] = rowTotal;

                finaltotal += (int)rowTotal;
            }

            lblTotal.Text = $"₱{finaltotal}";

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user=root;password=;database=pos_db;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    foreach (DataRow row in receiptData.Rows)
                    {
                        string name = row["ItemName"].ToString();
                        int qty = Convert.ToInt32(row["Qty"]);

                        string query = @"UPDATE images 
                                 SET stock = stock - @qty 
                                 WHERE name = @name AND stock >= @qty";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@qty", qty);
                            cmd.Parameters.AddWithValue("@name", name);

                            int affectedRows = cmd.ExecuteNonQuery();

                            if (affectedRows == 0)
                            {
                                throw new Exception("Not enough stock for " + name);
                            }
                        }
                    }


                    SaveTransaction(conn, transaction);

                    transaction.Commit();
                    MessageBox.Show("Purchase successful!");

                    receiptData.Rows.Clear();
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show(ex.Message);
                }
            }
            
        }

        private void SaveTransaction(MySqlConnection conn, MySqlTransaction transaction)
        {
            string insertTrans = @"
                INSERT INTO transactions (total,Cashier, created_at)
                VALUES (@total,@Cashier, @date);
                SELECT LAST_INSERT_ID();";

            MySqlCommand cmd = new MySqlCommand(insertTrans, conn, transaction);
            cmd.Parameters.AddWithValue("@total", GetTotalAmount());
            cmd.Parameters.AddWithValue("@Cashier", "Shawn G.");
            cmd.Parameters.AddWithValue("@date", DateTime.Now);

            int transactionId = Convert.ToInt32(cmd.ExecuteScalar());

            foreach (DataRow row in receiptData.Rows)
            {
                string insertItem = @"
                    INSERT INTO transaction_items
                    (transaction_id, product_name, price, quantity, subtotal)
                    VALUES (@tid, @name, @price, @qty, @subtotal)";

                MySqlCommand itemCmd = new MySqlCommand(insertItem, conn, transaction);

                decimal price = Convert.ToDecimal(row["Price"]);
                int qty = Convert.ToInt32(row["Qty"]);

                itemCmd.Parameters.AddWithValue("@tid", transactionId);
                itemCmd.Parameters.AddWithValue("@name", row["ItemName"]);
                itemCmd.Parameters.AddWithValue("@price", price);
                itemCmd.Parameters.AddWithValue("@qty", qty);
                itemCmd.Parameters.AddWithValue("@subtotal", price * qty);

                itemCmd.ExecuteNonQuery();
            }
        }
    }
}
