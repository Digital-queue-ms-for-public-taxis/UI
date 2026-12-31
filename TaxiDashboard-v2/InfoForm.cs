using System;
using System.Windows.Forms;

namespace TaxiDashboard
{
    public partial class InfoForm : Form
    {
        // The title is passed in through the constructor
        public InfoForm(string title)
        {
            InitializeComponent();
            Theme.Apply(this);
            Text = title;
            lblHeading.Text = title;
        }

        public void AddLine(string line)
        {
            lstInfo.Items.Add(line);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
