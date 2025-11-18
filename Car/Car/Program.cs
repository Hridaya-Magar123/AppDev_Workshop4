public class Car
{
    // Private field
    private int speed;

    // Public method to set speed
    public void SetSpeed(int value)
    {
        if (value >= 0 && value <= 200)
            speed = value;
        else
            Console.WriteLine("Speed must be between 0 and 100 km/h.");
    }

    // Public method to get speed
    public int GetSpeed()
    {
        return speed;
    }

    // Public method to accelerate
    public void Accelerate()
    {
        if (speed + 10 <= 100)
            speed += 10;
        Console.WriteLine("Accelerated! Current Speed: " + speed);
    }
}

class Program
{
    static void Main()
    {
        Car myCar = new Car();
        myCar.SetSpeed(50);
        Console.WriteLine("Current Speed: " + myCar.GetSpeed());
        myCar.Accelerate();
    }
}
