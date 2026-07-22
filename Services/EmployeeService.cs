using EmployeeManagementConsole.Models;

namespace EmployeeManagementConsole.Services;

public class EmployeeService
{
    private List<Employee> employees = new List<Employee>();
    public void AddEmployee(Employee employee)
    {
        employees.Add(employee);
    }
    public List<Employee> GetEmployees()
    {
        return employees;
    }
    public Employee? GetEmployeeById(int Id)
    {
        foreach(Employee e in employees)
        {
            if (e.Id==Id)
            {
                return e;
            }
        }
        return null;
    }
    public bool UpdateSalary(int id, decimal updatedSalary)
    {
        Employee? employee=GetEmployeeById(id);
        if (employee!=null)
        {
            employee.Salary=updatedSalary;
            return true;
        }
        return false;
    }
    public bool DeleteEmployee(int id)
    {
        Employee? employee=GetEmployeeById(id);
        if(employee!=null)
        {
            employees.Remove(employee);
            return true;
        }
        return false;
    }
}