using Microsoft.AspNetCore.Identity;

namespace TaskManager.Models
{
    public class ApplicationUser:IdentityUser
    {
        public int ApplicationUserId { get; set; }

    }
}
