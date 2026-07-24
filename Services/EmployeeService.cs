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
        //employees.Add(employee);
        using SqlConnection connection = databaseConnection.GetConnection();
        connection.Open();
        string query = @"INSERT INTO Employees(Id,Name,Department,Salary,Email) Values (@Id,@Name,@Department,@Salary,@Email)";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Id", employee.Id);
        command.Parameters.AddWithValue("@Name", employee.Name);
        command.Parameters.AddWithValue("@Department", employee.Department);
        command.Parameters.AddWithValue("@Salary", employee.Salary);
        command.Parameters.AddWithValue("@Email", employee.Email);

        command.ExecuteNonQuery();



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
    public Employee? GetEmployeeById(int Id)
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
        //Employee? employee=employees.FirstOrDefault(e=>e.Id==Id);
        //if(employee==null)
        //{
        //    throw new Exception("Employee not found.");
        //}
        //return employee;
        using SqlConnection connection = databaseConnection.GetConnection();
        connection.Open();
        string query = "select * from Employees where Id=@Id";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Id", Id);

        SqlDataReader reader = command.ExecuteReader();


        if(reader.Read())
        {
            Employee employee = new Employee();

            employee.Id = Convert.ToInt32(reader["Id"]);
            employee.Name = reader["Name"]?.ToString()?? "";
            employee.Department = reader["Department"]?.ToString() ?? "";
            employee.Salary = Convert.ToDecimal(reader["Salary"]);
            employee.Email = reader["Email"].ToString();

            return employee;

        }
        return null;

    }
    public bool UpdateSalary(int id, decimal updatedSalary)
    {
        //Employee? employee=GetEmployeeById(id);
        //Employee? employee=employees.FirstOrDefault(e=>e.Id==id);
        //if (employee!=null)
        //{
        //    employee.Salary=updatedSalary;
        //    return true;
        //}
        //return false;

        using SqlConnection connection = databaseConnection.GetConnection();
        connection.Open();
        string query = "update Employees set Salary=@Salary where Id=@Id";
        SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@Salary", updatedSalary);

        int rowsAffected=command.ExecuteNonQuery();

        return rowsAffected > 0;
        
    }
    public bool DeleteEmployee(int id)
    {
        //Employee? employee=GetEmployeeById(id);
        //Employee? employee = employees.FirstOrDefault(e=>e.Id==id);

        //if(employee!=null)
        //{
        //    employees.Remove(employee);
        //    return true;
        //}
        //return false;

        using SqlConnection connection = databaseConnection.GetConnection();
        connection.Open();
        string query = "delete from Employees where Id=@Id";
        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Id", id);
        int rowsAffected=command.ExecuteNonQuery();

        return rowsAffected > 0;


    }
    public List<Employee> GetEmployeeByName(string Name)
    {
        // foreach(Employee e in employees)
        // {
        //     if(e.Name.Equals(Name,StringComparison.OrdinalIgnoreCase)) //case-Insensitive
        //     {
        //         return e;
        //     }
        // }
        // return null;
        //return employees.FirstOrDefault(e=>e.Name.Equals(Name,StringComparison.OrdinalIgnoreCase));
        List<Employee> employeeList = new List<Employee>();
        using SqlConnection connection = databaseConnection.GetConnection();
        connection.Open();
        string query = "select * from Employees where Name=@Name";
        SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Name", Name);
        SqlDataReader reader = command.ExecuteReader();

        while(reader.Read())
        {
            Employee employee = new Employee();

            employee.Id = Convert.ToInt32(reader["Id"]);
            employee.Name = reader["Name"]?.ToString() ?? "";
            employee.Department = reader["Department"]?.ToString() ?? "";
            employee.Salary = Convert.ToDecimal(reader["Salary"]);
            employee.Email = reader["Email"].ToString();

            employeeList.Add(employee);

        }
        return employeeList;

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
        //return employees.Where(e=>e.Department.Equals(Department,StringComparison.OrdinalIgnoreCase)).ToList();

        List<Employee> employeeList = new List<Employee>();
        using SqlConnection connection = databaseConnection.GetConnection();
        connection.Open();
        string query = "select * from Employees where Department=@Department";
        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Department", Department);

        SqlDataReader reader = command.ExecuteReader();
        while(reader.Read())
        {
            Employee employee = new Employee();
            employee.Id = Convert.ToInt32(reader["Id"]);
            employee.Name = reader["Name"]?.ToString() ?? "";
            employee.Department = reader["Department"]?.ToString() ?? "";
            employee.Salary = Convert.ToDecimal(reader["Salary"]);
            employee.Email = reader["Email"]?.ToString() ?? "";

            employeeList.Add(employee);
        }
        return employeeList;
    }
    public List<Employee> GetEmployeeSortedBySalary()
    {
        // List<Employee> sortedEmployees=new List<Employee>(employees);
        // sortedEmployees.Sort((e1,e2)=>e1.Salary.CompareTo(e2.Salary));
        // return sortedEmployees;
        //return employees.OrderBy(e=>e.Salary).ToList();

        List<Employee> employeeList = new List<Employee>();
        using SqlConnection connection = databaseConnection.GetConnection();
        connection.Open();

        string query = "select * from Employees Order by Salary";

        SqlCommand command = new SqlCommand(query, connection);
        SqlDataReader reader = command.ExecuteReader();

        while(reader.Read())
        {
            Employee employee = new Employee();
            employee.Id = Convert.ToInt32(reader["Id"]);
            employee.Name = reader["Name"]?.ToString() ?? "";
            employee.Department = reader["Department"]?.ToString() ?? "";
            employee.Salary = Convert.ToDecimal(reader["Salary"]);
            employee.Email = reader["Email"]?.ToString() ?? "";

            employeeList.Add(employee);
        }
        return employeeList;

    }
}

