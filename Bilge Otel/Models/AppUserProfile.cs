using Bilge_Otel.Enums;

namespace Bilge_Otel.Models
{
    public class AppUserProfile
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Gender Gender { get; set; }
        public string Address { get; set; }
        public string? Nationality { get; set; }
        public string? IdentityNumber { get; set; }
        // Foreign Key
        public int AppUserId { get; set; }              // AppUserId, AppUser tablosundaki bir kullanıcıyı temsil eder ve profilin hangi kullanıcıya ait olduğunu belirler.

        // Relational Properties
        public virtual AppUser AppUser { get; set; }    // 1 AppUser 1 AppUserProfile, 1 AppUserProfile 1 AppUser
    }
}
    }
}
