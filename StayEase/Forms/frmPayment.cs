using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using StayEase.Helpers;

namespace StayEase.Forms
{
    public partial class frmPayment : Form
    {
        // ── Data passed in from frmBooking ────────────────────────
        private int _roomId;
        private int _customerId;
        private string _hotelName;
        private string _roomType;
        private DateTime _checkIn;
        private DateTime _checkOut;
        private int _nights;
        private decimal _totalPrice;
        private string _specialRequest;

        // ── Set true when payment succeeds ────────────────────────
        public bool PaymentSuccessful { get; private set; } = false;
        public int NewBookingId { get; private set; } = 0;

        public frmPayment(int roomId, int customerId,
                          string hotelName, string roomType,
                          DateTime checkIn, DateTime checkOut,
                          decimal totalPrice, string specialRequest)
        {
            InitializeComponent();
            _roomId = roomId;
            _customerId = customerId;
            _hotelName = hotelName;
            _roomType = roomType;
            _checkIn = checkIn;
            _checkOut = checkOut;
            _nights = (checkOut - checkIn).Days;
            _totalPrice = totalPrice;
            _specialRequest = specialRequest;
        }

        // ── On Load ───────────────────────────────────────────────
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            RoundPanel(pnlSummary, 12);
            RoundPanel(pnlMethod, 12);

            // Placeholders
            PlaceholderHelper.Set(txtCardNumber, "Card number");
            PlaceholderHelper.Set(txtCardExpiry, "MM/YY");
            PlaceholderHelper.Set(txtCardCVV, "CVV");
            PlaceholderHelper.Set(txtMobileNumber, "Mobile number e.g. 01XXXXXXXXX");

            // Populate summary
            lblHotel.Text = _hotelName;
            lblRoomDates.Text =
                $"{_roomType}  ·  " +
                $"{_checkIn:dd MMM yyyy} → {_checkOut:dd MMM yyyy}";
            lblNights.Text = $"{_nights} night(s)";
            lblTotal.Text = $"Total:  ৳ {_totalPrice:N0}";
            btnPay.Text = $"Pay  ৳ {_totalPrice:N0}  Now";

            // Wire radio buttons
            rbCash.CheckedChanged += RadioChanged;
            rbCard.CheckedChanged += RadioChanged;
            rbBkash.CheckedChanged += RadioChanged;
            rbNagad.CheckedChanged += RadioChanged;

            // Start with Cash selected
            rbCash.Checked = true;
        }

        // ── Show/hide sub-panels based on method ──────────────────
        private void RadioChanged(object sender, EventArgs e)
        {
            pnlCardDetails.Visible = rbCard.Checked;
            pnlMobileDetails.Visible = rbBkash.Checked || rbNagad.Checked;

            if (pnlMobileDetails.Visible)
            {
                string hint = rbBkash.Checked
                    ? "bKash number e.g. 01XXXXXXXXX"
                    : "Nagad number e.g. 01XXXXXXXXX";
                PlaceholderHelper.Set(txtMobileNumber, hint);
            }
        }

        // ── Determine selected payment method string ──────────────
        private string GetSelectedMethod()
        {
            if (rbCard.Checked) return "Credit/Debit Card";
            if (rbBkash.Checked) return "Mobile Banking (bKash)";
            if (rbNagad.Checked) return "Mobile Banking (Nagad)";
            return "Cash on Arrival";
        }

