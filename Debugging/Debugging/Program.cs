using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter marks: ");
        string inputMarks = Console.ReadLine();
        Console.Write("Enter total: ");
        string inputTotal = Console.ReadLine();

        // TryParse to safely convert input to integers
        bool isMarksValid = int.TryParse(inputMarks, out int marks);
        bool isTotalValid = int.TryParse(inputTotal, out int total);

        if (!isMarksValid || !isTotalValid || total == 0)
        {
            Console.WriteLine("Invalid input. Please enter valid integers and make sure total is not zero.");
            return;
        }

        // BREAKPOINT 1: Set here before calculation
        // double percentage = marks / total * 100;
        // casting to double to ensure floating point division
        double percentage = (double)marks / total * 100;

        // BREAKPOINT 2: Set here after calculation
        Console.WriteLine("Percentage: " + percentage);
    }
}