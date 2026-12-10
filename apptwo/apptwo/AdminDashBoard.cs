using System;
using System.Windows.Forms;

namespace apptwo
{
    public partial class AdminDashBoard : Form
    {
        private int adminId;

        public AdminDashBoard(int loggedInAdminId)
        {
            InitializeComponent();
            adminId = loggedInAdminId;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            UserProfile userForm = new UserProfile(adminId); // pass admin ID
            userForm.Show();
            this.Hide();
        }



        private void AdminDashBoard_Load(object sender, EventArgs e)
        {
            // Optional: show welcome message
            //lblWelcome.Text = "Welcome, Admin ID: " + adminId;
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            Car carForm = new Car(adminId); // pass the admin ID
            carForm.Show();
            this.Hide();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            // Admin Profile button
            adminprofile adminForm = new adminprofile(adminId);
            adminForm.ShowDialog(); // open profile as dialog
        }

        private void button3_Click(object sender, EventArgs e)
        {
            login fl = new login();
            fl.Show();
            this.Hide();
        }

        private void btnUserProfile_Click(object sender, EventArgs e)
        {
            UserProfile userForm = new UserProfile(adminId); // pass admin ID
            userForm.Show();
            this.Hide();
        }


    }
}
