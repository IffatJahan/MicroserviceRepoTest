using AuthService.Domain.Entities;

namespace AuthService.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetByUsername(string username);
        Task Add(User user);
    }
}
