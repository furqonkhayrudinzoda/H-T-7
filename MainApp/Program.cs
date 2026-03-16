using Domain.Models;
using Infrastructure.Services;
var employees = new EmployeeService();
var employees1 = new Employee
{
    Firstname = "Farux",
    Lastname = "Shokirov",
    BirthDate =new DateTime(2008, 04, 18, 23, 59, 59),
    Salary = 600000.0m,
};
employees.AddEmployees(employees1);

foreach (var item in employees.GetEmployees())
{
    Console.WriteLine($"{item.Firstname}\n{item.Lastname}\n{item.BirthDate}\n{item.Salary}\n{item.Department}");
}
var departments = new DepartmentService();
var manager = new Employee
{
    Firstname = "Yayo",
    Lastname = "Murodov",
    BirthDate = new DateTime(2008, 11, 2, 15, 59, 59),
    Salary = 350000.1m
};
var department1 = new Department
{
    Name = "IT",
    Description = "Programming Department.",
    Manager = manager
};
departments.AddEmployees(department1);
foreach (var item in departments.GetDepartments())
{
    Console.WriteLine($"{"Name's: " + item.Name}\n{"Description: " + item.Description}\n{"Manager name is: " + item.Manager?.Firstname} {item.Manager?.Lastname}");
}
