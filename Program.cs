using EmployeeManagementConsole.Models;
using EmployeeManagementConsole.Services;
using EmployeeManagementConsole.Data;
using Microsoft.Data.SqlClient;


// emp.Id=101;
// emp.Name="Shiva";
// emp.Department="CSE";
// emp.Salary=45000m;
// emp.Email="Shiva@email.com";
// Console.WriteLine($"Id of an Employee={emp.Id}");
// Console.WriteLine($"Name of an Employee={emp.Name}");
// Console.WriteLine($"Department of an Employee={emp.Department}");
// Console.WriteLine($"Salary of an Employee={emp.Salary}");
// Console.WriteLine($"Email Address of an Employee={emp.Email}");

// Console.Write("Enter Employee Id :");
// emp.Id=Convert.ToInt32(Console.ReadLine());
// Console.Write("Enter employee Name :");
// emp.Name=Console.ReadLine();
// Console.Write("Enter Department :");
// emp.Department=Console.ReadLine();
// Console.Write("Enter salary :");
// emp.Salary=Convert.ToDecimal(Console.ReadLine());
// Console.Write("Enter Email");
// emp.Email=Console.ReadLine();

DatabaseConnection databaseConnection = new DatabaseConnection();
SqlConnection connection = databaseConnection.GetConnection();
connection.Open();
Console.WriteLine("Database connected successfully!");
connection.Close();

Console.WriteLine("Welcome to Employee Management System");

EmployeeService employeeService= new EmployeeService();


