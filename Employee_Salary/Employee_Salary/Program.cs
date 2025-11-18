public class Employee
{
    // Private field
    private double salary;

    // Public method to set salary
    public void SetSalary(double value)
    {
        if (value >= 0)
            salary = value;
        else
            Console.WriteLine("Salary cannot be negative.");
    }

    // Public method to get salary
    public double GetSalary()
    {
        return salary;
    }

    // Public method to calculate yearly bonus (10% of salary)
    public double CalculateBonus()
    {
        return salary * 0.10;
    }
}

class Program
{
    static void Main()
    {
        Employee emp = new Employee();
        emp.SetSalary(50000);
        Console.WriteLine("Salary: Rs." + emp.GetSalary());
        Console.WriteLine("Yearly Bonus: Rs." + emp.CalculateBonus());
    }
}
