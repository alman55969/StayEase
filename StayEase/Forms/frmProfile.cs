using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using StayEase.Helpers;

namespace StayEase.Forms
{
    public partial class frmProfile : Form
    {
        public frmProfile()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            RoundPanel(pnlCard, 16);
            pnlCard.Paint += (s, pe) =>
            {
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(20, 0, 0, 0), 1))
                    pe.Graphics.DrawRoundedRectangle(pen, 1, 1,
                        pnlCard.Width - 2, pnlCard.Height - 2, 16);
            };

            PlaceholderHelper.Set(txtPassword, "Leave blank to keep current password");
            PlaceholderHelper.Set(txtConfirm, "Re-enter new password");

            txtPassword.TextChanged += CheckPasswordMatch;
            txtConfirm.TextChanged += CheckPasswordMatch;

            LoadProfile();
        }

        // ── Load current user data from DB ────────────────────────
        private void LoadProfile()
        {
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string sql =
                        "SELECT UserName, Email, Phone FROM Users WHERE UserId=@Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", SessionManager.UserId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                txtName.Text = r["UserName"].ToString();
                                txtEmail.Text = r["Email"].ToString();
                                txtPhone.Text = r["Phone"].ToString();
                                lblDisplayName.Text = r["UserName"].ToString();
                                lblRoleBadge.Text = SessionManager.Role;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Live password match ───────────────────────────────────
        private void CheckPasswordMatch(object sender, EventArgs e)
        {
            if (txtConfirm.Text.Length == 0)
            {
                txtConfirm.BackColor = Color.FromArgb(248, 248, 248);
                return;
            }
            txtConfirm.BackColor = txtPassword.Text == txtConfirm.Text
                ? Color.FromArgb(225, 245, 238)
                : Color.FromArgb(252, 235, 235);
        }

        // ── Show / hide password ──────────────────────────────────
        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShow.Checked;
            txtConfirm.UseSystemPasswordChar = !chkShow.Checked;
        }

        // ── Save changes ──────────────────────────────────────────
        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string newPass = txtPassword.Text;
            string confirm = txtConfirm.Text;

            // Validation
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Name cannot be empty.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus(); return;
            }

            if (!Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase))
            {
                MessageBox.Show("Please enter a valid email address.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus(); return;
            }

            if (!Regex.IsMatch(phone, @"^01[3-9]\d{8}$"))
            {
                MessageBox.Show(
                    "Please enter a valid Bangladeshi phone number.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus(); return;
            }

            // Password change is optional — only validate if filled
            bool changingPassword = !string.IsNullOrEmpty(newPass);
            if (changingPassword)
            {
                if (newPass.Length < 6)
                {
                    MessageBox.Show("New password must be at least 6 characters.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus(); return;
                }
                if (newPass != confirm)
                {
                    MessageBox.Show("Passwords do not match.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirm.Focus(); return;
                }
            }

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    // Check email not taken by another user
                    using (SqlCommand chk = new SqlCommand(
                        @"SELECT COUNT(*) FROM Users
                          WHERE Email=@Email AND UserId<>@Id", conn))
                    {
                        chk.Parameters.AddWithValue("@Email", email);
                        chk.Parameters.AddWithValue("@Id", SessionManager.UserId);
                        if ((int)chk.ExecuteScalar() > 0)
                        {
                            MessageBox.Show(
                                "This email is already used by another account.",
                                "Email Taken",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtEmail.Focus(); return;
                        }
                    }

                    // Build update SQL dynamically
                    string sql = changingPassword
                        ? @"UPDATE Users
                            SET UserName=@Name, Email=@Email,
                                Phone=@Phone, Password=@Pass
                            WHERE UserId=@Id"
                        : @"UPDATE Users
                            SET UserName=@Name, Email=@Email, Phone=@Phone
                            WHERE UserId=@Id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@Id", SessionManager.UserId);
                        if (changingPassword)
                            cmd.Parameters.AddWithValue("@Pass", newPass);

                        cmd.ExecuteNonQuery();
                    }
                }

                // Update session name live
                SessionManager.UserName = name;
                lblDisplayName.Text = name;

                // Clear password fields after save
                txtPassword.Clear();
                txtConfirm.Clear();
                txtConfirm.BackColor = Color.FromArgb(248, 248, 248);

                MessageBox.Show(
                    "Profile updated successfully!",
                    "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving profile: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Close ─────────────────────────────────────────────────
        private void btnClose_Click(object sender, EventArgs e)
            => this.Close();

        // ── Focus glow ────────────────────────────────────────────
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

        // ── Hover effects ─────────────────────────────────────────
        private void btnSave_MouseEnter(object sender, EventArgs e)
            => btnSave.BackColor = Color.FromArgb(15, 110, 86);
        private void btnSave_MouseLeave(object sender, EventArgs e)
            => btnSave.BackColor = Color.FromArgb(29, 158, 117);

        private void btnClose_MouseEnter(object sender, EventArgs e)
            => btnClose.BackColor = Color.FromArgb(180, 178, 168);
        private void btnClose_MouseLeave(object sender, EventArgs e)
            => btnClose.BackColor = Color.FromArgb(211, 209, 199);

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