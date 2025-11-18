using System;

class Student
{
    // Instance fields
    public string name;
    public int age;
    public string major;

    // Static field
    public static int studentCount = 0;

    // Constructor
    public Student(string name, int age, string major)
    {
        this.name = name;
        this.age = age;
        this.major = major;
        studentCount++; // Increment static field
    }

    // Method to display student details
    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {name}, Age: {age}, Major: {major}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create two Student objects
        Student student1 = new Student("Jon", 20, "Java");
        Student student2 = new Student("cina", 21, "C#");

        // Display their details
        student1.DisplayInfo();
        student2.DisplayInfo();

        // Display static field
        Console.WriteLine($"Total Students: {Student.studentCount}");
    }
}