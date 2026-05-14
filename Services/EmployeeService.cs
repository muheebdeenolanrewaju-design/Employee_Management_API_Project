using Employee_Management_API_Project.Data;
using Employee_Management_API_Project.DTOs;
using Employee_Management_API_Project.Models;

using Employee_Management_API_Project.Services.Interface;

namespace Employee_Management_API_Project.Services;

public class EmployeeService : IEmployeeService
{
    public List<Employee> GetAllEmployees()
    {
        return EmployeeData.Employees;
    }

    public Employee GetEmployeeById(int id)
    {
        return EmployeeData.Employees
            .FirstOrDefault(x => x.Id == id);
    }

    public Employee CreateEmployee(CreateEmployeeDto dto)
    {
        var employee = new Employee
        {
            Id = EmployeeData.Employees.Max(x => x.Id) + 1,
            FullName = dto.FullName,
            Department = dto.Department,
            Salary = dto.Salary
        };

        EmployeeData.Employees.Add(employee);

        return employee;
    }

    public Employee UpdateEmployee(int id, CreateEmployeeDto dto)
    {
        var employee = EmployeeData.Employees
            .FirstOrDefault(x => x.Id == id);

        if (employee == null)
            return null;

        employee.FullName = dto.FullName;
        employee.Department = dto.Department;
        employee.Salary = dto.Salary;

        return employee;
    }

    public bool DeleteEmployee(int id)
    {
        var employee = EmployeeData.Employees
            .FirstOrDefault(x => x.Id == id);

        if (employee == null)
            return false;

        EmployeeData.Employees.Remove(employee);

        return true;
    }

    public List<Employee> GetEmployeesByDepartment(string department)
    {
        return EmployeeData.Employees
            .Where(x => x.Department.ToLower() == department.ToLower())
            .ToList();
    }

    public List<Employee> GetEmployeesAboveSalary(decimal amount)
    {
        return EmployeeData.Employees
            .Where(x => x.Salary > amount)
            .ToList();
    }

    public int GetTotalEmployees()
    {
        return EmployeeData.Employees.Count;
    }
}