using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace FlightApp
{
    public class DbIntegrationModule
    {
        private string _salesConnString;
        private string _flightConnString = @"Server=localhost;Database=FlightControlDB;Integrated Security=True;TrustServerCertificate=True;";

        public DbIntegrationModule(string connString)
        {
            this._salesConnString = connString;
        }

        public bool CheckSeatsAvailable(string route, int requestedSeats)
        {
            try
            {
                using (SqlConnection flightConn = new SqlConnection(_flightConnString))
                {
                    flightConn.Open();
                    string checkSql = "SELECT AvailableSeats FROM Flights WHERE Route = @route";
                    int currentSeats = 0;
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, flightConn))
                    {
                        checkCmd.Parameters.AddWithValue("@route", route);
                        object result = checkCmd.ExecuteScalar();
                        if (result != null) currentSeats = Convert.ToInt32(result);
                    }

                    if (currentSeats < requestedSeats)
                    {
                        MessageBox.Show($"Không đủ ghế! Chuyến bay này chỉ còn {currentSeats} ghế trống.",
                                        "Cảnh báo Hết Ghế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra chuyến bay: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool IntegrateBooking(string route, int seats, decimal total)
        {
            try
            {
                using (SqlConnection flightConn = new SqlConnection(_flightConnString))
                {
                    flightConn.Open();
                    string updateSql = "UPDATE Flights SET AvailableSeats = AvailableSeats - @seats WHERE Route = @route";
                    using (SqlCommand updateCmd = new SqlCommand(updateSql, flightConn))
                    {
                        updateCmd.Parameters.AddWithValue("@route", route);
                        updateCmd.Parameters.AddWithValue("@seats", seats);
                        updateCmd.ExecuteNonQuery();
                    }
                }

                using (SqlConnection salesConn = new SqlConnection(_salesConnString))
                {
                    salesConn.Open();
                    string insertSql = "INSERT INTO Bookings (Route, Seats, TotalPrice) VALUES (@route, @seats, @total)";

                    using (SqlCommand insertCmd = new SqlCommand(insertSql, salesConn))
                    {
                        insertCmd.Parameters.AddWithValue("@route", route);
                        insertCmd.Parameters.AddWithValue("@seats", seats);
                        insertCmd.Parameters.AddWithValue("@total", total);
                        insertCmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình đồng bộ CSDL: " + ex.Message, "Lỗi DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}