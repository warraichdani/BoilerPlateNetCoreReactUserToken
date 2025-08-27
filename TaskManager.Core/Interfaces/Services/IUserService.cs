using TaskManager.Core.Interfaces.Models;

namespace TaskManager.Core.Interfaces.Services
{
    public interface IUserService
    {
        public Task<IUser?> GetUserByEmail(string email);
    }
}