        // ── Validate payment details ──────────────────────────────
        private bool ValidatePaymentDetails()
        {
            if (rbCard.Checked)
            {
                string cardNum = txtCardNumber.Text.Trim();
                string expiry = txtCardExpiry.Text.Trim();
                string cvv = txtCardCVV.Text.Trim();

                if (cardNum.Length < 16 || !IsAllDigits(cardNum.Replace(" ", "")))
                {
                    MessageBox.Show(
                        "Please enter a valid 16-digit card number.",
                        "Card Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCardNumber.Focus(); return false;
                }
                if (!System.Text.RegularExpressions.Regex.IsMatch(
                    expiry, @"^(0[1-9]|1[0-2])\/\d{2}$"))
                {
                    MessageBox.Show(
                        "Please enter expiry in MM/YY format.",
                        "Card Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCardExpiry.Focus(); return false;
                }
                if (cvv.Length < 3 || !IsAllDigits(cvv))
                {
                    MessageBox.Show(
                        "Please enter a valid 3-digit CVV.",
                        "Card Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCardCVV.Focus(); return false;
                }
            }

            if (rbBkash.Checked || rbNagad.Checked)
            {
                string mobile = txtMobileNumber.Text.Trim();
                if (!System.Text.RegularExpressions.Regex.IsMatch(
                    mobile, @"^01[3-9]\d{8}$"))
                {
                    MessageBox.Show(
                        "Please enter a valid Bangladeshi mobile number.",
                        "Mobile Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMobileNumber.Focus(); return false;
                }
            }

            return true;
        }

        private bool IsAllDigits(string s)
        {
            foreach (char c in s)
                if (!char.IsDigit(c)) return false;
            return true;
        }

        // ── Pay Now ───────────────────────────────────────────────
        private void btnPay_Click(object sender, EventArgs e)
        {
            if (!ValidatePaymentDetails()) return;

            string method = GetSelectedMethod();

            // Final confirmation
            string msg =
                $"Confirm payment of  ৳ {_totalPrice:N0}  via {method}?\n\n" +
                $"  Hotel    : {_hotelName}\n" +
                $"  Room     : {_roomType}\n" +
                $"  Check-in : {_checkIn:dd MMM yyyy}\n" +
                $"  Check-out: {_checkOut:dd MMM yyyy}\n" +
                $"  Nights   : {_nights}";

            if (MessageBox.Show(msg, "Confirm Payment",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes) return;

            // Show processing state
            btnPay.Enabled = false;
            btnPay.Text = "Processing…";

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Insert Booking
                            string bookingSql = @"
                                INSERT INTO Booking
                                    (CustomerId, RoomId, CheckIn, CheckOut,
                                     TotalPrice, Status, BookingDate,
                                     SpecialRequest)
                                OUTPUT INSERTED.BookingId
                                VALUES
                                    (@CId, @RId, @CI, @CO,
                                     @TP, 'Confirmed', GETDATE(), @SR)";

                            int bookingId;
                            using (SqlCommand cmd =
                                new SqlCommand(bookingSql, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@CId", _customerId);
                                cmd.Parameters.AddWithValue("@RId", _roomId);
                                cmd.Parameters.AddWithValue("@CI", _checkIn.Date);
                                cmd.Parameters.AddWithValue("@CO", _checkOut.Date);
                                cmd.Parameters.AddWithValue("@TP", _totalPrice);
                                cmd.Parameters.AddWithValue("@SR",
                                    string.IsNullOrWhiteSpace(_specialRequest)
                                    ? (object)DBNull.Value
                                    : _specialRequest);
                                bookingId = (int)cmd.ExecuteScalar();
                            }

                            // 2. Insert Payment
                            string paymentSql = @"
                                INSERT INTO Payment
                                    (BookingId, Amount, PaymentDate,
                                     Method, RefundAmount)
                                VALUES
                                    (@BId, @Amt, GETDATE(), @Method, 0)";

                            using (SqlCommand cmd =
                                new SqlCommand(paymentSql, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@BId", bookingId);
                                cmd.Parameters.AddWithValue("@Amt", _totalPrice);
                                cmd.Parameters.AddWithValue("@Method", method);
                                cmd.ExecuteNonQuery();
                            }

                            // 3. Mark room as Booked
                            using (SqlCommand cmd = new SqlCommand(
                                "UPDATE Room SET RoomStatus='Booked' WHERE RoomId=@Id",
                                conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Id", _roomId);
                                cmd.ExecuteNonQuery();
                            }

                            trans.Commit();

                            // Store results for caller
                            NewBookingId = bookingId;
                            PaymentSuccessful = true;

                            // Show success
                            ShowSuccessScreen(bookingId, method);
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
                btnPay.Enabled = true;
                btnPay.Text = $"Pay  ৳ {_totalPrice:N0}  Now";
                MessageBox.Show("Payment failed: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Success screen ────────────────────────────────────────
        private void ShowSuccessScreen(int bookingId, string method)
        {
            // Hide all controls
            foreach (Control c in this.Controls)
                c.Visible = false;

            // Build success panel
            Panel success = new Panel
            {
                Size = new Size(440, 340),
                Location = new Point(30, 80),
                BackColor = Color.White
            };
            RoundPanel(success, 16);
            this.Controls.Add(success);

            // Big tick
            Label tick = new Label
            {
                Text = "✓",
                Font = new Font("Segoe UI", 42, FontStyle.Bold),
                ForeColor = Color.FromArgb(29, 158, 117),
                Location = new Point(0, 30),
                Size = new Size(440, 70),
                TextAlign = ContentAlignment.MiddleCenter
            };
            success.Controls.Add(tick);

            Label lblDone = new Label
            {
                Text = "Payment Successful!",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(29, 158, 117),
                Location = new Point(0, 112),
                Size = new Size(440, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };
            success.Controls.Add(lblDone);

            Label lblInfo = new Label
            {
                Text =
                    $"Booking ID : #{bookingId}\n" +
                    $"Amount     : ৳ {_totalPrice:N0}\n" +
                    $"Method     : {method}\n" +
                    $"Hotel      : {_hotelName}\n" +
                    $"Check-in   : {_checkIn:dd MMM yyyy}\n" +
                    $"Check-out  : {_checkOut:dd MMM yyyy}",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(60, 154),
                Size = new Size(320, 140),
                AutoSize = false
            };
            success.Controls.Add(lblInfo);

            // View Receipt button
            Button btnViewReceipt = new Button
            {
                Text = "View Receipt",
                Size = new Size(200, 42),
                Location = new Point(30, 440),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(29, 158, 117),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnViewReceipt.FlatAppearance.BorderSize = 0;
            btnViewReceipt.Click += (s, e) =>
                new frmReceipt(bookingId).ShowDialog(this);
            this.Controls.Add(btnViewReceipt);

            // Done button
            Button btnDone = new Button
            {
                Text = "Done",
                Size = new Size(120, 42),
                Location = new Point(240, 440),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(211, 209, 199),
                ForeColor = Color.FromArgb(68, 68, 65),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDone.FlatAppearance.BorderSize = 0;
            btnDone.Click += (s, e) => this.Close();
            this.Controls.Add(btnDone);
        }

        // ── Cancel ────────────────────────────────────────────────
        private void btnCancel_Click(object sender, EventArgs e)
            => this.Close();

        // ── Hover effects ─────────────────────────────────────────
        private void btnPay_MouseEnter(object sender, EventArgs e)
            => btnPay.BackColor = Color.FromArgb(15, 110, 86);
        private void btnPay_MouseLeave(object sender, EventArgs e)
            => btnPay.BackColor = Color.FromArgb(29, 158, 117);

        private void btnCancel_MouseEnter(object sender, EventArgs e)
            => btnCancel.BackColor = Color.FromArgb(180, 178, 168);
        private void btnCancel_MouseLeave(object sender, EventArgs e)
            => btnCancel.BackColor = Color.FromArgb(211, 209, 199);

        // ── Helper ────────────────────────────────────────────────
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