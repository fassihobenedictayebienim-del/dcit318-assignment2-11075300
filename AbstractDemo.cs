using System;

public abstract class Shape
{
    public abstract double GetArea();
    public abstract string GetName();
}

public class Circle : Shape
{
    public double Radius { get; private set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * Radius * Radius;
    }

    public override string GetName() => "Circle";
}

public class Rectangle : Shape
{
    public double Width { get; private set; }
    public double Height { get; private set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override double GetArea()
    {
        return Width * Height;
    }

    public override string GetName() => "Rectangle";
}

public class AbstractDemo
{
    public static void Run()
    {
        Console.WriteLine("\n--- Abstract Class Demo ---");

        Console.Write("Enter radius for the circle: ");
        double radius = ReadPositiveDouble();

        Console.Write("Enter width of the rectangle: ");
        double width = ReadPositiveDouble();

        Console.Write("Enter height of the rectangle: ");
        double height = ReadPositiveDouble();

        Shape circle = new Circle(radius);
        Shape rectangle = new Rectangle(width, height);

        Console.WriteLine($"\n{circle.GetName()} Area: {circle.GetArea():F2}");
        Console.WriteLine($"{rectangle.GetName()} Area: {rectangle.GetArea():F2}");
    }

    private static double ReadPositiveDouble()
    {
        double value;
        while (!double.TryParse(Console.ReadLine(), out value) || value <= 0)
        {
            Console.Write("Invalid input. Enter a positive number: ");
        }
        return value;
    }
}
