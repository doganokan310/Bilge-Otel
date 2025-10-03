using Bilge_Otel.Enums;

namespace Bilge_Otel.Models
{
    public class BaseEntity
    {
        public int Id { get; set; } // Her tablonun benzersiz kimlik numarasını temsil eder.
        public DateTime CreatedDate { get; set; }   // Verinin oluşturulduğu tarih.
        public DateTime? ModifiedDate { get; set; } // Verinin en son güncellendiği tarih. Null olabilir.
        public DateTime? DeletedDate { get; set; }  // Verinin silindiği tarih. Null olabilir.
        public DataStatus Status { get; set; }      // Verinin durumunu (Inserted, Updated, Deleted) belirler.
    }
}
