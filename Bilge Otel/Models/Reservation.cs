using Bilge_Otel.Enums;

namespace Bilge_Otel.Models
{
    public class Reservation
    {
        public DateTime StartDate { get; set; }     // Rezervasyon başlangıç tarihi.
        public DateTime EndDate { get; set; }       // Rezervasyon bitiş tarihi.
        public decimal TotalPrice { get; set; }     // Rezervasyon toplam tutarı.
        public ReservationStatus ReservationStatus { get; set; } // Rezervasyonun mevcut durumu.

    }
}
