using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TaxiDashboard
{
    public partial class DriverForm : Form
    {
        private readonly Account account;

        public DriverForm(Account account)
        {
            InitializeComponent();
            Theme.Apply(this);
            string path = Path.Combine(Application.StartupPath, "van.jpg");
            if (File.Exists(path)) picVan.Image = Image.FromFile(path);
            this.account = account;
            lblHello.Text = "Hello, " + account.Name + " (" + account.Plate + ")";
            ShowStatus();
        }

        private void ShowStatus()
        {
            Entry me = Store.Drivers.Find(d => d.Key == account.Plate);
            int position = me == null ? 0 : Store.DriverQueue.IndexOf(me) + 1;
            bool waiting = position > 0;

            if (me == null)
                lblStatus.Text = "You are not in the queue.";
            else if (waiting)
                lblStatus.Text = "Waiting. Your queue position: " + position;
            else
                lblStatus.Text = me.Status.Replace(" (", "\n(");

            bool onTrip = me != null && me.OnTrip();
            if (me != null && me.Partner != null) lblStatus.Text += "\n" + me.Stage;
            btnTrip.Enabled = onTrip;
            btnTrip.Text = onTrip && me.Stage == "Trip started" ? "COMPLETE TRIP" : "START TRIP";
            btnJoin.Enabled = !waiting && !onTrip;
            btnLeave.Enabled = waiting;
        }

        private void btnJoin_Click(object sender, EventArgs e)
        {
            Store.JoinDriver(account.Name, account.Plate);
            ShowStatus();
        }

        private void btnLeave_Click(object sender, EventArgs e)
        {
            Entry me = Store.Drivers.Find(d => d.Key == account.Plate);
            Store.LeaveDriver(me);
            ShowStatus();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ShowStatus();
        }

        private void btnTrip_Click(object sender, EventArgs e)
        {
            Entry me = Store.Drivers.Find(d => d.Key == account.Plate);
            string next = me.Stage == "Trip started" ? "Trip completed" : "Trip started";
            me.Stage = next;
            me.Partner.Stage = next;
            ShowStatus();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            InfoForm info = new InfoForm("My Profile");
            info.AddLine("Name: " + account.Name);
            info.AddLine("Phone: " + account.Phone);
            info.AddLine("Plate: " + account.Plate);
            info.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