while (true)
{
    Console.WriteLine("\nEmployee Management System");
    Console.WriteLine("1. Add Employee");
    Console.WriteLine("2. View Employees");
    Console.WriteLine("3. Search Employee By Id");
    Console.WriteLine("4. Update Salary");
    Console.WriteLine("5. Delete Employee");
    Console.WriteLine("6. Search Employee By Name");
    Console.WriteLine("7. Search Employee By Department:"); 
    Console.WriteLine("8. Sort Employee By Salary :"); 
    Console.WriteLine("9. Exit");

    Console.Write("Enter your choice: ");

    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
        {
            Employee emp = new Employee();
            int id;

            Console.Write("Enter Id: ");
            while(!int.TryParse(Console.ReadLine(),out id))
            {
                Console.Write("Invalid Employee ID! please enter Id again:");
            }
            emp.Id=id;

            string? name;
            Console.Write("Enter Name: ");
            name = Console.ReadLine();
            while(string.IsNullOrWhiteSpace(name)||name.Any(char.IsDigit)){
                Console.WriteLine("name cannot be empty or spaces. Enter name again:");
                name=Console.ReadLine();
            }
            emp.Name=name;

            string? department;
            Console.Write("Enter Department: ");
            department = Console.ReadLine();
            while(string.IsNullOrWhiteSpace(department)||department.Any(char.IsDigit)){
                Console.WriteLine("name cannot be empty or spaces. Enter department again:");
                department=Console.ReadLine();
            }
            emp.Department=department;

            decimal salary;
            Console.Write("Enter Salary: ");
            while(!decimal.TryParse(Console.ReadLine(),out salary)|| salary<=0)
            {
                Console.WriteLine("Invalid salary");
            }
            emp.Salary=salary;

            string? email;
            Console.Write("Enter Email: ");
            email = Console.ReadLine();
            while(string.IsNullOrWhiteSpace(email)||!email.Contains("@")||!email.Contains(".")||!email.Contains("@gmail.com"))
            {
                Console.WriteLine("Invalid Email.Enter email again:");
                email=Console.ReadLine();
            }
            emp.Email=email;

            employeeService.AddEmployee(emp);

            Console.WriteLine("Employee Added Successfully!");

            break;
        }


        case 2:
        {
            //List<Employee> employees=employeeService.GetEmployees();

            foreach (Employee e in employeeService.GetEmployees())
            {
                Console.WriteLine($"Id: {e.Id}, Name: {e.Name}, Department: {e.Department}, Salary: {e.Salary}, Email: {e.Email}");
            }

            break;
        }


        case 3:
        {
            // Console.Write("Enter Employee Id to Search: ");
            // int searchId = Convert.ToInt32(Console.ReadLine());
            // Employee? employee= employeeService.GetEmployeeById(searchId);

            // if (employee!=null)
            // {
            //     Console.WriteLine($"Id: {employee.Id}");
            //     Console.WriteLine($"Name: {employee.Name}");
            //     Console.WriteLine($"Department: {employee.Department}");
            //     Console.WriteLine($"Salary: {employee.Salary}");
            //     Console.WriteLine($"Email: {employee.Email}");
            // }
            // else
            // {
            //     Console.WriteLine("Employee Not Found");
                  
            // }
            // break;
            Console.Write("Enter Employee Id to Search: ");
            int searchId = Convert.ToInt32(Console.ReadLine());

            try{
                Employee employee= employeeService.GetEmployeeById(searchId);
                Console.WriteLine($"Id: {employee.Id}");
                Console.WriteLine($"Name: {employee.Name}");
                Console.WriteLine($"Department: {employee.Department}");
                Console.WriteLine($"Salary: {employee.Salary}");
                Console.WriteLine($"Email: {employee.Email}");
            }
            catch(Exception ex)
            {
               Console.WriteLine(ex.Message); 
            }
            break;
        }


        case 4:
        {
            Console.Write("Enter Employee Id to Update Salary: ");
            int salaryUpdateId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Updated Salary: ");
            decimal updatedSalary = Convert.ToDecimal(Console.ReadLine());
            bool isUpdated=employeeService.UpdateSalary(salaryUpdateId,updatedSalary);
            if(isUpdated)
            {
                Console.WriteLine("Salary updated successfully");
            }
            else
            {
                Console.WriteLine("Employee Not Found");
            }

            break;
        }


        case 5:
        {
            Console.WriteLine("Enter employee Id to delete:");
            int deleteId=Convert.ToInt32(Console.ReadLine());

            bool isDeleted=employeeService.DeleteEmployee(deleteId);

            if(isDeleted)
            {
                Console.WriteLine("Employee deleted successfully");
            }
            else{
                Console.WriteLine("Employee not found, verify once?");
            }
            break;
        }
        case 6:
        {
            Console.Write("Enter Employee Name to Search: ");
            string searchName = Console.ReadLine() ?? "";
            Employee? employee= employeeService.GetEmployeeByName(searchName);

            if (employee!=null)
            {
                Console.WriteLine($"Id: {employee.Id}");
                Console.WriteLine($"Name: {employee.Name}");
                Console.WriteLine($"Department: {employee.Department}");
                Console.WriteLine($"Salary: {employee.Salary}");
                Console.WriteLine($"Email: {employee.Email}");
            }
            else
            {
                Console.WriteLine("Employee Not Found");
                  
            }
            break;
        }
        case 7:{
            Console.WriteLine("Enter department:");
            string searchDepartment=Console.ReadLine()?? "";
            List<Employee> employees= employeeService.GetEmployeesByDepartment(searchDepartment);
            if(employees.Count>0)
            {
                foreach (Employee e in employees)
                    {
                        Console.WriteLine($"Id: {e.Id}, Name: {e.Name}, Department: {e.Department}, Salary: {e.Salary}, Email: {e.Email}");
                    }
            }
            else{
                Console.WriteLine("No employees found");
            }
            break;
        }

        
        case 8:
        {
            List<Employee> sortedEmployees=employeeService.GetEmployeeSortedBySalary();
            foreach(Employee employee in sortedEmployees){
                Console.WriteLine($"Id: {employee.Id}, Name: {employee.Name}, Department: {employee.Department}, Salary: {employee.Salary}, Email: {employee.Email}");
            }
            break;

        }
        case 9:
        {
            Console.WriteLine("Exiting Application...");
            return;
        }

        default:
        {
            Console.WriteLine("Invalid Choice");
            break;
        }
    }
}
