using Bilge_Otel.Enums;

namespace Bilge_Otel.Models
{
    public class Payment
    {
        public DateTime PaymentDate { get; set; }            // Ödemenin yapıldığı tarih.
        public decimal PaymentAmount { get; set; }           // Ödenen toplam tutar.
        public PaymentMethod PaymentMethod { get; set; }     // Ödeme yöntemi (Kredi Kartı, Nakit, Banka Havalesi).
    }
}
