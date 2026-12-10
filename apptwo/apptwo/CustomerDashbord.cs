using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace apptwo
{
    public partial class CustomerDashbord : Form
    {
        private int customerId;

        public CustomerDashbord(int loggedInUserId)
        {
            InitializeComponent();
            customerId = loggedInUserId;
        }

        private void CustomerDashbord_Load(object sender, EventArgs e)
        {
            dgvCarDetails.Visible = false;
            txtRentTime.Visible = false;
            label1.Visible = false;
            btnConfirm.Visible = false;
        }

        private void txtRentTime_TextChanged(object sender, EventArgs e)
        {
            // You can leave empty or put logic here
        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Open customer profile instead of admin profile
            customerprofile customerProfileForm = new customerprofile(customerId); // Pass customerId
            customerProfileForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dgvCarDetails.Visible = true;
            label1.Visible = true;
            txtRentTime.Visible = true;
            btnConfirm.Visible = true;

            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
                                        AttachDbFilename=C:\Users\ASUS\Documents\CarRerntaldb.mdf;
                                        Integrated Security=True;
                                        Connect Timeout=30";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT CarName, CarModel, PricePerDay FROM CarRentInforDB";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvCarDetails.DataSource = dt;

                        dgvCarDetails.AutoGenerateColumns = true;
                        dgvCarDetails.BackgroundColor = Color.White;
                        dgvCarDetails.GridColor = Color.Gray;
                        dgvCarDetails.ForeColor = Color.Black;
                        dgvCarDetails.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
                        dgvCarDetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                        dgvCarDetails.EnableHeadersVisualStyles = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading car details: " + ex.Message);
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (dgvCarDetails.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a car from the list.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRentTime.Text))
            {
                MessageBox.Show("Please enter the number of days to rent.");
                return;
            }

            try
            {
                DataGridViewRow selectedRow = dgvCarDetails.SelectedRows[0];

                string carName = selectedRow.Cells["CarName"].Value.ToString();
                string carModel = selectedRow.Cells["CarModel"].Value.ToString();
                decimal pricePerDay = Convert.ToDecimal(selectedRow.Cells["PricePerDay"].Value);
                decimal rentTime = Convert.ToDecimal(txtRentTime.Text);
                decimal totalRent = pricePerDay * rentTime;

                DialogResult result = MessageBox.Show(
                    $"Car: {carName} ({carModel})\nDays: {rentTime}\nTotal Rent: {totalRent:C}\n\nClick OK to proceed with Payment or Cancel to abort.",
                    "Payment",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Information
                );

                if (result == DialogResult.OK)
                {
                    Payment paymentForm = new Payment(customerId); // Make sure Payment has a constructor with int parameter
                    paymentForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Payment cancelled.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtRentTime_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            new login().Show();
            this.Hide();
        }
    }
}
