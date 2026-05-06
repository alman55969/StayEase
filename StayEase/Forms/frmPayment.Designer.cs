namespace StayEase.Forms
{
    partial class frmPayment
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblNights = new System.Windows.Forms.Label();
            this.lblRoomDates = new System.Windows.Forms.Label();
            this.lblHotel = new System.Windows.Forms.Label();
            this.lblOrderTitle = new System.Windows.Forms.Label();
            this.pnlStrip = new System.Windows.Forms.Panel();
            this.pnlMethod = new System.Windows.Forms.Panel();
            this.pnlMobileDetails = new System.Windows.Forms.Panel();
            this.txtMobileNumber = new System.Windows.Forms.TextBox();
            this.pnlCardDetails = new System.Windows.Forms.Panel();
            this.txtCardCVV = new System.Windows.Forms.TextBox();
            this.txtCardExpiry = new System.Windows.Forms.TextBox();
            this.txtCardNumber = new System.Windows.Forms.TextBox();
            this.rbBkash = new System.Windows.Forms.RadioButton();
            this.rbNagad = new System.Windows.Forms.RadioButton();
            this.rbCard = new System.Windows.Forms.RadioButton();
            this.rbCash = new System.Windows.Forms.RadioButton();
            this.lblMethodTitle = new System.Windows.Forms.Label();
            this.pnlStrip2 = new System.Windows.Forms.Panel();
            this.btnPay = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlSummary.SuspendLayout();
            this.pnlMethod.SuspendLayout();
            this.pnlMobileDetails.SuspendLayout();
            this.pnlCardDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSummary
            // 
            this.pnlSummary.BackColor = System.Drawing.Color.White;
            this.pnlSummary.Controls.Add(this.lblTotal);
            this.pnlSummary.Controls.Add(this.lblNights);
            this.pnlSummary.Controls.Add(this.lblRoomDates);
            this.pnlSummary.Controls.Add(this.lblHotel);
            this.pnlSummary.Controls.Add(this.lblOrderTitle);
            this.pnlSummary.Controls.Add(this.pnlStrip);
            this.pnlSummary.Location = new System.Drawing.Point(30, 20);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(440, 160);
            this.pnlSummary.TabIndex = 0;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(158)))), ((int)(((byte)(117)))));
            this.lblTotal.Location = new System.Drawing.Point(20, 122);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(113, 30);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "Total: ৳ 0";
            // 
            // lblNights
            // 
            this.lblNights.AutoSize = true;
            this.lblNights.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(135)))), ((int)(((byte)(128)))));
            this.lblNights.Location = new System.Drawing.Point(20, 96);
            this.lblNights.Name = "lblNights";
            this.lblNights.Size = new System.Drawing.Size(24, 20);
            this.lblNights.TabIndex = 4;
            this.lblNights.Text = "—";
            // 
            // lblRoomDates
            // 
            this.lblRoomDates.AutoSize = true;
            this.lblRoomDates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(135)))), ((int)(((byte)(128)))));
            this.lblRoomDates.Location = new System.Drawing.Point(20, 74);
            this.lblRoomDates.Name = "lblRoomDates";
            this.lblRoomDates.Size = new System.Drawing.Size(24, 20);
            this.lblRoomDates.TabIndex = 3;
            this.lblRoomDates.Text = "—";
            // 
            // lblHotel
            // 
            this.lblHotel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHotel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(158)))), ((int)(((byte)(117)))));
            this.lblHotel.Location = new System.Drawing.Point(20, 48);
            this.lblHotel.Name = "lblHotel";
            this.lblHotel.Size = new System.Drawing.Size(400, 22);
            this.lblHotel.TabIndex = 2;
            this.lblHotel.Text = "—";
            // 
            // lblOrderTitle
            // 
            this.lblOrderTitle.AutoSize = true;
            this.lblOrderTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(42)))));
            this.lblOrderTitle.Location = new System.Drawing.Point(20, 18);
            this.lblOrderTitle.Name = "lblOrderTitle";
            this.lblOrderTitle.Size = new System.Drawing.Size(155, 25);
            this.lblOrderTitle.TabIndex = 1;
            this.lblOrderTitle.Text = "Order Summary";
            // 
            // pnlStrip
            // 
            this.pnlStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(158)))), ((int)(((byte)(117)))));
            this.pnlStrip.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip.Name = "pnlStrip";
            this.pnlStrip.Size = new System.Drawing.Size(440, 6);
            this.pnlStrip.TabIndex = 0;
            // 
            // pnlMethod
            // 
            this.pnlMethod.BackColor = System.Drawing.Color.White;
            this.pnlMethod.Controls.Add(this.pnlMobileDetails);
            this.pnlMethod.Controls.Add(this.pnlCardDetails);
            this.pnlMethod.Controls.Add(this.rbBkash);
            this.pnlMethod.Controls.Add(this.rbNagad);
            this.pnlMethod.Controls.Add(this.rbCard);
            this.pnlMethod.Controls.Add(this.rbCash);
            this.pnlMethod.Controls.Add(this.lblMethodTitle);
            this.pnlMethod.Controls.Add(this.pnlStrip2);
            this.pnlMethod.Location = new System.Drawing.Point(30, 196);
            this.pnlMethod.Name = "pnlMethod";
            this.pnlMethod.Size = new System.Drawing.Size(440, 260);
            this.pnlMethod.TabIndex = 1;
            // 
            // pnlMobileDetails
            // 
            this.pnlMobileDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.pnlMobileDetails.Controls.Add(this.txtMobileNumber);
            this.pnlMobileDetails.Location = new System.Drawing.Point(20, 186);
            this.pnlMobileDetails.Name = "pnlMobileDetails";
            this.pnlMobileDetails.Size = new System.Drawing.Size(400, 36);
            this.pnlMobileDetails.TabIndex = 7;
            this.pnlMobileDetails.Visible = false;
            // 
            // txtMobileNumber
            // 
            this.txtMobileNumber.BackColor = System.Drawing.Color.White;
            this.txtMobileNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMobileNumber.Location = new System.Drawing.Point(8, 4);
            this.txtMobileNumber.Name = "txtMobileNumber";
            this.txtMobileNumber.Size = new System.Drawing.Size(240, 27);
            this.txtMobileNumber.TabIndex = 0;
            // 
            // pnlCardDetails
            // 
            this.pnlCardDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.pnlCardDetails.Controls.Add(this.txtCardCVV);
            this.pnlCardDetails.Controls.Add(this.txtCardExpiry);
            this.pnlCardDetails.Controls.Add(this.txtCardNumber);
            this.pnlCardDetails.Location = new System.Drawing.Point(20, 132);
            this.pnlCardDetails.Name = "pnlCardDetails";
            this.pnlCardDetails.Size = new System.Drawing.Size(400, 56);
            this.pnlCardDetails.TabIndex = 6;
            this.pnlCardDetails.Visible = false;
            // 
            // txtCardCVV
            // 
            this.txtCardCVV.BackColor = System.Drawing.Color.White;
            this.txtCardCVV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCardCVV.Location = new System.Drawing.Point(334, 14);
            this.txtCardCVV.Name = "txtCardCVV";
            this.txtCardCVV.Size = new System.Drawing.Size(60, 27);
            this.txtCardCVV.TabIndex = 2;
            // 
            // txtCardExpiry
            // 
            this.txtCardExpiry.BackColor = System.Drawing.Color.White;
            this.txtCardExpiry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCardExpiry.Location = new System.Drawing.Point(258, 14);
            this.txtCardExpiry.Name = "txtCardExpiry";
            this.txtCardExpiry.Size = new System.Drawing.Size(70, 27);
            this.txtCardExpiry.TabIndex = 1;
            // 
            // txtCardNumber
            // 
            this.txtCardNumber.BackColor = System.Drawing.Color.White;
            this.txtCardNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCardNumber.Location = new System.Drawing.Point(8, 14);
            this.txtCardNumber.Name = "txtCardNumber";
            this.txtCardNumber.Size = new System.Drawing.Size(240, 27);
            this.txtCardNumber.TabIndex = 0;
            // 
            // rbBkash
            // 
            this.rbBkash.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbBkash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbBkash.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbBkash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(42)))));
            this.rbBkash.Location = new System.Drawing.Point(20, 140);
            this.rbBkash.Name = "rbBkash";
            this.rbBkash.Size = new System.Drawing.Size(400, 36);
            this.rbBkash.TabIndex = 5;
            this.rbBkash.Text = "📱  Mobile Banking — bKash";
            this.rbBkash.UseVisualStyleBackColor = true;
            // 
            // rbNagad
            // 
            this.rbNagad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbNagad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbNagad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbNagad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(42)))));
            this.rbNagad.Location = new System.Drawing.Point(20, 184);
            this.rbNagad.Name = "rbNagad";
            this.rbNagad.Size = new System.Drawing.Size(400, 36);
            this.rbNagad.TabIndex = 4;
            this.rbNagad.Text = "📱  Mobile Banking — Nagad";
            this.rbNagad.UseVisualStyleBackColor = true;
            // 
            // rbCard
            // 
            this.rbCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbCard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(42)))));
            this.rbCard.Location = new System.Drawing.Point(20, 96);
            this.rbCard.Name = "rbCard";
            this.rbCard.Size = new System.Drawing.Size(400, 36);
            this.rbCard.TabIndex = 3;
            this.rbCard.Text = "💳  Credit / Debit Card";
            this.rbCard.UseVisualStyleBackColor = true;
            // 
            // rbCash
            // 
            this.rbCash.Checked = true;
            this.rbCash.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbCash.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbCash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(42)))));
            this.rbCash.Location = new System.Drawing.Point(20, 52);
            this.rbCash.Name = "rbCash";
            this.rbCash.Size = new System.Drawing.Size(400, 36);
            this.rbCash.TabIndex = 2;
            this.rbCash.TabStop = true;
            this.rbCash.Text = "💵  Cash on Arrival";
            this.rbCash.UseVisualStyleBackColor = true;
            // 
            // lblMethodTitle
            // 
            this.lblMethodTitle.AutoSize = true;
            this.lblMethodTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMethodTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(42)))));
            this.lblMethodTitle.Location = new System.Drawing.Point(20, 18);
            this.lblMethodTitle.Name = "lblMethodTitle";
            this.lblMethodTitle.Size = new System.Drawing.Size(222, 25);
            this.lblMethodTitle.TabIndex = 1;
            this.lblMethodTitle.Text = "Select Payment Method";
            // 
            // pnlStrip2
            // 
            this.pnlStrip2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(158)))), ((int)(((byte)(117)))));
            this.pnlStrip2.Location = new System.Drawing.Point(0, 0);
            this.pnlStrip2.Name = "pnlStrip2";
            this.pnlStrip2.Size = new System.Drawing.Size(440, 6);
            this.pnlStrip2.TabIndex = 0;
            // 
            // btnPay
            // 
            this.btnPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(158)))), ((int)(((byte)(117)))));
            this.btnPay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPay.FlatAppearance.BorderSize = 0;
            this.btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnPay.ForeColor = System.Drawing.Color.White;
            this.btnPay.Location = new System.Drawing.Point(30, 472);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(440, 48);
            this.btnPay.TabIndex = 2;
            this.btnPay.Text = "Pay ৳ 0 Now";
            this.btnPay.UseVisualStyleBackColor = false;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            this.btnPay.MouseEnter += new System.EventHandler(this.btnPay_MouseEnter);
            this.btnPay.MouseLeave += new System.EventHandler(this.btnPay_MouseLeave);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(209)))), ((int)(((byte)(199)))));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(68)))), ((int)(((byte)(65)))));
            this.btnCancel.Location = new System.Drawing.Point(30, 528);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(440, 36);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.btnCancel.MouseEnter += new System.EventHandler(this.btnCancel_MouseEnter);
            this.btnCancel.MouseLeave += new System.EventHandler(this.btnCancel_MouseLeave);
            // 
            // frmPayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(502, 754);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnPay);
            this.Controls.Add(this.pnlMethod);
            this.Controls.Add(this.pnlSummary);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.Name = "frmPayment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "StayEase — Payment";
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            this.pnlMethod.ResumeLayout(false);
            this.pnlMethod.PerformLayout();
            this.pnlMobileDetails.ResumeLayout(false);
            this.pnlMobileDetails.PerformLayout();
            this.pnlCardDetails.ResumeLayout(false);
            this.pnlCardDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Panel pnlStrip;
        private System.Windows.Forms.Label lblOrderTitle;
        private System.Windows.Forms.Label lblHotel;
        private System.Windows.Forms.Label lblRoomDates;
        private System.Windows.Forms.Label lblNights;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel pnlMethod;
        private System.Windows.Forms.Panel pnlStrip2;
        private System.Windows.Forms.Label lblMethodTitle;
        private System.Windows.Forms.RadioButton rbBkash;
        private System.Windows.Forms.RadioButton rbNagad;
        private System.Windows.Forms.RadioButton rbCard;
        private System.Windows.Forms.RadioButton rbCash;
        private System.Windows.Forms.Panel pnlCardDetails;
        private System.Windows.Forms.TextBox txtCardNumber;
        private System.Windows.Forms.TextBox txtCardExpiry;
        private System.Windows.Forms.TextBox txtCardCVV;
        private System.Windows.Forms.Panel pnlMobileDetails;
        private System.Windows.Forms.TextBox txtMobileNumber;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Button btnCancel;
    }
}