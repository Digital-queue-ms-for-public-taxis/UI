namespace TaxiDashboard
{
    partial class WelcomeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnSignUp = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.picVan = new System.Windows.Forms.PictureBox();
            // pnlHeader
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(900, 70);
            this.pnlHeader.BackColor = System.Drawing.Color.MidnightBlue;
            // lblTitle
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "SmartQueue Taxi";
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            // lblHeading
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Text = "Smart queue. Smooth ride.";
            this.lblHeading.Location = new System.Drawing.Point(50, 150);
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            // lblInfo
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Text = "Request a taxi or join the taxi line.";
            this.lblInfo.Location = new System.Drawing.Point(54, 200);
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblInfo.ForeColor = System.Drawing.Color.MidnightBlue;
            // btnSignUp
            this.btnSignUp.Name = "btnSignUp";
            this.btnSignUp.Text = "GET STARTED";
            this.btnSignUp.Location = new System.Drawing.Point(54, 270);
            this.btnSignUp.Size = new System.Drawing.Size(320, 42);
            this.btnSignUp.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSignUp.ForeColor = System.Drawing.Color.White;
            this.btnSignUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignUp.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSignUp.Click += new System.EventHandler(this.btnSignUp_Click);
            // btnLogin
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Text = "I ALREADY HAVE AN ACCOUNT";
            this.btnLogin.Location = new System.Drawing.Point(54, 325);
            this.btnLogin.Size = new System.Drawing.Size(320, 42);
            this.btnLogin.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // picVan
            this.picVan.Name = "picVan";
            this.picVan.Location = new System.Drawing.Point(430, 170);
            this.picVan.Size = new System.Drawing.Size(440, 300);
            this.picVan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnSignUp);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.picVan);
            // form
            this.ClientSize = new System.Drawing.Size(900, 580);
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "WelcomeForm";
            this.Text = "SmartQueue Taxi";
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnSignUp;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.PictureBox picVan;
    }
}
