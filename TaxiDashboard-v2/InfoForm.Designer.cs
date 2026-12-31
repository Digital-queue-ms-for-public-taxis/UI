namespace TaxiDashboard
{
    partial class InfoForm
    {
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.ListBox lstInfo;
        private System.Windows.Forms.PictureBox picVan;
        private System.Windows.Forms.Button btnBack;

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Size = new System.Drawing.Size(900, 104);
            this.lblTitle.Text = "      SmartQueue Taxi";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.BackColor = System.Drawing.Color.MidnightBlue;
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblTitle);
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Location = new System.Drawing.Point(45, 120);
            this.lblHeading.Size = new System.Drawing.Size(380, 45);
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            this.Controls.Add(this.lblHeading);
            this.lstInfo = new System.Windows.Forms.ListBox();
            this.lstInfo.Name = "lstInfo";
            this.lstInfo.Location = new System.Drawing.Point(50, 185);
            this.lstInfo.Size = new System.Drawing.Size(360, 290);
            this.Controls.Add(this.lstInfo);
            this.picVan = new System.Windows.Forms.PictureBox();
            this.picVan.Name = "picVan";
            this.picVan.Location = new System.Drawing.Point(430, 170);
            this.picVan.Size = new System.Drawing.Size(440, 300);
            this.picVan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picVan.ImageLocation = "van.jpg";
            this.Controls.Add(this.picVan);
            this.btnBack = new System.Windows.Forms.Button();
            this.btnBack.Name = "btnBack";
            this.btnBack.Location = new System.Drawing.Point(50, 495);
            this.btnBack.Size = new System.Drawing.Size(360, 42);
            this.btnBack.Text = "BACK";
            this.btnBack.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            this.Controls.Add(this.btnBack);
            this.ClientSize = new System.Drawing.Size(900, 580);
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "InfoForm";
        }
    }
}
