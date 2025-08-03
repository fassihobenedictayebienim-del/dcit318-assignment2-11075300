using System;

public class Animal
{
    public virtual void MakeSound()
    {
        Console.WriteLine("Animal makes a generic sound.");
    }

    public virtual void Describe()
    {
        Console.WriteLine("This is a general animal.");
    }
}

public class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Dog says: Bark!");
    }

    public override void Describe()
    {
        Console.WriteLine("This is a Dog, a loyal companion.");
    }
}

public class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Cat says: Meow!");
    }

    public override void Describe()
    {
        Console.WriteLine("This is a Cat, an independent animal.");
    }
}

public class InheritanceDemo
{
    public static void Run()
    {
        Console.WriteLine("\n--- Inheritance and Method Overriding Demo ---");

        Animal genericAnimal = new Animal();
        Dog dog = new Dog();
        Cat cat = new Cat();

        Console.WriteLine("\nGeneric Animal:");
        genericAnimal.Describe();
        genericAnimal.MakeSound();

        Console.WriteLine("\nDog:");
        dog.Describe();
        dog.MakeSound();

        Console.WriteLine("\nCat:");
        cat.Describe();
        cat.MakeSound();
    }
}
