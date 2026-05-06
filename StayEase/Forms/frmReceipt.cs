using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using StayEase.Helpers;

namespace StayEase.Forms
{
    public partial class frmReceipt : Form
    {
        private int _bookingId;

        public frmReceipt(int bookingId)
        {
            InitializeComponent();
            _bookingId = bookingId;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            BuildReceiptUI();
        }

        private void BuildReceiptUI()
        {
            // Main scrollable panel
            Panel scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(245, 245, 243)
            };
            this.Controls.Add(scroll);

            // Receipt card
            Panel card = new Panel
            {
                Size = new Size(400, 490),
                Location = new Point(30, 20),
                BackColor = Color.White
            };
            RoundPanel(card, 12);
            scroll.Controls.Add(card);

            // Green header
            Panel header = new Panel
            {
                Size = new Size(400, 80),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(29, 158, 117)
            };
            card.Controls.Add(header);

            Label lblBrand = new Label
            {
                Text = "StayEase",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 12),
                AutoSize = true
            };
            header.Controls.Add(lblBrand);

            Label lblReceiptTitle = new Label
            {
                Text = "Booking Receipt",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(192, 237, 217),
                Location = new Point(20, 46),
                AutoSize = true
            };
            header.Controls.Add(lblReceiptTitle);

            Label lblBookingId = new Label
            {
                Text = $"# {_bookingId}",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(300, 26),
                AutoSize = true
            };
            header.Controls.Add(lblBookingId);

