using EmployeeManagementConsole.Models;
using EmployeeManagementConsole.Data;
using Microsoft.Data.SqlClient;
namespace EmployeeManagementConsole.Services;

public class EmployeeService
{
    private List<Employee> employees = new List<Employee>();
    private DatabaseConnection databaseConnection = new DatabaseConnection();
    public void AddEmployee(Employee employee)
    {
        employees.Add(employee);
    }
    public List<Employee> GetEmployees()
    {
        List<Employee> employeeList = new List<Employee>();
        using (SqlConnection connection = databaseConnection.GetConnection())
        {
            connection.Open();

            string query = "select * from Employees";

            SqlCommand command = new SqlCommand(query, connection);

            SqlDataReader reader = command.ExecuteReader();

            while(reader.Read())
            {
                Employee employee = new Employee();

                employee.Id = Convert.ToInt32(reader["Id"]);
                employee.Name = reader["Name"]?.ToString()?? "";
                employee.Department = reader["Department"]?.ToString()?? "";
                employee.Salary = Convert.ToDecimal(reader["Salary"]);
                employee.Email = reader["Email"].ToString();

                employeeList.Add(employee);
            }

        }
        return employeeList;
    }
    public Employee GetEmployeeById(int Id)
    {
        // foreach(Employee e in employees)
        // {
        //     if (e.Id==Id)
        //     {
        //         return e;
        //     }
        // }
        // return null;
        //return employees.FirstOrDefault(e=>e.Id==Id);
        Employee? employee=employees.FirstOrDefault(e=>e.Id==Id);
        if(employee==null)
        {
            throw new Exception("Employee not found.");
        }
        return employee;

    }
    public bool UpdateSalary(int id, decimal updatedSalary)
    {
        //Employee? employee=GetEmployeeById(id);
        Employee? employee=employees.FirstOrDefault(e=>e.Id==id);
        if (employee!=null)
        {
            employee.Salary=updatedSalary;
            return true;
        }
        return false;

        
    }
    public bool DeleteEmployee(int id)
    {
        //Employee? employee=GetEmployeeById(id);
        Employee? employee = employees.FirstOrDefault(e=>e.Id==id);

        if(employee!=null)
        {
            employees.Remove(employee);
            return true;
        }
        return false;
    }
    public Employee? GetEmployeeByName(string Name)
    {
        // foreach(Employee e in employees)
        // {
        //     if(e.Name.Equals(Name,StringComparison.OrdinalIgnoreCase)) //case-Insensitive
        //     {
        //         return e;
        //     }
        // }
        // return null;
        return employees.FirstOrDefault(e=>e.Name.Equals(Name,StringComparison.OrdinalIgnoreCase));
    }
    public List<Employee> GetEmployeesByDepartment(string Department)
    {
        // List<Employee> empListByDepartWise=new List<Employee>();
    //    foreach(Employee e in employees)
    //    {
    //     if(e.Department.Equals(Department,StringComparison.OrdinalIgnoreCase))
    //     {
    //         empListByDepartWise.Add(e);
    //     }
    //    }
    //    return empListByDepartWise;
    return employees.Where(e=>e.Department.Equals(Department,StringComparison.OrdinalIgnoreCase)).ToList();
    }
    public List<Employee> GetEmployeeSortedBySalary()
    {
        // List<Employee> sortedEmployees=new List<Employee>(employees);
        // sortedEmployees.Sort((e1,e2)=>e1.Salary.CompareTo(e2.Salary));
        // return sortedEmployees;
        return employees.OrderBy(e=>e.Salary).ToList();
    }
}
