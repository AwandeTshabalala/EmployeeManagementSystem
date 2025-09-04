using Microsoft.Identity.Client;

using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagementSystem.Models
{
    public class EmployeeService
    {
        private static readonly List<Employee> _employees = new();

        public List<Employee> GetAllEmployees() => _employees;

        public void AddEmployee(Employee employee)
        {
            employee.Id = _employees.Count == 0 ? 1 : _employees.Max(e => e.Id) + 1;
            _employees.Add(employee);
        }

        public Employee? GetEmployeeById(int id) => _employees.FirstOrDefault(e => e.Id == id);

        public void UpdateEmployee(Employee updatedEmployee)
        {
            var e = _employees.FirstOrDefault(x => x.Id == updatedEmployee.Id);
            if (e != null)
            {
                e.FullName = updatedEmployee.FullName;
                e.EmailAddress = updatedEmployee.EmailAddress;
                e.JobTitle = updatedEmployee.JobTitle;
                e.Department = updatedEmployee.Department;
            }
        }

        public void RemoveEmployee(int id)
        {
            var e = _employees.FirstOrDefault(x => x.Id == id);
            if (e != null) _employees.Remove(e);
        }
    }
}
