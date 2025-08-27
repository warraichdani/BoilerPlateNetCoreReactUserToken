using TaskManager.Core.Interfaces.Models;
using TaskManager.Core.Interfaces.Services;
using TaskManager.Infrastructure.Interfaces;
using TaskManager.Server.Models.Users;

namespace TaskManager.Server.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;

        public UserService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<IUser?> GetUserByEmail(string email)
        {
            var user = await _userRepo.GetByEmailAsync(email);
            return user is null
                ? null
                : new User { Id = user.Id, Email = user.Email, Role = "TBD", TenantId = user.TenantId };
        }
    }
}
