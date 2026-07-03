// PROJECT: FlightApp
// FILE: PaymentForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlightApp
{
    public class PaymentForm : Form
    {
        public PaymentForm(decimal totalAmount)
        {
            this.Text = "Thanh toán vé máy bay";
            this.Size = new Size(350, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblTitle = new Label { Text = "QUÉT MÃ QR THANH TOÁN", Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(9, 132, 227), Dock = DockStyle.Top, Height = 50, TextAlign = ContentAlignment.MiddleCenter };
            Label lblAmount = new Label { Text = $"{totalAmount:N0} VNĐ", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(232, 65, 24), Dock = DockStyle.Top, Height = 40, TextAlign = ContentAlignment.MiddleCenter };

            PictureBox picQR = new PictureBox { Size = new Size(200, 200), Location = new Point(65, 100), SizeMode = PictureBoxSizeMode.StretchImage };
            picQR.ImageLocation = "https://api.qrserver.com/v1/create-qr-code/?size=200x200&data=FlightBookingPayment";

            Button btnConfirm = new Button { Text = "TÔI ĐÃ CHUYỂN KHOẢN", Location = new Point(30, 365), Size = new Size(270, 45), BackColor = Color.FromArgb(0, 184, 148), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnConfirm.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };

            this.Controls.Add(btnConfirm);
            this.Controls.Add(picQR);
            this.Controls.Add(lblAmount);
            this.Controls.Add(lblTitle);
        }
    }
}