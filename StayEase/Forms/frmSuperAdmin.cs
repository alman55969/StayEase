using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using StayEase.Helpers;

namespace StayEase.Forms
{
    public partial class frmSuperAdmin : Form
    {
        private Button _activeNav = null;

        public frmSuperAdmin()
        {
            InitializeComponent();
        }

        // ── On Load ───────────────────────────────────────────────
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            lblAdminName.Text = SessionManager.UserName;
            lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");

            pnlHeader.Paint += (s, pe) =>
                pe.Graphics.DrawLine(
                    new Pen(Color.FromArgb(220, 220, 218), 1),
                    0, pnlHeader.Height - 1,
                    pnlHeader.Width, pnlHeader.Height - 1);

            SetActiveNav(btnNavDashboard);
            ShowDashboard();
        }

        // ── Sidebar highlight ─────────────────────────────────────
        private void SetActiveNav(Button btn)
        {
            if (_activeNav != null)
                _activeNav.BackColor = Color.FromArgb(26, 26, 24);
            _activeNav = btn;
            _activeNav.BackColor = Color.FromArgb(29, 158, 117);
        }

        // ══════════════════════════════════════════════════════════
        //  NAV CLICKS
        // ══════════════════════════════════════════════════════════
        private void btnNavDashboard_Click(object s, EventArgs e)
        {
            SetActiveNav(btnNavDashboard);
            lblPageTitle.Text = "Platform Overview";
            ShowDashboard();
        }

        private void btnNavOwners_Click(object s, EventArgs e)
        {
            SetActiveNav(btnNavOwners);
            lblPageTitle.Text = "Manage Owners";
            ShowOwners();
        }

        private void btnNavCustomers_Click(object s, EventArgs e)
        {
            SetActiveNav(btnNavCustomers);
            lblPageTitle.Text = "Manage Customers";
            ShowCustomers();
        }

        private void btnNavBookings_Click(object s, EventArgs e)
        {
            SetActiveNav(btnNavBookings);
            lblPageTitle.Text = "All Bookings";
            ShowAllBookings();
        }

        private void btnNavAnalytics_Click(object s, EventArgs e)
        {
            SetActiveNav(btnNavAnalytics);
            lblPageTitle.Text = "Platform Analytics";
            ShowAnalytics();
        }

