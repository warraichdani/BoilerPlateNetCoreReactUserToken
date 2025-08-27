namespace TaskManager.Core.Interfaces.Models
{
    public interface IUser
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string TenantId { get; set; }
    }
}
