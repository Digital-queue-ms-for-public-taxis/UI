using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TaxiDashboard
{
    public partial class DashboardForm : Form
    {
        private readonly List<Control> homeControls = new List<Control>();
        private PeoplePage driverPage;
        private PeoplePage passengerPage;

        public DashboardForm()
        {
            InitializeComponent();

            foreach (Control control in pnlMainContent.Controls)
                homeControls.Add(control);

            driverPage = new PeoplePage("Driver Management", "Driver name", "Plate number",
                "Join Queue", "Leave Queue", JoinDriver, LeaveDriver);
            passengerPage = new PeoplePage("Passenger Management", "Passenger name", "Destination",
                "Request Taxi", "Cancel Request", RequestTaxi, CancelRequest);
            pnlMainContent.Controls.Add(driverPage);
            pnlMainContent.Controls.Add(passengerPage);

            ShowPage(null);
            RefreshAll();
        }

        // page == null shows the home dashboard
        private void ShowPage(Control page)
        {
            pnlMainContent.AutoScrollPosition = new Point(0, 0);
            foreach (Control control in homeControls)
                control.Visible = page == null;
            driverPage.Visible = page == driverPage;
            passengerPage.Visible = page == passengerPage;
        }

        private bool JoinDriver(string name, string plate)
        {
            bool added = Store.JoinDriver(name, plate);
            if (!added) MessageBox.Show("This taxi is already in the queue.");
            RefreshAll();
            return added;
        }

        private bool RequestTaxi(string name, string destination)
        {
            bool added = Store.RequestTaxi(name, name, destination);
            if (!added) MessageBox.Show("This passenger is already waiting.");
            RefreshAll();
            return added;
        }

        private void LeaveDriver(Entry driver)
        {
            Store.LeaveDriver(driver);
            RefreshAll();
        }

        private void CancelRequest(Entry passenger)
        {
            Store.CancelRequest(passenger);
            RefreshAll();
        }

        private void RefreshAll()
        {
            lblPassengersCount.Text = Store.Passengers.Count.ToString();
            lblDriversCount.Text = Store.Drivers.Count.ToString();
            lblTaxisCount.Text = Store.DriverQueue.Count.ToString();
            lblRequestsCount.Text = Store.PassengerQueue.Count.ToString();

            lstRecentActivities.Items.Clear();
            lstRecentActivities.Items.AddRange(Store.Activities.ToArray());
            lstNotifications.Items.Clear();
            lstNotifications.Items.AddRange(Store.Notifications.ToArray());

            driverPage.Fill(Store.Drivers, Store.DriverQueue);
            passengerPage.Fill(Store.Passengers, Store.PassengerQueue);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowPage(null);
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            if (sender == btnDrivers)
                ShowPage(driverPage);
            else if (sender == btnPassengers)
                ShowPage(passengerPage);
            else
                ShowList((Button)sender);
        }

        private void ShowList(Button menu)
        {
            InfoForm info = new InfoForm(menu.Text);
            if (menu == btnQueue)
                foreach (Entry d in Store.DriverQueue)
                    info.AddLine((Store.DriverQueue.IndexOf(d) + 1) + ". " + d.Name + " - " + d.Detail);
            else if (menu == btnRequests)
                foreach (Entry p in Store.PassengerQueue)
                    info.AddLine((Store.PassengerQueue.IndexOf(p) + 1) + ". " + p.Name + " to " + p.Detail);
            else if (menu == btnAssignments)
                foreach (Entry p in Store.Passengers)
                {
                    if (p.Partner != null)
                        info.AddLine(p.Partner.Detail + " - " + p.Name + ": " + p.Stage);
                }
            else
            {
                info.AddLine("Total drivers: " + Store.Drivers.Count);
                info.AddLine("Total passengers: " + Store.Passengers.Count);
                info.AddLine("Taxis in queue: " + Store.DriverQueue.Count);
                info.AddLine("Pending requests: " + Store.PassengerQueue.Count);
            }
            info.ShowDialog();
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

    // One page layout, used for both drivers and passengers
    public class PeoplePage : Panel
    {
        private readonly TextBox txtName = new TextBox();
        private readonly TextBox txtDetail = new TextBox();
        private readonly DataGridView grid = new DataGridView();

        public PeoplePage(string title, string nameText, string detailText, string addText, string removeText,
            Func<string, string, bool> add, Action<Entry> remove)
        {
            Size = new Size(900, 480);
            Font = new Font("Segoe UI", 10F);

            Controls.Add(new Label
            {
                Text = title,
                Location = new Point(14, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.MidnightBlue
            });
            Controls.Add(new Label { Text = nameText, Location = new Point(20, 70), AutoSize = true });
            Controls.Add(new Label { Text = detailText, Location = new Point(20, 108), AutoSize = true });

            txtName.SetBounds(160, 67, 250, 27);
            txtDetail.SetBounds(160, 105, 250, 27);

            Button btnAdd = MakeButton(addText, 440, 65);
            btnAdd.Click += (s, e) =>
            {
                string name = txtName.Text.Trim();
                string detail = txtDetail.Text.Trim();

                if (name == "" || detail == "")
                {
                    MessageBox.Show("Please fill in both boxes.");
                    return;
                }

                if (add(name, detail))
                {
                    txtName.Clear();
                    txtDetail.Clear();
                }
            };

            Button btnRemove = MakeButton(removeText, 440, 103);
            btnRemove.Click += (s, e) =>
            {
                if (grid.CurrentRow != null)
                    remove((Entry)grid.CurrentRow.Tag);
            };

            grid.SetBounds(20, 155, 860, 300);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.Columns.Add("name", nameText);
            grid.Columns.Add("detail", detailText);
            grid.Columns.Add("position", "Queue position");
            grid.Columns.Add("status", "Status");

            Controls.AddRange(new Control[] { txtName, txtDetail, btnAdd, btnRemove, grid });
        }

        private static Button MakeButton(string text, int x, int y)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(160, 32),
                BackColor = Color.MidnightBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
        }

        public void Fill(List<Entry> people, List<Entry> queue)
        {
            grid.Rows.Clear();
            foreach (Entry person in people)
            {
                int index = queue.IndexOf(person);
                string position = index >= 0 ? (index + 1).ToString() : "-";
                int row = grid.Rows.Add(person.Name, person.Detail, position, person.Status);
                grid.Rows[row].Tag = person;
            }
        }
    }
}
