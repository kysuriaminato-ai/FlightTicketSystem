using System;

namespace FlightApp
{
    public static class Global
    {
        // Phục vụ TÍCH HỢP GIAO DIỆN giữa Form chính và Form thanh toán
        public static string FlightRoute { get; set; } // Tuyến bay (VD: TP.HCM - Hà Nội)
        public static decimal TicketPrice { get; set; } // Giá vé
    }
}