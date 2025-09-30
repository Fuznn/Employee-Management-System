using EmployeeManagementSystem;
namespace EmployeeManagementSystem
{
    class Program
    {
        public static void Main()
        {
            Console.WriteLine("=== EMPLOYEE MANAGEMENT SYSTEM ===\n");
            FullTimeEmployee fullTime = new FullTimeEmployee("John", "Doe", "IT", "Software Engineer", 5000);
            fullTime.DisplaySalary();
            PartTimeEmployee partTime = new PartTimeEmployee("Jane", "Smith", "HR", "Recruiter", 60);
            partTime.AddHours(120);
            partTime.DisplaySalary();
            Intern intern = new Intern("Alice", "Johnson", "Marketing", "Intern", 3000);
            intern.DisplaySalary();
            ContractEmployee contract = new ContractEmployee("Bob", "Brown", "Finance", "Consultant", 50);
            contract.AddHours(120);
            contract.DisplaySalary();
        }
    }
}