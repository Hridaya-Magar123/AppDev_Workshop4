public class Program
{
    public string Email;
    public string Message;

    // Constructor to initialize the fields
    public Program(string email, string message)
    {
        Email = email;
        Message = message;
    }

    // Entry point of the application
    public static void Main(string[] args)
    {
        // Create an object of Program class
        Program userMessage = new Program("hridaya@example.com", "Hello from Damak!");

        // Print the values
        Console.WriteLine("Email: " + userMessage.Email);
        Console.WriteLine("Message: " + userMessage.Message);
    }
}