using System;

class Program
{
    static void Main(string[] args)
    {
        // Ask user to input a day
        Console.Write("Enter a day (e.g., Sunday): ");
        string inputDay = Console.ReadLine();

        // Normalize input and determine DayType
        string day = inputDay.Trim().ToLower();
        DayType dayType = (day == "friday" || day == "saturday") ? DayType.Weekend : DayType.Weekday;

        Console.WriteLine($"It is: {dayType}");

        // Create a Book object
        Book book1 = new Book("One Piece", "Oda", 49.99);

        // Create another Book object using 'with' expression
        Book book2 = book1 with { title = "Happy", price = 39.50 };

        // Print the first book
        Console.WriteLine("\nFirst Book:");
        Console.WriteLine(book1);

        // Deconstruct the second book
        var (title, author, price) = book2;
        Console.WriteLine("\nSecond Book (Deconstructed):");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Price: {price}");
    }
}