using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using StayEase.Helpers;

namespace StayEase.Forms
{
    public partial class frmReviews : Form
    {
        private int _hotelId;
        private string _hotelName;

        public frmReviews(int hotelId, string hotelName)
        {
            InitializeComponent();
            _hotelId = hotelId;
            _hotelName = hotelName;
            this.Text = $"Reviews — {hotelName}";
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            BuildUI();
        }

        private void BuildUI()
        {
            // Header
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.White,
                Padding = new Padding(20, 14, 20, 0)
            };

            Label lblTitle = new Label
            {
                Text = _hotelName,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 44, 42),
                Location = new Point(20, 12),
                AutoSize = true
            };

            // Fetch summary stats
            double avgRating = 0;
            int totalReviews = 0;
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
                            if (r.Read())
                            {
                                avgRating = Convert.ToDouble(r["Avg"]);
                                totalReviews = Convert.ToInt32(r["Total"]);
                            }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            Label lblAvg = new Label
            {
                Text = totalReviews == 0
                             ? "No reviews yet"
                             : $"★ {avgRating:F1}  ·  {totalReviews} review(s)",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = avgRating > 0
                             ? Color.FromArgb(186, 117, 23)
                             : Color.FromArgb(136, 135, 128),
                Location = new Point(20, 42),
                AutoSize = true
            };

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblAvg);
            this.Controls.Add(header);

            // Scrollable review list
            Panel scrollArea = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(245, 245, 243),
                Padding = new Padding(16, 12, 16, 12)
            };
            this.Controls.Add(scrollArea);

            // Load reviews
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT u.UserName, rv.Rating,
                               rv.Comment, rv.ReviewDate
                        FROM   Review rv
                        JOIN   Users  u ON rv.CustomerId = u.UserId
                        WHERE  rv.HotelId = @Id
                        ORDER  BY rv.ReviewDate DESC";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", _hotelId);
                        new SqlDataAdapter(cmd).Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            if (dt.Rows.Count == 0)
            {
                Label noReview = new Label
                {
                    Text = "No reviews have been submitted for this hotel yet.",
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.FromArgb(136, 135, 128),
                    Location = new Point(20, 40),
                    AutoSize = true
                };
                scrollArea.Controls.Add(noReview);
                return;
            }

            int cardY = 8;
            foreach (DataRow row in dt.Rows)
            {
                Panel card = BuildReviewCard(row, scrollArea.Width - 48);
                card.Location = new Point(8, cardY);
                scrollArea.Controls.Add(card);
                cardY += card.Height + 10;
            }

            scrollArea.AutoScrollMinSize = new Size(0, cardY + 12);
        }

        private Panel BuildReviewCard(DataRow row, int w)
        {
            string name = row["UserName"].ToString();
            int rating = Convert.ToInt32(row["Rating"]);
            string comment = row["Comment"].ToString();
            string date = Convert.ToDateTime(row["ReviewDate"])
                                    .ToString("dd MMM yyyy");

            // Star string
            string stars = new string('★', rating) +
                           new string('☆', 5 - rating);

            // Measure comment height
            int commentLines = Math.Max(1,
                (int)Math.Ceiling(comment.Length / 60.0));
            int cardH = 70 + commentLines * 18;

            Panel card = new Panel
            {
                Size = new Size(w, cardH),
                BackColor = Color.White,
                Padding = new Padding(14, 10, 14, 10)
            };

            // Accent left bar
            Panel accentBar = new Panel
            {
                Size = new Size(4, cardH),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(186, 117, 23)
            };
            card.Controls.Add(accentBar);

            // Reviewer name
            Label lblName = new Label
            {
                Text = name,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 44, 42),
                Location = new Point(18, 10),
                AutoSize = true
            };
            card.Controls.Add(lblName);

            // Date
            Label lblDate = new Label
            {
                Text = date,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(136, 135, 128),
                Location = new Point(w - 100, 12),
                Size = new Size(90, 18),
                TextAlign = ContentAlignment.MiddleRight
            };
            card.Controls.Add(lblDate);

            // Stars
            Label lblStars = new Label
            {
                Text = stars,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(186, 117, 23),
                Location = new Point(18, 32),
                AutoSize = true
            };
            card.Controls.Add(lblStars);

            // Comment
            Label lblComment = new Label
            {
                Text = comment,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(68, 68, 65),
                Location = new Point(18, 54),
                Size = new Size(w - 36, cardH - 60),
                AutoSize = false
            };
            card.Controls.Add(lblComment);

            return card;
        }
    }
}