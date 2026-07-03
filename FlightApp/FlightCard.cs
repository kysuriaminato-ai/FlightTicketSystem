// PROJECT: FlightApp
// FILE: FlightCard.cs (Gộp code UI + Logic để dễ copy)
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlightApp
{
    public partial class FlightCard : UserControl
    {
        public string RouteName { get; set; }
        public decimal TicketPrice { get; set; }

        private Label lblAirline;
        private Label lblRoute;
        private Label lblPrice;
        private Button btnBook;

        public FlightCard(string route, string airline, decimal price, Color bgColor)
        {
            InitializeComponentUI();

            this.RouteName = route;
            this.TicketPrice = price;
            this.BackColor = bgColor;

            lblRoute.Text = route;
            lblAirline.Text = airline;
            lblPrice.Text = $"{price:N0} VNĐ";
        }

        private void InitializeComponentUI()
        {
            this.Size = new Size(220, 240);
            this.Margin = new Padding(15);
            this.Padding = new Padding(15);
            this.Cursor = Cursors.Hand;

            lblAirline = new Label { Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.Gray, Dock = DockStyle.Top, Height = 25 };
            lblRoute = new Label { Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(45, 52, 54), Dock = DockStyle.Top, Height = 60 };
            lblPrice = new Label { Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(9, 132, 227), Dock = DockStyle.Top, Height = 30 };

            btnBook = new Button
            {
                Text = "Đặt vé ngay",
                Dock = DockStyle.Bottom,
                Height = 45,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Click += BtnBook_Click;

            this.Controls.Add(lblPrice);
            this.Controls.Add(lblRoute);
            this.Controls.Add(lblAirline);
            this.Controls.Add(btnBook);
        }

        private void BtnBook_Click(object sender, EventArgs e)
        {
            Global.FlightRoute = this.RouteName;
            Global.TicketPrice = this.TicketPrice;

            CheckoutForm checkout = new CheckoutForm();
            checkout.ShowDialog();
        }
    }
}