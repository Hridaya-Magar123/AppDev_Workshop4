using System;

public class ParameterDemo
{
    // Method using ref parameter to increase the value by 10
    public void Increase(ref int number)
    {
        number += 10;
    }

    // Method using out parameter to assign a full name
    public void GetFullName(out string fullname)
    {
        fullname = "Hridaya Magar";
    }

    // Method using params to sum all integers
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }
}