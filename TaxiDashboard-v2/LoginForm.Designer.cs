namespace TaxiDashboard
{
    partial class LoginForm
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
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnEnter = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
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
            this.lblHeading.Text = "Login";
            this.lblHeading.Location = new System.Drawing.Point(50, 110);
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            // lblPhone
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Phone number";
            this.lblPhone.Location = new System.Drawing.Point(50, 180);
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.MidnightBlue;
            // txtPhone
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Location = new System.Drawing.Point(50, 203);
            this.txtPhone.Size = new System.Drawing.Size(320, 27);
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            // lblPassword
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Password";
            this.lblPassword.Location = new System.Drawing.Point(50, 250);
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.MidnightBlue;
            // txtPassword
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Location = new System.Drawing.Point(50, 273);
            this.txtPassword.Size = new System.Drawing.Size(320, 27);
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPassword_KeyDown);
            // btnEnter
            this.btnEnter.Name = "btnEnter";
            this.btnEnter.Text = "LOGIN";
            this.btnEnter.Location = new System.Drawing.Point(50, 335);
            this.btnEnter.Size = new System.Drawing.Size(320, 42);
            this.btnEnter.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnEnter.ForeColor = System.Drawing.Color.White;
            this.btnEnter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEnter.Click += new System.EventHandler(this.btnEnter_Click);
            // btnBack
            this.btnBack.Name = "btnBack";
            this.btnBack.Text = "BACK";
            this.btnBack.Location = new System.Drawing.Point(50, 390);
            this.btnBack.Size = new System.Drawing.Size(320, 42);
            this.btnBack.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // picVan
            this.picVan.Name = "picVan";
            this.picVan.Location = new System.Drawing.Point(430, 170);
            this.picVan.Size = new System.Drawing.Size(440, 300);
            this.picVan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnEnter);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.picVan);
            // form
            this.ClientSize = new System.Drawing.Size(900, 580);
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "LoginForm";
            this.Text = "Login";
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnEnter;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.PictureBox picVan;
    }
}
