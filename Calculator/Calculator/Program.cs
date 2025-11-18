using System;

class Program
{
    static void Main(string[] args)
    {
        // Create an object of Calculator
        Calculator calc = new Calculator();

        // Call and display the welcome message
        calc.PrintWelcome();

        // Call Add method
        int sum = calc.Add(10, 20);
        Console.WriteLine("Addition Result: " + sum);

        // Call Multiply method with both parameters
        int product1 = calc.Multiply(5, 4);
        Console.WriteLine("Multiplication Result (5 * 4): " + product1);

        // Call Multiply method with only one parameter (uses default value for num2)
        int product2 = calc.Multiply(7);
        Console.WriteLine("Multiplication Result (7 * default): " + product2);
    }
}