using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using StayEase.Helpers;

namespace StayEase.Forms
{
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            MakeRoundedPanel(pnlCard, 20);
            pnlCard.Paint += PnlCard_Paint;

            // Placeholders
            PlaceholderHelper.Set(txtName, "Enter your full name");
            PlaceholderHelper.Set(txtEmail, "Enter your email");
            PlaceholderHelper.Set(txtPhone, "e.g. 01712345678");
            PlaceholderHelper.Set(txtPassword, "Create a password (min 6 chars)");
            PlaceholderHelper.Set(txtConfirm, "Re-enter your password");

            // Live password match
            txtPassword.TextChanged += CheckPasswordMatch;
            txtConfirm.TextChanged += CheckPasswordMatch;
        }

        private void MakeRoundedPanel(Panel pnl, int radius)
        {
            var gp = new GraphicsPath();
            gp.AddArc(0, 0, radius, radius, 180, 90);
            gp.AddArc(pnl.Width - radius, 0, radius, radius, 270, 90);
            gp.AddArc(pnl.Width - radius, pnl.Height - radius, radius, radius, 0, 90);
            gp.AddArc(0, pnl.Height - radius, radius, radius, 90, 90);
            gp.CloseAllFigures();
            pnl.Region = new Region(gp);
        }

        private void PnlCard_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(Color.FromArgb(20, 0, 0, 0), 1))
                e.Graphics.DrawRoundedRectangle(pen, 1, 1,
                    pnlCard.Width - 2, pnlCard.Height - 2, 20);
        }

        // ── Show / hide password ──────────────────────────────────
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool show = chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = !show;
            txtConfirm.UseSystemPasswordChar = !show;
        }

        // ── Live password match indicator ─────────────────────────
        private void CheckPasswordMatch(object sender, EventArgs e)
        {
            if (txtConfirm.Text.Length == 0)
            {
                txtConfirm.BackColor = Color.FromArgb(248, 248, 248);
                return;
            }
            txtConfirm.BackColor = txtPassword.Text == txtConfirm.Text
                ? Color.FromArgb(225, 245, 238)   // light green  = match
                : Color.FromArgb(252, 235, 235);  // light red    = mismatch
        }

        // ── Validation helpers ────────────────────────────────────
        private bool IsValidEmail(string email) =>
            Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase);

        private bool IsValidPhone(string phone) =>
            Regex.IsMatch(phone, @"^01[3-9]\d{8}$");

        private void HighlightField(TextBox tb)
        {
            tb.BackColor = string.IsNullOrWhiteSpace(tb.Text)
                ? Color.FromArgb(252, 235, 235)
                : Color.FromArgb(248, 248, 248);
        }

        // ── Register ──────────────────────────────────────────────
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;
            string role = cmbRole.SelectedItem.ToString();

            // Highlight empty fields
            HighlightField(txtName);
            HighlightField(txtEmail);
            HighlightField(txtPhone);
            HighlightField(txtPassword);
            HighlightField(txtConfirm);

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("All fields are required.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus(); return;
            }

            if (!IsValidPhone(phone))
            {
                MessageBox.Show(
                    "Enter a valid Bangladeshi number.\nExample: 01712345678",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus(); return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus(); return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirm.Focus(); return;
            }

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    // Check duplicate email
                    using (SqlCommand chk = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE Email = @Email", conn))
                    {
                        chk.Parameters.AddWithValue("@Email", email);
                        if ((int)chk.ExecuteScalar() > 0)
                        {
                            MessageBox.Show(
                                "This email is already registered. Please sign in.",
                                "Email Exists",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtEmail.Focus(); return;
                        }
                    }

                    // Insert user
                    string sql = @"INSERT INTO Users
                                   (UserName, Password, Email, Phone, Role, JoinDate)
                                   VALUES
                                   (@Name, @Password, @Email, @Phone, @Role, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@Role", role);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Account created successfully!\nYou can now sign in.",
                    "Welcome to StayEase",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Back to login ─────────────────────────────────────────
        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
            => this.Close();

        // ── Hover effects ─────────────────────────────────────────
        private void btnRegister_MouseEnter(object sender, EventArgs e)
            => btnRegister.BackColor = Color.FromArgb(15, 110, 86);

        private void btnRegister_MouseLeave(object sender, EventArgs e)
            => btnRegister.BackColor = Color.FromArgb(29, 158, 117);

        // ── Focus glow on textboxes ───────────────────────────────
        private void TextBox_Enter(object sender, EventArgs e)
        {
            if (sender is TextBox tb) tb.BackColor = Color.White;
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox tb &&
                tb.BackColor != Color.FromArgb(225, 245, 238) &&
                tb.BackColor != Color.FromArgb(252, 235, 235))
                tb.BackColor = Color.FromArgb(248, 248, 248);
        }

        // ── Enter key submits ─────────────────────────────────────
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                btnRegister_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}