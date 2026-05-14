namespace Employee_Management_API_Project.DTOs;

public class CreateEmployeeDto
{
    public string FullName { get; set; }

    public string Department { get; set; }

    public decimal Salary { get; set; }
}