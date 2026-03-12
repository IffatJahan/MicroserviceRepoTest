using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;

namespace AuthService.Application
{
    
    public class AuthServices
    {
        private readonly IUserRepository _repo;
        private readonly JwtService _jwt;

        public AuthServices(IUserRepository repo, JwtService jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public async Task<string> Login(string username, string password)
        {
            var user = await _repo.GetByUsername(username);

            if (user == null)
                throw new Exception("Invalid user");

            return _jwt.GenerateToken(username);
        }

        public async Task Register(User user)
        {
            await _repo.Add(user);
        }
    }
}
