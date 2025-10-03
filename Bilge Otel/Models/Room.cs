using Bilge_Otel.Enums;

namespace Bilge_Otel.Models
{
    public class Room
    {
        public string RoomNumber { get; set; }      // Odanın numarası.
        public int Floor { get; set; }              // Odanın bulunduğu kat.
        public decimal PricePerNight { get; set; }  // Odanın gecelik fiyatı.
        public RoomStatus RoomStatus { get; set; }  // Odanın durumu (Boş, Dolu, Bakımda).
        public bool HasBalcony { get; set; }        // Oda balkona sahip mi?
        public bool HasMinibar { get; set; }        // Oda minibara sahip mi?
        public bool HasAirConditioner { get; set; } // Oda klima içeriyor mu?
        public bool HasTV { get; set; }             // Oda TV içeriyor mu?
        public bool HasHairDryer { get; set; }      // Oda saç kurutma makinesi içeriyor mu?
        public bool HasWifi { get; set; }           // Oda WiFi içeriyor mu?

    }
}
