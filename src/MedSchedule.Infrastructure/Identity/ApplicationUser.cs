using Microsoft.AspNetCore.Identity;

namespace MedSchedule.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
