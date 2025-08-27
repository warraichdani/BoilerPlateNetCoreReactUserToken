using TaskManager.Core.Interfaces.Models;

namespace TaskManager.Server.Models.Users
{
    public class User : IUser
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string TenantId { get; set; }
    }
}
