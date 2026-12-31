using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TaxiDashboard
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            string path = Path.Combine(Application.StartupPath, "van.jpg");
            if (File.Exists(path)) picVan.Image = Image.FromFile(path);
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            Hide();
            new SignUpForm().ShowDialog();
            Show();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Hide();
            new LoginForm().ShowDialog();
            Show();
        }
    }
}
