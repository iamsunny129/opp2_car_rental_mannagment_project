using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace apptwo
{
    public partial class login : Form
    {
        SqlConnection conn = new SqlConnection(
    "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\ASUS\\Documents\\CarRerntaldb.mdf;Integrated Security=True;Connect Timeout=30");

        public login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        string log;
        private void btn_login_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter ID and Password");
                return;
            }

            try
            {
                conn.Open();

                string query = @"SELECT ID, Role 
                         FROM LoginDB 
                         WHERE ID = @ID AND [Password] = @Password";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", txtID.Text);
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string role = reader["Role"].ToString();
                    int loggedInUserId = Convert.ToInt32(reader["ID"]); // declare only once

                    MessageBox.Show("Login Successful");

                    this.Hide(); // Hide login form

                    if (role == "Admin")
                    {
                        AdminDashBoard adminDash = new AdminDashBoard(loggedInUserId);
                        adminDash.Show();
                    }
                    else if (role == "User")
                    {
                        CustomerDashbord customerForm = new CustomerDashbord(loggedInUserId); // pass the same ID
                        customerForm.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid ID or Password");
                }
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




        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            this.Hide();
            Registration registrationForm = new Registration();
            registrationForm.Show();
        }
    }
}
