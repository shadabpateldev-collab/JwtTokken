using Employee.Core.DTOs;
using Employee.Infra.Repository.Interfaces;
using Jwt.Core.DTOs;

namespace Employee.Infra.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        public IEnumerable<EmployeeDto> GetAllEmployees()
        {
            return new List<EmployeeDto>
            {
                new EmployeeDto { Id = 1, Name = "Alice", City = "Mumbai", Salary = 50000 },
                new EmployeeDto { Id = 2, Name = "Bob", City = "Delhi", Salary = 60000 }
            };
        }
    }
}
