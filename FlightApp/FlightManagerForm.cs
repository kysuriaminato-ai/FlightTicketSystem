// PROJECT: FlightApp
// FILE: FlightManagerForm.cs (Thay thế WarehouseForm)
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FlightApp
{
    public class FlightManagerForm : Form
    {
        private string connString = @"Server=localhost;Database=FlightControlDB;Integrated Security=True;TrustServerCertificate=True;";
        private DataGridView dgvFlights;
        private TextBox txtId, txtRoute, txtSeats;

        public FlightManagerForm()
        {
            this.Text = "Quản lý Chuyến Bay (FlightControlDB)";
            this.Size = new Size(800, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);

            // Giao diện cơ bản (Mô phỏng WarehouseForm)
            Label lblTitle = new Label { Text = "✈ QUẢN LÝ CHUYẾN BAY", Font = new Font("Segoe UI", 16F, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true };

            dgvFlights = new DataGridView { Location = new Point(20, 60), Size = new Size(500, 420), SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, AllowUserToAddRows = false };
            dgvFlights.CellClick += DgvFlights_CellClick;

            txtId = new TextBox { Location = new Point(540, 100), Size = new Size(220, 30), ReadOnly = true };
            txtRoute = new TextBox { Location = new Point(540, 160), Size = new Size(220, 30) };
            txtSeats = new TextBox { Location = new Point(540, 220), Size = new Size(220, 30) };

            Button btnAdd = new Button { Text = "Thêm", Location = new Point(540, 280), Size = new Size(100, 40), BackColor = Color.FromArgb(0, 184, 148), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAdd.Click += BtnAdd_Click;

            this.Controls.Add(lblTitle); this.Controls.Add(dgvFlights);
            this.Controls.Add(new Label { Text = "ID:", Location = new Point(540, 80) }); this.Controls.Add(txtId);
            this.Controls.Add(new Label { Text = "Tuyến Bay:", Location = new Point(540, 140) }); this.Controls.Add(txtRoute);
            this.Controls.Add(new Label { Text = "Số ghế trống:", Location = new Point(540, 200) }); this.Controls.Add(txtSeats);
            this.Controls.Add(btnAdd);

            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Route AS [Tuyến Bay], AvailableSeats AS [Ghế Trống] FROM Flights", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvFlights.DataSource = dt;
            }
        }

        private void DgvFlights_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFlights.Rows[e.RowIndex];
                txtId.Text = row.Cells["Id"].Value.ToString();
                txtRoute.Text = row.Cells["Tuyến Bay"].Value.ToString();
                txtSeats.Text = row.Cells["Ghế Trống"].Value.ToString();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Flights (Route, AvailableSeats) VALUES (@route, @seats)", conn);
                cmd.Parameters.AddWithValue("@route", txtRoute.Text);
                cmd.Parameters.AddWithValue("@seats", int.Parse(txtSeats.Text));
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }
    }
}