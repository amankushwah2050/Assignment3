using System;

public record Student(
    int RollNumber,
    string Name,
    string Course,
    int Semester
);

class XYZ
{
    static void Main(String[] args)
    {
        Student student1 = new Student(
            101, "Aman", "MCA", 2);

        Student student2 = new Student(
            101, "Aman", "MCA", 2);

        Console.WriteLine("Student 1:");
        Console.WriteLine(student1);

        Console.WriteLine("\nStudent 2:");
        Console.WriteLine(student2);

        Console.WriteLine("\nAre both students equal?");

        if (student1 == student2)
            Console.WriteLine("Yes, both students are equal.");
        else
            Console.WriteLine("No, students are different.");
    }
}