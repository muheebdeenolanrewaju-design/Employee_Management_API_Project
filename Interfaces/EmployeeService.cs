using Employee_Management_API_Project.DTOs;

using Employee_Management_API_Project.Models;

namespace Employee_Management_API_Project.Services.Interface;


    public interface IEmployeeService
    {
        List<Employee> GetAllEmployees();

        Employee GetEmployeeById(int id);

        Employee CreateEmployee(CreateEmployeeDto dto);

        Employee UpdateEmployee(int id, CreateEmployeeDto dto);

        bool DeleteEmployee(int id);

        List<Employee> GetEmployeesByDepartment(string department);

        List<Employee> GetEmployeesAboveSalary(decimal amount);

        int GetTotalEmployees();
    }
