using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using testing;

namespace Point_Of_Sale
{
    public partial class SalesReport : Form
    {
        public SalesReport()
        {
            InitializeComponent();
        }

        private void label10_Click(object sender, EventArgs e)
        {

            this.Hide();
        }

        private void SalesReport_Load(object sender, EventArgs e)
        {
            LoadData();
            AverageSales();
            TotalItemsSold();

            btnFilter_Click(null, null);
        }

        private void LoadData()
        {
            // para madisplay yung data sa datagridview
            DBConnect db = new DBConnect();
            try
            {
                db.Open();

                string sql = "SELECT * FROM transactions";
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(sql, db.Connection))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            //resize ng width & height sa gdv pati fontsize
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 12F, FontStyle.Regular);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12F, FontStyle.Bold);

        }

        private void AverageSales()
        {

            //total sale
            //total transaction
            //average sale

            decimal total = 0;

            int totalRows = 0;

            DBConnect db = new DBConnect();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow && row.Cells["total"].Value != null)
                {
                    total += Convert.ToDecimal(row.Cells["total"].Value);
                }
            }
            lblTotal.Text = $"₱{total.ToString()}";

            try
            {
                db.Open();
                string query = "SELECT COUNT(*) FROM transactions";

                using (MySqlCommand cmd = new MySqlCommand(query, db.Connection))
                {
                    totalRows = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            lblTotalTransactions.Text = totalRows.ToString();

            if (totalRows > 0)
            {
                decimal average = total / totalRows;
                lblAverageSales.Text = $"₱{average.ToString("00.00")}";
            }
            else
            {
                lblAverageSales.Text = "₱00.00";
            }
        }

        public void TotalItemsSold()
        {

            //total item sold
            int totalitem = 0;

            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = "SELECT SUM(quantity) FROM transaction_items";

                using (MySqlCommand cmd = new MySqlCommand(query, db.Connection))
                {
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        totalitem = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }

            lblTotalItems.Text = totalitem.ToString();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {

            // searchable yung data by datepicker
            DBConnect db = new DBConnect();
            DataTable dt = new DataTable();

            try
            {
                db.Open();

                string query = "SELECT * FROM transactions WHERE DATE(created_at) = @date";

                using (MySqlCommand cmd = new MySqlCommand(query, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
    }


}
