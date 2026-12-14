using Employee.Core.DTOs;
using Employee.Infra.Repository.Interfaces;
using Employee.Infra.Services.Interfaces;
using Jwt.Core.DTOs;

namespace Employee.Infra.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public IEnumerable<EmployeeDto> GetEmployees()
        {
            return _employeeRepository.GetAllEmployees();
        }
    }
}
