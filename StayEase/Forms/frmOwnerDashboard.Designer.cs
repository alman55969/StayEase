namespace StayEase.Forms
{
    partial class frmOwnerDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblOwnerName = new System.Windows.Forms.Label();
            this.btnNavEarnings = new System.Windows.Forms.Button();
            this.btnNavStaff = new System.Windows.Forms.Button();
            this.btnNavBookings = new System.Windows.Forms.Button();
            this.btnNavRooms = new System.Windows.Forms.Button();
            this.btnNavHotels = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.pnlSideDiv = new System.Windows.Forms.Panel();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.btnNavOffers = new System.Windows.Forms.Button();
            this.btnNavReviews = new System.Windows.Forms.Button();
            this.btnNavProfile = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(42)))));
            this.pnlSidebar.Controls.Add(this.btnNavProfile);
            this.pnlSidebar.Controls.Add(this.btnNavReviews);
            this.pnlSidebar.Controls.Add(this.btnNavOffers);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.lblOwnerName);
            this.pnlSidebar.Controls.Add(this.btnNavEarnings);
            this.pnlSidebar.Controls.Add(this.btnNavStaff);
            this.pnlSidebar.Controls.Add(this.btnNavBookings);
            this.pnlSidebar.Controls.Add(this.btnNavRooms);
            this.pnlSidebar.Controls.Add(this.btnNavHotels);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.pnlSideDiv);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(210, 841);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(43)))), ((int)(((byte)(19)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(20, 656);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(170, 36);
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblOwnerName
            // 
            this.lblOwnerName.AutoSize = true;
            this.lblOwnerName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOwnerName.ForeColor = System.Drawing.Color.White;
            this.lblOwnerName.Location = new System.Drawing.Point(20, 582);
            this.lblOwnerName.Name = "lblOwnerName";
            this.lblOwnerName.Size = new System.Drawing.Size(101, 20);
            this.lblOwnerName.TabIndex = 9;
            this.lblOwnerName.Text = "Owner Name";
            // 
            // btnNavEarnings
            // 
            this.btnNavEarnings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavEarnings.FlatAppearance.BorderSize = 0;
            this.btnNavEarnings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(58)))));
            this.btnNavEarnings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavEarnings.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavEarnings.ForeColor = System.Drawing.Color.White;
            this.btnNavEarnings.Location = new System.Drawing.Point(0, 336);
            this.btnNavEarnings.Name = "btnNavEarnings";
            this.btnNavEarnings.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavEarnings.Size = new System.Drawing.Size(210, 48);
            this.btnNavEarnings.TabIndex = 8;
            this.btnNavEarnings.Text = "💰  Earnings";
            this.btnNavEarnings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavEarnings.UseVisualStyleBackColor = true;
            this.btnNavEarnings.Click += new System.EventHandler(this.btnNavEarnings_Click);
            // 
            // btnNavStaff
            // 
            this.btnNavStaff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavStaff.FlatAppearance.BorderSize = 0;
            this.btnNavStaff.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(58)))));
            this.btnNavStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavStaff.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavStaff.ForeColor = System.Drawing.Color.White;
            this.btnNavStaff.Location = new System.Drawing.Point(0, 288);
            this.btnNavStaff.Name = "btnNavStaff";
            this.btnNavStaff.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavStaff.Size = new System.Drawing.Size(210, 48);
            this.btnNavStaff.TabIndex = 7;
            this.btnNavStaff.Text = "👥  Staff";
            this.btnNavStaff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavStaff.UseVisualStyleBackColor = true;
            this.btnNavStaff.Click += new System.EventHandler(this.btnNavStaff_Click);
            // 
            // btnNavBookings
            // 
            this.btnNavBookings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavBookings.FlatAppearance.BorderSize = 0;
            this.btnNavBookings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(58)))));
            this.btnNavBookings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavBookings.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavBookings.ForeColor = System.Drawing.Color.White;
            this.btnNavBookings.Location = new System.Drawing.Point(0, 240);
            this.btnNavBookings.Name = "btnNavBookings";
            this.btnNavBookings.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavBookings.Size = new System.Drawing.Size(210, 48);
            this.btnNavBookings.TabIndex = 6;
            this.btnNavBookings.Text = "📋  Bookings";
            this.btnNavBookings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavBookings.UseVisualStyleBackColor = true;
            this.btnNavBookings.Click += new System.EventHandler(this.btnNavBookings_Click);
            // 
            // btnNavRooms
            // 
            this.btnNavRooms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavRooms.FlatAppearance.BorderSize = 0;
            this.btnNavRooms.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(58)))));
            this.btnNavRooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRooms.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavRooms.ForeColor = System.Drawing.Color.White;
            this.btnNavRooms.Location = new System.Drawing.Point(0, 192);
            this.btnNavRooms.Name = "btnNavRooms";
            this.btnNavRooms.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavRooms.Size = new System.Drawing.Size(210, 48);
            this.btnNavRooms.TabIndex = 5;
            this.btnNavRooms.Text = "🛏  Rooms";
            this.btnNavRooms.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRooms.UseVisualStyleBackColor = true;
            this.btnNavRooms.Click += new System.EventHandler(this.btnNavRooms_Click);
            // 
            // btnNavHotels
            // 
            this.btnNavHotels.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavHotels.FlatAppearance.BorderSize = 0;
            this.btnNavHotels.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(58)))));
            this.btnNavHotels.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHotels.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavHotels.ForeColor = System.Drawing.Color.White;
            this.btnNavHotels.Location = new System.Drawing.Point(0, 144);
            this.btnNavHotels.Name = "btnNavHotels";
            this.btnNavHotels.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavHotels.Size = new System.Drawing.Size(210, 48);
            this.btnNavHotels.TabIndex = 4;
            this.btnNavHotels.Text = "🏨  My Hotels";
            this.btnNavHotels.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHotels.UseVisualStyleBackColor = true;
            this.btnNavHotels.Click += new System.EventHandler(this.btnNavHotels_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(58)))));
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(0, 96);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(210, 48);
            this.btnNavDashboard.TabIndex = 3;
            this.btnNavDashboard.Text = "📊  Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = true;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // pnlSideDiv
            // 
            this.pnlSideDiv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(68)))), ((int)(((byte)(65)))));
            this.pnlSideDiv.Location = new System.Drawing.Point(20, 76);
            this.pnlSideDiv.Name = "pnlSideDiv";
            this.pnlSideDiv.Size = new System.Drawing.Size(170, 1);
            this.pnlSideDiv.TabIndex = 2;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(135)))), ((int)(((byte)(128)))));
            this.lblRole.Location = new System.Drawing.Point(20, 52);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(87, 19);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Owner Panel";
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(158)))), ((int)(((byte)(117)))));
            this.lblBrand.Location = new System.Drawing.Point(20, 22);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(115, 35);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "StayEase";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblDate);
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Location = new System.Drawing.Point(210, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(940, 64);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(135)))), ((int)(((byte)(128)))));
            this.lblDate.Location = new System.Drawing.Point(750, 22);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(158, 20);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "Monday, 27 April 2026";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(42)))));
            this.lblPageTitle.Location = new System.Drawing.Point(24, 16);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(252, 32);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard Overview";
            // 
            // pnlContent
            // 
            this.pnlContent.AutoScroll = true;
            this.pnlContent.Location = new System.Drawing.Point(210, 64);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(940, 636);
            this.pnlContent.TabIndex = 2;
            // 
            // btnNavOffers
            // 
            this.btnNavOffers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavOffers.FlatAppearance.BorderSize = 0;
            this.btnNavOffers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(58)))));
            this.btnNavOffers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavOffers.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavOffers.ForeColor = System.Drawing.Color.White;
            this.btnNavOffers.Location = new System.Drawing.Point(0, 384);
            this.btnNavOffers.Name = "btnNavOffers";
            this.btnNavOffers.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavOffers.Size = new System.Drawing.Size(210, 48);
            this.btnNavOffers.TabIndex = 11;
            this.btnNavOffers.Text = "🏷  Offers";
            this.btnNavOffers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavOffers.UseVisualStyleBackColor = true;
            this.btnNavOffers.Click += new System.EventHandler(this.btnNavOffers_Click);
            // 
            // btnNavReviews
            // 
            this.btnNavReviews.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReviews.FlatAppearance.BorderSize = 0;
            this.btnNavReviews.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(58)))));
            this.btnNavReviews.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReviews.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavReviews.ForeColor = System.Drawing.Color.White;
            this.btnNavReviews.Location = new System.Drawing.Point(0, 432);
            this.btnNavReviews.Name = "btnNavReviews";
            this.btnNavReviews.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavReviews.Size = new System.Drawing.Size(210, 48);
            this.btnNavReviews.TabIndex = 12;
            this.btnNavReviews.Text = "★  Reviews";
            this.btnNavReviews.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReviews.UseVisualStyleBackColor = true;
            this.btnNavReviews.Click += new System.EventHandler(this.btnNavReviews_Click);
            // 
            // btnNavProfile
            // 
            this.btnNavProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(110)))), ((int)(((byte)(86)))));
            this.btnNavProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavProfile.FlatAppearance.BorderSize = 0;
            this.btnNavProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavProfile.ForeColor = System.Drawing.Color.White;
            this.btnNavProfile.Location = new System.Drawing.Point(20, 610);
            this.btnNavProfile.Name = "btnNavProfile";
            this.btnNavProfile.Size = new System.Drawing.Size(170, 36);
            this.btnNavProfile.TabIndex = 13;
            this.btnNavProfile.Text = "⚙  My Profile";
            this.btnNavProfile.UseVisualStyleBackColor = false;
            this.btnNavProfile.Click += new System.EventHandler(this.btnNavProfile_Click);
            // 
            // frmOwnerDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1132, 841);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(1150, 888);
            this.Name = "frmOwnerDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StayEase — Owner Dashboard";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Panel pnlSideDiv;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavEarnings;
        private System.Windows.Forms.Button btnNavStaff;
        private System.Windows.Forms.Button btnNavBookings;
        private System.Windows.Forms.Button btnNavRooms;
        private System.Windows.Forms.Button btnNavHotels;
        private System.Windows.Forms.Label lblOwnerName;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Button btnNavOffers;
        private System.Windows.Forms.Button btnNavReviews;
        private System.Windows.Forms.Button btnNavProfile;
    }
}