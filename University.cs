using System;

class University
{
    public class Department
    {
        public string DepartmentName { get; set; }
        public string HODName { get; set; }
        public int FacultyMembers { get; set; }

        public void DisplayDepartment()
        {
            Console.WriteLine("\n--- Department Details ---");
            Console.WriteLine("Department: " + DepartmentName);
            Console.WriteLine("HOD: " + HODName);
            Console.WriteLine("Faculty Members: " + FacultyMembers);
        }
    }
}

class Uni
{
    static void Main(String[] args)
    {
        University.Department department =
            new University.Department();

        Console.Write("Enter Department Name: ");
        department.DepartmentName = Console.ReadLine();

        Console.Write("Enter HOD Name: ");
        department.HODName = Console.ReadLine();

        Console.Write("Enter Number of Faculty Members: ");
        department.FacultyMembers =
            Convert.ToInt32(Console.ReadLine());

        department.DisplayDepartment();
    }
}