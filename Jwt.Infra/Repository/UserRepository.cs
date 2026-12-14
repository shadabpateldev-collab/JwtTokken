using Employee.Core.DTOs;
using Employee.Infra.Repository.Interfaces;

namespace Employee.Infra.Repository
{
    public class UserRepository : IUserRepository
    {
        public bool ValidateUser(UserDto user)
        {
            return user.Username == "admin" && user.Password == "123";
        }

        public IEnumerable<UserDto> GetAllUsers()
        {
            // Dummy users if needed
            return new List<UserDto>
            {
                new UserDto { Username = "admin", Password = "123" },
                new UserDto { Username = "user", Password = "123" }
            };
        }
    }
}
