namespace TaxiDashboard
{
    partial class PassengerForm
    {
        private System.Windows.Forms.Button btnProfile;
        private System.Windows.Forms.Button btnTrack;
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnProfile = new System.Windows.Forms.Button();
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Text = "PROFILE";
            this.btnProfile.Location = new System.Drawing.Point(655, 485);
            this.btnProfile.Size = new System.Drawing.Size(215, 42);
            this.btnProfile.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnProfile.ForeColor = System.Drawing.Color.White;
            this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            this.Controls.Add(this.btnProfile);
            this.btnTrack = new System.Windows.Forms.Button();
            this.btnTrack.Name = "btnTrack";
            this.btnTrack.Text = "TRACK RIDE";
            this.btnTrack.Location = new System.Drawing.Point(430, 485);
            this.btnTrack.Size = new System.Drawing.Size(215, 42);
            this.btnTrack.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnTrack.ForeColor = System.Drawing.Color.White;
            this.btnTrack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrack.Click += new System.EventHandler(this.btnTrack_Click);
            this.Controls.Add(this.btnTrack);
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblHello = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblDestination = new System.Windows.Forms.Label();
            this.txtDestination = new System.Windows.Forms.TextBox();
            this.btnRequest = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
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
            this.lblHeading.Text = "Passenger Dashboard";
            this.lblHeading.Location = new System.Drawing.Point(50, 95);
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            // lblHello
            this.lblHello.Name = "lblHello";
            this.lblHello.Text = "Hello";
            this.lblHello.Location = new System.Drawing.Point(50, 145);
            this.lblHello.AutoSize = true;
            this.lblHello.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHello.ForeColor = System.Drawing.Color.RoyalBlue;
            // lblStatus
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Status";
            this.lblStatus.Location = new System.Drawing.Point(50, 185);
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.MidnightBlue;
            // lblDestination
            this.lblDestination.Name = "lblDestination";
            this.lblDestination.Text = "Destination";
            this.lblDestination.Location = new System.Drawing.Point(50, 285);
            this.lblDestination.AutoSize = true;
            this.lblDestination.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDestination.ForeColor = System.Drawing.Color.MidnightBlue;
            // txtDestination
            this.txtDestination.Name = "txtDestination";
            this.txtDestination.Location = new System.Drawing.Point(50, 308);
            this.txtDestination.Size = new System.Drawing.Size(320, 27);
            this.txtDestination.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.txtDestination.TextChanged += new System.EventHandler(this.txtDestination_TextChanged);
            // btnRequest
            this.btnRequest.Name = "btnRequest";
            this.btnRequest.Text = "REQUEST TAXI";
            this.btnRequest.Location = new System.Drawing.Point(50, 355);
            this.btnRequest.Size = new System.Drawing.Size(320, 42);
            this.btnRequest.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnRequest.ForeColor = System.Drawing.Color.White;
            this.btnRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRequest.Click += new System.EventHandler(this.btnRequest_Click);
            // btnCancel
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Text = "CANCEL REQUEST";
            this.btnCancel.Location = new System.Drawing.Point(50, 405);
            this.btnCancel.Size = new System.Drawing.Size(320, 42);
            this.btnCancel.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // btnRefresh
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Text = "REFRESH STATUS";
            this.btnRefresh.Location = new System.Drawing.Point(50, 455);
            this.btnRefresh.Size = new System.Drawing.Size(320, 42);
            this.btnRefresh.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // btnLogout
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Text = "LOGOUT";
            this.btnLogout.Location = new System.Drawing.Point(50, 505);
            this.btnLogout.Size = new System.Drawing.Size(320, 42);
            this.btnLogout.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // picVan
            this.picVan.Name = "picVan";
            this.picVan.Location = new System.Drawing.Point(430, 170);
            this.picVan.Size = new System.Drawing.Size(440, 300);
            this.picVan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.lblHello);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblDestination);
            this.Controls.Add(this.txtDestination);
            this.Controls.Add(this.btnRequest);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.picVan);
            // form
            this.ClientSize = new System.Drawing.Size(900, 580);
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "PassengerForm";
            this.Text = "Passenger Dashboard";
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblHello;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblDestination;
        private System.Windows.Forms.TextBox txtDestination;
        private System.Windows.Forms.Button btnRequest;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.PictureBox picVan;
    }
}
