using static EmployeeManagement.Employee;
using EmployeeManagement;
public class Program
{
    public static void Main(string[] args)
    {
        IEmployee fullTime = new FullTimeEmployee("John", "Doe", "IT", "Software Engineer", 5000);
        fullTime.DisplaySalary();
        IEmployee partTime = new PartTimeEmployee("Erickson", "Smith", "Teacher", "IT Instructor", 45, 12);
        partTime.DisplaySalary();
        IEmployee intern = new Intern("Ian", "Ambrosio", "Call Center", "Intern", 800);
        intern.DisplaySalary();
        IEmployee contractor = new ContractEmployee("Ross", "Brownie", "DPWH", "Contractor", 100000, 5);
        contractor.DisplaySalary();

        Console.ReadLine();
    }
}