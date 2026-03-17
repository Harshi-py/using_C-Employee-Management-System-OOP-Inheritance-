// Console.WriteLine("Hello, World!");
using System;
using System.Collections.Generic;
using System.Linq;

//creating a base class
class Employee
{
    public int Id;
    public string Name;
    public string Department;
    public double BaseSalary;
    //creating virtual method for calculatesalary
    public virtual double CalculateSalary()
    {
        return BaseSalary;
    }
    public virtual void Display()
    {
        Console.WriteLine($"Id:{Id},Name:{ Name},Dept:{Department},Salary:{ CalculateSalary()}");
    }
}
class FullTimeEmployee : Employee
{
    public double Bonus;
    public override double CalculateSalary()
    {
        return BaseSalary + Bonus;
    }
    public override void Display()
    {
        Console.WriteLine($"fulltime ID : {Id},Name:{Name},Dept:{Department},Salary:{CalculateSalary()}");
    }
}
    class ContractEmployee:Employee
    {
    public int HoursWorked;
    public double HourlyRate;
    public override double CalculateSalary()
    {
        return HoursWorked * HourlyRate;
    }
    public override void Display()
    {
       Console.WriteLine($"contractemploye id:{Id},Name:{Name},Dept:{Department},Salary:{CalculateSalary()}");
    }
    }
class Program
{
    static List<Employee> employees = new List<Employee>();
    static void Main()
    {
        while(true) {
            Console.WriteLine("1.add full time\n 2.add contract employee\n3.view all employees\n4.search by department\n5.sort by salary\n6.delete employee\n7.highest paid employee\n8.average salary\n9.group by department\n10.exit");
            Console.Write("choose option:");
            try
            {
                int choice = int.Parse(Console.ReadLine());
                switch(choice)
                {
                    case 1:
                    AddFullTime();
                    break;
                    case 2:
                    AddContract();
                    break;
                    case 3:
                    ViewAll();
                     break;
                    case 4:
                    SearchByDepartment();
                    break;
                    case 5:
                    SortBySalary();
                    break;
                    case 6:
                    DeleteEmployee();
                    break;
                    case 7:
                    HighestPaid();
                    break;
                    case 8:
                    AverageSalary();
                    break;
                    case 9:
                    GroupByDepartment();
                    break;
                    case 10:
                    return;
                    default:
                    Console.WriteLine("Invalid choice");
                    break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input Enter numbers only");
            }
        }
    }

    // Add Full-Time employee
    static void AddFullTime()
    {
        try
        {

            FullTimeEmployee emp = new FullTimeEmployee();
            Console.Write("ID:");
            emp.Id = int.Parse(Console.ReadLine());
            Console.Write("Name:");
            emp.Name = Console.ReadLine();
            Console.Write("Department:");
            emp.Department = Console.ReadLine();
            Console.Write("Base Salary:");
            emp.BaseSalary = double.Parse(Console.ReadLine());
            Console.Write("Bonus:");
            emp.Bonus = double.Parse(Console.ReadLine());
            employees.Add(emp);
        }
        catch
        {
            Console.WriteLine("Invalid input!");
        }
    }

    // Add Contract employee
    static void AddContract()
    {
        try
        {
            ContractEmployee emp = new ContractEmployee();

            Console.Write("ID:");
            emp.Id = int.Parse(Console.ReadLine());
            Console.Write("Name:");
            emp.Name = Console.ReadLine();
            Console.Write("Department:");
            emp.Department = Console.ReadLine();
            Console.Write("Hours Worked:");
            emp.HoursWorked = int.Parse(Console.ReadLine());
            Console.Write("hourly Rate:");
            emp.HourlyRate = double.Parse(Console.ReadLine());
            employees.Add(emp);
        }
        catch
        {
            Console.WriteLine("Invalid input");
        }
    }
    // View All
    static void ViewAll()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No employees found");
            return;
        }

        foreach (var emp in employees)
        {
            emp.Display();
        }
    }
    // Search by Department
    static void SearchByDepartment()
    {
        Console.Write("Enter Department: ");
        string dept = Console.ReadLine();
        var result = employees.Where(e => e.Department.Equals(dept, StringComparison.OrdinalIgnoreCase)).ToList();
        if (result.Count == 0)
        {
            Console.WriteLine("No employees found");
            return;
        }
        foreach (var emp in result)
        {
            emp.Display();
        }
    }
    // Sort by Salary
    static void SortBySalary()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("List is empty");
            return;
        }
        var sorted = employees.OrderByDescending(e => e.CalculateSalary());

        foreach (var emp in sorted)
        {
            emp.Display();
        }
    }
    // Delete
    static void DeleteEmployee()
    {
        Console.Write("Enter ID to delete: ");
        int id = int.Parse(Console.ReadLine());
        var emp = employees.FirstOrDefault(e => e.Id == id);
        if (emp == null)
        {
            Console.WriteLine("Employee not found");
            return;
        }
        employees.Remove(emp);
        Console.WriteLine("Deleted successfully");
    }
    // Bonus highest paid
    static void HighestPaid()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No employees");
            return;
        }
        var emp = employees.OrderByDescending(e => e.CalculateSalary()).First();
        Console.WriteLine("Highest Paid Employee:");
        emp.Display();
    }
    // Bonus average salary
    static void AverageSalary()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No employees");
            return;
        }
        double avg = employees.Average(e => e.CalculateSalary());
        Console.WriteLine($"Average Salary: {avg}");
    }
    // Bonus: Group By Department
    static void GroupByDepartment()
    {
        var groups = employees.GroupBy(e => e.Department);

        foreach (var group in groups)
        {
            Console.WriteLine($"\nDepartment: {group.Key}");
            foreach (var emp in group)
            {
                emp.Display();
            }
        }
    }
}

  
          