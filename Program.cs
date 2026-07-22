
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

Console.WriteLine("Welcome to Employee Management System");


List<Employee> employees = new List<Employee>();

while (true)
{
    Console.WriteLine("\nEmployee Management System");
    Console.WriteLine("1. Add Employee");
    Console.WriteLine("2. View Employees");
    Console.WriteLine("3. Search Employee By Id");
    Console.WriteLine("4. Update Salary");
    Console.WriteLine("5. Delete Employee");
    Console.WriteLine("6. Exit");

    Console.Write("Enter your choice: ");

    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
        {
            Employee emp = new Employee();

            Console.Write("Enter Id: ");
            emp.Id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Name: ");
            emp.Name = Console.ReadLine()!;

            Console.Write("Enter Department: ");
            emp.Department = Console.ReadLine()!;

            Console.Write("Enter Salary: ");
            emp.Salary = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter Email: ");
            emp.Email = Console.ReadLine();

            employees.Add(emp);

            Console.WriteLine("Employee Added Successfully!");

            break;
        }


        case 2:
        {
            foreach (Employee e in employees)
            {
                Console.WriteLine($"Id: {e.Id}, Name: {e.Name}, Department: {e.Department}, Salary: {e.Salary}, Email: {e.Email}");
            }

            break;
        }


        case 3:
        {
            Console.Write("Enter Employee Id to Search: ");
            int searchId = Convert.ToInt32(Console.ReadLine());

            bool found = false;

            foreach (Employee e in employees)
            {
                if (e.Id == searchId)
                {
                    found = true;

                    Console.WriteLine($"Id: {e.Id}");
                    Console.WriteLine($"Name: {e.Name}");
                    Console.WriteLine($"Department: {e.Department}");
                    Console.WriteLine($"Salary: {e.Salary}");
                    Console.WriteLine($"Email: {e.Email}");

                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Employee Not Found");
            }

            break;
        }


        case 4:
        {
            Console.Write("Enter Employee Id to Update Salary: ");
            int salaryUpdateId = Convert.ToInt32(Console.ReadLine());

            bool found = false;

            foreach (Employee e in employees)
            {
                if (e.Id == salaryUpdateId)
                {
                    found = true;

                    Console.Write("Enter Updated Salary: ");
                    decimal updatedSalary = Convert.ToDecimal(Console.ReadLine());

                    e.Salary = updatedSalary;

                    Console.WriteLine("Salary Updated Successfully!");

                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Employee Not Found");
            }

            break;
        }


        case 5:
        {
            Console.WriteLine("Enter employee Id to delete:");
            int deleteId=Convert.ToInt32(Console.ReadLine());

            bool found=false;
            Employee? employeeToDelete=null;
            foreach(Employee e in employees)
            {
                if(e.Id==deleteId)
                {
                    found=true;
                    employeeToDelete=e;
                    break;
                }
            }
            if(found)
            {
                employees.Remove(employeeToDelete!);
                Console.WriteLine("Employee deleted successfully");
            }
            else{
                Console.WriteLine("Employee not found, verify once?");
            }

            break;
        }


        case 6:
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
