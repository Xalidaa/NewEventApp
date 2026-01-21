using Microsoft.AspNetCore.Identity;

namespace NewEventApp.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
    }
}
