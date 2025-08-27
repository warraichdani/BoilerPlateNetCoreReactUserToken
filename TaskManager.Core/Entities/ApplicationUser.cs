
using Microsoft.AspNetCore.Identity;

namespace TaskManager.Core.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string TenantId { get; set; } = string.Empty;

        // You can add more domain-specific properties here
    }
}