            // Fetch booking data
            DataRow dr = FetchBookingData();
            if (dr == null)
            {
                MessageBox.Show("Booking not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close(); return;
            }

            // Build receipt rows
            int rowY = 98;
            AddReceiptRow(card, "Customer", dr["Customer"].ToString(), ref rowY);
            AddReceiptRow(card, "Hotel", dr["Hotel"].ToString(), ref rowY);
            AddReceiptRow(card, "Location", dr["Location"].ToString(), ref rowY);
            AddReceiptRow(card, "Room type", dr["RoomType"].ToString(), ref rowY);
            AddReceiptRow(card, "Check-in",
                Convert.ToDateTime(dr["CheckIn"]).ToString("dd MMM yyyy"), ref rowY);
            AddReceiptRow(card, "Check-out",
                Convert.ToDateTime(dr["CheckOut"]).ToString("dd MMM yyyy"), ref rowY);
            AddReceiptRow(card, "Nights", dr["Nights"].ToString(), ref rowY);
            AddReceiptRow(card, "Guests", dr["Guests"].ToString(), ref rowY);
            AddReceiptRow(card, "Payment", dr["Method"].ToString(), ref rowY);

            if (!string.IsNullOrEmpty(dr["SpecialRequest"].ToString()) &&
                dr["SpecialRequest"].ToString() != "—")
                AddReceiptRow(card, "Request",
                    dr["SpecialRequest"].ToString(), ref rowY);

            // Divider
            Panel div = new Panel
            {
                Size = new Size(360, 1),
                Location = new Point(20, rowY + 4),
                BackColor = Color.FromArgb(211, 209, 199)
            };
            card.Controls.Add(div);
            rowY += 14;

            // Charged
            decimal charged = Convert.ToDecimal(dr["Charged"]);
            decimal refunded = Convert.ToDecimal(dr["Refunded"]);
            decimal net = charged - refunded;

            AddAmountRow(card, "Charged", $"৳ {charged:N0}",
                Color.FromArgb(68, 68, 65), ref rowY);

            if (refunded > 0)
            {
                AddAmountRow(card, "Refunded", $"- ৳ {refunded:N0}",
                    Color.FromArgb(209, 90, 48), ref rowY);
                AddAmountRow(card, "Net paid", $"৳ {net:N0}",
                    Color.FromArgb(29, 158, 117), ref rowY, bold: true);
            }
            else
            {
                AddAmountRow(card, "Total paid", $"৳ {net:N0}",
                    Color.FromArgb(29, 158, 117), ref rowY, bold: true);
            }

            // Status badge
            string status = dr["Status"].ToString();
            Color statusColor = status == "Confirmed" ? Color.FromArgb(29, 158, 117)
                               : status == "Completed" ? Color.FromArgb(186, 117, 23)
                               : status == "Cancelled" ? Color.FromArgb(160, 45, 45)
                               : status == "Rejected" ? Color.FromArgb(83, 74, 183)
                               : Color.FromArgb(136, 135, 128);

            Panel badge = new Panel
            {
                Size = new Size(100, 26),
                Location = new Point(150, rowY + 10),
                BackColor = Color.FromArgb(30,
                    statusColor.R, statusColor.G, statusColor.B)
            };
            RoundPanel(badge, 13);
            Label lblStatus = new Label
            {
                Text = status,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = statusColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            badge.Controls.Add(lblStatus);
            card.Controls.Add(badge);
            rowY += 44;

            // Resize card to fit content
            card.Size = new Size(400, rowY + 20);

            // Action buttons below card
            Button btnPrint = new Button
            {
                Text = "🖨  Print Receipt",
                Size = new Size(180, 40),
                Location = new Point(30, card.Bottom + 16),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(29, 158, 117),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += BtnPrint_Click;
            scroll.Controls.Add(btnPrint);

            Button btnClose = new Button
            {
                Text = "Close",
                Size = new Size(100, 40),
                Location = new Point(220, card.Bottom + 16),
                Font = new Font("Segoe UI", 9.5f),
                BackColor = Color.FromArgb(211, 209, 199),
                ForeColor = Color.FromArgb(68, 68, 65),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, ev) => this.Close();
            scroll.Controls.Add(btnClose);

            // Resize form to fit
            this.ClientSize = new Size(460,
                Math.Min(card.Bottom + 90, 640));
        }

        // ── Receipt row builder ───────────────────────────────────
        private void AddReceiptRow(Panel card, string key,
                                   string value, ref int y)
        {
            Label lKey = new Label
            {
                Text = key,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(136, 135, 128),
                Location = new Point(20, y),
                Size = new Size(130, 20),
                AutoSize = false
            };
            Label lVal = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(44, 44, 42),
                Location = new Point(158, y),
                Size = new Size(222, 20),
                AutoSize = false
            };
            card.Controls.Add(lKey);
            card.Controls.Add(lVal);
            y += 24;
        }

        private void AddAmountRow(Panel card, string key,
                                  string value, Color valueColor,
                                  ref int y, bool bold = false)
        {
            Label lKey = new Label
            {
                Text = key,
                Font = new Font("Segoe UI", 9, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(20, y),
                Size = new Size(130, 22),
                AutoSize = false
            };
            Label lVal = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", bold ? 11 : 9,
                                bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = valueColor,
                Location = new Point(158, y),
                AutoSize = true
            };
            card.Controls.Add(lKey);
            card.Controls.Add(lVal);
            y += bold ? 28 : 24;
        }

        // ── Fetch booking data from DB ────────────────────────────
        private DataRow FetchBookingData()
        {
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT  u.UserName                              AS Customer,
                                h.HotelName                             AS Hotel,
                                h.Location                              AS Location,
                                r.RoomType                              AS RoomType,
                                b.CheckIn,
                                b.CheckOut,
                                DATEDIFF(DAY, b.CheckIn, b.CheckOut)    AS Nights,
                                b.TotalPrice                            AS Charged,
                                ISNULL(p.RefundAmount, 0)               AS Refunded,
                                ISNULL(p.Method, 'N/A')                 AS Method,
                                ISNULL(b.SpecialRequest, '')            AS SpecialRequest,
                                b.Status,
                                ISNULL(nu.MaxGuests, 1)                 AS Guests
                        FROM    Booking b
                        JOIN    Users   u  ON b.CustomerId = u.UserId
                        JOIN    Room    r  ON b.RoomId     = r.RoomId
                        JOIN    Hotel   h  ON r.HotelId    = h.HotelId
                        LEFT JOIN Payment p ON p.BookingId = b.BookingId
                        LEFT JOIN Room   nu ON nu.RoomId   = b.RoomId
                        WHERE   b.BookingId   = @Id
                          AND   b.CustomerId  = @CId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", _bookingId);
                        cmd.Parameters.AddWithValue("@CId", SessionManager.UserId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt.Rows.Count > 0 ? dt.Rows[0] : null;
                    }
                }
            }
            catch { return null; }
        }

        // ── Print ─────────────────────────────────────────────────
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += PrintReceipt;

            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = pd,
                Width = 700,
                Height = 700,
                StartPosition = FormStartPosition.CenterParent
            };
            preview.ShowDialog(this);
        }

        private void PrintReceipt(object sender, PrintPageEventArgs e)
        {
            DataRow dr = FetchBookingData();
            if (dr == null) return;

            Graphics g = e.Graphics;
            Font title = new Font("Segoe UI", 16, FontStyle.Bold);
            Font head = new Font("Segoe UI", 10, FontStyle.Bold);
            Font body = new Font("Segoe UI", 10);
            Font small = new Font("Segoe UI", 8);
            Brush dark = new SolidBrush(Color.FromArgb(44, 44, 42));
            Brush gray = new SolidBrush(Color.FromArgb(136, 135, 128));
            Brush green = new SolidBrush(Color.FromArgb(29, 158, 117));

            int x = 60, y = 40;

            // Header
            g.FillRectangle(new SolidBrush(Color.FromArgb(29, 158, 117)),
                x - 20, y - 10, 480, 60);
            g.DrawString("StayEase", title, Brushes.White, x, y);
            g.DrawString("Booking Receipt  #" + _bookingId,
                body, Brushes.White, x, y + 28);
            y += 80;

            // Rows
            void Row(string key, string val)
            {
                g.DrawString(key, body, gray, x, y);
                g.DrawString(val, body, dark, x + 150, y);
                y += 22;
            }

            Row("Customer", dr["Customer"].ToString());
            Row("Hotel", dr["Hotel"].ToString());
            Row("Location", dr["Location"].ToString());
            Row("Room", dr["RoomType"].ToString());
            Row("Check-in",
                Convert.ToDateTime(dr["CheckIn"]).ToString("dd MMM yyyy"));
            Row("Check-out",
                Convert.ToDateTime(dr["CheckOut"]).ToString("dd MMM yyyy"));
            Row("Nights", dr["Nights"].ToString());
            Row("Payment", dr["Method"].ToString());

            y += 10;
            g.DrawLine(new Pen(Color.FromArgb(211, 209, 199)), x, y, x + 420, y);
            y += 14;

            decimal charged = Convert.ToDecimal(dr["Charged"]);
            decimal refunded = Convert.ToDecimal(dr["Refunded"]);
            decimal net = charged - refunded;

            Row("Charged", $"৳ {charged:N0}");
            if (refunded > 0)
            {
                Row("Refunded", $"- ৳ {refunded:N0}");
                g.DrawString("Net paid", head, dark, x, y);
                g.DrawString($"৳ {net:N0}", head, green, x + 150, y);
                y += 26;
            }
            else
            {
                g.DrawString("Total paid", head, dark, x, y);
                g.DrawString($"৳ {net:N0}", head, green, x + 150, y);
                y += 26;
            }

            y += 10;
            g.DrawString("Status: " + dr["Status"].ToString(),
                head, green, x, y);
            y += 30;
            g.DrawString("Thank you for choosing StayEase!",
                small, gray, x, y);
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
    }
}