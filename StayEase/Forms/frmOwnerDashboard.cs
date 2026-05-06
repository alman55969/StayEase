using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using StayEase.Helpers;

namespace StayEase.Forms
{
    public partial class frmOwnerDashboard : Form
    {
        // Track which nav button is active
        private Button _activeNav = null;

        public frmOwnerDashboard()
        {
            InitializeComponent();
        }

        // ── On Load ───────────────────────────────────────────────
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            lblOwnerName.Text = SessionManager.UserName;
            lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");

            // Draw header bottom border
            pnlHeader.Paint += (s, pe) =>
                pe.Graphics.DrawLine(
                    new Pen(Color.FromArgb(220, 220, 218), 1),
                    0, pnlHeader.Height - 1,
                    pnlHeader.Width, pnlHeader.Height - 1);

            // Start on Dashboard page
            SetActiveNav(btnNavDashboard);
            ShowDashboard();
        }

        // ── Sidebar nav highlight ─────────────────────────────────
        private void SetActiveNav(Button btn)
        {
            if (_activeNav != null)
            {
                _activeNav.BackColor = Color.FromArgb(44, 44, 42);
                _activeNav.ForeColor = Color.White;
            }
            _activeNav = btn;
            _activeNav.BackColor = Color.FromArgb(29, 158, 117);
            _activeNav.ForeColor = Color.White;
        }

        // ══════════════════════════════════════════════════════════
        //  NAV BUTTON CLICKS
        // ══════════════════════════════════════════════════════════
        private void btnNavDashboard_Click(object s, EventArgs e)
        {
            SetActiveNav(btnNavDashboard);
            lblPageTitle.Text = "Dashboard Overview";
            ShowDashboard();
        }

        private void btnNavHotels_Click(object s, EventArgs e)
        {
            SetActiveNav(btnNavHotels);
            lblPageTitle.Text = "My Hotels";
            ShowHotels();
        }

        private void btnNavRooms_Click(object s, EventArgs e)
        {
            SetActiveNav(btnNavRooms);
            lblPageTitle.Text = "Room Management";
            ShowRooms();
        }

        private void btnNavBookings_Click(object s, EventArgs e)
        {
            SetActiveNav(btnNavBookings);
            lblPageTitle.Text = "Bookings";
            ShowBookings();
        }

        private void btnNavStaff_Click(object s, EventArgs e)
        {
            SetActiveNav(btnNavStaff);
            lblPageTitle.Text = "Staff Management";
            ShowStaff();
        }

        private void btnNavEarnings_Click(object s, EventArgs e)
        {
            SetActiveNav(btnNavEarnings);
            lblPageTitle.Text = "Earnings";
            ShowEarnings();
        }

        private void btnLogout_Click(object s, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?",
                "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                == DialogResult.Yes)
            {
                SessionManager.Clear();
                this.Hide();
                new frmLogin().Show();
            }
        }

        // ══════════════════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════════════════

        // Clear the content area and return it ready for new controls
        private void ClearContent()
        {
            pnlContent.Controls.Clear();
            pnlContent.AutoScrollPosition = new Point(0, 0);
        }

        // Stat card builder used on Dashboard page
        private Panel MakeStatCard(string title, string value,
                                   string subtitle, Color accent,
                                   int x, int y)
        {
            Panel card = new Panel
            {
                Size = new Size(200, 110),
                Location = new Point(x, y),
                BackColor = Color.White
            };
            RoundPanel(card, 10);

            Panel strip = new Panel
            {
                Size = new Size(200, 5),
                Location = new Point(0, 0),
                BackColor = accent
            };
            card.Controls.Add(strip);

            Label lTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(136, 135, 128),
                Location = new Point(14, 16),
                AutoSize = true
            };
            card.Controls.Add(lTitle);

