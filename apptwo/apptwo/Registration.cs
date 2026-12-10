using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace apptwo
{
    public partial class Registration : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\ASUS\\Documents\\CarRerntaldb.mdf;Integrated Security=True;Connect Timeout=30");

        public Registration()
        {
            InitializeComponent();
        }

        private void back_Click(object sender, EventArgs e)
        {
            new login().Show();
            this.Hide();
        }

        private void register_Click(object sender, EventArgs e)
        {
            if (textBox_name.Text == "" ||
                textBox_email.Text == "" ||
                textBox_pass.Text == "" ||
                textBox_con_pass.Text == "" ||
                comboBox_role.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            if (textBox_pass.Text != textBox_con_pass.Text)
            {
                MessageBox.Show("Passwords do not match");
                return;
            }

            try
            {
                conn.Open();

                // Use OUTPUT INSERTED.ID or SCOPE_IDENTITY() to get the auto-generated ID
                string query = "INSERT INTO LoginDB ([Name], [Password], [Role], [Email]) " +
                               "OUTPUT INSERTED.ID " +
                               "VALUES (@Name, @Password, @Role, @Email)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", textBox_name.Text);
                cmd.Parameters.AddWithValue("@Password", textBox_pass.Text);
                cmd.Parameters.AddWithValue("@Role", comboBox_role.Text);
                cmd.Parameters.AddWithValue("@Email", textBox_email.Text);

                // ExecuteScalar returns the first column of the first row (the new ID)
                int newId = (int)cmd.ExecuteScalar();

                MessageBox.Show($"Registration Successful! Your ID is: {newId}");

                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }



        private void Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            textBox_name.Clear();
            textBox_email.Clear();
            textBox_pass.Clear();
            textBox_con_pass.Clear();
            comboBox_role.SelectedIndex = -1;
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void name_Click(object sender, EventArgs e) { }
        private void passwpd_Click(object sender, EventArgs e) { }
        private void com_pass_Click(object sender, EventArgs e) { }
        private void textBox_name_TextChanged(object sender, EventArgs e) { }
        private void textBox_email_TextChanged(object sender, EventArgs e) { }
        private void textBox_pass_TextChanged(object sender, EventArgs e) { }
        private void textBox_con_pass_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void comboBox_role_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void Registration_Load(object sender, EventArgs e)
        {

        }
    }
}