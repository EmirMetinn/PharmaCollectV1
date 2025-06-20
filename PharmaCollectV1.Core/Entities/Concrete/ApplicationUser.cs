using Microsoft.AspNetCore.Identity;

namespace PharmaCollectV1.Core.Entities.Concrete
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        
        // Navigation Properties
        public int? EczaneId { get; set; }
        public Eczane? Eczane { get; set; }
    }

    public static class UserRoles
    {
        public const string Admin = "Admin";
        public const string Eczane = "Eczane";
        public const string Surucu = "Surucu";
        public const string Tedarikci = "Tedarikci";
    }
} 