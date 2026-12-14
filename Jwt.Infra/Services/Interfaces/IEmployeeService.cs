using Employee.Core.DTOs;
using Jwt.Core.DTOs;

namespace Employee.Infra.Services.Interfaces
{
    public interface IEmployeeService
    {
        IEnumerable<EmployeeDto> GetEmployees();
    }
}

