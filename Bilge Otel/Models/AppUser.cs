using Bilge_Otel.Enums;

namespace Bilge_Otel.Models
{
    public class AppUser
    {
        public Guid ActivationCode { get; set; }    // Kullanıcının e-posta doğrulaması için benzersiz aktivasyon kodu.
        public DateTime CreatedDate { get; set; }   // Kullanıcının sisteme eklendiği tarih.
        public DateTime? ModifiedDate { get; set; } // Kullanıcı bilgileri en son güncellendiği tarih. Null olabilir.
        public DateTime? DeletedDate { get; set; }  // Kullanıcının silindiği tarih. Null olabilir.
        public DataStatus Status { get; set; }      // Kullanıcının durumunu belirtir (Inserted, Updated, Deleted).
    }
}
