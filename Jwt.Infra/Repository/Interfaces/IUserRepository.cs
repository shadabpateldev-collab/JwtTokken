using Employee.Core.DTOs;

namespace Employee.Infra.Repository.Interfaces
{
    public interface IUserRepository
    {
        bool ValidateUser(UserDto user);
        IEnumerable<UserDto> GetAllUsers(); // If you need
    }
}
