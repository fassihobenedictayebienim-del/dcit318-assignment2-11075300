using System;

public interface IMovable
{
    void Move();
}

public class Car : IMovable
{
    public void Move()
    {
        Console.WriteLine("Car is moving.");
    }
}

public class Bicycle : IMovable
{
    public void Move()
    {
        Console.WriteLine("Bicycle is moving.");
    }
}

public class InterfaceDemo
{
    public static void Run()
    {
        Console.WriteLine("\n--- Interface Demo ---");

        IMovable car = new Car();
        IMovable bike = new Bicycle();

        Console.WriteLine("\nCar behavior:");
        car.Move();

        Console.WriteLine("\nBicycle behavior:");
        bike.Move();
    }
}
