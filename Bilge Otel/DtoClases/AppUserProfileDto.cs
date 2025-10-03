using Bilge_Otel.Enums;

namespace Bilge_Otel.DtoClases
{
    public class AppUserProfileDto
    {
        public string FİrstName { get; set; } //Kullanıcınnın adı
        public string LastName { get; set; }        // Kullanıcının soyadı
        public Gender Gender { get; set; }          // Kullanıcının cinsiyeti
        public string Address { get; set; }         // Kullanıcının adresi
        public string Nationality { get; set; }     // Kullanıcının uyruğu
        public string IdentityNumber { get; set; }  // Kullanıcının kimlik veya pasaport numarası
        public int? AppUserId { get; set; }         // İlgili AppUser ID'si (varsa)
    }
}
