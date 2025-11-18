using System;

public class Calculator
{
    // Method to print a welcome message
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");
    }

    // Method to add two integers
    public int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    // Method to multiply two integers, with num2 as an optional parameter
    public int Multiply(int num1, int num2 = 1)
    {
        return num1 * num2;
    }
}