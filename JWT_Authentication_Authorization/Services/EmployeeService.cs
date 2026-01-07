using JWT_Authentication_Authorization.Context;
using JWT_Authentication_Authorization.Interfaces;
using JWT_Authentication_Authorization.Models;

namespace JWT_Authentication_Authorization.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly JWTContext _Context;
        public EmployeeService(JWTContext context)
        {
            _Context = context;
        }
        public Employee AddEmployee(Employee employee)
        {
            var emp = _Context.Employees.Add(employee);
            _Context.SaveChanges();
            return emp.Entity;
        }

        public List<Employee> GetEmployeeDetails()
        {
            var employee = _Context.Employees.ToList();
            return employee;
        }
    }
}
