// PROJECT: FlightApp
// FILE: CheckoutForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlightApp
{
    public class CheckoutForm : Form
    {
        private string connectionString = @"Server=localhost;Database=TicketSalesDB;Integrated Security=True;TrustServerCertificate=True;";

        private Label lblRoute;
        private TextBox txtSeats;
        private Button btnConfirm;

        public CheckoutForm()
        {
            InitializeComponentUI();
            lblRoute.Text = $"Chuyến: {Global.FlightRoute}\nĐơn giá: {Global.TicketPrice:N0} VNĐ";
        }

        private void InitializeComponentUI()
        {
            this.Text = "Xác nhận đặt vé";
            this.Size = new Size(350, 220);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblRoute = new Label { Font = new Font("Arial", 11F, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            Label lblSeats = new Label { Text = "Số lượng hành khách:", Location = new Point(20, 70), AutoSize = true };
            txtSeats = new TextBox { Location = new Point(160, 67), Width = 100 };

            btnConfirm = new Button { Text = "Xác nhận & Thanh toán", Location = new Point(20, 110), Width = 290, Height = 40, BackColor = Color.FromArgb(9, 132, 227), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnConfirm.Click += BtnConfirm_Click;

            this.Controls.Add(lblRoute);
            this.Controls.Add(lblSeats);
            this.Controls.Add(txtSeats);
            this.Controls.Add(btnConfirm);
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtSeats.Text, out int seats) && seats > 0)
            {
                DbIntegrationModule db = new DbIntegrationModule(connectionString);

                // Check Database 1: FlightControlDB
                if (!db.CheckSeatsAvailable(Global.FlightRoute, seats)) return;

                decimal total = seats * Global.TicketPrice;
                PaymentForm paymentForm = new PaymentForm(total);

                if (paymentForm.ShowDialog() == DialogResult.OK)
                {
                    // Integrate to Database 2: TicketSalesDB
                    if (db.IntegrateBooking(Global.FlightRoute, seats, total))
                    {
                        MessageBox.Show("Đặt vé & Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Số lượng hành khách không hợp lệ!");
            }
        }
    }
}