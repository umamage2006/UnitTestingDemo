
using EmployeeAPI.Models;

namespace EmployeeAPI.Services
{
    public class EmployeeService
    {
        private List<Employee> employees = new List<Employee>
        {
            new Employee()
            {
                EmployeeId = 1,
                Name = "Uma",
                Dept = "IT",
                email = "uma@gmail.com",
                sal = 30000
            },
            new Employee()
            {
                EmployeeId = 2,
                Name = "Priya",
                Dept = "HR",
                email = "priya@gmail.com",
                sal = 25000
            },
            new Employee()
            {
                EmployeeId = 3,
                Name = "Arun",
                Dept = "Development",
                email = "arun@gmail.com",
                sal = 35000
            },
            new Employee()
            {
                EmployeeId = 4,
                Name = "Divya",
                Dept = "Finance",
                email = "divya@gmail.com",
                sal = 40000
            },
            new Employee()
            {
                EmployeeId = 5,
                Name = "Karthik",
                Dept = "Testing",
                email = "karthik@gmail.com",
                sal = 32000
            }
        };

        // GET - All employees
        public List<Employee> GetAll()
        {
            return employees;
        }

        // GET - Employee by ID
        public Employee? GetById(int id)
        {
            return employees.FirstOrDefault(
                e => e.EmployeeId == id
            );
        }

        // POST - Add employee
        public bool Add(Employee employee)
        {
            if (employees.Any(e => e.EmployeeId == employee.EmployeeId))
                return false;

            employees.Add(employee);
            return true;
        }

        // PUT - Update employee
        public bool Update(int id, Employee updatedEmployee)
        {
            var employee = GetById(id);

            if (employee == null)
                return false;

            employee.Name = updatedEmployee.Name;
            employee.Dept = updatedEmployee.Dept;
            employee.email = updatedEmployee.email;
            employee.sal = updatedEmployee.sal;

            return true;
        }

        // DELETE - Delete employee
        public bool Delete(int id)
        {
            var employee = GetById(id);

            if (employee == null)
                return false;

            employees.Remove(employee);
            return true;
        }
    }
}
