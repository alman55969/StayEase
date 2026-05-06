using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using StayEase.Helpers;

namespace StayEase.Forms
{
    public partial class frmBooking : Form
    {
        // ── Room data passed in from Customer Home ────────────────
        private int _roomId;
        private int _hotelId;
        private string _hotelName;
        private string _location;
        private string _roomType;
        private string _features;
        private int _maxGuests;
        private decimal _pricePerNight;
        private int _discount;

        // ── Constructor receives room info ────────────────────────
        public frmBooking(int roomId, string hotelName, string location,
                  string roomType, string features,
                  int maxGuests, decimal pricePerNight,
                  int discount, int hotelId)
        {
            InitializeComponent();
            _roomId = roomId;
            _hotelName = hotelName;
            _location = location;
            _roomType = roomType;
            _features = features;
            _maxGuests = maxGuests;
            _pricePerNight = pricePerNight;
            _discount = discount;
            _hotelId = hotelId;
        }

        // ── On Load ───────────────────────────────────────────────
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Rounded panels
            RoundPanel(pnlSummary, 12);
            RoundPanel(pnlForm, 12);

            // Placeholders
            PlaceholderHelper.Set(txtName, "Enter your full name");
            PlaceholderHelper.Set(txtPhone, "e.g. 01712345678");
            PlaceholderHelper.Set(txtRequests, "Any special requests for your stay...");

            // Pre-fill name and phone from session user
            LoadUserDetails();

            // Date pickers — check-in from today, check-out tomorrow
            dtpCheckIn.MinDate = DateTime.Today;
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.MinDate = DateTime.Today.AddDays(1);
            dtpCheckOut.Value = DateTime.Today.AddDays(1);

            // Guest max from room
            nudGuests.Maximum = _maxGuests;

            // Populate summary panel
            PopulateSummary();

            // Wire date change events
            dtpCheckIn.ValueChanged += Dates_Changed;
            dtpCheckOut.ValueChanged += Dates_Changed;
            nudGuests.ValueChanged += (s, ev) => ValidateGuestCount();
        }

        // ── Pull user name and phone from DB ──────────────────────
        private void LoadUserDetails()
        {
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT UserName, Phone FROM Users WHERE UserId = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", SessionManager.UserId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                txtName.Text = r["UserName"].ToString();
                                txtPhone.Text = r["Phone"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ── Fill left summary panel ───────────────────────────────
        private void PopulateSummary()
        {
            lblHotelName.Text = _hotelName;
            lblLocation.Text = "📍 " + _location;
            lblValType.Text = _roomType;
            lblValGuests.Text = $"Up to {_maxGuests} guest(s)";
            lblValFeatures.Text = _features;

            if (_discount > 0)
            {
                decimal discounted = Math.Round(
                    _pricePerNight - (_pricePerNight * _discount / 100), 0);
                lblValPrice.Text = $"৳ {discounted:N0}  (was ৳ {_pricePerNight:N0})";
                lblValDiscount.Text = $"{_discount}% off — active offer";
                _pricePerNight = discounted; // use discounted going forward
            }
            else
            {
                lblValPrice.Text = $"৳ {_pricePerNight:N0}";
                lblValDiscount.Text = "None";
            }

            // Load rating for this hotel
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT ISNULL(AVG(CAST(Rating AS FLOAT)),0) AS Avg,
                     COUNT(*) AS Total
              FROM Review WHERE HotelId=@Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", _hotelId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                double avg = Convert.ToDouble(r["Avg"]);
                                int total = Convert.ToInt32(r["Total"]);
                                lblValRating.Text = avg > 0
                                    ? $"★ {avg:F1}  ({total} review(s))"
                                    : "No reviews yet";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            lnkSeeReviews.LinkClicked += (s, e) =>
                new frmReviews(_hotelId, _hotelName).ShowDialog(this);

            UpdateTotalPrice();
        }

        // ── Recalculate nights and total whenever dates change ────
        private void Dates_Changed(object sender, EventArgs e)
        {
            // Keep check-out always after check-in
            if (dtpCheckOut.Value <= dtpCheckIn.Value)
                dtpCheckOut.Value = dtpCheckIn.Value.AddDays(1);

            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            int nights = (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days;
            if (nights < 1) nights = 1;

            decimal total = _pricePerNight * nights;
            lblValNights.Text = $"{nights} night(s)";
            lblValTotal.Text = $"৳ {total:N0}";
        }

        private void ValidateGuestCount()
        {
            if (nudGuests.Value > _maxGuests)
            {
                MessageBox.Show(
                    $"This room allows a maximum of {_maxGuests} guest(s).",
                    "Guest Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudGuests.Value = _maxGuests;
            }
        }

        // ── Confirm Booking ───────────────────────────────────────
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // ── Validate inputs ───────────────────────────────────────
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            HighlightField(txtName, name);
            HighlightField(txtPhone, phone);

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter your full name.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus(); return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                phone, @"^01[3-9]\d{8}$"))
            {
                MessageBox.Show(
                    "Please enter a valid Bangladeshi phone number.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus(); return;
            }

            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
            {
                MessageBox.Show("Check-out date must be after check-in date.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int nights = (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days;
            decimal totalPrice = _pricePerNight * nights;

            // ── Open payment form ─────────────────────────────────────
            frmPayment payment = new frmPayment(
                roomId: _roomId,
                customerId: SessionManager.UserId,
                hotelName: _hotelName,
                roomType: _roomType,
                checkIn: dtpCheckIn.Value.Date,
                checkOut: dtpCheckOut.Value.Date,
                totalPrice: totalPrice,
                specialRequest: txtRequests.Text.Trim()
            );

            payment.ShowDialog(this);

            // If payment completed successfully, close booking form too
            if (payment.PaymentSuccessful)
                this.Close();
        }

        // ── Cancel ────────────────────────────────────────────────
        private void btnCancel_Click(object sender, EventArgs e)
            => this.Close();

        // ── Hover effects ─────────────────────────────────────────
        private void btnConfirm_MouseEnter(object sender, EventArgs e)
            => btnConfirm.BackColor = Color.FromArgb(15, 110, 86);
        private void btnConfirm_MouseLeave(object sender, EventArgs e)
            => btnConfirm.BackColor = Color.FromArgb(29, 158, 117);

        private void btnCancel_MouseEnter(object sender, EventArgs e)
            => btnCancel.BackColor = Color.FromArgb(180, 178, 168);
        private void btnCancel_MouseLeave(object sender, EventArgs e)
            => btnCancel.BackColor = Color.FromArgb(211, 209, 199);

        // ── Focus glow on textboxes ───────────────────────────────
        private void TextBox_Enter(object sender, EventArgs e)
        {
            if (sender is TextBox tb) tb.BackColor = Color.White;
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox tb &&
                tb.BackColor != Color.FromArgb(252, 235, 235))
                tb.BackColor = Color.FromArgb(248, 248, 248);
        }

        // ── Helpers ───────────────────────────────────────────────
        private void HighlightField(TextBox tb, string value)
        {
            tb.BackColor = string.IsNullOrEmpty(value)
                ? Color.FromArgb(252, 235, 235)
                : Color.FromArgb(248, 248, 248);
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