using System;
using System.Windows.Forms;

namespace TaxiDashboard
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            LoadDashboard();
        }

        // Sample data. Replace with values from your database.
        private void LoadDashboard()
        {
            lblPassengersCount.Text = "12";
            lblDriversCount.Text = "8";
            lblTaxisCount.Text = "5";
            lblRequestsCount.Text = "3";

            lstRecentActivities.Items.Clear();
            lstRecentActivities.Items.Add("Driver joined the queue");
            lstRecentActivities.Items.Add("Passenger requested a taxi");
            lstRecentActivities.Items.Add("Taxi assigned to passenger");

            lstNotifications.Items.Clear();
            lstNotifications.Items.Add("3 requests are waiting");
            lstNotifications.Items.Add("5 taxis are in the queue");
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        // Until the other forms exist, show which page was clicked.
        private void MenuButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            MessageBox.Show(button.Text + " page is not built yet.");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
