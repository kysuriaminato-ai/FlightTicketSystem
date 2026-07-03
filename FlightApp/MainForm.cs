// PROJECT: FlightApp
// FILE: MainForm.cs
using System;
using System.IO;
using System.Reflection;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FlightPluginInterfaces;

namespace FlightApp
{
    public class MainForm : Form
    {
        private string connectionString = @"Server=localhost;Database=TicketSalesDB;Integrated Security=True;TrustServerCertificate=True;";
        private FlowLayoutPanel flpFlights;
        private FlowLayoutPanel flpPluginMenu;

        private Color[] pastelColors = {
            Color.FromArgb(240, 244, 255), Color.FromArgb(255, 243, 235),
            Color.FromArgb(245, 250, 245), Color.FromArgb(252, 240, 245)
        };

        public MainForm()
        {
            InitializeComponentUI();
            LoadFlightsAsCards();
            BuildPluginMenu();
        }

        private void InitializeComponentUI()
        {
            this.Text = "Hệ thống Bán Vé Máy Bay Hiện Đại";
            this.Size = new Size(1200, 750);
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.StartPosition = FormStartPosition.CenterScreen;

            // SIDEBAR
            Panel pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 260, BackColor = Color.FromArgb(34, 47, 62), ForeColor = Color.White, Padding = new Padding(20) };
            Label lblLogo = new Label { Text = "SkyTickets.", Font = new Font("Segoe UI Black", 20F, FontStyle.Bold), Dock = DockStyle.Top, Height = 80 };

            Button btnManager = new Button { Text = "✈ Quản lý Chuyến bay", Dock = DockStyle.Top, Height = 50, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(52, 73, 94), Font = new Font("Segoe UI", 11F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnManager.FlatAppearance.BorderSize = 0;
            btnManager.Click += (s, e) => { new FlightManagerForm().ShowDialog(); LoadFlightsAsCards(); };

            flpPluginMenu = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 250, FlowDirection = FlowDirection.TopDown };
            Label lblPluginTitle = new Label { Text = "\nCÔNG CỤ TÍCH HỢP", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(200, 214, 229), Dock = DockStyle.Bottom, Height = 40 };

            pnlSidebar.Controls.Add(btnManager);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(lblPluginTitle);
            pnlSidebar.Controls.Add(flpPluginMenu);

            // MAIN CONTENT
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 90 };
            pnlHeader.Controls.Add(new Label { Text = "Chuyến Bay Hôm Nay", Font = new Font("Segoe UI", 26F, FontStyle.Bold), Location = new Point(30, 20), AutoSize = true, ForeColor = Color.FromArgb(45, 52, 54) });

            flpFlights = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(30, 10, 30, 30) };

            this.Controls.Add(flpFlights);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);
        }

        private void LoadFlightsAsCards()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Giả sử DB Bán vé có danh mục hiển thị (Nếu cần Join thì tùy chỉnh query)
                    string query = "SELECT Route, Airline, Price FROM FlightListings";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        int index = 0;
                        flpFlights.Controls.Clear();
                        while (reader.Read())
                        {
                            Color bgColor = pastelColors[index % pastelColors.Length];
                            FlightCard card = new FlightCard(reader["Route"].ToString(), reader["Airline"].ToString(), Convert.ToDecimal(reader["Price"]), bgColor);
                            flpFlights.Controls.Add(card);
                            index++;
                        }
                    }
                }
            }
            catch { /* Có thể do chưa tạo bảng CSDL */ }
        }

        private void BuildPluginMenu()
        {
            string pluginPath = Path.Combine(Application.StartupPath, "Plugins");
            if (!Directory.Exists(pluginPath)) Directory.CreateDirectory(pluginPath);

            string[] dllFiles = Directory.GetFiles(pluginPath, "*.dll");
            flpPluginMenu.Controls.Clear();

            foreach (string file in dllFiles)
            {
                try
                {
                    Assembly assembly = Assembly.LoadFrom(file);
                    foreach (Type type in assembly.GetTypes())
                    {
                        // Đã sửa thành IFlightPlugin ở đây
                        if (typeof(IFlightPlugin).IsAssignableFrom(type) && !type.IsInterface)
                        {
                            IFlightPlugin plugin = (IFlightPlugin)Activator.CreateInstance(type);
                            Button btnPlugin = new Button { Text = "🧩 " + plugin.Name, Width = 220, Height = 45, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(87, 101, 116), ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(0, 0, 0, 10), Cursor = Cursors.Hand };
                            btnPlugin.FlatAppearance.BorderSize = 0;
                            btnPlugin.Click += (s, e) => plugin.Execute(this);
                            flpPluginMenu.Controls.Add(btnPlugin);
                        }
                    }
                }
                catch { }
            }
        }
    }
}