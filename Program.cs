using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== OOP Demo Menu ===");
            Console.WriteLine("1. Inheritance and Method Overriding");
            Console.WriteLine("2. Abstract Classes and Methods");
            Console.WriteLine("3. Interfaces");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice (1-4): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    InheritanceDemo.Run();
                    break;
                case "2":
                    AbstractDemo.Run();
                    break;
                case "3":
                    InterfaceDemo.Run();
                    break;
                case "4":
                    Console.WriteLine("Exiting program.");
                    return;
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }
}
