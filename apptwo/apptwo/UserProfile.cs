using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace apptwo
{
    public partial class UserProfile : Form
    {
        // ✅ Use AttachDbFilename like your Car form
        private string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;
              AttachDbFilename=C:\Users\ASUS\Documents\CarRerntaldb.mdf;
              Integrated Security=True;
              Connect Timeout=30";

        private int adminId;
        private int userId;

        public UserProfile(int loggedInUserId)
        {
            InitializeComponent();
            userId = loggedInUserId; // store the logged-in user ID
        }



        private void UserProfile_Load(object sender, EventArgs e)
        {
            btnEdit.Click += btnEdit_Click;
            LoadUserData();
        }

        // Load all users with Role='User'
        private void LoadUserData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT ID, Name, Email, Password FROM LoginDB WHERE Role = @Role";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Role", "User");
                        conn.Open();

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvUser.DataSource = dt;

                        // Make sure columns are visible
                        dgvUser.AutoGenerateColumns = true;
                        dgvUser.BackgroundColor = System.Drawing.Color.White;
                        dgvUser.GridColor = System.Drawing.Color.Gray;
                        dgvUser.ForeColor = System.Drawing.Color.Black;
                        dgvUser.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
                        dgvUser.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
                        dgvUser.EnableHeadersVisualStyles = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message);
            }
        }

        private void dgvUser_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvUser_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUser.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvUser.SelectedRows[0];
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtPassword.Text = row.Cells["Password"].Value.ToString();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUser.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to edit.");
                return;
            }

            // Get selected user ID
            int userId = Convert.ToInt32(dgvUser.SelectedRows[0].Cells["ID"].Value);

            // Get new values from textboxes
            string newName = txtName.Text.Trim();
            string newEmail = txtEmail.Text.Trim();
            string newPassword = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newEmail) || string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Please fill all fields before updating.");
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
                            MessageBox.Show("User updated successfully!");
                            LoadUserData(); // Refresh DataGridView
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
                MessageBox.Show("Error updating user: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            // 2️⃣ Validate inputs
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill all fields before adding a user.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string insertQuery = @"
                INSERT INTO LoginDB (Name, Email, Password, Role)
                VALUES (@Name, @Email, @Password, @Role)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@Role", "User"); // Always User

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("User added successfully!");

                // 3️⃣ Refresh DataGridView
                LoadUserData();

                // 4️⃣ Clear textboxes
                txtName.Clear();
                txtEmail.Clear();
                txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding user: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUser.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to delete.");
                return;
            }

            // 2️⃣ Get the ID of the selected user
            int userId = Convert.ToInt32(dgvUser.SelectedRows[0].Cells[0].Value); // ID is first column

            // 3️⃣ Confirm deletion
            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete the user with ID {userId}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.No)
                return;

            // 4️⃣ Delete from database
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string deleteQuery = "DELETE FROM LoginDB WHERE ID = @ID";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", userId);
                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("User deleted successfully!");
                            LoadUserData(); // 5️⃣ Refresh DataGridView
                        }
                        else
                        {
                            MessageBox.Show("Delete failed. User not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting user: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashBoard adminForm = new AdminDashBoard(adminId); // pass the admin ID
            adminForm.Show();
            this.Hide();
        }

    }
}
