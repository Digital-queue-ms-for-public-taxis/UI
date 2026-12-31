using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TaxiDashboard
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            string path = Path.Combine(Application.StartupPath, "van.jpg");
            if (File.Exists(path)) picVan.Image = Image.FromFile(path);
            rdoPassenger.Checked = true;
            txtPlate.Enabled = false;
            AcceptButton = btnCreate;
        }

        private void rdoPassenger_CheckedChanged(object sender, EventArgs e)
        {
            txtPlate.Enabled = false;
        }

        private void rdoDriver_CheckedChanged(object sender, EventArgs e)
        {
            txtPlate.Enabled = rdoDriver.Checked;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Account account = new Account();
            account.Role = rdoDriver.Checked ? "Driver" : "Passenger";
            account.Name = txtName.Text.Trim();
            account.Phone = txtPhone.Text.Trim();
            account.Password = txtPassword.Text;
            account.Plate = account.Role == "Driver" ? txtPlate.Text.Trim().ToUpper() : "";

            if (account.Name == "" || account.Phone == "" || (account.Role == "Driver" && account.Plate == ""))
            {
                MessageBox.Show("Please fill in all the boxes.");
                return;
            }
            if (account.Password.Length < 6)
            {
                MessageBox.Show("The password must have at least 6 characters.");
                return;
            }
            if (txtConfirm.Text != account.Password)
            {
                MessageBox.Show("The passwords do not match.");
                txtConfirm.Clear();
                txtConfirm.Focus();
                return;
            }
            if (!Store.Register(account))
            {
                MessageBox.Show("This phone or plate number is already registered.");
                return;
            }

            // Pass the account to the next form
            Hide();
            if (account.Role == "Driver")
                new DriverForm(account).ShowDialog();
            else
                new PassengerForm(account).ShowDialog();
            Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
