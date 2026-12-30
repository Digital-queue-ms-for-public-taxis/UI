namespace TaxiDashboard
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSystemTitle = new System.Windows.Forms.Label();
            this.lblFooterText = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnPassengers = new System.Windows.Forms.Button();
            this.btnDrivers = new System.Windows.Forms.Button();
            this.btnQueue = new System.Windows.Forms.Button();
            this.btnRequests = new System.Windows.Forms.Button();
            this.btnAssignments = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblDashboardHeading = new System.Windows.Forms.Label();
            this.pnlPassengersCard = new System.Windows.Forms.Panel();
            this.lblPassengersTitle = new System.Windows.Forms.Label();
            this.lblPassengersCount = new System.Windows.Forms.Label();
            this.pnlDriversCard = new System.Windows.Forms.Panel();
            this.lblDriversTitle = new System.Windows.Forms.Label();
            this.lblDriversCount = new System.Windows.Forms.Label();
            this.pnlTaxisCard = new System.Windows.Forms.Panel();
            this.lblTaxisTitle = new System.Windows.Forms.Label();
            this.lblTaxisCount = new System.Windows.Forms.Label();
            this.pnlRequestsCard = new System.Windows.Forms.Panel();
            this.lblRequestsTitle = new System.Windows.Forms.Label();
            this.lblRequestsCount = new System.Windows.Forms.Label();
            this.lblRecentActivities = new System.Windows.Forms.Label();
            this.lstRecentActivities = new System.Windows.Forms.ListBox();
            this.lblNotifications = new System.Windows.Forms.Label();
            this.lstNotifications = new System.Windows.Forms.ListBox();
            // pnlMainContent
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.AutoScroll = true;
            this.pnlMainContent.BackColor = System.Drawing.Color.White;
            // pnlSidebar
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Width = 220;
            this.pnlSidebar.BackColor = System.Drawing.Color.MidnightBlue;
            // pnlFooter
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Height = 35;
            this.pnlFooter.BackColor = System.Drawing.Color.MidnightBlue;
            // pnlHeader
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 70;
            this.pnlHeader.BackColor = System.Drawing.Color.MidnightBlue;
            // lblSystemTitle
            this.lblSystemTitle.Name = "lblSystemTitle";
            this.lblSystemTitle.AutoSize = true;
            this.lblSystemTitle.Text = "Digital Queue System for Public Taxis";
            this.lblSystemTitle.Location = new System.Drawing.Point(12, 18);
            this.lblSystemTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSystemTitle.ForeColor = System.Drawing.Color.White;
            // lblFooterText
            this.lblFooterText.Name = "lblFooterText";
            this.lblFooterText.AutoSize = true;
            this.lblFooterText.Text = "Digital Queue System for Public Taxis - 2026";
            this.lblFooterText.Location = new System.Drawing.Point(12, 7);
            this.lblFooterText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFooterText.ForeColor = System.Drawing.Color.White;
            // btnDashboard
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.Location = new System.Drawing.Point(0, 8);
            this.btnDashboard.Size = new System.Drawing.Size(220, 46);
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // btnPassengers
            this.btnPassengers.Name = "btnPassengers";
            this.btnPassengers.Text = "Passenger Management";
            this.btnPassengers.Location = new System.Drawing.Point(0, 58);
            this.btnPassengers.Size = new System.Drawing.Size(220, 46);
            this.btnPassengers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPassengers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPassengers.ForeColor = System.Drawing.Color.White;
            this.btnPassengers.Click += new System.EventHandler(this.MenuButton_Click);
            // btnDrivers
            this.btnDrivers.Name = "btnDrivers";
            this.btnDrivers.Text = "Driver Management";
            this.btnDrivers.Location = new System.Drawing.Point(0, 108);
            this.btnDrivers.Size = new System.Drawing.Size(220, 46);
            this.btnDrivers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDrivers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDrivers.ForeColor = System.Drawing.Color.White;
            this.btnDrivers.Click += new System.EventHandler(this.MenuButton_Click);
            // btnQueue
            this.btnQueue.Name = "btnQueue";
            this.btnQueue.Text = "Taxi Queue";
            this.btnQueue.Location = new System.Drawing.Point(0, 158);
            this.btnQueue.Size = new System.Drawing.Size(220, 46);
            this.btnQueue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQueue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQueue.ForeColor = System.Drawing.Color.White;
            this.btnQueue.Click += new System.EventHandler(this.MenuButton_Click);
            // btnRequests
            this.btnRequests.Name = "btnRequests";
            this.btnRequests.Text = "Taxi Requests";
            this.btnRequests.Location = new System.Drawing.Point(0, 208);
            this.btnRequests.Size = new System.Drawing.Size(220, 46);
            this.btnRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRequests.ForeColor = System.Drawing.Color.White;
            this.btnRequests.Click += new System.EventHandler(this.MenuButton_Click);
            // btnAssignments
            this.btnAssignments.Name = "btnAssignments";
            this.btnAssignments.Text = "Assignments";
            this.btnAssignments.Location = new System.Drawing.Point(0, 258);
            this.btnAssignments.Size = new System.Drawing.Size(220, 46);
            this.btnAssignments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignments.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAssignments.ForeColor = System.Drawing.Color.White;
            this.btnAssignments.Click += new System.EventHandler(this.MenuButton_Click);
            // btnReports
            this.btnReports.Name = "btnReports";
            this.btnReports.Text = "Reports";
            this.btnReports.Location = new System.Drawing.Point(0, 308);
            this.btnReports.Size = new System.Drawing.Size(220, 46);
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Click += new System.EventHandler(this.MenuButton_Click);
            // btnLogout
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Text = "Logout";
            this.btnLogout.Location = new System.Drawing.Point(0, 358);
            this.btnLogout.Size = new System.Drawing.Size(220, 46);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // lblDashboardHeading
            this.lblDashboardHeading.Name = "lblDashboardHeading";
            this.lblDashboardHeading.AutoSize = true;
            this.lblDashboardHeading.Text = "Dashboard";
            this.lblDashboardHeading.Location = new System.Drawing.Point(14, 12);
            this.lblDashboardHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblDashboardHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            // pnlPassengersCard
            this.pnlPassengersCard.Name = "pnlPassengersCard";
            this.pnlPassengersCard.Location = new System.Drawing.Point(20, 65);
            this.pnlPassengersCard.Size = new System.Drawing.Size(200, 110);
            this.pnlPassengersCard.BackColor = System.Drawing.Color.LightSteelBlue;
            this.pnlPassengersCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblPassengersTitle
            this.lblPassengersTitle.Name = "lblPassengersTitle";
            this.lblPassengersTitle.AutoSize = true;
            this.lblPassengersTitle.Text = "Total Passengers";
            this.lblPassengersTitle.Location = new System.Drawing.Point(8, 8);
            this.lblPassengersTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassengersTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            // lblPassengersCount
            this.lblPassengersCount.Name = "lblPassengersCount";
            this.lblPassengersCount.AutoSize = true;
            this.lblPassengersCount.Text = "0";
            this.lblPassengersCount.Location = new System.Drawing.Point(70, 40);
            this.lblPassengersCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblPassengersCount.ForeColor = System.Drawing.Color.Black;
            // pnlDriversCard
            this.pnlDriversCard.Name = "pnlDriversCard";
            this.pnlDriversCard.Location = new System.Drawing.Point(240, 65);
            this.pnlDriversCard.Size = new System.Drawing.Size(200, 110);
            this.pnlDriversCard.BackColor = System.Drawing.Color.Honeydew;
            this.pnlDriversCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblDriversTitle
            this.lblDriversTitle.Name = "lblDriversTitle";
            this.lblDriversTitle.AutoSize = true;
            this.lblDriversTitle.Text = "Total Drivers";
            this.lblDriversTitle.Location = new System.Drawing.Point(8, 8);
            this.lblDriversTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDriversTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            // lblDriversCount
            this.lblDriversCount.Name = "lblDriversCount";
            this.lblDriversCount.AutoSize = true;
            this.lblDriversCount.Text = "0";
            this.lblDriversCount.Location = new System.Drawing.Point(70, 40);
            this.lblDriversCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblDriversCount.ForeColor = System.Drawing.Color.Black;
            // pnlTaxisCard
            this.pnlTaxisCard.Name = "pnlTaxisCard";
            this.pnlTaxisCard.Location = new System.Drawing.Point(460, 65);
            this.pnlTaxisCard.Size = new System.Drawing.Size(200, 110);
            this.pnlTaxisCard.BackColor = System.Drawing.Color.LightYellow;
            this.pnlTaxisCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblTaxisTitle
            this.lblTaxisTitle.Name = "lblTaxisTitle";
            this.lblTaxisTitle.AutoSize = true;
            this.lblTaxisTitle.Text = "Taxis in Queue";
            this.lblTaxisTitle.Location = new System.Drawing.Point(8, 8);
            this.lblTaxisTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTaxisTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            // lblTaxisCount
            this.lblTaxisCount.Name = "lblTaxisCount";
            this.lblTaxisCount.AutoSize = true;
            this.lblTaxisCount.Text = "0";
            this.lblTaxisCount.Location = new System.Drawing.Point(70, 40);
            this.lblTaxisCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTaxisCount.ForeColor = System.Drawing.Color.Black;
            // pnlRequestsCard
            this.pnlRequestsCard.Name = "pnlRequestsCard";
            this.pnlRequestsCard.Location = new System.Drawing.Point(680, 65);
            this.pnlRequestsCard.Size = new System.Drawing.Size(200, 110);
            this.pnlRequestsCard.BackColor = System.Drawing.Color.Coral;
            this.pnlRequestsCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblRequestsTitle
            this.lblRequestsTitle.Name = "lblRequestsTitle";
            this.lblRequestsTitle.AutoSize = true;
            this.lblRequestsTitle.Text = "Pending Requests";
            this.lblRequestsTitle.Location = new System.Drawing.Point(8, 8);
            this.lblRequestsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRequestsTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            // lblRequestsCount
            this.lblRequestsCount.Name = "lblRequestsCount";
            this.lblRequestsCount.AutoSize = true;
            this.lblRequestsCount.Text = "0";
            this.lblRequestsCount.Location = new System.Drawing.Point(70, 40);
            this.lblRequestsCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblRequestsCount.ForeColor = System.Drawing.Color.Black;
            // lblRecentActivities
            this.lblRecentActivities.Name = "lblRecentActivities";
            this.lblRecentActivities.AutoSize = true;
            this.lblRecentActivities.Text = "Recent Activities";
            this.lblRecentActivities.Location = new System.Drawing.Point(20, 200);
            this.lblRecentActivities.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblRecentActivities.ForeColor = System.Drawing.Color.MidnightBlue;
            // lstRecentActivities
            this.lstRecentActivities.Name = "lstRecentActivities";
            this.lstRecentActivities.Location = new System.Drawing.Point(20, 240);
            this.lstRecentActivities.Size = new System.Drawing.Size(420, 190);
            this.lstRecentActivities.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lstRecentActivities.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblNotifications
            this.lblNotifications.Name = "lblNotifications";
            this.lblNotifications.AutoSize = true;
            this.lblNotifications.Text = "Notifications";
            this.lblNotifications.Location = new System.Drawing.Point(460, 200);
            this.lblNotifications.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblNotifications.ForeColor = System.Drawing.Color.MidnightBlue;
            // lstNotifications
            this.lstNotifications.Name = "lstNotifications";
            this.lstNotifications.Location = new System.Drawing.Point(460, 240);
            this.lstNotifications.Size = new System.Drawing.Size(420, 190);
            this.lstNotifications.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lstNotifications.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlMainContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.pnlHeader.Controls.Add(this.lblSystemTitle);
            this.pnlFooter.Controls.Add(this.lblFooterText);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnPassengers);
            this.pnlSidebar.Controls.Add(this.btnDrivers);
            this.pnlSidebar.Controls.Add(this.btnQueue);
            this.pnlSidebar.Controls.Add(this.btnRequests);
            this.pnlSidebar.Controls.Add(this.btnAssignments);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlMainContent.Controls.Add(this.lblDashboardHeading);
            this.pnlMainContent.Controls.Add(this.pnlPassengersCard);
            this.pnlPassengersCard.Controls.Add(this.lblPassengersTitle);
            this.pnlPassengersCard.Controls.Add(this.lblPassengersCount);
            this.pnlMainContent.Controls.Add(this.pnlDriversCard);
            this.pnlDriversCard.Controls.Add(this.lblDriversTitle);
            this.pnlDriversCard.Controls.Add(this.lblDriversCount);
            this.pnlMainContent.Controls.Add(this.pnlTaxisCard);
            this.pnlTaxisCard.Controls.Add(this.lblTaxisTitle);
            this.pnlTaxisCard.Controls.Add(this.lblTaxisCount);
            this.pnlMainContent.Controls.Add(this.pnlRequestsCard);
            this.pnlRequestsCard.Controls.Add(this.lblRequestsTitle);
            this.pnlRequestsCard.Controls.Add(this.lblRequestsCount);
            this.pnlMainContent.Controls.Add(this.lblRecentActivities);
            this.pnlMainContent.Controls.Add(this.lstRecentActivities);
            this.pnlMainContent.Controls.Add(this.lblNotifications);
            this.pnlMainContent.Controls.Add(this.lstNotifications);
            this.ClientSize = new System.Drawing.Size(1140, 620);
            this.MinimumSize = new System.Drawing.Size(1150, 650);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "DashboardForm";
            this.Text = "Dashboard";
        }

        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblSystemTitle;
        private System.Windows.Forms.Label lblFooterText;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnPassengers;
        private System.Windows.Forms.Button btnDrivers;
        private System.Windows.Forms.Button btnQueue;
        private System.Windows.Forms.Button btnRequests;
        private System.Windows.Forms.Button btnAssignments;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblDashboardHeading;
        private System.Windows.Forms.Panel pnlPassengersCard;
        private System.Windows.Forms.Label lblPassengersTitle;
        private System.Windows.Forms.Label lblPassengersCount;
        private System.Windows.Forms.Panel pnlDriversCard;
        private System.Windows.Forms.Label lblDriversTitle;
        private System.Windows.Forms.Label lblDriversCount;
        private System.Windows.Forms.Panel pnlTaxisCard;
        private System.Windows.Forms.Label lblTaxisTitle;
        private System.Windows.Forms.Label lblTaxisCount;
        private System.Windows.Forms.Panel pnlRequestsCard;
        private System.Windows.Forms.Label lblRequestsTitle;
        private System.Windows.Forms.Label lblRequestsCount;
        private System.Windows.Forms.Label lblRecentActivities;
        private System.Windows.Forms.ListBox lstRecentActivities;
        private System.Windows.Forms.Label lblNotifications;
        private System.Windows.Forms.ListBox lstNotifications;
    }
}
