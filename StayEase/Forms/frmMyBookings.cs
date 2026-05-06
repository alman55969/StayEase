using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using StayEase.Helpers;

namespace StayEase.Forms
{
    public partial class frmMyBookings : Form
    {
        private DataTable _bookingTable = new DataTable();

        public frmMyBookings()
        {
            InitializeComponent();
        }

        // ── On Load ───────────────────────────────────────────────
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            lblCustomerName.Text = SessionManager.UserName;

            StyleGrid();
            BuildStatStrip();
            LoadBookings();

            // Filter bar bottom border
            pnlFilterBar.Paint += (s, pe) =>
                pe.Graphics.DrawLine(
                    new Pen(Color.FromArgb(220, 220, 218), 1),
                    0, pnlFilterBar.Height - 1,
                    pnlFilterBar.Width, pnlFilterBar.Height - 1);

            // Stats strip bottom border
            pnlStats.Paint += (s, pe) =>
                pe.Graphics.DrawLine(
                    new Pen(Color.FromArgb(220, 220, 218), 1),
                    0, pnlStats.Height - 1,
                    pnlStats.Width, pnlStats.Height - 1);
        }

        // ── Style the DataGridView ────────────────────────────────
        private void StyleGrid()
        {
            dgvBookings.BackgroundColor = Color.White;
            dgvBookings.BorderStyle = BorderStyle.None;
            dgvBookings.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvBookings.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvBookings.EnableHeadersVisualStyles = false;
            dgvBookings.RowHeadersVisible = false;
            dgvBookings.AllowUserToAddRows = false;
            dgvBookings.AllowUserToDeleteRows = false;
            dgvBookings.ReadOnly = true;
            dgvBookings.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvBookings.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.Font = new Font("Segoe UI", 9.5f);
            dgvBookings.GridColor = Color.FromArgb(230, 230, 228);
            dgvBookings.RowTemplate.Height = 42;

            // Header
            dgvBookings.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(44, 44, 42);
            dgvBookings.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBookings.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvBookings.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(6, 0, 0, 0);
            dgvBookings.ColumnHeadersHeight = 42;

            // Rows
            dgvBookings.DefaultCellStyle.BackColor = Color.White;
            dgvBookings.DefaultCellStyle.ForeColor =
                Color.FromArgb(44, 44, 42);
            dgvBookings.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(29, 158, 117);
            dgvBookings.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvBookings.DefaultCellStyle.Padding =
                new Padding(6, 0, 0, 0);
            dgvBookings.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 252, 248);

