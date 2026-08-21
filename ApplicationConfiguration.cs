using System;

static class ApplicationConfiguration
{
    public static string ConnectionString =
        "Server=localhost;Database=CollegeDB;Trusted_Connection=True;";

    public static string ApplicationName =
        "Student Management System";

    public static string Version =
        "1.0";

    public static void DisplayConfiguration()
    {
        Console.WriteLine("--- Application Configuration ---");
        Console.WriteLine("Application Name: " + ApplicationName);
        Console.WriteLine("Version: " + Version);
        Console.WriteLine("Connection String: " + ConnectionString);
    }
}

class Application
{
    static void Main(String[] args)
    {
        ApplicationConfiguration.DisplayConfiguration();
    }
}