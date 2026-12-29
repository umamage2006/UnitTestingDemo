
using EmployeeAPI.Models;
using EmployeeAPI.Services;
using Xunit;

namespace EmployeeAPI.tests
{
    public class EmployeeServiceTest
    {
        // 1. Test GetAll()
        [Fact]
        public void GetAll_ReturnsAllEmployees()
        {
            // Arrange
            var service = new EmployeeService();

            // Act
            var result = service.GetAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(5, result.Count);
        }

        // 2. Test GetById()
        [Fact]
        public void GetById_ReturnsEmployee()
        {
            // Arrange
            var service = new EmployeeService();

            // Act
            var result = service.GetById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Uma", result.Name);
        }

        // 3. Test GetById() with invalid ID
        [Fact]
        public void GetById_ReturnsNullForInvalidId()
        {
            // Arrange
            var service = new EmployeeService();

            // Act
            var result = service.GetById(100);

            // Assert
            Assert.Null(result);
        }

        // 4. Test Add()
        [Fact]
        public void Add_AddsNewEmployee()
        {
            // Arrange
            var service = new EmployeeService();

            var employee = new Employee()
            {
                EmployeeId = 6,
                Name = "Ravi",
                Dept = "Support",
                email = "ravi@gmail.com",
                sal = 28000
            };

            // Act
            var result = service.Add(employee);

            // Assert
            Assert.True(result);
            Assert.Equal(6, service.GetAll().Count);
        }

        // 5. Test Add() with duplicate ID
        [Fact]
        public void Add_ReturnsFalseForDuplicateEmployee()
        {
            // Arrange
            var service = new EmployeeService();

            var employee = new Employee()
            {
                EmployeeId = 1,
                Name = "Test",
                Dept = "IT",
                email = "test@gmail.com",
                sal = 20000
            };

            // Act
            var result = service.Add(employee);

            // Assert
            Assert.False(result);
            Assert.Equal(5, service.GetAll().Count);
        }

        // 6. Test Update()
        [Fact]
        public void Update_UpdatesEmployeeDetails()
        {
            // Arrange
            var service = new EmployeeService();

            var updatedEmployee = new Employee()
            {
                EmployeeId = 1,
                Name = "Uma M",
                Dept = "Development",
                email = "umam@gmail.com",
                sal = 45000
            };

            // Act
            var result = service.Update(1, updatedEmployee);

            // Assert
            Assert.True(result);

            var employee = service.GetById(1);

            Assert.NotNull(employee);
            Assert.Equal("Uma M", employee.Name);
            Assert.Equal("Development", employee.Dept);
            Assert.Equal(45000, employee.sal);
        }

        // 7. Test Update() with invalid ID
        [Fact]
        public void Update_ReturnsFalseForInvalidId()
        {
            // Arrange
            var service = new EmployeeService();

            var updatedEmployee = new Employee()
            {
                EmployeeId = 100,
                Name = "Test",
                Dept = "IT",
                email = "test@gmail.com",
                sal = 20000
            };

            // Act
            var result = service.Update(100, updatedEmployee);

            // Assert
            Assert.False(result);
        }

        // 8. Test Delete()
        [Fact]
        public void Delete_RemovesEmployee()
        {
            // Arrange
            var service = new EmployeeService();

            // Act
            var result = service.Delete(1);

            // Assert
            Assert.True(result);
            Assert.Equal(4, service.GetAll().Count);
            Assert.Null(service.GetById(1));
        }

        // 9. Test Delete() with invalid ID
        [Fact]
        public void Delete_ReturnsFalseForInvalidId()
        {
            // Arrange
            var service = new EmployeeService();

            // Act
            var result = service.Delete(100);

            // Assert
            Assert.False(result);
            Assert.Equal(5, service.GetAll().Count);
        }
    }
}
