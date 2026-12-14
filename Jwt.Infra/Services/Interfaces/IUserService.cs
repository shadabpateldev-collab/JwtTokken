using Employee.Core.DTOs;

namespace Employee.Infra.Services.Interfaces
{
    public interface IUserService
    {
        string Authenticate(UserDto user);
        IEnumerable<UserDto> GetAllUsers(); // Optional, if you want user list
    }
}
