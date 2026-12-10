using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace apptwo
{
    public partial class Car : Form
    {
        // Connection string
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ASUS\Documents\CarRerntaldb.mdf;Integrated Security=True;Connect Timeout=30";

        private int adminId; // store logged-in admin ID in Car form

        public Car(int loggedInAdminId)
        {
            InitializeComponent();
            adminId = loggedInAdminId;
        }


        private void Car_Load(object sender, EventArgs e)
        {
            LoadCarIDs();     // For CarID combo
            LoadUserIDs();    // For UserID combo
            cmbUserID.Visible = false;
            LoadCarData();
            cmbCarID.Visible = false;
            label4.Visible = false;
            lblRentTime.Visible = false;
            txtRentTime.Visible = false;
        }


        private void LoadUserIDs()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT ID FROM LoginDB WHERE role = @Role";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Role", "User");
                        conn.Open();

                        SqlDataReader reader = cmd.ExecuteReader();

                        cmbUserID.Items.Clear(); // Clear previous items

                        while (reader.Read())
                        {
                            cmbUserID.Items.Add(reader["ID"].ToString());
                        }

                        reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading User IDs: " + ex.Message);
            }
        }


        private void btnCalculateRent_Click(object sender, EventArgs e)
        {
            if (cmbCarID.SelectedItem == null)
            {
                MessageBox.Show("Please select a CarID.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRentTime.Text))
            {
                MessageBox.Show("Please enter the rent time.");
                return;
            }

            try
            {
                int carId = Convert.ToInt32(cmbCarID.SelectedItem);
                decimal rentTime = Convert.ToDecimal(txtRentTime.Text);
                decimal pricePerDay = 0;

                // Step 1: Get PricePerDay for selected CarID
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT PricePerDay FROM CarRentInforDB WHERE CarID = @CarID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CarID", carId);
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            pricePerDay = Convert.ToDecimal(result);
                        }
                        else
                        {
                            MessageBox.Show("Car not found.");
                            return;
                        }
                    }
                }

                // Step 2: Calculate TotalRentTime
                decimal totalRent = pricePerDay * rentTime;

                // Step 3: Update Time and TotalRentTime in DB
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string updateQuery = "UPDATE CarRentInforDB SET Time = @RentTime, TotalRentTime = @TotalRent WHERE CarID = @CarID";
                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@RentTime", rentTime);
                        cmd.Parameters.AddWithValue("@TotalRent", totalRent);
                        cmd.Parameters.AddWithValue("@CarID", carId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"CarID {carId} updated!\nTime: {rentTime}\nTotal Rent: {totalRent}");
                LoadCarData(); // Refresh DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }





        private void txtRentTime_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtRentTime.Text) && cmbCarID.SelectedItem != null)
            {
                CalculateAndSaveTotalRent();
            }
        }



        // Add new car
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCarName.Text) ||
                string.IsNullOrWhiteSpace(txtCarModel.Text) ||
                string.IsNullOrWhiteSpace(txtRate.Text))
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO CarRentInforDB (CarName, CarModel, PricePerDay) VALUES (@CarName, @CarModel, @PricePerDay)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CarName", txtCarName.Text);
                        cmd.Parameters.AddWithValue("@CarModel", txtCarModel.Text);
                        cmd.Parameters.AddWithValue("@PricePerDay", Convert.ToDecimal(txtRate.Text));

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Car added successfully!");
                ClearFields();
                LoadCarData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Delete selected car
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCarRentInfo.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.");
                return;
            }

            // Get the CarID of the selected row
            int selectedId = Convert.ToInt32(dgvCarRentInfo.SelectedRows[0].Cells["CarID"].Value);

            // Ask for confirmation
            DialogResult result = MessageBox.Show("Are you sure you want to delete this car?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (result == DialogResult.No) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM CarRentInforDB WHERE CarID = @CarID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CarID", selectedId);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Car deleted successfully!");
                LoadCarData(); // Refresh the DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        // Clear text fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtCarName.Clear();
            txtCarModel.Clear();
            txtRate.Clear();
        }

        // Load data into DataGridView
        private void LoadCarData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM CarRentInforDB";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvCarRentInfo.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void LoadCarIDs()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT CarID FROM CarRentInforDB";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        cmbCarID.Items.Clear(); // Clear previous items

                        while (reader.Read())
                        {
                            cmbCarID.Items.Add(reader["CarID"].ToString());
                        }

                        reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading CarIDs: " + ex.Message);
            }
        }


        private void btnRent_Click(object sender, EventArgs e)
        {
            cmbCarID.Visible = true;
            lblRentTime.Visible = true;
            txtRentTime.Visible = true;
            cmbUserID.Visible = true;
            label4.Visible = true;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            CalculateAndSaveTotalRent();
        }

        private void CalculateAndSaveTotalRent()
        {
            if (cmbCarID.SelectedItem == null)
            {
                MessageBox.Show("Please select a CarID.");
                return;
            }

            if (cmbUserID.SelectedItem == null)
            {
                MessageBox.Show("Please select a UserID.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRentTime.Text))
            {
                MessageBox.Show("Please enter the rent time.");
                return;
            }

            try
            {
                int carId = Convert.ToInt32(cmbCarID.SelectedItem);
                int userId = Convert.ToInt32(cmbUserID.SelectedItem);
                decimal rentTime = Convert.ToDecimal(txtRentTime.Text);
                decimal pricePerDay = 0;

                // Step 1: Get PricePerDay for selected CarID
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT PricePerDay FROM CarRentInforDB WHERE CarID = @CarID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CarID", carId);
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            pricePerDay = Convert.ToDecimal(result);
                        }
                        else
                        {
                            MessageBox.Show("Car not found.");
                            return;
                        }
                    }
                }

                // Step 2: Calculate TotalRent
                decimal totalRent = pricePerDay * rentTime;

                // Step 3: Update Time, TotalRent, and UserID in DB
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string updateQuery = @"
                UPDATE CarRentInforDB 
                SET Time = @RentTime, TotalRent = @TotalRent, UserID = @UserID
                WHERE CarID = @CarID";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@RentTime", rentTime);
                        cmd.Parameters.AddWithValue("@TotalRent", totalRent);
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.Parameters.AddWithValue("@CarID", carId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"CarID {carId} updated!\nUserID: {userId}\nTime: {rentTime}\nTotal Rent: {totalRent}");
                LoadCarData(); // Refresh DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            AdminDashBoard adminDash = new AdminDashBoard(adminId);
            adminDash.Show();
            this.Hide();
        }

    }

}
