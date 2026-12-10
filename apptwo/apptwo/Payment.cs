using System;
using System.Windows.Forms;

namespace apptwo
{
    public partial class Payment : Form
    {
        private int customerId;

        // Constructor takes only the logged-in user ID
        public Payment(int loggedInUserId)
        {
            InitializeComponent();
            customerId = loggedInUserId;
        }

       

        private void btnback_Click(object sender, EventArgs e)
        {
            // Go back to CustomerDashbord
            CustomerDashbord customerDash = new CustomerDashbord(customerId);
            customerDash.Show();
            this.Hide(); // Hide Payment form
        }


        private void btnPayNow_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Payment Successful!", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Return to CustomerDashbord
            CustomerDashbord customerForm = new CustomerDashbord(customerId);
            customerForm.Show();
            this.Hide();
        }

        private void btncash_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Payment is Successful");
        }

        private void btnpayonline_Click(object sender, EventArgs e)
        {
            btnbKash.Visible = true;
            btnnagad.Visible = true;
        }

        private void Payment_Load(object sender, EventArgs e)
        {
            btnbKash.Visible = false;
            btnnagad.Visible = false;
        }

        private void btnbKash_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Payment is Successful");
        }

        private void btnnagad_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Payment is Successful");
        }
    }
}