            // Status column colour formatting
            dgvBookings.CellFormatting += DgvBookings_CellFormatting;
        }

        // ── Build the three stat mini-cards in pnlStats ───────────
        private void BuildStatStrip()
        {
            pnlStats.Controls.Clear();

            int total = 0, confirmed = 0, completed = 0, cancelled = 0;
            decimal totalSpent = 0;

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    // Count per status
                    string sqlCounts = @"
                    SELECT b.Status, COUNT(*) AS Cnt
                    FROM   Booking b
                    WHERE  b.CustomerId = @Id
                    GROUP  BY b.Status";

                    using (SqlCommand cmd = new SqlCommand(sqlCounts, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", SessionManager.UserId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                int cnt = Convert.ToInt32(r["Cnt"]);
                                total += cnt;
                                switch (r["Status"].ToString())
                                {
                                    case "Confirmed": confirmed = cnt; break;
                                    case "Completed": completed = cnt; break;
                                    case "Cancelled": cancelled = cnt; break;
                                }
                            }
                        }
                    }

                    // Total actually spent = amount paid minus any refunds
                    // Cancelled/Rejected bookings only count the kept portion (Amount - RefundAmount)
                    string sqlSpent = @"
                    SELECT ISNULL(SUM(p.Amount - p.RefundAmount), 0) AS NetSpent
                    FROM   Booking b
                    JOIN   Payment p ON p.BookingId = b.BookingId
                    WHERE  b.CustomerId = @Id";

                    using (SqlCommand cmd = new SqlCommand(sqlSpent, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", SessionManager.UserId);
                        totalSpent = (decimal)cmd.ExecuteScalar();
                    }
                }
            }
            catch { }

            // Build mini stat cards inside the strip
            AddStatCard("Total Bookings", total.ToString(),
                Color.FromArgb(29, 158, 117), 20);
            AddStatCard("Confirmed", confirmed.ToString(),
                Color.FromArgb(83, 74, 183), 210);
            AddStatCard("Completed", completed.ToString(),
                Color.FromArgb(186, 117, 23), 400);
            AddStatCard("Total Spent", $"৳ {totalSpent:N0}",
                Color.FromArgb(209, 90, 48), 590);
        }

        private void AddStatCard(string title, string value,
                                 Color accent, int x)
        {
            // Accent bar
            Panel bar = new Panel
            {
                Size = new Size(4, 48),
                Location = new Point(x, 16),
                BackColor = accent
            };

            Label lTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8, FontStyle.Regular),
                ForeColor = Color.FromArgb(136, 135, 128),
                Location = new Point(x + 14, 16),
                AutoSize = true
            };

            Label lValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = accent,
                Location = new Point(x + 14, 34),
                AutoSize = true
            };

            pnlStats.Controls.Add(bar);
            pnlStats.Controls.Add(lTitle);
            pnlStats.Controls.Add(lValue);
        }

        // ── Load bookings from DB ─────────────────────────────────
        private void LoadBookings(string statusFilter = "All Bookings")
        {
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                    SELECT  b.BookingId                                    AS [Booking ID],
                            h.HotelName                                    AS [Hotel],
                            h.Location                                     AS [Location],
                            r.RoomType                                     AS [Room Type],
                            r.Features                                     AS [Features],
                            b.CheckIn                                      AS [Check-in],
                            b.CheckOut                                     AS [Check-out],
                            DATEDIFF(DAY, b.CheckIn, b.CheckOut)           AS [Nights],
                            p.Method                                       AS [Payment],
                            b.TotalPrice                                   AS [Charged (৳)],
                            ISNULL(p.RefundAmount, 0)                      AS [Refunded (৳)],
                            b.TotalPrice - ISNULL(p.RefundAmount, 0)       AS [Net Spent (৳)],
                            ISNULL(p.RefundNote, '—')                      AS [Refund Info],
                            b.Status                                       AS [Status],
                            b.BookingDate                                  AS [Booked On],
                            h.HotelId                                      AS [HotelId]
                    FROM    Booking b
                    JOIN    Room      r ON b.RoomId     = r.RoomId
                    JOIN    Hotel     h ON r.HotelId    = h.HotelId
                    LEFT JOIN Payment p ON p.BookingId  = b.BookingId
                    WHERE   b.CustomerId = @Id
                      AND  (@Filter = 'All Bookings' OR b.Status = @Filter)
                    ORDER  BY b.BookingDate DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", SessionManager.UserId);
                        cmd.Parameters.AddWithValue("@Filter", statusFilter);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        _bookingTable = new DataTable();
                        da.Fill(_bookingTable);
                    }
                }

                dgvBookings.DataSource = _bookingTable;

                if (dgvBookings.Columns.Contains("HotelId"))
                    dgvBookings.Columns["HotelId"].Visible = false;
                if (dgvBookings.Columns.Contains("Features"))
                    dgvBookings.Columns["Features"].Visible = false;

                SetColumnWidth("Booking ID", 70);
                SetColumnWidth("Hotel", 160);
                SetColumnWidth("Location", 120);
                SetColumnWidth("Room Type", 80);
                SetColumnWidth("Check-in", 96);
                SetColumnWidth("Check-out", 96);
                SetColumnWidth("Nights", 55);
                SetColumnWidth("Payment", 110);
                SetColumnWidth("Charged (৳)", 96);
                SetColumnWidth("Refunded (৳)", 96);
                SetColumnWidth("Net Spent (৳)", 96);
                SetColumnWidth("Refund Info", 160);
                SetColumnWidth("Status", 90);
                SetColumnWidth("Booked On", 96);

                FormatDateColumn("Check-in", "dd MMM yyyy");
                FormatDateColumn("Check-out", "dd MMM yyyy");
                FormatDateColumn("Booked On", "dd MMM yyyy");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading bookings: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetColumnWidth(string col, int width)
        {
            if (dgvBookings.Columns.Contains(col))
            {
                dgvBookings.Columns[col].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.None;
                dgvBookings.Columns[col].Width = width;
            }
        }

        private void FormatDateColumn(string col, string fmt)
        {
            if (dgvBookings.Columns.Contains(col))
                dgvBookings.Columns[col].DefaultCellStyle.Format = fmt;
        }

        // ── Status cell colour ────────────────────────────────────
        private void DgvBookings_CellFormatting(object sender,
    DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvBookings.Columns[e.ColumnIndex].Name != "Status") return;

            string status = e.Value?.ToString();
            switch (status)
            {
                case "Confirmed":
                    e.CellStyle.ForeColor = Color.FromArgb(29, 158, 117);
                    e.CellStyle.BackColor = Color.FromArgb(225, 245, 238);
                    break;
                case "Completed":
                    e.CellStyle.ForeColor = Color.FromArgb(186, 117, 23);
                    e.CellStyle.BackColor = Color.FromArgb(250, 238, 218);
                    break;
                case "Cancelled":
                    e.CellStyle.ForeColor = Color.FromArgb(160, 45, 45);
                    e.CellStyle.BackColor = Color.FromArgb(252, 235, 235);
                    break;
                case "Rejected":
                    e.CellStyle.ForeColor = Color.FromArgb(83, 74, 183);
                    e.CellStyle.BackColor = Color.FromArgb(238, 237, 254);
                    break;
            }
            e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        }

        // ── Filter ComboBox changed ───────────────────────────────
        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBookings(cmbFilter.SelectedItem?.ToString() ?? "All Bookings");
        }

        // ── Cancel Booking ────────────────────────────────────────
        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to cancel.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = dgvBookings.SelectedRows[0]
                .Cells["Status"].Value?.ToString();

            if (status != "Confirmed")
            {
                MessageBox.Show("Only confirmed bookings can be cancelled.",
                    "Cannot Cancel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookingId = Convert.ToInt32(
                dgvBookings.SelectedRows[0].Cells["Booking ID"].Value);
            decimal totalPaid = Convert.ToDecimal(
                dgvBookings.SelectedRows[0].Cells["Charged (৳)"].Value);
            DateTime checkIn = Convert.ToDateTime(
                dgvBookings.SelectedRows[0].Cells["Check-in"].Value);
            string hotel = dgvBookings.SelectedRows[0]
                .Cells["Hotel"].Value?.ToString();

            // ── Calculate refund ──────────────────────────────────────
            int daysLeft = (checkIn.Date - DateTime.Today).Days;

            decimal refundPercent;
            string refundPolicy;

            if (daysLeft >= 7)
            {
                refundPercent = 50;
                refundPolicy = "7+ days notice — 50% refund";
            }
            else if (daysLeft >= 2)
            {
                refundPercent = 20;
                refundPolicy = "2–6 days notice — 20% refund";
            }
            else if (daysLeft == 1)
            {
                refundPercent = 10;
                refundPolicy = "1 day notice — 10% refund";
            }
            else
            {
                refundPercent = 0;
                refundPolicy = "Same day cancellation — no refund";
            }

            decimal refundAmount = Math.Round(totalPaid * refundPercent / 100, 2);
            decimal amountKept = totalPaid - refundAmount;

            // ── Confirm dialog ────────────────────────────────────────
            string msg =
                $"Cancel booking at {hotel}?\n\n" +
                $"  Check-in      : {checkIn:dd MMM yyyy}\n" +
                $"  Days remaining: {daysLeft}\n" +
                $"  Total paid    : ৳ {totalPaid:N0}\n\n" +
                $"  Policy        : {refundPolicy}\n" +
                $"  Refund to you : ৳ {refundAmount:N0}\n" +
                $"  Owner keeps   : ৳ {amountKept:N0}\n\n" +
                "Proceed with cancellation?";

            if (MessageBox.Show(msg, "Confirm Cancellation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                != DialogResult.Yes) return;

            // ── Write to database ─────────────────────────────────────
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Cancel the booking
                            using (SqlCommand cmd = new SqlCommand(
                                "UPDATE Booking SET Status='Cancelled' WHERE BookingId=@Id",
                                conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Id", bookingId);
                                cmd.ExecuteNonQuery();
                            }

                            // 2. Record refund amount on the payment row
                            using (SqlCommand cmd = new SqlCommand(
                                @"UPDATE Payment
                          SET RefundAmount = @Refund,
                              RefundNote   = @Note
                          WHERE BookingId  = @Id",
                                conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Refund", refundAmount);
                                cmd.Parameters.AddWithValue("@Note", refundPolicy);
                                cmd.Parameters.AddWithValue("@Id", bookingId);
                                cmd.ExecuteNonQuery();
                            }

                            // 3. Free the room
                            using (SqlCommand cmd = new SqlCommand(
                                @"UPDATE Room SET RoomStatus='Available'
                          WHERE RoomId=(
                              SELECT RoomId FROM Booking WHERE BookingId=@Id)",
                                conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Id", bookingId);
                                cmd.ExecuteNonQuery();
                            }

                            trans.Commit();

                            string result = refundAmount > 0
                                ? $"Booking cancelled.\n\nRefund of ৳ {refundAmount:N0} " +
                                  $"will be returned to your payment method.\n({refundPolicy})"
                                : $"Booking cancelled.\n\nNo refund applies.\n({refundPolicy})";

                            MessageBox.Show(result, "Cancelled",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            BuildStatStrip();
                            LoadBookings(cmbFilter.SelectedItem?.ToString()
                                ?? "All Bookings");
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
        }

        // ── Leave Review ──────────────────────────────────────────
        private void btnReview_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a completed booking to review.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = dgvBookings.SelectedRows[0]
                .Cells["Status"].Value?.ToString();

            if (status != "Completed")
            {
                MessageBox.Show(
                    "You can only leave a review for completed stays.",
                    "Not Eligible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int hotelId = Convert.ToInt32(
                dgvBookings.SelectedRows[0].Cells["HotelId"].Value);
            string hotelName = dgvBookings.SelectedRows[0]
                .Cells["Hotel"].Value?.ToString();

            // Check if already reviewed
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand chk = new SqlCommand(
                        @"SELECT COUNT(*) FROM Review
                          WHERE CustomerId=@CId AND HotelId=@HId", conn))
                    {
                        chk.Parameters.AddWithValue("@CId", SessionManager.UserId);
                        chk.Parameters.AddWithValue("@HId", hotelId);
                        if ((int)chk.ExecuteScalar() > 0)
                        {
                            MessageBox.Show(
                                "You have already reviewed this hotel.",
                                "Already Reviewed",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message); return;
            }

            // Show review dialog
            ShowReviewDialog(hotelId, hotelName);
        }

        private void ShowReviewDialog(int hotelId, string hotelName)
        {
            Form dlg = new Form
            {
                Text = $"Review — {hotelName}",
                Size = new Size(420, 320),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9)
            };

            Label lblTitle = new Label
            {
                Text = $"Review for {hotelName}",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 44, 42),
                Location = new Point(20, 20),
                AutoSize = true
            };

            Label lblRating = new Label
            {
                Text = "Your Rating:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(20, 60),
                AutoSize = true
            };

            // Star rating using radio buttons styled as stars
            Panel starPanel = new Panel
            {
                Location = new Point(20, 80),
                Size = new Size(300, 34),
                BackColor = Color.White
            };

            RadioButton[] stars = new RadioButton[5];
            for (int i = 0; i < 5; i++)
            {
                stars[i] = new RadioButton
                {
                    Text = (i + 1).ToString() + " ★",
                    Location = new Point(i * 58, 6),
                    Size = new Size(54, 24),
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(186, 117, 23),
                    Tag = i + 1
                };
                starPanel.Controls.Add(stars[i]);
            }
            stars[4].Checked = true; // default 5 stars

            Label lblComment = new Label
            {
                Text = "Comment:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(20, 126),
                AutoSize = true
            };

            TextBox txtComment = new TextBox
            {
                Location = new Point(20, 146),
                Size = new Size(368, 70),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(248, 248, 248),
                Font = new Font("Segoe UI", 9)
            };
            PlaceholderHelper.Set(txtComment,
                "Share your experience at this hotel...");

            Button btnSubmit = new Button
            {
                Text = "Submit Review",
                Size = new Size(140, 38),
                Location = new Point(20, 228),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(186, 117, 23),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSubmit.FlatAppearance.BorderSize = 0;

            Button btnClose = new Button
            {
                Text = "Cancel",
                Size = new Size(80, 38),
                Location = new Point(172, 228),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            dlg.Controls.AddRange(new Control[]
            {
                lblTitle, lblRating, starPanel,
                lblComment, txtComment, btnSubmit, btnClose
            });

            btnClose.Click += (s, e) => dlg.Close();

            btnSubmit.Click += (s, e) =>
            {
                int selectedRating = 5;
                foreach (RadioButton rb in stars)
                    if (rb.Checked)
                        selectedRating = (int)rb.Tag;

                string comment = txtComment.Text.Trim();
                if (string.IsNullOrEmpty(comment))
                {
                    MessageBox.Show("Please write a comment.",
                        "Validation", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (SqlConnection conn = DBHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = @"
                            INSERT INTO Review
                                (CustomerId, HotelId, Rating, Comment, ReviewDate)
                            VALUES
                                (@CId, @HId, @Rating, @Comment, GETDATE())";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@CId", SessionManager.UserId);
                            cmd.Parameters.AddWithValue("@HId", hotelId);
                            cmd.Parameters.AddWithValue("@Rating", selectedRating);
                            cmd.Parameters.AddWithValue("@Comment", comment);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show(
                        "Thank you for your review!",
                        "Review Submitted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    dlg.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error submitting review: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            dlg.ShowDialog(this);
        }

        // ── Export to CSV ─────────────────────────────────────────
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_bookingTable == null || _bookingTable.Rows.Count == 0)
            {
                MessageBox.Show("No bookings to export.",
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.FileName =
                    $"StayEase_Bookings_{SessionManager.UserName}" +
                    $"_{DateTime.Now:yyyyMMdd}.csv";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    StringBuilder sb = new StringBuilder();

                    // Header row (skip HotelId column)
                    foreach (DataColumn col in _bookingTable.Columns)
                        if (col.ColumnName != "HotelId")
                            sb.Append($"\"{col.ColumnName}\",");
                    sb.Length--; // remove trailing comma
                    sb.AppendLine();

                    // Data rows
                    foreach (DataRow row in _bookingTable.Rows)
                    {
                        foreach (DataColumn col in _bookingTable.Columns)
                        {
                            if (col.ColumnName == "HotelId") continue;

                            string val = row[col]?.ToString() ?? "";

                            // Format dates
                            if (col.DataType == typeof(DateTime) &&
                                DateTime.TryParse(val, out DateTime dt))
                                val = dt.ToString("dd MMM yyyy");

                            // Escape quotes
                            val = val.Replace("\"", "\"\"");
                            sb.Append($"\"{val}\",");
                        }
                        sb.Length--;
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(),
                        Encoding.UTF8);

                    MessageBox.Show(
                        $"Exported {_bookingTable.Rows.Count} booking(s) to:\n{sfd.FileName}",
                        "Export Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export failed: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ── Back button ───────────────────────────────────────────
        private void btnBack_Click(object sender, EventArgs e)
            => this.Close();

        // ── Hover effects ─────────────────────────────────────────
        private void btnCancelBooking_MouseEnter(object sender, EventArgs e)
            => btnCancelBooking.BackColor = Color.FromArgb(153, 60, 29);
        private void btnCancelBooking_MouseLeave(object sender, EventArgs e)
            => btnCancelBooking.BackColor = Color.FromArgb(216, 90, 48);

        private void btnReview_MouseEnter(object sender, EventArgs e)
            => btnReview.BackColor = Color.FromArgb(133, 79, 11);
        private void btnReview_MouseLeave(object sender, EventArgs e)
            => btnReview.BackColor = Color.FromArgb(186, 117, 23);

        private void btnExport_MouseEnter(object sender, EventArgs e)
            => btnExport.BackColor = Color.FromArgb(68, 68, 65);
        private void btnExport_MouseLeave(object sender, EventArgs e)
            => btnExport.BackColor = Color.FromArgb(95, 94, 90);

        private void btnBack_MouseEnter(object sender, EventArgs e)
            => btnBack.BackColor = Color.FromArgb(8, 80, 65);
        private void btnBack_MouseLeave(object sender, EventArgs e)
            => btnBack.BackColor = Color.FromArgb(15, 110, 86);
        private void btnReceipt_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to view its receipt.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookingId = Convert.ToInt32(
                dgvBookings.SelectedRows[0].Cells["Booking ID"].Value);

            new frmReceipt(bookingId).ShowDialog(this);
        }

        private void btnReceipt_MouseEnter(object sender, EventArgs e)
            => btnReceipt.BackColor = Color.FromArgb(65, 57, 155);
        private void btnReceipt_MouseLeave(object sender, EventArgs e)
            => btnReceipt.BackColor = Color.FromArgb(83, 74, 183);
    }
}