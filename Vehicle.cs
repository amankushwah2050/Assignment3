using System;

public partial class Vehicle
{
    
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public string Color { get; set; }
}


public partial class Vehicle
{
    
    public void Start()
    {
        Console.WriteLine($"{Make} {Model} is starting...");
    }

    public void Drive()
    {
        Console.WriteLine($"{Make} {Model} is driving...");
    }

    public void Stop()
    {
        Console.WriteLine($"{Make} {Model} is stopping...");
    }
}


class A
{
    static void Main(string[] args)
    {
        Vehicle car = new Vehicle
        {
            Make = "Toyota",
            Model = "Corolla",
            Year = 2022,
            Color = "Red"
        };

        car.Start();
        car.Drive();
        car.Stop();
    }
}