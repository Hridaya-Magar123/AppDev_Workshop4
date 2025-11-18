using System;

class Program
{
    static void Main(string[] args)
    {
        // Create an object of ParameterDemo
        ParameterDemo demo = new ParameterDemo();

        // Call Increase method
        int value = 15;
        demo.Increase(ref value);
        Console.WriteLine("Increased Value: " + value);

        // Call GetFullName method
        string name;
        demo.GetFullName(out name);
        Console.WriteLine("Full Name: " + name);

        // Call SumAll method
        int total = demo.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of All Numbers: " + total);
    }
}