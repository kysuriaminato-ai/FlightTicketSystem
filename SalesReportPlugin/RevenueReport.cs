using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FlightPluginInterfaces; // Đổi using theo tên mới

namespace SalesReportPlugin // Không gian tên mới
{
    public class RevenueReport : IFlightPlugin // Dùng interface mới
    {
        public string Name => "Báo Cáo Doanh Thu (Plugin Mới)";
        public string Version => "1.0.1";
        public string Author => "Developer";

        public void Execute(Form hostForm)
        {
            Form reportForm = new Form { Text = "Báo Cáo Bán Vé", Size = new System.Drawing.Size(400, 400), StartPosition = FormStartPosition.CenterScreen };
            ListBox lstReport = new ListBox { Dock = DockStyle.Fill, Font = new System.Drawing.Font("Consolas", 10F) };

            try
            {
                string connStr = @"Server=localhost;Database=TicketSalesDB;Integrated Security=True;TrustServerCertificate=True;";
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string query = "SELECT Route, Seats, TotalPrice FROM Bookings";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        decimal grandTotal = 0;
                        while (reader.Read())
                        {
                            lstReport.Items.Add($"- {reader["Route"]} ({reader["Seats"]} khách): {Convert.ToDecimal(reader["TotalPrice"]):N0} đ");
                            grandTotal += Convert.ToDecimal(reader["TotalPrice"]);
                        }
                        lstReport.Items.Add("--------------------------------");
                        lstReport.Items.Add($"TỔNG DOANH THU: {grandTotal:N0} đ");
                    }
                }
            }
            catch (Exception ex) { lstReport.Items.Add("Lỗi lấy dữ liệu: " + ex.Message); }

            reportForm.Controls.Add(lstReport);
            reportForm.ShowDialog();
        }
    }
}