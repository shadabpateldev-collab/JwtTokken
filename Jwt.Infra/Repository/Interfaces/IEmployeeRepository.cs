using Employee.Core.DTOs;
using Jwt.Core.DTOs;

namespace Employee.Infra.Repository.Interfaces
{
    public interface IEmployeeRepository
    {
        IEnumerable<EmployeeDto> GetAllEmployees();
    }
}
