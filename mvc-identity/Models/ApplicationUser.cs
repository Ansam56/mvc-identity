using Microsoft.AspNetCore.Identity;

namespace mvc_session7.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? City { get; set; }
        public string? Gender { get; set; }
    }
}
