using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TaxiDashboard
{
    public partial class PassengerForm : Form
    {
        private readonly Account account;

        public PassengerForm(Account account)
        {
            InitializeComponent();
            Theme.Apply(this);
            string path = Path.Combine(Application.StartupPath, "van.jpg");
            if (File.Exists(path)) picVan.Image = Image.FromFile(path);
            this.account = account;
            lblHello.Text = "Hello, " + account.Name;
            ShowStatus();
        }

        private void ShowStatus()
        {
            Entry me = Store.Passengers.Find(p => p.Key == account.Phone);
            int position = me == null ? 0 : Store.PassengerQueue.IndexOf(me) + 1;
            bool waiting = position > 0;

            if (me == null)
                lblStatus.Text = "You have not requested a taxi.";
            else if (waiting)
                lblStatus.Text = "Waiting. Your queue position: " + position;
            else
                lblStatus.Text = me.Status.Replace(" (", "\nPlate: ").Replace(")", "");

            bool busy = waiting || (me != null && me.OnTrip());
            if (me != null && me.Partner != null) lblStatus.Text += "\n" + me.Stage;
            btnTrack.Enabled = me != null && me.Partner != null;
            txtDestination.Enabled = !busy;
            btnRequest.Enabled = !busy && txtDestination.Text.Trim() != "";
            btnCancel.Enabled = waiting;
        }

        private void txtDestination_TextChanged(object sender, EventArgs e)
        {
            btnRequest.Enabled = txtDestination.Text.Trim() != "";
        }

        private void btnRequest_Click(object sender, EventArgs e)
        {
            Store.RequestTaxi(account.Phone, account.Name, txtDestination.Text.Trim());
            ShowStatus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Entry me = Store.Passengers.Find(p => p.Key == account.Phone);
            Store.CancelRequest(me);
            ShowStatus();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ShowStatus();
        }

        private void btnTrack_Click(object sender, EventArgs e)
        {
            Entry me = Store.Passengers.Find(p => p.Key == account.Phone);
            InfoForm info = new InfoForm("Track Ride");
            info.AddLine("Taxi plate: " + me.Partner.Detail);
            info.AddLine("Driver: " + me.Partner.Name);
            info.AddLine("Destination: " + me.Detail);
            info.AddLine("Status: " + me.Stage);
            info.ShowDialog();
            ShowStatus();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            InfoForm info = new InfoForm("My Profile");
            info.AddLine("Name: " + account.Name);
            info.AddLine("Phone: " + account.Phone);
            info.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
