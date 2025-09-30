using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem
{
    abstract class Employee : IEmployee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Department { get; set; }
        public string JobTitle { get; set; }
        public Employee(string FirstName, string LastName, string Department, string JobTitle)
        {
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Department = Department;
            this.JobTitle = JobTitle;
        }
        public abstract decimal CalculateSalary();
        public void DisplaySalary()
        {
            Console.WriteLine("--- Employee Salary Information ---"
                + $"\nName: {FirstName} {LastName}"
                + $"\nDepartment: {Department}"
                + $"\nJob Title: {JobTitle}"
                + $"\nCalculated Salary: ${CalculateSalary():N2}"
                + "\n-----------------------------------");
        }
    }
    class FullTimeEmployee : Employee
    {
        public decimal MonthlySalary { get; set; }
        public FullTimeEmployee(string FirstName, string LastName, string Department, string JobTitle, decimal MonthlySalary)
            : base(FirstName, LastName, Department, JobTitle)
        {
            this.MonthlySalary = MonthlySalary;
        }
        public override decimal CalculateSalary()
        {
            return MonthlySalary * 12;
        }
    }
    class PartTimeEmployee : Employee
    {
        public decimal RatePerHour { get; set; }
        public int TotalHoursWorked { get; set; }
        public PartTimeEmployee(string FirstName, string LastName, string Department, string JobTitle, decimal RatePerHour)
            : base(FirstName, LastName, Department, JobTitle)
        {
            this.RatePerHour = RatePerHour;
        }
        public void AddHours(int hours)
        {
            TotalHoursWorked += hours;
        }
        public override decimal CalculateSalary()
        {
            return RatePerHour * TotalHoursWorked;
        }
    }
    class Intern : Employee
    {
        public decimal MonthlyStipend { get; set; }
        public Intern(string FirstName, string LastName, string Department, string JobTitle, decimal MonthlyStipend)
            : base(FirstName, LastName, Department, JobTitle)
        {
            this.MonthlyStipend = MonthlyStipend;
        }
        public override decimal CalculateSalary()
        {
            return MonthlyStipend;
        }
    }
    class ContractEmployee : Employee
    {
        public decimal RatePerHour { get; set; }
        public int TotalHoursWorked { get; set; }
        public ContractEmployee(string FirstName, string LastName, string Department, string JobTitle, decimal RatePerHour)
            : base(FirstName, LastName, Department, JobTitle)
        {
            this.RatePerHour = RatePerHour;
        }
        public void AddHours(int hours)
        {
            TotalHoursWorked += hours;
        }
        public override decimal CalculateSalary()
        {
            return RatePerHour * TotalHoursWorked;
        }
    }
}