        private void btnLogout_Click(object s, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?",
                "Logout", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SessionManager.Clear();
                this.Hide();
                new frmLogin().Show();
            }
        }

        // ══════════════════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════════════════
        private void ClearContent()
        {
            pnlContent.Controls.Clear();
            pnlContent.AutoScrollPosition = new Point(0, 0);
        }

        private Panel MakeStatCard(string title, string value,
            string subtitle, Color accent, int x, int y)
        {
            Panel card = new Panel
            {
                Size = new Size(200, 110),
                Location = new Point(x, y),
                BackColor = Color.White
            };
            RoundPanel(card, 10);

            card.Controls.Add(new Panel
            {
                Size = new Size(200, 5),
                Location = new Point(0, 0),
                BackColor = accent
            });
            card.Controls.Add(new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(136, 135, 128),
                Location = new Point(14, 16),
                AutoSize = true
            });
            card.Controls.Add(new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = accent,
                Location = new Point(12, 36),
                AutoSize = true
            });
            card.Controls.Add(new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = Color.FromArgb(136, 135, 128),
                Location = new Point(14, 84),
                AutoSize = true
            });
            return card;
        }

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

            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(26, 26, 24);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(4, 0, 0, 0);
            dgv.ColumnHeadersHeight = 38;
            dgv.EnableHeadersVisualStyles = false;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor =
                Color.FromArgb(44, 44, 42);
            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(29, 158, 117);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding =
                new Padding(4, 4, 0, 4);
            dgv.RowTemplate.Height = 36;
            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 252, 248);

            return dgv;
        }

        private Button MakeActionBtn(string text, Color bg,
            int x, int y, int w = 120)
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

        private Label MakeSectionLabel(string text, int x, int y)
            => new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 44, 42),
                Location = new Point(x, y),
                AutoSize = true
            };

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
        //  PAGE 1 — DASHBOARD OVERVIEW
        // ══════════════════════════════════════════════════════════
        private void ShowDashboard()
        {
            ClearContent();

            int totalOwners = 0, totalCustomers = 0;
            int totalHotels = 0, totalRooms = 0;
            int totalBookings = 0, todayBookings = 0;
            decimal totalRevenue = 0;

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    void Q(string sql, Action<SqlCommand> act)
                    {
                        using (var cmd = new SqlCommand(sql, conn)) act(cmd);
                    }

                    Q("SELECT COUNT(*) FROM Users WHERE Role='Owner'",
                        c => totalOwners = (int)c.ExecuteScalar());
                    Q("SELECT COUNT(*) FROM Users WHERE Role='Customer'",
                        c => totalCustomers = (int)c.ExecuteScalar());
                    Q("SELECT COUNT(*) FROM Hotel",
                        c => totalHotels = (int)c.ExecuteScalar());
                    Q("SELECT COUNT(*) FROM Room",
                        c => totalRooms = (int)c.ExecuteScalar());
                    Q("SELECT COUNT(*) FROM Booking",
                        c => totalBookings = (int)c.ExecuteScalar());
                    Q(@"SELECT COUNT(*) FROM Booking
                        WHERE CAST(BookingDate AS DATE)=CAST(GETDATE() AS DATE)",
                        c => todayBookings = (int)c.ExecuteScalar());
                    Q(@"SELECT ISNULL(SUM(Amount-RefundAmount),0) FROM Payment",
                        c => totalRevenue = (decimal)c.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message); return;
            }

            // ── Stat cards ────────────────────────────────────────
            int cy = 24;
            pnlContent.Controls.Add(MakeStatCard("Owners",
                totalOwners.ToString(), "registered on platform",
                Color.FromArgb(29, 158, 117), 20, cy));
            pnlContent.Controls.Add(MakeStatCard("Customers",
                totalCustomers.ToString(), "registered accounts",
                Color.FromArgb(83, 74, 183), 240, cy));
            pnlContent.Controls.Add(MakeStatCard("Total Hotels",
                totalHotels.ToString(), $"{totalRooms} rooms total",
                Color.FromArgb(186, 117, 23), 460, cy));
            pnlContent.Controls.Add(MakeStatCard("Platform Revenue",
                $"৳{totalRevenue:N0}", $"{totalBookings} bookings total",
                Color.FromArgb(209, 90, 48), 680, cy));

            // ── Today bookings alert ──────────────────────────────
            if (todayBookings > 0)
            {
                Panel alert = new Panel
                {
                    Size = new Size(870, 40),
                    Location = new Point(20, 154),
                    BackColor = Color.FromArgb(225, 245, 238)
                };
                RoundPanel(alert, 6);
                alert.Controls.Add(new Label
                {
                    Text = $"🟢  {todayBookings} new booking(s) made today " +
                                "across the platform.",
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(15, 110, 86),
                    Location = new Point(14, 11),
                    AutoSize = true
                });
                pnlContent.Controls.Add(alert);
            }

            // ── Recent bookings across all hotels ─────────────────
            int tableY = todayBookings > 0 ? 214 : 154;
            pnlContent.Controls.Add(
                MakeSectionLabel("Recent Platform Bookings", 20, tableY));

            DataGridView dgv = MakeGrid(20, tableY + 30, 880, 340);
            pnlContent.Controls.Add(dgv);

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT TOP 20
                               b.BookingId      AS [ID],
                               cu.UserName      AS [Customer],
                               ow.UserName      AS [Owner],
                               h.HotelName      AS [Hotel],
                               r.RoomType       AS [Room],
                               b.CheckIn        AS [Check-in],
                               b.TotalPrice -
                               ISNULL(p.RefundAmount,0) AS [Net (৳)],
                               b.Status         AS [Status]
                        FROM   Booking b
                        JOIN   Users  cu ON b.CustomerId = cu.UserId
                        JOIN   Room    r ON b.RoomId     = r.RoomId
                        JOIN   Hotel   h ON r.HotelId    = h.HotelId
                        JOIN   Users  ow ON h.OwnerId    = ow.UserId
                        LEFT JOIN Payment p ON p.BookingId = b.BookingId
                        ORDER  BY b.BookingDate DESC";

                    SqlDataAdapter da = new SqlDataAdapter(
                        new SqlCommand(sql, conn));
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgv.DataSource = dt;

                    if (dgv.Columns.Contains("Check-in"))
                        dgv.Columns["Check-in"].DefaultCellStyle.Format =
                            "dd MMM yyyy";
                    if (dgv.Columns.Contains("ID"))
                        dgv.Columns["ID"].Width = 40;

                    dgv.CellFormatting += StatusColour;
                }
            }
            catch (Exception ex)
            { MessageBox.Show("Error: " + ex.Message); }
        }

        // ══════════════════════════════════════════════════════════
        //  PAGE 2 — MANAGE OWNERS
        // ══════════════════════════════════════════════════════════
        private void ShowOwners()
        {
            ClearContent();

            // Search bar
            Label lblSearch = new Label
            {
                Text = "Search:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(20, 26),
                AutoSize = true
            };
            TextBox txtSearch = new TextBox
            {
                Size = new Size(220, 30),
                Location = new Point(72, 22),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            PlaceholderHelper.Set(txtSearch, "Name or email...");

            Button btnSearch = MakeActionBtn("Search",
                Color.FromArgb(29, 158, 117), 304, 20, 90);
            Button btnAdd = MakeActionBtn("+ Add Owner",
                Color.FromArgb(83, 74, 183), 404, 20, 110);
            Button btnSuspend = MakeActionBtn("⊘ Suspend",
                Color.FromArgb(186, 117, 23), 524, 20, 100);
            Button btnDelete = MakeActionBtn("🗑 Delete",
                Color.FromArgb(160, 45, 45), 634, 20, 90);

            pnlContent.Controls.AddRange(new Control[]
            { lblSearch, txtSearch, btnSearch,
              btnAdd, btnSuspend, btnDelete });

            DataGridView dgv = MakeGrid(20, 70, 880, 500);
            pnlContent.Controls.Add(dgv);

            Action<string> loadOwners = (filter) =>
            {
                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"
                            SELECT  u.UserId          AS [ID],
                                    u.UserName        AS [Name],
                                    u.Email           AS [Email],
                                    u.Phone           AS [Phone],
                                    u.JoinDate        AS [Joined],
                                    COUNT(DISTINCT h.HotelId)
                                                      AS [Hotels],
                                    COUNT(DISTINCT r.RoomId)
                                                      AS [Rooms],
                                    ISNULL(SUM(
                                        p.Amount - ISNULL(p.RefundAmount,0)
                                    ),0)              AS [Net Earned (৳)],
                                    CASE u.Address
                                        WHEN 'SUSPENDED' THEN 'Suspended'
                                        ELSE 'Active'
                                    END               AS [Status]
                            FROM    Users u
                            LEFT JOIN Hotel   h ON h.OwnerId    = u.UserId
                            LEFT JOIN Room    r ON r.HotelId    = h.HotelId
                            LEFT JOIN Booking b ON b.RoomId     = r.RoomId
                            LEFT JOIN Payment p ON p.BookingId  = b.BookingId
                            WHERE   u.Role = 'Owner'
                              AND  (@F='' OR u.UserName LIKE @FL
                                         OR u.Email    LIKE @FL)
                            GROUP BY u.UserId, u.UserName,
                                     u.Email, u.Phone,
                                     u.JoinDate, u.Address
                            ORDER BY u.UserName";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@F", filter);
                            cmd.Parameters.AddWithValue("@FL",
                                "%" + filter + "%");
                            SqlDataAdapter da = new SqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgv.DataSource = dt;

                            if (dgv.Columns.Contains("ID"))
                                dgv.Columns["ID"].Width = 40;
                            if (dgv.Columns.Contains("Joined"))
                                dgv.Columns["Joined"]
                                    .DefaultCellStyle.Format = "dd MMM yyyy";

                            dgv.CellFormatting += (s, ev) =>
                            {
                                if (ev.RowIndex < 0) return;
                                if (dgv.Columns[ev.ColumnIndex].Name
                                    != "Status") return;
                                ev.CellStyle.ForeColor =
                                    ev.Value?.ToString() == "Active"
                                    ? Color.FromArgb(29, 158, 117)
                                    : Color.FromArgb(160, 45, 45);
                                ev.CellStyle.Font =
                                    new Font("Segoe UI", 9,
                                        FontStyle.Bold);
                            };
                        }
                    }
                }
                catch (Exception ex)
                { MessageBox.Show("Error: " + ex.Message); }
            };

            loadOwners("");
            btnSearch.Click += (s, e)
                => loadOwners(txtSearch.Text.Trim());
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    loadOwners(txtSearch.Text.Trim());
            };

            // ── ADD OWNER ─────────────────────────────────────────
            btnAdd.Click += (s, e) =>
            {
                string name = Prompt("Full Name:");
                if (string.IsNullOrWhiteSpace(name)) return;
                string email = Prompt("Email:");
                if (string.IsNullOrWhiteSpace(email)) return;
                string phone = Prompt("Phone:");
                string pass = Prompt("Temporary Password:");
                if (string.IsNullOrWhiteSpace(pass)) return;

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();

                        // Check duplicate email
                        using (SqlCommand chk = new SqlCommand(
                            "SELECT COUNT(*) FROM Users WHERE Email=@E",
                            conn))
                        {
                            chk.Parameters.AddWithValue("@E", email);
                            if ((int)chk.ExecuteScalar() > 0)
                            {
                                MessageBox.Show(
                                    "This email is already registered.",
                                    "Duplicate Email",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        string sql = @"
                            INSERT INTO Users
                                (UserName,Password,Email,
                                 Phone,Role,JoinDate)
                            VALUES
                                (@N,@P,@E,@Ph,'Owner',GETDATE())";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@N", name);
                            cmd.Parameters.AddWithValue("@P", pass);
                            cmd.Parameters.AddWithValue("@E", email);
                            cmd.Parameters.AddWithValue("@Ph", phone);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show(
                        $"Owner account created.\n\n" +
                        $"Name  : {name}\n" +
                        $"Email : {email}\n" +
                        $"Pass  : {pass}\n\n" +
                        "Share these credentials with the owner.",
                        "Owner Created",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    loadOwners("");
                }
                catch (Exception ex)
                { MessageBox.Show("Error: " + ex.Message); }
            };

            // ── SUSPEND / UNSUSPEND ───────────────────────────────
            btnSuspend.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0)
                { MessageBox.Show("Select an owner first."); return; }

                int ownerId = Convert.ToInt32(
                    dgv.SelectedRows[0].Cells["ID"].Value);
                string name = dgv.SelectedRows[0]
                    .Cells["Name"].Value?.ToString();
                string status = dgv.SelectedRows[0]
                    .Cells["Status"].Value?.ToString();

                bool isSuspended = status == "Suspended";
                string action = isSuspended ? "Reinstate" : "Suspend";
                string newAddr = isSuspended ? "" : "SUSPENDED";

                if (MessageBox.Show(
                    $"{action} owner '{name}'?\n\n" +
                    (isSuspended
                        ? "Their account will be restored to active."
                        : "They will not be able to login until reinstated."),
                    $"Confirm {action}",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(
                            @"UPDATE Users SET Address=@A
                              WHERE UserId=@Id AND Role='Owner'",
                            conn))
                        {
                            cmd.Parameters.AddWithValue("@A", newAddr);
                            cmd.Parameters.AddWithValue("@Id", ownerId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    loadOwners("");
                }
                catch (Exception ex)
                { MessageBox.Show("Error: " + ex.Message); }
            };

            // ── DELETE OWNER ──────────────────────────────────────
            btnDelete.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0)
                { MessageBox.Show("Select an owner first."); return; }

                int ownerId = Convert.ToInt32(
                    dgv.SelectedRows[0].Cells["ID"].Value);
                string name = dgv.SelectedRows[0]
                    .Cells["Name"].Value?.ToString();

                if (MessageBox.Show(
                    $"Permanently delete owner '{name}'?\n\n" +
                    "This will delete ALL their hotels, rooms,\n" +
                    "bookings, staff, offers and reviews.\n\n" +
                    "This CANNOT be undone.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Error) != DialogResult.Yes) return;

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        // Cascade delete in dependency order
                        string[] steps =
                        {
                            @"DELETE FROM Payment WHERE BookingId IN (
                                SELECT b.BookingId FROM Booking b
                                JOIN Room r ON b.RoomId=r.RoomId
                                JOIN Hotel h ON r.HotelId=h.HotelId
                                WHERE h.OwnerId=@Id)",
                            @"DELETE FROM Booking WHERE RoomId IN (
                                SELECT r.RoomId FROM Room r
                                JOIN Hotel h ON r.HotelId=h.HotelId
                                WHERE h.OwnerId=@Id)",
                            @"DELETE FROM Review WHERE HotelId IN (
                                SELECT HotelId FROM Hotel WHERE OwnerId=@Id)",
                            @"DELETE FROM Offer WHERE HotelId IN (
                                SELECT HotelId FROM Hotel WHERE OwnerId=@Id)",
                            @"DELETE FROM Staff WHERE HotelId IN (
                                SELECT HotelId FROM Hotel WHERE OwnerId=@Id)",
                            @"DELETE FROM Room WHERE HotelId IN (
                                SELECT HotelId FROM Hotel WHERE OwnerId=@Id)",
                            "DELETE FROM Hotel WHERE OwnerId=@Id",
                            "DELETE FROM Users WHERE UserId=@Id AND Role='Owner'"
                        };

                        foreach (string step in steps)
                        {
                            using (SqlCommand cmd =
                                new SqlCommand(step, conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", ownerId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    MessageBox.Show($"Owner '{name}' deleted.",
                        "Deleted", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    loadOwners("");
                }
                catch (Exception ex)
                { MessageBox.Show("Error: " + ex.Message); }
            };
        }

        // ══════════════════════════════════════════════════════════
        //  PAGE 3 — MANAGE CUSTOMERS
        // ══════════════════════════════════════════════════════════
        private void ShowCustomers()
        {
            ClearContent();

            Label lblSearch = new Label
            {
                Text = "Search:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(20, 26),
                AutoSize = true
            };
            TextBox txtSearch = new TextBox
            {
                Size = new Size(220, 30),
                Location = new Point(72, 22),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            PlaceholderHelper.Set(txtSearch, "Name or email...");

            Button btnSearch = MakeActionBtn("Search",
                Color.FromArgb(29, 158, 117), 304, 20, 90);
            Button btnDelete = MakeActionBtn("🗑 Delete",
                Color.FromArgb(160, 45, 45), 404, 20, 90);

            pnlContent.Controls.AddRange(new Control[]
            { lblSearch, txtSearch, btnSearch, btnDelete });

            DataGridView dgv = MakeGrid(20, 70, 880, 520);
            pnlContent.Controls.Add(dgv);

            Action<string> loadCustomers = (filter) =>
            {
                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"
                            SELECT  u.UserId       AS [ID],
                                    u.UserName     AS [Name],
                                    u.Email        AS [Email],
                                    u.Phone        AS [Phone],
                                    u.JoinDate     AS [Joined],
                                    COUNT(DISTINCT b.BookingId)
                                                   AS [Bookings],
                                    ISNULL(SUM(
                                        p.Amount - ISNULL(p.RefundAmount,0)
                                    ),0)           AS [Total Spent (৳)]
                            FROM    Users u
                            LEFT JOIN Booking b ON b.CustomerId = u.UserId
                            LEFT JOIN Payment p ON p.BookingId  = b.BookingId
                            WHERE   u.Role = 'Customer'
                              AND  (@F='' OR u.UserName LIKE @FL
                                         OR u.Email    LIKE @FL)
                            GROUP BY u.UserId, u.UserName,
                                     u.Email, u.Phone, u.JoinDate
                            ORDER BY u.JoinDate DESC";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@F", filter);
                            cmd.Parameters.AddWithValue("@FL",
                                "%" + filter + "%");
                            SqlDataAdapter da = new SqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgv.DataSource = dt;

                            if (dgv.Columns.Contains("ID"))
                                dgv.Columns["ID"].Width = 40;
                            if (dgv.Columns.Contains("Joined"))
                                dgv.Columns["Joined"]
                                    .DefaultCellStyle.Format = "dd MMM yyyy";
                        }
                    }
                }
                catch (Exception ex)
                { MessageBox.Show("Error: " + ex.Message); }
            };

            loadCustomers("");
            btnSearch.Click += (s, e)
                => loadCustomers(txtSearch.Text.Trim());
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    loadCustomers(txtSearch.Text.Trim());
            };

            // ── DELETE CUSTOMER ───────────────────────────────────
            btnDelete.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0)
                { MessageBox.Show("Select a customer first."); return; }

                int custId = Convert.ToInt32(
                    dgv.SelectedRows[0].Cells["ID"].Value);
                string name = dgv.SelectedRows[0]
                    .Cells["Name"].Value?.ToString();

                if (MessageBox.Show(
                    $"Delete customer '{name}'?\n\n" +
                    "Their booking and payment history will also be removed.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string[] steps =
                        {
                            @"DELETE FROM Payment WHERE BookingId IN (
                                SELECT BookingId FROM Booking
                                WHERE CustomerId=@Id)",
                            @"UPDATE Room SET RoomStatus='Available'
                              WHERE RoomId IN (
                                SELECT RoomId FROM Booking
                                WHERE CustomerId=@Id
                                  AND Status='Confirmed')",
                            "DELETE FROM Review  WHERE CustomerId=@Id",
                            "DELETE FROM Booking WHERE CustomerId=@Id",
                            "DELETE FROM Users   WHERE UserId=@Id AND Role='Customer'"
                        };
                        foreach (string step in steps)
                        {
                            using (SqlCommand cmd =
                                new SqlCommand(step, conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", custId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    MessageBox.Show($"Customer '{name}' deleted.",
                        "Deleted", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    loadCustomers("");
                }
                catch (Exception ex)
                { MessageBox.Show("Error: " + ex.Message); }
            };
        }

        // ══════════════════════════════════════════════════════════
        //  PAGE 4 — ALL BOOKINGS
        // ══════════════════════════════════════════════════════════
        private void ShowAllBookings()
        {
            ClearContent();

            // Filters row
            Label lblStatus = new Label
            {
                Text = "Status:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(20, 26),
                AutoSize = true
            };
            ComboBox cmbStatus = new ComboBox
            {
                Size = new Size(140, 28),
                Location = new Point(68, 22),
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbStatus.Items.AddRange(new object[]
            { "All", "Confirmed", "Completed",
              "Cancelled", "Rejected" });
            cmbStatus.SelectedIndex = 0;

            Label lblFrom = new Label
            {
                Text = "From:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(224, 26),
                AutoSize = true
            };
            DateTimePicker dtpFrom = new DateTimePicker
            {
                Size = new Size(140, 28),
                Location = new Point(264, 22),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddMonths(-3)
            };
            Label lblTo = new Label
            {
                Text = "To:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(416, 26),
                AutoSize = true
            };
            DateTimePicker dtpTo = new DateTimePicker
            {
                Size = new Size(140, 28),
                Location = new Point(442, 22),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            Button btnApply = MakeActionBtn("Apply",
                Color.FromArgb(29, 158, 117), 596, 20, 80);

            // Revenue total label
            Label lblRevenue = new Label
            {
                Text = "Filtered Revenue: ৳ 0",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(29, 158, 117),
                Location = new Point(690, 24),
                AutoSize = true
            };

            pnlContent.Controls.AddRange(new Control[]
            {
                lblStatus, cmbStatus, lblFrom, dtpFrom,
                lblTo, dtpTo, btnApply, lblRevenue
            });

            DataGridView dgv = MakeGrid(20, 70, 880, 510);
            pnlContent.Controls.Add(dgv);

            Action loadBookings = () =>
            {
                string statusFilter = cmbStatus.SelectedItem?.ToString();
                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"
                            SELECT  b.BookingId         AS [ID],
                                    cu.UserName         AS [Customer],
                                    ow.UserName         AS [Owner],
                                    h.HotelName         AS [Hotel],
                                    r.RoomType          AS [Room],
                                    b.CheckIn           AS [Check-in],
                                    b.CheckOut          AS [Check-out],
                                    b.TotalPrice        AS [Charged (৳)],
                                    ISNULL(p.RefundAmount,0)
                                                        AS [Refunded (৳)],
                                    b.TotalPrice -
                                    ISNULL(p.RefundAmount,0)
                                                        AS [Net (৳)],
                                    b.Status            AS [Status]
                            FROM    Booking b
                            JOIN    Users  cu ON b.CustomerId = cu.UserId
                            JOIN    Room    r ON b.RoomId     = r.RoomId
                            JOIN    Hotel   h ON r.HotelId    = h.HotelId
                            JOIN    Users  ow ON h.OwnerId    = ow.UserId
                            LEFT JOIN Payment p
                                      ON p.BookingId = b.BookingId
                            WHERE  (@S='All' OR b.Status=@S)
                              AND  b.BookingDate BETWEEN @From AND @To
                            ORDER  BY b.BookingDate DESC";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@S", statusFilter);
                            cmd.Parameters.AddWithValue("@From", dtpFrom.Value.Date);
                            cmd.Parameters.AddWithValue("@To", dtpTo.Value.Date);

                            SqlDataAdapter da = new SqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgv.DataSource = dt;

                            if (dgv.Columns.Contains("ID"))
                                dgv.Columns["ID"].Width = 40;
                            if (dgv.Columns.Contains("Check-in"))
                                dgv.Columns["Check-in"]
                                    .DefaultCellStyle.Format = "dd MMM yyyy";
                            if (dgv.Columns.Contains("Check-out"))
                                dgv.Columns["Check-out"]
                                    .DefaultCellStyle.Format = "dd MMM yyyy";

                            dgv.CellFormatting += StatusColour;

                            // Calculate filtered revenue
                            decimal rev = 0;
                            foreach (DataRow row in dt.Rows)
                                rev += Convert.ToDecimal(row["Net (৳)"]);
                            lblRevenue.Text =
                                $"Filtered Revenue: ৳ {rev:N0}";
                        }
                    }
                }
                catch (Exception ex)
                { MessageBox.Show("Error: " + ex.Message); }
            };

            btnApply.Click += (s, e) => loadBookings();
            cmbStatus.SelectedIndexChanged += (s, e) => loadBookings();
            loadBookings();
        }

        // ══════════════════════════════════════════════════════════
        //  PAGE 5 — PLATFORM ANALYTICS
        // ══════════════════════════════════════════════════════════
        private void ShowAnalytics()
        {
            ClearContent();

            pnlContent.Controls.Add(
                MakeSectionLabel("Top 5 Hotels by Revenue", 20, 20));
            DataGridView dgvHotels = MakeGrid(20, 50, 880, 180);
            pnlContent.Controls.Add(dgvHotels);

            pnlContent.Controls.Add(
                MakeSectionLabel("Top 5 Customers by Spend", 20, 256));
            DataGridView dgvCustomers = MakeGrid(20, 286, 880, 160);
            pnlContent.Controls.Add(dgvCustomers);

            pnlContent.Controls.Add(
                MakeSectionLabel("Booking Status Breakdown", 20, 472));
            DataGridView dgvStatus = MakeGrid(20, 502, 880, 120);
            pnlContent.Controls.Add(dgvStatus);

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    // Top hotels by revenue
                    string sql1 = @"
                        SELECT TOP 5
                               h.HotelName          AS [Hotel],
                               ow.UserName          AS [Owner],
                               h.Location           AS [Location],
                               COUNT(DISTINCT b.BookingId)
                                                    AS [Bookings],
                               ISNULL(SUM(
                                   p.Amount - ISNULL(p.RefundAmount,0)
                               ),0)                 AS [Net Revenue (৳)],
                               ISNULL(AVG(
                                   CAST(rv.Rating AS FLOAT)
                               ),0)                 AS [Avg Rating]
                        FROM   Hotel h
                        JOIN   Users ow ON h.OwnerId    = ow.UserId
                        LEFT JOIN Room    r ON r.HotelId    = h.HotelId
                        LEFT JOIN Booking b ON b.RoomId     = r.RoomId
                        LEFT JOIN Payment p ON p.BookingId  = b.BookingId
                        LEFT JOIN Review rv ON rv.HotelId   = h.HotelId
                        GROUP BY h.HotelName, ow.UserName, h.Location
                        ORDER BY [Net Revenue (৳)] DESC";

                    SqlDataAdapter da1 =
                        new SqlDataAdapter(new SqlCommand(sql1, conn));
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    dgvHotels.DataSource = dt1;

                    // Top customers by spend
                    string sql2 = @"
                        SELECT TOP 5
                               u.UserName           AS [Customer],
                               u.Email              AS [Email],
                               COUNT(b.BookingId)   AS [Bookings],
                               ISNULL(SUM(
                                   p.Amount - ISNULL(p.RefundAmount,0)
                               ),0)                 AS [Net Spent (৳)]
                        FROM   Users u
                        LEFT JOIN Booking b ON b.CustomerId = u.UserId
                        LEFT JOIN Payment p ON p.BookingId  = b.BookingId
                        WHERE  u.Role = 'Customer'
                        GROUP BY u.UserId, u.UserName, u.Email
                        ORDER BY [Net Spent (৳)] DESC";

                    SqlDataAdapter da2 =
                        new SqlDataAdapter(new SqlCommand(sql2, conn));
                    DataTable dt2 = new DataTable();
                    da2.Fill(dt2);
                    dgvCustomers.DataSource = dt2;

                    // Status breakdown
                    string sql3 = @"
                        SELECT  Status              AS [Status],
                                COUNT(*)            AS [Count],
                                ISNULL(SUM(
                                    p.Amount - ISNULL(p.RefundAmount,0)
                                ),0)               AS [Net Revenue (৳)],
                                CAST(
                                    COUNT(*) * 100.0 /
                                    NULLIF((SELECT COUNT(*) FROM Booking),0)
                                AS DECIMAL(5,1))    AS [% of Total]
                        FROM    Booking b
                        LEFT JOIN Payment p ON p.BookingId=b.BookingId
                        GROUP BY b.Status
                        ORDER BY [Count] DESC";

                    SqlDataAdapter da3 =
                        new SqlDataAdapter(new SqlCommand(sql3, conn));
                    DataTable dt3 = new DataTable();
                    da3.Fill(dt3);
                    dgvStatus.DataSource = dt3;
                    dgvStatus.CellFormatting += StatusColour;
                }
            }
            catch (Exception ex)
            { MessageBox.Show("Error loading analytics: " + ex.Message); }
        }

        // ══════════════════════════════════════════════════════════
        //  SHARED — Status cell colour formatter
        // ══════════════════════════════════════════════════════════
        private void StatusColour(object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv == null || e.RowIndex < 0) return;
            if (dgv.Columns[e.ColumnIndex].Name != "Status") return;

            string st = e.Value?.ToString();
            e.CellStyle.ForeColor =
                st == "Confirmed" ? Color.FromArgb(29, 158, 117)
              : st == "Completed" ? Color.FromArgb(186, 117, 23)
              : st == "Cancelled" ? Color.FromArgb(160, 45, 45)
              : st == "Rejected" ? Color.FromArgb(83, 74, 183)
              : Color.FromArgb(136, 135, 128);
            e.CellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
        }

        // ══════════════════════════════════════════════════════════
        //  PROMPT DIALOG (reused from Owner Dashboard)
        // ══════════════════════════════════════════════════════════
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
                Font = new Font("Segoe UI", 9),
                BackColor = Color.White
            };
            Label lbl = new Label
            {
                Text = message,
                Location = new Point(14, 14),
                AutoSize = true
            };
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
            dlg.Controls.AddRange(
                new Control[] { lbl, tb, ok, cancel });
            dlg.AcceptButton = ok;
            dlg.CancelButton = cancel;
            return dlg.ShowDialog() == DialogResult.OK
                ? tb.Text.Trim() : null;
        }
    }
}