            Label lValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = accent,
                Location = new Point(12, 36),
                AutoSize = true
            };
            card.Controls.Add(lValue);

            Label lSub = new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(136, 135, 128),
                Location = new Point(14, 84),
                AutoSize = true
            };
            card.Controls.Add(lSub);

            return card;
        }

        // Standard DataGridView factory
        private DataGridView MakeGrid(int x, int y, int w, int h)
        {
            var dgv = new DataGridView
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9),
                GridColor = Color.FromArgb(230, 230, 228)
            };

            // Header style
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 44, 42);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
            dgv.ColumnHeadersHeight = 38;
            dgv.EnableHeadersVisualStyles = false;

            // Row style
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(44, 44, 42);
            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(29, 158, 117);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding = new Padding(4, 4, 0, 4);
            dgv.RowTemplate.Height = 36;

            // Alternate row color
            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 252, 248);

            return dgv;
        }

        // Section header label
        private Label MakeSectionLabel(string text, int x, int y)
            => new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 44, 42),
                Location = new Point(x, y),
                AutoSize = true
            };

        // Action button (used in grids toolbar)
        private Button MakeActionBtn(string text, Color bg,
                                     int x, int y, int w = 110)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(w, 34),
                Location = new Point(x, y),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void RoundPanel(Panel pnl, int radius)
        {
            var gp = new GraphicsPath();
            gp.AddArc(0, 0, radius, radius, 180, 90);
            gp.AddArc(pnl.Width - radius, 0, radius, radius, 270, 90);
            gp.AddArc(pnl.Width - radius, pnl.Height - radius,
                      radius, radius, 0, 90);
            gp.AddArc(0, pnl.Height - radius, radius, radius, 90, 90);
            gp.CloseAllFigures();
            pnl.Region = new Region(gp);
        }

        // ══════════════════════════════════════════════════════════
        //  PAGE 1 — DASHBOARD
        // ══════════════════════════════════════════════════════════
        private void ShowDashboard()
        {
            ClearContent();

            // ── Fetch stats ───────────────────────────────────────
            int totalHotels = 0;
            int totalRooms = 0;
            int availRooms = 0;
            int totalBookings = 0;
            decimal totalEarned = 0;
            int newBookings = 0;
            int reservedRooms = 0;

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    // Hotels owned
                    Exec(conn,
                        "SELECT COUNT(*) FROM Hotel WHERE OwnerId=@Id",
                        r => totalHotels = (int)r.ExecuteScalar(),
                        SessionManager.UserId);

                    // Total rooms — no status filter needed, count all
                    Exec(conn,
                        @"SELECT COUNT(*) FROM Room r
                          JOIN Hotel h ON r.HotelId=h.HotelId
                          WHERE h.OwnerId=@Id",
                        r => totalRooms = (int)r.ExecuteScalar(),
                        SessionManager.UserId);

                    Exec(conn,
                        @"SELECT COUNT(*) FROM Room r
                          JOIN Hotel h ON r.HotelId=h.HotelId
                          WHERE h.OwnerId=@Id
                            AND r.RoomStatus = 'Reserved'",
                        r => reservedRooms = (int)r.ExecuteScalar(),
                        SessionManager.UserId);

                    // Available rooms — only truly Available ones
                    Exec(conn,
                        @"SELECT COUNT(*) FROM Room r
                          JOIN Hotel h ON r.HotelId=h.HotelId
                          WHERE h.OwnerId=@Id
                            AND r.RoomStatus = 'Available'",
                        r => availRooms = (int)r.ExecuteScalar(),
                        SessionManager.UserId);

                    // Total bookings
                    Exec(conn,
                        @"SELECT COUNT(*) FROM Booking b
                          JOIN Room r ON b.RoomId=r.RoomId
                          JOIN Hotel h ON r.HotelId=h.HotelId
                          WHERE h.OwnerId=@Id",
                        r => totalBookings = (int)r.ExecuteScalar(),
                        SessionManager.UserId);

                    // Total earned = amount paid minus refunds issued
                    Exec(conn,
                        @"SELECT ISNULL(SUM(p.Amount - p.RefundAmount), 0)
                          FROM Payment p
                          JOIN Booking b ON p.BookingId=b.BookingId
                          JOIN Room r    ON b.RoomId=r.RoomId
                          JOIN Hotel h   ON r.HotelId=h.HotelId
                          WHERE h.OwnerId=@Id",
                        r => totalEarned = (decimal)r.ExecuteScalar(),
                        SessionManager.UserId);

                    // New bookings today
                    Exec(conn,
                        @"SELECT COUNT(*) FROM Booking b
                          JOIN Room r  ON b.RoomId=r.RoomId
                          JOIN Hotel h ON r.HotelId=h.HotelId
                          WHERE h.OwnerId=@Id
                            AND CAST(b.BookingDate AS DATE)=CAST(GETDATE() AS DATE)",
                        r => newBookings = (int)r.ExecuteScalar(),
                        SessionManager.UserId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message);
                return;
            }

            // ── Stat cards row ────────────────────────────────────
            int cardY = 24;
            pnlContent.Controls.Add(MakeStatCard("My Hotels",
                totalHotels.ToString(),
                "properties registered",
                Color.FromArgb(29, 158, 117), 20, cardY));

            pnlContent.Controls.Add(MakeStatCard("Total Rooms",
                totalRooms.ToString(),
                $"{availRooms} available now",
                Color.FromArgb(83, 74, 183), 240, cardY));

            pnlContent.Controls.Add(MakeStatCard("Total Rooms",
                totalRooms.ToString(),
                $"{availRooms} available · {reservedRooms} reserved",
                Color.FromArgb(83, 74, 183), 240, cardY));

            pnlContent.Controls.Add(MakeStatCard("Total Bookings",
                totalBookings.ToString(),
                $"{newBookings} new today",
                Color.FromArgb(186, 117, 23), 460, cardY));

            pnlContent.Controls.Add(MakeStatCard("Total Earned",
                $"৳{totalEarned:N0}",
                "all time revenue",
                Color.FromArgb(209, 90, 48), 680, cardY));

            // ── Low availability alert ────────────────────────────
            if (availRooms == 0)
            {
                Panel alert = new Panel
                {
                    Size = new Size(870, 40),
                    Location = new Point(20, 154),
                    BackColor = Color.FromArgb(252, 235, 235)
                };
                Label alertLbl = new Label
                {
                    Text = "⚠  No rooms are currently available to customers. " +
                                "Check room statuses — some may be Reserved or Booked.",
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(160, 45, 45),
                    Location = new Point(14, 11),
                    AutoSize = true
                };
                alert.Controls.Add(alertLbl);
                RoundPanel(alert, 6);
                pnlContent.Controls.Add(alert);
            }

            // ── Recent bookings mini-table ────────────────────────
            int tableY = availRooms == 0 ? 215 : 155;
            pnlContent.Controls.Add(
                MakeSectionLabel("Recent Bookings", 20, tableY));

            DataGridView dgv = MakeGrid(20, tableY + 30, 880, 320);
            pnlContent.Controls.Add(dgv);

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                    SELECT TOP 15
                           b.BookingId                        AS [ID],
                           u.UserName                         AS [Customer],
                           h.HotelName                        AS [Hotel],
                           r.RoomType                         AS [Room],
                           b.CheckIn                          AS [Check-in],
                           b.CheckOut                         AS [Check-out],
                           b.TotalPrice                       AS [Charged (৳)],
                           ISNULL(p.RefundAmount, 0)          AS [Refunded (৳)],
                           b.TotalPrice - ISNULL(p.RefundAmount, 0) AS [Net (৳)],
                           b.Status                           AS [Status]
                    FROM   Booking b
                    JOIN   Users   u ON b.CustomerId = u.UserId
                    JOIN   Room    r ON b.RoomId     = r.RoomId
                    JOIN   Hotel   h ON r.HotelId   = h.HotelId
                    LEFT JOIN Payment p ON p.BookingId = b.BookingId
                    WHERE  h.OwnerId = @Id
                    ORDER  BY b.BookingDate DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", SessionManager.UserId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgv.DataSource = dt;

                        // Format columns
                        if (dgv.Columns.Contains("Check-in"))
                            dgv.Columns["Check-in"].DefaultCellStyle.Format = "dd MMM yyyy";
                        if (dgv.Columns.Contains("Check-out"))
                            dgv.Columns["Check-out"].DefaultCellStyle.Format = "dd MMM yyyy";
                        if (dgv.Columns.Contains("Special Request"))
                        {
                            dgv.Columns["Special Request"].AutoSizeMode =
                                DataGridViewAutoSizeColumnMode.None;
                            dgv.Columns["Special Request"].Width = 200;
                        }

                        // Colour status column
                        dgv.CellFormatting += (s, ev) =>
                        {
                            if (ev.RowIndex < 0) return;
                            if (dgv.Columns[ev.ColumnIndex].Name == "Status")
                            {
                                string status = ev.Value?.ToString();
                                ev.CellStyle.ForeColor = status == "Confirmed"
                                    ? Color.FromArgb(29, 158, 117)
                                    : status == "Cancelled"
                                    ? Color.FromArgb(160, 45, 45)
                                    : Color.FromArgb(186, 117, 23);
                                ev.CellStyle.Font =
                                    new Font("Segoe UI", 9, FontStyle.Bold);
                            }
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading bookings: " + ex.Message);
            }
        }

        // ══════════════════════════════════════════════════════════
        //  PAGE 2 — MY HOTELS
        // ══════════════════════════════════════════════════════════
        private void ShowHotels()
        {
            ClearContent();

            // Toolbar
            Button btnAdd = MakeActionBtn("+ Add Hotel",
                Color.FromArgb(29, 158, 117), 20, 20);
            Button btnEdit = MakeActionBtn("✏ Edit",
                Color.FromArgb(83, 74, 183), 140, 20);
            Button btnDelete = MakeActionBtn("🗑 Delete",
                Color.FromArgb(160, 45, 45), 260, 20);
            Button btnRefresh = MakeActionBtn("↺ Refresh",
                Color.FromArgb(95, 94, 90), 380, 20);

            pnlContent.Controls.Add(btnAdd);
            pnlContent.Controls.Add(btnEdit);
            pnlContent.Controls.Add(btnDelete);
            pnlContent.Controls.Add(btnRefresh);

            DataGridView dgv = MakeGrid(20, 70, 880, 500);
            pnlContent.Controls.Add(dgv);

            Action loadHotels = () =>
            {
                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"
                        SELECT h.HotelId       AS [ID],
                               h.HotelName     AS [Hotel Name],
                               h.Location      AS [Location],
                               h.Description   AS [Description],
                               ISNULL(
                                 (SELECT CAST(AVG(CAST(rv.Rating AS FLOAT))
                                         AS DECIMAL(3,1))
                                  FROM Review rv WHERE rv.HotelId=h.HotelId
                                 ), 0)          AS [Avg Rating],
                               (SELECT COUNT(*) FROM Room r
                                WHERE r.HotelId=h.HotelId)
                                               AS [Total Rooms],
                               (SELECT COUNT(*) FROM Room r
                                WHERE r.HotelId=h.HotelId
                                  AND r.RoomStatus = 'Available')
                                               AS [Available],
                               (SELECT COUNT(*) FROM Room r
                                WHERE r.HotelId=h.HotelId
                                  AND r.RoomStatus = 'Reserved')
                                               AS [Reserved]
                        FROM   Hotel h
                        WHERE  h.OwnerId = @Id
                        ORDER  BY h.HotelName";

                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@Id", SessionManager.UserId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgv.DataSource = dt;
                        if (dgv.Columns.Contains("ID"))
                            dgv.Columns["ID"].Width = 40;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            };

            loadHotels();
            btnRefresh.Click += (s, e) => loadHotels();

            // ── ADD ───────────────────────────────────────────────
            btnAdd.Click += (s, e) =>
            {
                string name = Prompt("Hotel Name:");
                if (string.IsNullOrWhiteSpace(name)) return;
                string loc = Prompt("Location:");
                string desc = Prompt("Description:");

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"INSERT INTO Hotel
                                       (OwnerId,HotelName,Location,Description)
                                       VALUES(@OId,@N,@L,@D)";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@OId", SessionManager.UserId);
                            cmd.Parameters.AddWithValue("@N", name);
                            cmd.Parameters.AddWithValue("@L", loc);
                            cmd.Parameters.AddWithValue("@D", desc);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Hotel added successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadHotels();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };

            // ── EDIT ──────────────────────────────────────────────
            btnEdit.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a hotel to edit.");
                    return;
                }
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["ID"].Value);
                string name = Prompt("New Hotel Name:",
                    dgv.SelectedRows[0].Cells["Hotel Name"].Value.ToString());
                if (string.IsNullOrWhiteSpace(name)) return;
                string loc = Prompt("New Location:",
                    dgv.SelectedRows[0].Cells["Location"].Value.ToString());
                string desc = Prompt("New Description:",
                    dgv.SelectedRows[0].Cells["Description"].Value.ToString());

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"UPDATE Hotel
                                       SET HotelName=@N,Location=@L,Description=@D
                                       WHERE HotelId=@Id AND OwnerId=@OId";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@N", name);
                            cmd.Parameters.AddWithValue("@L", loc);
                            cmd.Parameters.AddWithValue("@D", desc);
                            cmd.Parameters.AddWithValue("@Id", id);
                            cmd.Parameters.AddWithValue("@OId", SessionManager.UserId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Hotel updated successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadHotels();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };

            // ── DELETE ────────────────────────────────────────────
            btnDelete.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a hotel to delete.");
                    return;
                }
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["ID"].Value);
                if (MessageBox.Show(
                    "Delete this hotel and ALL its rooms, staff, bookings and offers?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    != DialogResult.Yes) return;

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        // Delete in dependency order
                        foreach (string sql in new[]
                        {
                            "DELETE FROM Payment WHERE BookingId IN (SELECT BookingId FROM Booking b JOIN Room r ON b.RoomId=r.RoomId WHERE r.HotelId=@Id)",
                            "DELETE FROM Booking WHERE RoomId IN (SELECT RoomId FROM Room WHERE HotelId=@Id)",
                            "DELETE FROM Review  WHERE HotelId=@Id",
                            "DELETE FROM Offer   WHERE HotelId=@Id",
                            "DELETE FROM Staff   WHERE HotelId=@Id",
                            "DELETE FROM Room    WHERE HotelId=@Id",
                            "DELETE FROM Hotel   WHERE HotelId=@Id AND OwnerId=@OId"
                        })
                        {
                            using (SqlCommand cmd = new SqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", id);
                                cmd.Parameters.AddWithValue("@OId", SessionManager.UserId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    MessageBox.Show("Hotel deleted.",
                        "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadHotels();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };
        }

        // ══════════════════════════════════════════════════════════
        //  PAGE 3 — ROOMS
        // ══════════════════════════════════════════════════════════
        private void ShowRooms()
        {
            ClearContent();

            // Hotel selector
            Label lblHotel = new Label
            {
                Text = "Select Hotel:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(20, 26),
                AutoSize = true
            };
            ComboBox cmbHotel = new ComboBox
            {
                Size = new Size(260, 30),
                Location = new Point(110, 22),
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            pnlContent.Controls.Add(lblHotel);
            pnlContent.Controls.Add(cmbHotel);

            // Load owner's hotels into combo
            DataTable hotelTable = new DataTable();
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT HotelId, HotelName FROM Hotel WHERE OwnerId=@Id",
                        conn);
                    da.SelectCommand.Parameters.AddWithValue("@Id", SessionManager.UserId);
                    da.Fill(hotelTable);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            cmbHotel.DataSource = hotelTable;
            cmbHotel.DisplayMember = "HotelName";
            cmbHotel.ValueMember = "HotelId";

            // Toolbar
            Button btnAdd = MakeActionBtn("+ Add Room",
                Color.FromArgb(29, 158, 117), 390, 20);
            Button btnToggle = MakeActionBtn("⟳ Toggle Avail.",
                Color.FromArgb(83, 74, 183), 510, 20, 130);
            Button btnDelete = MakeActionBtn("🗑 Delete",
                Color.FromArgb(160, 45, 45), 650, 20);

            pnlContent.Controls.Add(btnAdd);
            pnlContent.Controls.Add(btnToggle);
            pnlContent.Controls.Add(btnDelete);

            DataGridView dgv = MakeGrid(20, 70, 880, 490);
            pnlContent.Controls.Add(dgv);

            Action loadRooms = () =>
            {
                if (cmbHotel.SelectedValue == null) return;
                int hotelId = Convert.ToInt32(cmbHotel.SelectedValue);
                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"
                        SELECT RoomId       AS [ID],
                               RoomType     AS [Type],
                               Price        AS [Price (৳)],
                               MaxGuests    AS [Max Guests],
                               Features     AS [Features],
                               RoomStatus   AS [Status]
                        FROM Room WHERE HotelId=@HId
                        ORDER BY RoomType";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@HId", hotelId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgv.DataSource = dt;

                        if (dgv.Columns.Contains("ID"))
                            dgv.Columns["ID"].Width = 40;

                        // Status colour
                        dgv.CellFormatting += (s, ev) =>
                        {
                            if (ev.RowIndex < 0) return;
                            if (dgv.Columns[ev.ColumnIndex].Name == "Status")
                            {
                                string st = ev.Value?.ToString();
                                ev.CellStyle.ForeColor =
                                    st == "Available" ? Color.FromArgb(29, 158, 117)  // green
                                  : st == "Reserved" ? Color.FromArgb(83, 74, 183)   // purple
                                                      : Color.FromArgb(160, 45, 45);  // red
                                ev.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                            }
                        };
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };

            cmbHotel.SelectedIndexChanged += (s, e) => loadRooms();
            if (cmbHotel.Items.Count > 0) loadRooms();

            // ── ADD ROOM ──────────────────────────────────────────
            btnAdd.Click += (s, e) =>
            {
                if (cmbHotel.SelectedValue == null) return;
                int hotelId = Convert.ToInt32(cmbHotel.SelectedValue);

                string type = PromptChoice("Room Type:", "Single", "Double", "Suite");
                if (type == null) return;
                string price = Prompt("Price per night (৳):");
                if (!decimal.TryParse(price, out decimal p)) { MessageBox.Show("Invalid price."); return; }
                string guests = Prompt("Max guests:");
                if (!int.TryParse(guests, out int g)) { MessageBox.Show("Invalid number."); return; }
                string feat = Prompt("Features (e.g. WiFi, AC):");

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"INSERT INTO Room
                                       (HotelId,RoomType,Price,MaxGuests,Features,IsAvailable)
                                       VALUES(@HId,@T,@P,@G,@F,1)";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@HId", hotelId);
                            cmd.Parameters.AddWithValue("@T", type);
                            cmd.Parameters.AddWithValue("@P", p);
                            cmd.Parameters.AddWithValue("@G", g);
                            cmd.Parameters.AddWithValue("@F", feat);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Room added!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadRooms();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };

            // ── TOGGLE AVAILABILITY ───────────────────────────────
            btnToggle.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0)
                { MessageBox.Show("Select a room first."); return; }

                int roomId = Convert.ToInt32(dgv.SelectedRows[0].Cells["ID"].Value);
                string curStatus = dgv.SelectedRows[0].Cells["Status"].Value?.ToString();

                // Cycle: Available → Reserved → Booked → Available
                // Owner can only manually set Available or Reserved
                // Booked is set automatically by customer booking
                string nextStatus = curStatus == "Available" ? "Reserved"
                                  : curStatus == "Reserved" ? "Available"
                                  : "Available"; // if Booked, owner can free it

                string confirm = nextStatus == "Reserved"
                    ? "Mark this room as Reserved? Customers will not be able to book it."
                    : "Mark this room as Available? Customers can now book it.";

                if (MessageBox.Show(confirm, "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    != DialogResult.Yes) return;

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE Room SET RoomStatus=@S WHERE RoomId=@Id", conn))
                        {
                            cmd.Parameters.AddWithValue("@S", nextStatus);
                            cmd.Parameters.AddWithValue("@Id", roomId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    loadRooms();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };

            // ── DELETE ROOM ───────────────────────────────────────
            btnDelete.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select a room first."); return;
                }
                int roomId = Convert.ToInt32(dgv.SelectedRows[0].Cells["ID"].Value);
                if (MessageBox.Show("Delete this room?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    != DialogResult.Yes) return;

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        foreach (string sql in new[]
                        {
                            "DELETE FROM Payment WHERE BookingId IN (SELECT BookingId FROM Booking WHERE RoomId=@Id)",
                            "DELETE FROM Booking WHERE RoomId=@Id",
                            "DELETE FROM Room    WHERE RoomId=@Id"
                        })
                        {
                            using (SqlCommand cmd = new SqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", roomId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    loadRooms();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };
        }

        // ══════════════════════════════════════════════════════════
        //  PAGE 4 — BOOKINGS
        // ══════════════════════════════════════════════════════════
        private void ShowBookings()
        {
            ClearContent();

            // Status filter
            Label lblFilter = new Label
            {
                Text = "Filter by Status:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(20, 26),
                AutoSize = true
            };
            ComboBox cmbStatus = new ComboBox
            {
                Size = new Size(160, 30),
                Location = new Point(140, 22),
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbStatus.Items.AddRange(new object[]
                { "All", "Confirmed", "Cancelled", "Completed" });
            cmbStatus.SelectedIndex = 0;

            Button btnCancel = MakeActionBtn("✕ Cancel Booking",
                Color.FromArgb(160, 45, 45), 320, 20, 140);
            Button btnComplete = MakeActionBtn("✓ Mark Complete",
                Color.FromArgb(29, 158, 117), 470, 20, 140);
            Button btnReject = MakeActionBtn("✕ Reject Booking",
                Color.FromArgb(83, 74, 183), 620, 20, 140);

            pnlContent.Controls.Add(btnReject);
            pnlContent.Controls.Add(lblFilter);
            pnlContent.Controls.Add(cmbStatus);
            pnlContent.Controls.Add(btnCancel);
            pnlContent.Controls.Add(btnComplete);

            DataGridView dgv = MakeGrid(20, 70, 880, 490);
            pnlContent.Controls.Add(dgv);

            Action loadBookings = () =>
            {
                string statusFilter = cmbStatus.SelectedItem?.ToString() ?? "All";
                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"
                        SELECT b.BookingId        AS [ID],
                               u.UserName         AS [Customer],
                               u.Phone            AS [Phone],
                               h.HotelName        AS [Hotel],
                               r.RoomType         AS [Room],
                               b.CheckIn          AS [Check-in],
                               b.CheckOut         AS [Check-out],
                               b.TotalPrice       AS [Total (৳)],
                               b.Status           AS [Status],
                               ISNULL(b.SpecialRequest, '—') AS [Special Request]
                        FROM   Booking b
                        JOIN   Users u  ON b.CustomerId=u.UserId
                        JOIN   Room  r  ON b.RoomId=r.RoomId
                        JOIN   Hotel h  ON r.HotelId=h.HotelId
                        WHERE  h.OwnerId=@Id
                          AND (@Status='All' OR b.Status=@Status)
                        ORDER BY b.BookingDate DESC";

                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@Id", SessionManager.UserId);
                        cmd.Parameters.AddWithValue("@Status", statusFilter);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgv.DataSource = dt;

                        if (dgv.Columns.Contains("Check-in"))
                            dgv.Columns["Check-in"].DefaultCellStyle.Format = "dd MMM yyyy";
                        if (dgv.Columns.Contains("Check-out"))
                            dgv.Columns["Check-out"].DefaultCellStyle.Format = "dd MMM yyyy";
                        if (dgv.Columns.Contains("ID"))
                            dgv.Columns["ID"].Width = 40;

                        dgv.CellFormatting += (s, ev) =>
                        {
                            if (ev.RowIndex < 0) return;
                            if (dgv.Columns[ev.ColumnIndex].Name == "Status")
                            {
                                string st = ev.Value?.ToString();
                                ev.CellStyle.ForeColor = st == "Confirmed"
                                    ? Color.FromArgb(29, 158, 117)
                                    : st == "Cancelled"
                                    ? Color.FromArgb(160, 45, 45)
                                    : Color.FromArgb(186, 117, 23);
                                ev.CellStyle.Font =
                                    new Font("Segoe UI", 9, FontStyle.Bold);
                            }
                        };
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };

            cmbStatus.SelectedIndexChanged += (s, e) => loadBookings();
            loadBookings();

            // Update booking status helper
            Action<string> updateStatus = (newStatus) =>
            {
                if (dgv.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select a booking first."); return;
                }
                int bookingId = Convert.ToInt32(
                    dgv.SelectedRows[0].Cells["ID"].Value);
                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"UPDATE Booking
                                       SET Status=@S WHERE BookingId=@Id";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@S", newStatus);
                            cmd.Parameters.AddWithValue("@Id", bookingId);
                            cmd.ExecuteNonQuery();
                        }

                        // If cancelling, free the room
                        if (newStatus == "Cancelled")
                        {
                            int roomId = Convert.ToInt32(
                                dgv.SelectedRows[0].Cells["Room"].Value == null
                                ? 0
                                : dgv.Tag ?? 0);

                            string freeRoom = @"
                                UPDATE Room SET IsAvailable=1
                                WHERE RoomId=(
                                    SELECT RoomId FROM Booking WHERE BookingId=@Id)";
                            using (SqlCommand cmd2 = new SqlCommand(freeRoom, conn))
                            {
                                cmd2.Parameters.AddWithValue("@Id", bookingId);
                                cmd2.ExecuteNonQuery();
                            }
                        }
                    }
                    loadBookings();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };

            btnCancel.Click += (s, e) => updateStatus("Cancelled");
            btnComplete.Click += (s, e) => updateStatus("Completed");
            btnReject.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select a booking first."); return;
                }

                string currentStatus = dgv.SelectedRows[0]
                    .Cells["Status"].Value?.ToString();

                if (currentStatus != "Confirmed")
                {
                    MessageBox.Show(
                        "Only Confirmed bookings can be rejected.",
                        "Cannot Reject",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int bookingId = Convert.ToInt32(
                    dgv.SelectedRows[0].Cells["ID"].Value);
                string customer = dgv.SelectedRows[0]
                    .Cells["Customer"].Value?.ToString();
                decimal totalPaid = Convert.ToDecimal(
                    dgv.SelectedRows[0].Cells["Total (৳)"].Value);

                if (MessageBox.Show(
                    $"Reject booking for {customer}?\n\n" +
                    $"The customer will receive a FULL refund of ৳ {totalPaid:N0}.\n" +
                    "This action cannot be undone.",
                    "Confirm Rejection",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    != DialogResult.Yes) return;

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        using (SqlTransaction trans = conn.BeginTransaction())
                        {
                            try
                            {
                                // 1. Mark booking as Rejected
                                using (SqlCommand cmd = new SqlCommand(
                                    "UPDATE Booking SET Status='Rejected' WHERE BookingId=@Id",
                                    conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@Id", bookingId);
                                    cmd.ExecuteNonQuery();
                                }

                                // 2. Full refund — RefundAmount = Amount paid
                                using (SqlCommand cmd = new SqlCommand(
                                    @"UPDATE Payment
                          SET RefundAmount = Amount,
                              RefundNote   = 'Owner rejected booking — full refund'
                          WHERE BookingId  = @Id",
                                    conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@Id", bookingId);
                                    cmd.ExecuteNonQuery();
                                }

                                // 3. Free the room
                                using (SqlCommand cmd = new SqlCommand(
                                    @"UPDATE Room SET RoomStatus = 'Available'
                          WHERE RoomId = (
                              SELECT RoomId FROM Booking WHERE BookingId=@Id)",
                                    conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@Id", bookingId);
                                    cmd.ExecuteNonQuery();
                                }

                                trans.Commit();

                                MessageBox.Show(
                                    $"Booking rejected.\n" +
                                    $"Full refund of ৳ {totalPaid:N0} issued to {customer}.",
                                    "Booking Rejected",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                                loadBookings();
                            }
                            catch
                            {
                                trans.Rollback();
                                throw;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }

        // ══════════════════════════════════════════════════════════
        //  PAGE 5 — STAFF
        // ══════════════════════════════════════════════════════════
        private void ShowStaff()
        {
            ClearContent();

            Label lblHotel = new Label
            {
                Text = "Select Hotel:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(20, 26),
                AutoSize = true
            };
            ComboBox cmbHotel = new ComboBox
            {
                Size = new Size(240, 30),
                Location = new Point(110, 22),
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };

            DataTable hotelTable = new DataTable();
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT HotelId, HotelName FROM Hotel WHERE OwnerId=@Id",
                        conn);
                    da.SelectCommand.Parameters.AddWithValue("@Id", SessionManager.UserId);
                    da.Fill(hotelTable);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            cmbHotel.DataSource = hotelTable;
            cmbHotel.DisplayMember = "HotelName";
            cmbHotel.ValueMember = "HotelId";

            Button btnAdd = MakeActionBtn("+ Add Staff",
                Color.FromArgb(29, 158, 117), 370, 20);
            Button btnToggle = MakeActionBtn("⟳ Toggle Avail.",
                Color.FromArgb(83, 74, 183), 490, 20, 130);
            Button btnDelete = MakeActionBtn("🗑 Remove",
                Color.FromArgb(160, 45, 45), 630, 20);

            pnlContent.Controls.AddRange(new Control[]
            { lblHotel, cmbHotel, btnAdd, btnToggle, btnDelete });

            DataGridView dgv = MakeGrid(20, 70, 880, 490);
            pnlContent.Controls.Add(dgv);

            Action loadStaff = () =>
            {
                if (cmbHotel.SelectedValue == null) return;
                int hotelId = Convert.ToInt32(cmbHotel.SelectedValue);
                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"
                            SELECT StaffId    AS [ID],
                                   StaffName  AS [Name],
                                   Role       AS [Role],
                                   Phone      AS [Phone],
                                   Shift      AS [Shift],
                                   CASE IsAvailable
                                        WHEN 1 THEN 'On Duty'
                                        ELSE 'Off Duty' END AS [Status]
                            FROM Staff WHERE HotelId=@HId
                            ORDER BY StaffName";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@HId", hotelId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgv.DataSource = dt;

                        if (dgv.Columns.Contains("ID"))
                            dgv.Columns["ID"].Width = 40;

                        dgv.CellFormatting += (s, ev) =>
                        {
                            if (ev.RowIndex < 0) return;
                            if (dgv.Columns[ev.ColumnIndex].Name == "Status")
                            {
                                ev.CellStyle.ForeColor =
                                    ev.Value?.ToString() == "On Duty"
                                    ? Color.FromArgb(29, 158, 117)
                                    : Color.FromArgb(160, 45, 45);
                                ev.CellStyle.Font =
                                    new Font("Segoe UI", 9, FontStyle.Bold);
                            }
                        };
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };

            cmbHotel.SelectedIndexChanged += (s, e) => loadStaff();
            if (cmbHotel.Items.Count > 0) loadStaff();

            btnAdd.Click += (s, e) =>
            {
                if (cmbHotel.SelectedValue == null) return;
                int hotelId = Convert.ToInt32(cmbHotel.SelectedValue);
                string name = Prompt("Staff Name:");
                if (string.IsNullOrWhiteSpace(name)) return;
                string role = PromptChoice("Role:",
                    "Receptionist", "Cleaner", "Security", "Manager", "Cook");
                if (role == null) return;
                string phone = Prompt("Phone:");
                string shift = PromptChoice("Shift:", "Morning", "Evening", "Night");
                if (shift == null) return;

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"INSERT INTO Staff
                                       (HotelId,StaffName,Role,Phone,Shift,IsAvailable)
                                       VALUES(@H,@N,@R,@Ph,@S,1)";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@H", hotelId);
                            cmd.Parameters.AddWithValue("@N", name);
                            cmd.Parameters.AddWithValue("@R", role);
                            cmd.Parameters.AddWithValue("@Ph", phone);
                            cmd.Parameters.AddWithValue("@S", shift);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Staff added!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadStaff();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };

            btnToggle.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0)
                { MessageBox.Show("Select a staff member first."); return; }
                int staffId = Convert.ToInt32(dgv.SelectedRows[0].Cells["ID"].Value);
                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE Staff SET IsAvailable=1-IsAvailable WHERE StaffId=@Id",
                            conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", staffId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    loadStaff();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };

            btnDelete.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0)
                { MessageBox.Show("Select a staff member first."); return; }
                int staffId = Convert.ToInt32(dgv.SelectedRows[0].Cells["ID"].Value);
                if (MessageBox.Show("Remove this staff member?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    != DialogResult.Yes) return;
                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(
                            "DELETE FROM Staff WHERE StaffId=@Id", conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", staffId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    loadStaff();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };
        }

        // ══════════════════════════════════════════════════════════
        //  PAGE 6 — EARNINGS
        // ══════════════════════════════════════════════════════════
        private void ShowEarnings()
        {
            ClearContent();

            // Date range filter
            Label lblFrom = new Label
            {
                Text = "From:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(20, 26),
                AutoSize = true
            };
            DateTimePicker dtpFrom = new DateTimePicker
            {
                Size = new Size(150, 30),
                Location = new Point(65, 22),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddMonths(-1)
            };
            Label lblTo = new Label
            {
                Text = "To:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(228, 26),
                AutoSize = true
            };
            DateTimePicker dtpTo = new DateTimePicker
            {
                Size = new Size(150, 30),
                Location = new Point(255, 22),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            Button btnFilter = MakeActionBtn("Apply Filter",
                Color.FromArgb(29, 158, 117), 418, 20, 110);

            // Total earned label
            Label lblTotal = new Label
            {
                Text = "Total: ৳ 0",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(29, 158, 117),
                Location = new Point(680, 24),
                AutoSize = true
            };

            pnlContent.Controls.AddRange(new Control[]
            { lblFrom, dtpFrom, lblTo, dtpTo, btnFilter, lblTotal });

            DataGridView dgv = MakeGrid(20, 70, 880, 490);
            pnlContent.Controls.Add(dgv);

            Action loadEarnings = () =>
            {
                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"
                        SELECT p.PaymentId       AS [Payment ID],
                               u.UserName        AS [Customer],
                               h.HotelName       AS [Hotel],
                               r.RoomType        AS [Room],
                               b.CheckIn         AS [Check-in],
                               b.CheckOut        AS [Check-out],
                               p.Method          AS [Method],
                               p.Amount          AS [Charged (৳)],
                               p.RefundAmount    AS [Refunded (৳)],
                               p.Amount - p.RefundAmount AS [Net (৳)],
                               p.RefundNote      AS [Refund Policy],
                               p.PaymentDate     AS [Date]
                        FROM   Payment p
                        JOIN   Booking b ON p.BookingId=b.BookingId
                        JOIN   Users   u ON b.CustomerId=u.UserId
                        JOIN   Room    r ON b.RoomId=r.RoomId
                        JOIN   Hotel   h ON r.HotelId=h.HotelId
                        WHERE  h.OwnerId=@Id
                          AND  p.PaymentDate BETWEEN @From AND @To
                        ORDER  BY p.PaymentDate DESC";

                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@Id", SessionManager.UserId);
                        cmd.Parameters.AddWithValue("@From", dtpFrom.Value.Date);
                        cmd.Parameters.AddWithValue("@To", dtpTo.Value.Date);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgv.DataSource = dt;

                        if (dgv.Columns.Contains("Check-in"))
                            dgv.Columns["Check-in"].DefaultCellStyle.Format = "dd MMM yyyy";
                        if (dgv.Columns.Contains("Check-out"))
                            dgv.Columns["Check-out"].DefaultCellStyle.Format = "dd MMM yyyy";
                        if (dgv.Columns.Contains("Date"))
                            dgv.Columns["Date"].DefaultCellStyle.Format = "dd MMM yyyy";

                        // Sum total
                        decimal total = 0;
                        foreach (DataRow row in dt.Rows)
                            total += Convert.ToDecimal(row["Net (৳)"]);
                        lblTotal.Text = $"Net Earned: ৳ {total:N0}";
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };

            btnFilter.Click += (s, e) =>
            {
                if (dtpFrom.Value > dtpTo.Value)
                {
                    MessageBox.Show("From date must be before To date.",
                        "Filter Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                loadEarnings();
            };

            loadEarnings();
        }

        private void btnNavOffers_Click(object s, EventArgs e)
        {
            SetActiveNav(btnNavOffers);
            lblPageTitle.Text = "Offers & Discounts";
            ShowOffers();
        }

        private void btnNavReviews_Click(object s, EventArgs e)
        {
            SetActiveNav(btnNavReviews);
            lblPageTitle.Text = "Guest Reviews";
            ShowReviews();
        }

        // ══════════════════════════════════════════════════════════
        //  PAGE 7 — OFFERS & DISCOUNTS
        // ══════════════════════════════════════════════════════════
        private void ShowOffers()
        {
            ClearContent();

            // Hotel selector
            Label lblHotel = new Label
            {
                Text = "Select Hotel:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(20, 26),
                AutoSize = true
            };
            ComboBox cmbHotel = new ComboBox
            {
                Size = new Size(260, 30),
                Location = new Point(110, 22),
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };

            DataTable hotelTable = new DataTable();
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT HotelId, HotelName FROM Hotel WHERE OwnerId=@Id",
                        conn);
                    da.SelectCommand.Parameters.AddWithValue("@Id",
                        SessionManager.UserId);
                    da.Fill(hotelTable);
                }
            }
            catch { }

            cmbHotel.DataSource = hotelTable;
            cmbHotel.DisplayMember = "HotelName";
            cmbHotel.ValueMember = "HotelId";

            Button btnAdd = MakeActionBtn("+ Add Offer",
                Color.FromArgb(29, 158, 117), 390, 20);
            Button btnEdit = MakeActionBtn("✏ Edit",
                Color.FromArgb(83, 74, 183), 510, 20);
            Button btnDelete = MakeActionBtn("🗑 Delete",
                Color.FromArgb(160, 45, 45), 630, 20);

            pnlContent.Controls.AddRange(new Control[]
                { lblHotel, cmbHotel, btnAdd, btnEdit, btnDelete });

            DataGridView dgv = MakeGrid(20, 70, 880, 490);
            pnlContent.Controls.Add(dgv);

            Action loadOffers = () =>
            {
                if (cmbHotel.SelectedValue == null) return;
                int hotelId = Convert.ToInt32(cmbHotel.SelectedValue);
                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"
                    SELECT  OfferId             AS [ID],
                            DiscountPercent     AS [Discount %],
                            StartDate           AS [Start Date],
                            EndDate             AS [End Date],
                            Description         AS [Description],
                            CASE
                                WHEN GETDATE() BETWEEN StartDate AND EndDate
                                THEN 'Active'
                                WHEN GETDATE() < StartDate
                                THEN 'Upcoming'
                                ELSE 'Expired'
                            END                 AS [Status]
                    FROM    Offer
                    WHERE   HotelId = @HId
                    ORDER   BY StartDate DESC";

                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@HId", hotelId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgv.DataSource = dt;

                        if (dgv.Columns.Contains("ID"))
                            dgv.Columns["ID"].Width = 40;
                        if (dgv.Columns.Contains("Start Date"))
                            dgv.Columns["Start Date"].DefaultCellStyle.Format =
                                "dd MMM yyyy";
                        if (dgv.Columns.Contains("End Date"))
                            dgv.Columns["End Date"].DefaultCellStyle.Format =
                                "dd MMM yyyy";

                        // Status colour
                        dgv.CellFormatting += (s, ev) =>
                        {
                            if (ev.RowIndex < 0) return;
                            if (dgv.Columns[ev.ColumnIndex].Name != "Status") return;
                            string st = ev.Value?.ToString();
                            ev.CellStyle.ForeColor =
                                st == "Active" ? Color.FromArgb(29, 158, 117)
                              : st == "Upcoming" ? Color.FromArgb(83, 74, 183)
                                                 : Color.FromArgb(136, 135, 128);
                            ev.CellStyle.Font =
                                new Font("Segoe UI", 9, FontStyle.Bold);
                        };
                    }
                }
                catch (Exception ex)
                { MessageBox.Show("Error: " + ex.Message); }
            };

            cmbHotel.SelectedIndexChanged += (s, e) => loadOffers();
            if (cmbHotel.Items.Count > 0) loadOffers();

            // ── ADD OFFER ─────────────────────────────────────────────
            btnAdd.Click += (s, e) =>
            {
                if (cmbHotel.SelectedValue == null) return;
                int hotelId = Convert.ToInt32(cmbHotel.SelectedValue);

                string discStr = Prompt("Discount percentage (e.g. 15):");
                if (!double.TryParse(discStr, out double disc) ||
                    disc <= 0 || disc > 100)
                {
                    MessageBox.Show("Enter a valid discount between 1 and 100.");
                    return;
                }

                string desc = Prompt("Offer description:");
                if (string.IsNullOrWhiteSpace(desc)) return;

                // Date picker dialog
                DateTime start, end;
                if (!PickDateRange(out start, out end)) return;

                if (end <= start)
                {
                    MessageBox.Show("End date must be after start date.");
                    return;
                }

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"
                    INSERT INTO Offer
                        (HotelId, DiscountPercent, StartDate,
                         EndDate, Description)
                    VALUES
                        (@HId, @D, @S, @E, @Desc)";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@HId", hotelId);
                            cmd.Parameters.AddWithValue("@D", disc);
                            cmd.Parameters.AddWithValue("@S", start.Date);
                            cmd.Parameters.AddWithValue("@E", end.Date);
                            cmd.Parameters.AddWithValue("@Desc", desc);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Offer added successfully!",
                        "Success", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    loadOffers();
                }
                catch (Exception ex)
                { MessageBox.Show("Error: " + ex.Message); }
            };

            // ── EDIT OFFER ────────────────────────────────────────────
            btnEdit.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0)
                { MessageBox.Show("Select an offer to edit."); return; }

                int offerId = Convert.ToInt32(
                    dgv.SelectedRows[0].Cells["ID"].Value);
                double curDisc = Convert.ToDouble(
                    dgv.SelectedRows[0].Cells["Discount %"].Value);
                string curDesc = dgv.SelectedRows[0]
                    .Cells["Description"].Value?.ToString();

                string discStr = Prompt("New discount %:", curDisc.ToString());
                if (!double.TryParse(discStr, out double disc) ||
                    disc <= 0 || disc > 100)
                {
                    MessageBox.Show("Enter a valid discount between 1 and 100.");
                    return;
                }

                string desc = Prompt("New description:", curDesc);
                if (string.IsNullOrWhiteSpace(desc)) return;

                DateTime start, end;
                if (!PickDateRange(out start, out end)) return;

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"
                    UPDATE Offer
                    SET DiscountPercent = @D,
                        StartDate       = @S,
                        EndDate         = @E,
                        Description     = @Desc
                    WHERE OfferId = @Id";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@D", disc);
                            cmd.Parameters.AddWithValue("@S", start.Date);
                            cmd.Parameters.AddWithValue("@E", end.Date);
                            cmd.Parameters.AddWithValue("@Desc", desc);
                            cmd.Parameters.AddWithValue("@Id", offerId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Offer updated!",
                        "Success", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    loadOffers();
                }
                catch (Exception ex)
                { MessageBox.Show("Error: " + ex.Message); }
            };

            // ── DELETE OFFER ──────────────────────────────────────────
            btnDelete.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0)
                { MessageBox.Show("Select an offer to delete."); return; }

                int offerId = Convert.ToInt32(
                    dgv.SelectedRows[0].Cells["ID"].Value);

                if (MessageBox.Show("Delete this offer?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    != DialogResult.Yes) return;

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(
                            "DELETE FROM Offer WHERE OfferId=@Id", conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", offerId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    loadOffers();
                }
                catch (Exception ex)
                { MessageBox.Show("Error: " + ex.Message); }
            };
        }

        // ══════════════════════════════════════════════════════════
        //  PAGE 8 — GUEST REVIEWS
        // ══════════════════════════════════════════════════════════
        private void ShowReviews()
        {
            ClearContent();

            // Hotel selector
            Label lblHotel = new Label
            {
                Text = "Select Hotel:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(20, 26),
                AutoSize = true
            };
            ComboBox cmbHotel = new ComboBox
            {
                Size = new Size(260, 30),
                Location = new Point(110, 22),
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };

            // Average rating label
            Label lblAvg = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(186, 117, 23),
                Location = new Point(390, 24),
                AutoSize = true
            };

            DataTable hotelTable = new DataTable();
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT HotelId, HotelName FROM Hotel WHERE OwnerId=@Id",
                        conn);
                    da.SelectCommand.Parameters.AddWithValue("@Id",
                        SessionManager.UserId);
                    da.Fill(hotelTable);
                }
            }
            catch { }

            cmbHotel.DataSource = hotelTable;
            cmbHotel.DisplayMember = "HotelName";
            cmbHotel.ValueMember = "HotelId";

            pnlContent.Controls.Add(lblHotel);
            pnlContent.Controls.Add(cmbHotel);
            pnlContent.Controls.Add(lblAvg);

            DataGridView dgv = MakeGrid(20, 70, 880, 500);
            pnlContent.Controls.Add(dgv);

            Action loadReviews = () =>
            {
                if (cmbHotel.SelectedValue == null) return;
                int hotelId = Convert.ToInt32(cmbHotel.SelectedValue);

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();

                        // Load average
                        using (SqlCommand cmd = new SqlCommand(
                            @"SELECT ISNULL(AVG(CAST(Rating AS FLOAT)),0) AS Avg,
                             COUNT(*) AS Total
                      FROM Review WHERE HotelId=@HId", conn))
                        {
                            cmd.Parameters.AddWithValue("@HId", hotelId);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    double avg = Convert.ToDouble(r["Avg"]);
                                    int total = Convert.ToInt32(r["Total"]);
                                    lblAvg.Text = total == 0
                                        ? "No reviews yet"
                                        : $"★ {avg:F1}  average  ·  {total} review(s)";
                                }
                            }
                        }

                        // Load reviews
                        string sql = @"
                    SELECT  rv.ReviewId         AS [ID],
                            u.UserName          AS [Guest],
                            rv.Rating           AS [Rating],
                            rv.Comment          AS [Comment],
                            rv.ReviewDate       AS [Date]
                    FROM    Review rv
                    JOIN    Users  u ON rv.CustomerId = u.UserId
                    WHERE   rv.HotelId = @HId
                    ORDER   BY rv.ReviewDate DESC";

                        SqlCommand cmd2 = new SqlCommand(sql, conn);
                        cmd2.Parameters.AddWithValue("@HId", hotelId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd2);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgv.DataSource = dt;

                        if (dgv.Columns.Contains("ID"))
                            dgv.Columns["ID"].Width = 40;
                        if (dgv.Columns.Contains("Date"))
                            dgv.Columns["Date"].DefaultCellStyle.Format =
                                "dd MMM yyyy";
                        if (dgv.Columns.Contains("Rating"))
                            dgv.Columns["Rating"].Width = 60;
                        if (dgv.Columns.Contains("Comment"))
                        {
                            dgv.Columns["Comment"].AutoSizeMode =
                                DataGridViewAutoSizeColumnMode.None;
                            dgv.Columns["Comment"].Width = 380;
                        }

                        // Star colour on Rating column
                        dgv.CellFormatting += (s, ev) =>
                        {
                            if (ev.RowIndex < 0) return;
                            if (dgv.Columns[ev.ColumnIndex].Name != "Rating") return;
                            if (ev.Value == null || ev.Value == DBNull.Value) return;

                            if (!int.TryParse(ev.Value.ToString(), out int rating))
                                return;

                            ev.CellStyle.ForeColor =
                                rating >= 4 ? Color.FromArgb(29, 158, 117)
                              : rating == 3 ? Color.FromArgb(186, 117, 23)
                                            : Color.FromArgb(160, 45, 45);

                            ev.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            ev.Value = new string('★', rating) +
                                       new string('☆', 5 - rating);

                            ev.FormattingApplied = true;
                        };
                    }
                }
                catch (Exception ex)
                { MessageBox.Show("Error: " + ex.Message); }
            };

            cmbHotel.SelectedIndexChanged += (s, e) => loadReviews();
            if (cmbHotel.Items.Count > 0) loadReviews();
        }

        private void btnNavProfile_Click(object sender, EventArgs e)
        {
            frmOwnerProfile profile = new frmOwnerProfile();
            profile.ShowDialog(this);

            // Refresh name in sidebar if it changed
            lblOwnerName.Text = SessionManager.UserName;
        }

        // ══════════════════════════════════════════════════════════
        //  UTILITY — Exec helper and Prompt dialogs
        // ══════════════════════════════════════════════════════════
        private void Exec(SqlConnection conn, string sql,
                          Action<SqlCommand> action, int userId)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Id", userId);
                action(cmd);
            }
        }

        // Simple one-line input dialog
        private string Prompt(string message, string defaultValue = "")
        {
            Form dlg = new Form
            {
                Width = 400,
                Height = 160,
                Text = "Input",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                Font = new Font("Segoe UI", 9)
            };
            Label lbl = new Label
            { Text = message, Location = new Point(14, 14), AutoSize = true };
            TextBox tb = new TextBox
            {
                Text = defaultValue,
                Location = new Point(14, 36),
                Size = new Size(356, 26),
                BorderStyle = BorderStyle.FixedSingle
            };
            Button ok = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(214, 76),
                Size = new Size(75, 28),
                BackColor = Color.FromArgb(29, 158, 117),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            ok.FlatAppearance.BorderSize = 0;
            Button cancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(296, 76),
                Size = new Size(75, 28),
                FlatStyle = FlatStyle.Flat
            };
            dlg.Controls.AddRange(new Control[] { lbl, tb, ok, cancel });
            dlg.AcceptButton = ok;
            dlg.CancelButton = cancel;
            return dlg.ShowDialog() == DialogResult.OK ? tb.Text.Trim() : null;
        }

        // Choice dialog (radio-style via ComboBox)
        private string PromptChoice(string message, params string[] options)
        {
            Form dlg = new Form
            {
                Width = 340,
                Height = 160,
                Text = "Select",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                Font = new Font("Segoe UI", 9)
            };
            Label lbl = new Label
            { Text = message, Location = new Point(14, 14), AutoSize = true };
            ComboBox cmb = new ComboBox
            {
                Location = new Point(14, 36),
                Size = new Size(296, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmb.Items.AddRange(options);
            cmb.SelectedIndex = 0;
            Button ok = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(154, 76),
                Size = new Size(75, 28),
                BackColor = Color.FromArgb(29, 158, 117),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            ok.FlatAppearance.BorderSize = 0;
            Button cancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(236, 76),
                Size = new Size(75, 28),
                FlatStyle = FlatStyle.Flat
            };
            dlg.Controls.AddRange(new Control[] { lbl, cmb, ok, cancel });
            dlg.AcceptButton = ok;
            return dlg.ShowDialog() == DialogResult.OK
                ? cmb.SelectedItem.ToString() : null;
        }

        private bool PickDateRange(out DateTime start, out DateTime end)
        {
            start = DateTime.Today;
            end = DateTime.Today.AddDays(30);

            Form dlg = new Form
            {
                Text = "Select Date Range",
                Size = new Size(340, 200),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                Font = new Font("Segoe UI", 9),
                BackColor = Color.White
            };

            Label lblStart = new Label
            {
                Text = "Start Date:",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65)
            };
            DateTimePicker dtpStart = new DateTimePicker
            {
                Location = new Point(110, 16),
                Size = new Size(180, 28),
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                Value = DateTime.Today
            };

            Label lblEnd = new Label
            {
                Text = "End Date:",
                Location = new Point(20, 60),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65)
            };
            DateTimePicker dtpEnd = new DateTimePicker
            {
                Location = new Point(110, 56),
                Size = new Size(180, 28),
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today.AddDays(1),
                Value = DateTime.Today.AddDays(30)
            };

            Button ok = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(130, 106),
                Size = new Size(80, 32),
                BackColor = Color.FromArgb(29, 158, 117),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            ok.FlatAppearance.BorderSize = 0;

            Button cancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(220, 106),
                Size = new Size(80, 32),
                FlatStyle = FlatStyle.Flat
            };

            dlg.Controls.AddRange(new Control[]
                { lblStart, dtpStart, lblEnd, dtpEnd, ok, cancel });
            dlg.AcceptButton = ok;
            dlg.CancelButton = cancel;

            if (dlg.ShowDialog() != DialogResult.OK) return false;

            start = dtpStart.Value.Date;
            end = dtpEnd.Value.Date;
            return true;
        }
    }
}