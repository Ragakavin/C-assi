using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter units consumed: ");
        int units = Convert.ToInt32(Console.ReadLine());
        double bill;

        if (units <= 100)
            bill = units * 2.0;
        else if (units <= 200)
            bill = units * 3.0;
        else
            bill = units * 5.0;

        Console.WriteLine($"Total bill: Rs. {bill:F2}");
    }
}
