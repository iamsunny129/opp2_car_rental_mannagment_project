using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace apptwo
{
    public partial class customerprofile : Form
    {
        private int userId; // logged-in user ID
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ASUS\Documents\CarRerntaldb.mdf;Integrated Security=True;Connect Timeout=30";

        public customerprofile(int loggedInUserId)
        {
            InitializeComponent();
            userId = loggedInUserId;
            this.btnedit.Click += new EventHandler(this.btnEdit_Click);
        }

        private void customerprofile_Load(object sender, EventArgs e)
        {
            LoadUserData();
        }

        // Load Name, Email, Password from LoginDB
        private void LoadUserData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT Name, Email, Password FROM LoginDB WHERE ID = @ID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", userId);
                        conn.Open();

                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            txtname.Text = reader["Name"].ToString();
                            txtemail.Text = reader["Email"].ToString();
                            txtpassword.Text = reader["Password"].ToString();
                        }
                        reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile: " + ex.Message);
            }
        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {
            // You can leave this empty if no action is needed
        }

        private void txtemail_TextChanged(object sender, EventArgs e)
        {
            // You can leave this empty if no action is needed
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            string newName = txtname.Text.Trim();
            string newEmail = txtemail.Text.Trim();
            string newPassword = txtpassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newEmail) || string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Please fill all fields before saving.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string updateQuery = @"
                        UPDATE LoginDB
                        SET Name = @Name, Email = @Email, Password = @Password
                        WHERE ID = @ID";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", newName);
                        cmd.Parameters.AddWithValue("@Email", newEmail);
                        cmd.Parameters.AddWithValue("@Password", newPassword);
                        cmd.Parameters.AddWithValue("@ID", userId);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Profile updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Update failed.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating profile: " + ex.Message);
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            // Pass the same userId that you have
            CustomerDashbord dashboardForm = new CustomerDashbord(userId);
            dashboardForm.Show();
            this.Hide(); // Hide the current customerprofile form
        }

    }
}
