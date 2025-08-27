using TaskManager.Core.Entities;

namespace TaskManager.Infrastructure.Interfaces
{
    public interface IUserRepository
    {
        Task<ApplicationUser?> GetByEmailAsync(string email);
        Task<IEnumerable<ApplicationUser>> GetAllAsync();
    }
}
