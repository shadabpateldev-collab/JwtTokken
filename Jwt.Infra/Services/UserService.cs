using Employee.Core.DTOs;
using Employee.Infra.Repository.Interfaces;
using Employee.Infra.Services.Interfaces;
using Employee.Common.Helpers;
using Microsoft.Extensions.Configuration;

namespace Employee.Infra.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _config;

        public UserService(IUserRepository userRepository, IConfiguration config)
        {
            _userRepository = userRepository;
            _config = config;
        }

        public string Authenticate(UserDto user)
        {
            if (!_userRepository.ValidateUser(user))
                return string.Empty;

            return JwtHelper.GenerateJwtToken(
                user.Username,
                _config["Jwt:Key"]!,
                _config["Jwt:Issuer"]!,
                _config["Jwt:Audience"]!
            );
        }

        public IEnumerable<UserDto> GetAllUsers()
        {
            return _userRepository.GetAllUsers();
        }
    }
}
