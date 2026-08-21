using System;

sealed class EmployeePayroll
{
    public double CalculateSalary(double basicSalary, double allowance)
    {
        return basicSalary + allowance;
    }

    public double CalculateTax(double salary)
    {
        return salary * 0.10;
    }

    public double CalculateNetSalary(double salary, double tax)
    {
        return salary - tax;
    }
}

class Employee
{
    static void Main(String[] args)
    {
        Console.Write("Enter Basic Salary: ");
        double basic = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Allowance: ");
        double allowance = Convert.ToDouble(Console.ReadLine());

        EmployeePayroll payroll = new EmployeePayroll();

        double salary = payroll.CalculateSalary(basic, allowance);
        double tax = payroll.CalculateTax(salary);
        double netSalary = payroll.CalculateNetSalary(salary, tax);

        Console.WriteLine("\n--- Payroll Details ---");
        Console.WriteLine("Gross Salary: " + salary);
        Console.WriteLine("Tax: " + tax);
        Console.WriteLine("Net Salary: " + netSalary);
    }
}