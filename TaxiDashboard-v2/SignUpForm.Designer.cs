namespace TaxiDashboard
{
    partial class SignUpForm
    {
        private System.Windows.Forms.RadioButton rdoPassenger;
        private System.Windows.Forms.RadioButton rdoDriver;
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.rdoPassenger = new System.Windows.Forms.RadioButton();
            this.rdoPassenger.Name = "rdoPassenger";
            this.rdoPassenger.Text = "Passenger";
            this.rdoPassenger.Location = new System.Drawing.Point(50, 158);
            this.rdoPassenger.Size = new System.Drawing.Size(150, 28);
            this.rdoPassenger.CheckedChanged += new System.EventHandler(this.rdoPassenger_CheckedChanged);
            this.Controls.Add(this.rdoPassenger);
            this.rdoDriver = new System.Windows.Forms.RadioButton();
            this.rdoDriver.Name = "rdoDriver";
            this.rdoDriver.Text = "Driver";
            this.rdoDriver.Location = new System.Drawing.Point(220, 158);
            this.rdoDriver.Size = new System.Drawing.Size(130, 28);
            this.rdoDriver.CheckedChanged += new System.EventHandler(this.rdoDriver_CheckedChanged);
            this.Controls.Add(this.rdoDriver);
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.btnCreate = new System.Windows.Forms.Button();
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
            this.lblHeading.Text = "Sign Up";
            this.lblHeading.Location = new System.Drawing.Point(50, 85);
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            // lblRole
            this.lblRole.Name = "lblRole";
            this.lblRole.Text = "Sign up as";
            this.lblRole.Location = new System.Drawing.Point(50, 135);
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.MidnightBlue;
            // lblName
            this.lblName.Name = "lblName";
            this.lblName.Text = "Full name";
            this.lblName.Location = new System.Drawing.Point(50, 195);
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.MidnightBlue;
            // txtName
            this.txtName.Name = "txtName";
            this.txtName.Location = new System.Drawing.Point(50, 218);
            this.txtName.Size = new System.Drawing.Size(320, 27);
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            // lblPhone
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Phone number";
            this.lblPhone.Location = new System.Drawing.Point(50, 255);
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.MidnightBlue;
            // txtPhone
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Location = new System.Drawing.Point(50, 278);
            this.txtPhone.Size = new System.Drawing.Size(320, 27);
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            // lblPassword
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Password (at least 6 characters)";
            this.lblPassword.Location = new System.Drawing.Point(50, 315);
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.MidnightBlue;
            // txtPassword
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Location = new System.Drawing.Point(50, 338);
            this.txtPassword.Size = new System.Drawing.Size(320, 27);
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.txtPassword.UseSystemPasswordChar = true;
            // lblConfirm
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Text = "Confirm password";
            this.lblConfirm.Location = new System.Drawing.Point(50, 375);
            this.lblConfirm.AutoSize = true;
            this.lblConfirm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblConfirm.ForeColor = System.Drawing.Color.MidnightBlue;
            // txtConfirm
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.Location = new System.Drawing.Point(50, 398);
            this.txtConfirm.Size = new System.Drawing.Size(320, 27);
            this.txtConfirm.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.txtConfirm.UseSystemPasswordChar = true;
            // lblPlate
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.Text = "Plate number (drivers only)";
            this.lblPlate.Location = new System.Drawing.Point(50, 435);
            this.lblPlate.AutoSize = true;
            this.lblPlate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPlate.ForeColor = System.Drawing.Color.MidnightBlue;
            // txtPlate
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Location = new System.Drawing.Point(50, 458);
            this.txtPlate.Size = new System.Drawing.Size(320, 27);
            this.txtPlate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            // btnCreate
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Text = "SIGN UP";
            this.btnCreate.Location = new System.Drawing.Point(50, 510);
            this.btnCreate.Size = new System.Drawing.Size(155, 42);
            this.btnCreate.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // btnBack
            this.btnBack.Name = "btnBack";
            this.btnBack.Text = "BACK";
            this.btnBack.Location = new System.Drawing.Point(215, 510);
            this.btnBack.Size = new System.Drawing.Size(155, 42);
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
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblConfirm);
            this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.lblPlate);
            this.Controls.Add(this.txtPlate);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.picVan);
            // form
            this.ClientSize = new System.Drawing.Size(900, 580);
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "SignUpForm";
            this.Text = "Sign Up";
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.PictureBox picVan;
    }
}
