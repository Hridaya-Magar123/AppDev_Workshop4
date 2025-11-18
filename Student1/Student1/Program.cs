using System;

public class Student
{
    public string Name;
    public int Age;

    // Constructor
    public Student(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public void DisplayInfo()
    {
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
    }
}

class Program
{
    static void Main()
    {
        // Constructing an object of Student class
        Student student1 = new Student("Hrdaya", 20);
        student1.DisplayInfo();
    }
}
