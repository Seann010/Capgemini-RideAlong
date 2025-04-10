using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;

namespace RideAlong.Logic.Services
{
    public class LogInService
    {
        private readonly IUserRepository _userRepository;

        public LogInService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> RetrieveUserAsync(string identifier, string password)
        {
            var users = await _userRepository.GetAllAsync();
            return users.FirstOrDefault(u => (u.Email == identifier || u.Username == identifier) && u.PasswordHash == password);
        }
    }
}
