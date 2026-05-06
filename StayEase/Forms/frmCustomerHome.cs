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
    public partial class frmCustomerHome : Form
    {
        // Holds current room data for card building
        private DataTable _roomTable = new DataTable();

        public frmCustomerHome()
        {
            InitializeComponent();
        }

        // ── On Load ───────────────────────────────────────────────
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            lblWelcome.Text = "Welcome, " + SessionManager.UserName;

            PlaceholderHelper.Set(txtMinPrice, "Min price");
            PlaceholderHelper.Set(txtMaxPrice, "Max price");

            cmbRoomType.SelectedIndex = 0;
            cmbRating.SelectedIndex = 0;
            txtMinPrice.Text = "0";
            txtMaxPrice.Text = "99999";
            nudGuests.Value = 1;

            LoadLocations();  // this repopulates cmbLocation, so reset again after
            cmbLocation.SelectedIndex = 0;

            LoadRooms();
            LoadRejectionBadge();

            pnlFilter.Paint += (s, pe) =>
            {
                pe.Graphics.DrawLine(
                    new Pen(Color.FromArgb(220, 220, 220), 1),
                    0, pnlFilter.Height - 1,
                    pnlFilter.Width, pnlFilter.Height - 1);
            };
        }

        // ── Load distinct locations into ComboBox ─────────────────
        private void LoadLocations()
        {
            cmbLocation.Items.Clear();
            cmbLocation.Items.Add("All Locations");

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT DISTINCT Location FROM Hotel ORDER BY Location";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                        while (r.Read())
                            cmbLocation.Items.Add(r["Location"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        // ── Build SQL and load rooms ──────────────────────────────
        private void LoadRooms(string location = "All Locations",
                       string roomType = "All Types",
                       decimal minPrice = 0,
                       decimal maxPrice = 99999,
                       int guests = 1,
                       double minRating = 0)
        {
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                    SELECT  r.RoomId,
                            r.RoomType,
                            r.Price,
                            r.MaxGuests,
                            r.Features,
                            r.RoomStatus,
                            h.HotelName,
                            h.Location,
                            h.HotelId,
                            ISNULL(
                                (SELECT CAST(AVG(CAST(rv.Rating AS FLOAT))
                                        AS DECIMAL(3,1))
                                 FROM Review rv WHERE rv.HotelId = h.HotelId
                                ), 0) AS AvgRating,
                            (SELECT COUNT(*)
                             FROM Review rv
                             WHERE rv.HotelId = h.HotelId) AS ReviewCount,
                            ISNULL(
                                (SELECT TOP 1 CAST(o.DiscountPercent AS INT)
                                 FROM Offer o
                                 WHERE o.HotelId = h.HotelId
                                   AND GETDATE() BETWEEN o.StartDate AND o.EndDate
                                ), 0) AS Discount
                    FROM    Room r
                    INNER JOIN Hotel h ON r.HotelId = h.HotelId
                    WHERE   r.RoomStatus = 'Available'
                      AND   r.Price      BETWEEN @MinPrice AND @MaxPrice
                      AND   r.MaxGuests >= @Guests
                      AND   (@RoomType = 'All Types'      OR r.RoomType = @RoomType)
                      AND   (@Location  = 'All Locations' OR h.Location = @Location)
                      AND   @MinRating <= ISNULL(
                                (SELECT CAST(AVG(CAST(rv.Rating AS FLOAT))
                                        AS DECIMAL(3,1))
                                 FROM Review rv WHERE rv.HotelId = h.HotelId
                                ), 0)
                    ORDER BY r.Price ASC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MinPrice", minPrice);
                        cmd.Parameters.AddWithValue("@MaxPrice", maxPrice);
                        cmd.Parameters.AddWithValue("@Guests", guests);
                        cmd.Parameters.AddWithValue("@RoomType", roomType);
                        cmd.Parameters.AddWithValue("@Location", location);
                        cmd.Parameters.AddWithValue("@MinRating", minRating);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        _roomTable = new DataTable();
                        da.Fill(_roomTable);
                    }
                }

                lblResultCount.Text = _roomTable.Rows.Count == 0
                    ? "No rooms found matching your filters."
                    : $"Showing {_roomTable.Rows.Count} available room(s)";

                BuildRoomCards();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Rejection notification badge ──────────────────────────
        private void LoadRejectionBadge()
        {
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM Booking
                  WHERE CustomerId = @Id
                    AND Status     = 'Rejected'",
                        conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", SessionManager.UserId);
                        int count = (int)cmd.ExecuteScalar();

                        if (count > 0)
                        {
                            btnMyBookings.Text =
                                $"My Bookings  ●{count}";
                            btnMyBookings.ForeColor = Color.White;

                            // Draw a small red dot via FlatAppearance
                            btnMyBookings.BackColor = Color.FromArgb(160, 45, 45);
                        }
                        else
                        {
                            btnMyBookings.Text = "My Bookings";
                            btnMyBookings.BackColor = Color.FromArgb(15, 110, 86);
                        }
                    }
                }
            }
            catch { }
        }

        // ── Dynamically build room cards ──────────────────────────
        private void BuildRoomCards()
        {
            pnlRooms.Controls.Clear();

            if (_roomTable.Rows.Count == 0)
            {
                Label noResult = new Label
                {
                    Text = "No available rooms match your search.",
                    Font = new Font("Segoe UI", 11, FontStyle.Regular),
                    ForeColor = Color.FromArgb(136, 135, 128),
                    AutoSize = true,
                    Location = new Point(350, 180)
                };
                pnlRooms.Controls.Add(noResult);
                return;
            }

            int cardW = 320;
            int cardH = 210;
            int padX = 18;
            int padY = 16;
            int col = 0;
            int row = 0;
            int perRow = 3;

            foreach (DataRow dr in _roomTable.Rows)
            {
                Panel card = MakeRoomCard(dr, cardW, cardH);
                int x = padX + col * (cardW + padX);
                int y = padY + row * (cardH + padY);
                card.Location = new Point(x, y);
                pnlRooms.Controls.Add(card);

                col++;
                if (col >= perRow) { col = 0; row++; }
            }

            // Make the scroll area tall enough
            int totalRows = (int)Math.Ceiling(_roomTable.Rows.Count / (double)perRow);
            pnlRooms.AutoScrollMinSize =
                new Size(0, totalRows * (cardH + padY) + padY);
        }

        // ── Build a single card Panel ─────────────────────────────
        private Panel MakeRoomCard(DataRow dr, int w, int h)
        {
            string hotelName = dr["HotelName"].ToString();
            string location = dr["Location"].ToString();
            string roomType = dr["RoomType"].ToString();
            string features = dr["Features"].ToString();
            decimal price = Convert.ToDecimal(dr["Price"]);
            int guests = Convert.ToInt32(dr["MaxGuests"]);
            double avgRating = Convert.ToDouble(dr["AvgRating"]);
            int reviewCount = Convert.ToInt32(dr["ReviewCount"]);
            int discount = Convert.ToInt32(dr["Discount"]);
            int roomId = Convert.ToInt32(dr["RoomId"]);
            int hotelId = Convert.ToInt32(dr["HotelId"]);

            Panel card = new Panel
            {
                Size = new Size(w, h),
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Tag = roomId
            };
            RoundPanel(card, 12);

            Panel strip = new Panel
            {
                Size = new Size(w, 6),
                Location = new Point(0, 0),
                BackColor = RoomTypeColor(roomType)
            };
            card.Controls.Add(strip);

            Label lblHotel = new Label
            {
                Text = hotelName,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 44, 42),
                Location = new Point(14, 16),
                Size = new Size(w - 28, 22),
                AutoSize = false
            };
            card.Controls.Add(lblHotel);

            Label lblLoc = new Label
            {
                Text = "📍 " + location,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(136, 135, 128),
                Location = new Point(14, 40),
                AutoSize = true
            };
            card.Controls.Add(lblLoc);

            Label lblType = new Label
            {
                Text = roomType,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = RoomTypeColor(roomType),
                BackColor = LightenColor(RoomTypeColor(roomType)),
                Location = new Point(14, 64),
                AutoSize = true,
                Padding = new Padding(4, 2, 4, 2)
            };
            card.Controls.Add(lblType);

            // ── Rating row — stars + review count + View Reviews link ──
            string starText = avgRating > 0 ? $"★ {avgRating:F1}" : "★ —";
            string reviewText = reviewCount == 0 ? "No reviews yet"
                              : reviewCount == 1 ? "1 review"
                              : $"{reviewCount} reviews";

            Label lblRating = new Label
            {
                Text = starText,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = avgRating > 0
                             ? Color.FromArgb(186, 117, 23)
                             : Color.FromArgb(136, 135, 128),
                Location = new Point(14, 88),
                AutoSize = true
            };
            card.Controls.Add(lblRating);

            Label lblReviewCount = new Label
            {
                Text = reviewText,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(136, 135, 128),
                Location = new Point(60, 90),
                AutoSize = true
            };
            card.Controls.Add(lblReviewCount);

            // "View Reviews" clickable link
            Label lblViewReviews = new Label
            {
                Text = reviewCount > 0 ? "Read reviews →" : "",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Underline),
                ForeColor = Color.FromArgb(29, 158, 117),
                Location = new Point(14, 108),
                AutoSize = true,
                Cursor = Cursors.Hand,
                Tag = hotelId
            };
            lblViewReviews.Click += (s, e) =>
            {
                e.GetType(); // stop card click firing
                new frmReviews(hotelId, hotelName).ShowDialog();
            };
            card.Controls.Add(lblViewReviews);

            Label lblGuests = new Label
            {
                Text = $"👥 Up to {guests} guest(s)",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(95, 94, 90),
                Location = new Point(14, 128),
                AutoSize = true
            };
            card.Controls.Add(lblGuests);

            string featDisplay = features.Length > 38
                ? features.Substring(0, 38) + "…" : features;
            Label lblFeatures = new Label
            {
                Text = featDisplay,
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = Color.FromArgb(136, 135, 128),
                Location = new Point(14, 148),
                Size = new Size(w - 28, 18),
                AutoSize = false
            };
            card.Controls.Add(lblFeatures);

            Panel divider = new Panel
            {
                Size = new Size(w - 28, 1),
                Location = new Point(14, 170),
                BackColor = Color.FromArgb(220, 220, 218)
            };
            card.Controls.Add(divider);

            decimal finalPrice = discount > 0
                ? Math.Round(price - (price * discount / 100), 0) : price;

            Label lblPrice = new Label
            {
                Text = $"৳ {finalPrice:N0} / night",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(29, 158, 117),
                Location = new Point(14, 178),
                AutoSize = true
            };
            card.Controls.Add(lblPrice);

            if (discount > 0)
            {
                Label lblOld = new Label
                {
                    Text = $"৳ {price:N0}",
                    Font = new Font("Segoe UI", 7.5f,
                        FontStyle.Strikeout | FontStyle.Regular),
                    ForeColor = Color.FromArgb(180, 50, 30),
                    Location = new Point(14 + lblPrice.PreferredWidth + 6, 184),
                    AutoSize = true
                };
                card.Controls.Add(lblOld);

                Label lblDisc = new Label
                {
                    Text = $"-{discount}%",
                    Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(209, 90, 48),
                    Location = new Point(w - 54, 178),
                    Size = new Size(44, 20),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                card.Controls.Add(lblDisc);
            }

            Button btnBook = new Button
            {
                Text = "Book Now",
                Size = new Size(90, 30),
                Location = new Point(w - 106, 178),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(29, 158, 117),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Tag = roomId
            };
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Click += BtnBook_Click;
            card.Controls.Add(btnBook);

            card.MouseEnter += Card_MouseEnter;
            card.MouseLeave += Card_MouseLeave;
            foreach (Control c in card.Controls)
            {
                c.MouseEnter += Card_MouseEnter;
                c.MouseLeave += Card_MouseLeave;
            }
            card.Click += (s, e) => BtnBook_Click(btnBook, e);

            return card;
        }

        // ── Card hover ────────────────────────────────────────────
        private void Card_MouseEnter(object sender, EventArgs e)
        {
            Panel card = sender is Panel p ? p
                       : (sender as Control)?.Parent as Panel;
            if (card != null)
                card.BackColor = Color.FromArgb(245, 252, 248);
        }

        private void Card_MouseLeave(object sender, EventArgs e)
        {
            Panel card = sender is Panel p ? p
                       : (sender as Control)?.Parent as Panel;
            if (card == null) return;

            // Only reset if mouse truly left the card
            if (!card.ClientRectangle.Contains(card.PointToClient(Cursor.Position)))
                card.BackColor = Color.White;
        }

        // ── Book Now clicked ──────────────────────────────────────
        private void BtnBook_Click(object sender, EventArgs e)
        {
            int roomId = Convert.ToInt32((sender as Control).Tag);
            DataRow[] rows = _roomTable.Select($"RoomId = {roomId}");
            if (rows.Length == 0) return;

            DataRow r = rows[0];

            frmBooking booking = new frmBooking(
            roomId: Convert.ToInt32(r["RoomId"]),
            hotelName: r["HotelName"].ToString(),
            location: r["Location"].ToString(),
            roomType: r["RoomType"].ToString(),
            features: r["Features"].ToString(),
            maxGuests: Convert.ToInt32(r["MaxGuests"]),
            pricePerNight: Convert.ToDecimal(r["Price"]),
            discount: Convert.ToInt32(r["Discount"]),
            hotelId: Convert.ToInt32(r["HotelId"])
            );

            booking.ShowDialog();

            // Refresh room list after booking
            // (booked room is now unavailable so it disappears)
            LoadRooms(
                cmbLocation.SelectedItem?.ToString() ?? "All Locations",
                cmbRoomType.SelectedItem?.ToString() ?? "All Types",
                decimal.TryParse(txtMinPrice.Text, out decimal mn) ? mn : 0,
                decimal.TryParse(txtMaxPrice.Text, out decimal mx) ? mx : 99999,
                (int)nudGuests.Value
            );
        }

        // ── Search button ─────────────────────────────────────────
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtMinPrice.Text, out decimal min)) min = 0;
            if (!decimal.TryParse(txtMaxPrice.Text, out decimal max)) max = 99999;

            if (min > max)
            {
                MessageBox.Show("Min price cannot be greater than max price.",
                    "Filter Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Map ComboBox index to minimum rating value
            double[] ratingMap = { 0, 1, 2, 3, 4, 5 };
            double minRating = ratingMap[cmbRating.SelectedIndex];

            LoadRooms(
                cmbLocation.SelectedItem?.ToString() ?? "All Locations",
                cmbRoomType.SelectedItem?.ToString() ?? "All Types",
                min, max,
                (int)nudGuests.Value,
                minRating);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbLocation.SelectedIndex = 0;
            cmbRoomType.SelectedIndex = 0;
            cmbRating.SelectedIndex = 0;
            txtMinPrice.Text = "0";
            txtMaxPrice.Text = "99999";
            nudGuests.Value = 1;
            LoadRooms();
        }

        // ── Logout ────────────────────────────────────────────────
        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                SessionManager.Clear();
                this.Hide();
                new frmLogin().Show();
            }
        }

        // ── My Bookings button ────────────────────────────────────
        private void btnMyBookings_Click(object sender, EventArgs e)
        {
            frmMyBookings myBookings = new frmMyBookings();
            myBookings.ShowDialog();

            // Refresh room list when returning (cancelled bookings free rooms)
            LoadRooms(
                cmbLocation.SelectedItem?.ToString() ?? "All Locations",
                cmbRoomType.SelectedItem?.ToString() ?? "All Types",
                decimal.TryParse(txtMinPrice.Text, out decimal mn) ? mn : 0,
                decimal.TryParse(txtMaxPrice.Text, out decimal mx) ? mx : 99999,
                (int)nudGuests.Value
            );
            LoadRejectionBadge();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            new frmProfile().ShowDialog();

            // Refresh welcome label in case name changed
            lblWelcome.Text = "Welcome, " + SessionManager.UserName;
        }

        private void btnProfile_MouseEnter(object sender, EventArgs e)
            => btnProfile.BackColor = Color.FromArgb(8, 80, 65);
        private void btnProfile_MouseLeave(object sender, EventArgs e)
            => btnProfile.BackColor = Color.FromArgb(15, 110, 86);
        private void btnMyBookings_MouseEnter(object sender, EventArgs e)
            => btnMyBookings.BackColor = Color.FromArgb(8, 80, 65);
        private void btnMyBookings_MouseLeave(object sender, EventArgs e)
            => btnMyBookings.BackColor = Color.FromArgb(15, 110, 86);

        private void btnLogout_MouseEnter(object sender, EventArgs e)
            => btnLogout.BackColor = Color.FromArgb(74, 27, 12);
        private void btnLogout_MouseLeave(object sender, EventArgs e)
            => btnLogout.BackColor = Color.FromArgb(113, 43, 19);

        private void btnSearch_MouseEnter(object sender, EventArgs e)
            => btnSearch.BackColor = Color.FromArgb(15, 110, 86);
        private void btnSearch_MouseLeave(object sender, EventArgs e)
            => btnSearch.BackColor = Color.FromArgb(29, 158, 117);

        // ── Helpers ───────────────────────────────────────────────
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

        private Color RoomTypeColor(string type)
        {
            switch (type)
            {
                case "Suite": return Color.FromArgb(83, 74, 183);  // purple
                case "Double": return Color.FromArgb(29, 158, 117); // teal
                default: return Color.FromArgb(186, 117, 23); // amber
            }
        }

        private Color LightenColor(Color c)
            => Color.FromArgb(30, c.R, c.G, c.B);
    }
}