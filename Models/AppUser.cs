using Microsoft.AspNetCore.Identity;

namespace FastKartMPA101.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } 
    }
}
