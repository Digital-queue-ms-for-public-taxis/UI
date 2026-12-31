using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TaxiDashboard
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            string path = Path.Combine(Application.StartupPath, "van.jpg");
            if (File.Exists(path)) picVan.Image = Image.FromFile(path);
        }

        // Pressing Enter in the password box logs in
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnEnter.PerformClick();
            }
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text;

            // Admin account for the class demo
            if (phone == "admin" && password == "admin123")
            {
                Hide();
                new DashboardForm().ShowDialog();
                Close();
                return;
            }

            Account account = Store.Login(phone, password);
            if (account == null)
            {
                MessageBox.Show("Wrong phone number or password.");
                return;
            }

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
