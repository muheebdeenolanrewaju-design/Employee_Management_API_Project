using Employee_Management_API_Project.DTOs;
using Employee_Management_API_Project.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_API_Project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController: ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet("GetAll")]
    public IActionResult GetAllEmployees()
    {
        return Ok(_employeeService.GetAllEmployees());
    }

    [HttpGet("GetById/{id}")]
    public IActionResult GetEmployeeById(int id)
    {
        var employee = _employeeService.GetEmployeeById(id);

        if (employee == null)
            return NotFound("Employee not found");

        return Ok(employee);
    }

    [HttpPost("AddEmployee")]
    public IActionResult CreateEmployee(CreateEmployeeDto dto)
    {
        var employee = _employeeService.CreateEmployee(dto);

        return Ok(employee);
    }

    [HttpPut("UpdateEmployee/{id}")]
    public IActionResult UpdateEmployee(int id, CreateEmployeeDto dto)
    {
        var employee = _employeeService.UpdateEmployee(id, dto);

        if (employee == null)
            return NotFound("Employee not found");

        return Ok(employee);
    }

    [HttpDelete("DeleteEmployee/{id}")]
    public IActionResult DeleteEmployee(int id)
    {
        var deleted = _employeeService.DeleteEmployee(id);

        if (!deleted)
            return NotFound("Employee not found");

        return Ok("Employee deleted successfully");
    }

    [HttpGet("GetByDepartment/{department}")]
    public IActionResult GetEmployeesByDepartment(string department)
    {
        var employees = _employeeService.GetEmployeesByDepartment(department);

        return Ok(employees);
    }

    [HttpGet("salary-above/{amount}")]
    public IActionResult GetEmployeesAboveSalary(decimal amount)
    {
        var employees = _employeeService.GetEmployeesAboveSalary(amount);

        return Ok(employees);
    }

    [HttpGet("total-employees")]
    public IActionResult GetTotalEmployees()
    {
        return Ok(_employeeService.GetTotalEmployees());
    }
}
