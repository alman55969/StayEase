using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using StayEase.Helpers;

namespace StayEase.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            MakeRoundedPanel(pnlCard, 20);
            pnlCard.Paint += PnlCard_Paint;

            // Placeholders for older .NET Framework
            PlaceholderHelper.Set(txtEmail, "Enter your email");
            PlaceholderHelper.Set(txtPassword, "Enter your password");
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
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        // ── Login ─────────────────────────────────────────────────
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cmbRole.SelectedItem.ToString();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT UserId, UserName, Role, Address
                             FROM Users
                             WHERE Email    = @Email
                               AND Password = @Password
                               AND Role     = @Role";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@Role", role);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                SessionManager.UserId =
                                    Convert.ToInt32(reader["UserId"]);
                                SessionManager.UserName =
                                    reader["UserName"].ToString();
                                SessionManager.Role =
                                    reader["Role"].ToString();
                                string address =
                                    reader["Address"].ToString();
                                reader.Close();

                                // Block suspended owners
                                if (SessionManager.Role == "Owner" &&
                                    address == "SUSPENDED")
                                {
                                    SessionManager.Clear();
                                    MessageBox.Show(
                                        "Your account has been suspended " +
                                        "by the administrator.\n" +
                                        "Please contact support.",
                                        "Account Suspended",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                                    return;
                                }

                                this.Hide();

                                switch (SessionManager.Role)
                                {
                                    case "Customer":
                                        new frmCustomerHome().Show();
                                        MessageBox.Show("Welcome, " + SessionManager.UserName
                                            + "!\nLogin Success");
                                        break;
                                    case "Owner":
                                        new frmOwnerDashboard().Show();
                                        MessageBox.Show("Welcome, " + SessionManager.UserName
                                            + "!\nLogin Success");
                                        break;
                                    case "SuperAdmin":
                                        new frmSuperAdmin().Show();
                                        MessageBox.Show("Welcome, " + SessionManager.UserName
                                            + "!\nLogin Success");
                                        break;
                                }
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Invalid email, password, or role.",
                                    "Login Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Register link ─────────────────────────────────────────
        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new frmRegister().ShowDialog();
        }

        // ── Hover effects ─────────────────────────────────────────
        private void btnLogin_MouseEnter(object sender, EventArgs e)
            => btnLogin.BackColor = Color.FromArgb(15, 110, 86);

        private void btnLogin_MouseLeave(object sender, EventArgs e)
            => btnLogin.BackColor = Color.FromArgb(29, 158, 117);

        // ── Enter key submits ─────────────────────────────────────
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                btnLogin_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}