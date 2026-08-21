using System;

public static class StudentUtility
{
    public static double CalculatePercentage(double totalMarks, double obtainedMarks)
    {
        return (obtainedMarks / totalMarks) * 100;
    }

    public static string CalculateGrade(double percentage)
    {
        if (percentage >= 90)
            return "A+";
        else if (percentage >= 80)
            return "A";
        else if (percentage >= 70)
            return "B";
        else if (percentage >= 60)
            return "C";
        else if (percentage >= 50)
            return "D";
        else
            return "F";
    }

    public static double CalculateAttendancePercentage(int presentDays, int totalDays)
    {
        return ((double)presentDays / totalDays) * 100;
    }
}

class Program
{
    static void Main(String[] args)
    {
        Console.Write("Enter Total Marks: ");
        double total = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Obtained Marks: ");
        double obtained = Convert.ToDouble(Console.ReadLine());

        double percentage = StudentUtility.CalculatePercentage(total, obtained);
        string grade = StudentUtility.CalculateGrade(percentage);

        Console.Write("Enter Present Days: ");
        int present = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Total Days: ");
        int days = Convert.ToInt32(Console.ReadLine());

        double attendance =
            StudentUtility.CalculateAttendancePercentage(present, days);

        Console.WriteLine("\nPercentage: " + percentage.ToString("F2") + "%");
        Console.WriteLine("Grade: " + grade);
        Console.WriteLine("Attendance: " + attendance.ToString("F2") + "%");
    }
}