using System;

class Program
{
    static void Main()
    {
        double price = 1000.0;
        double discountPercentage = 10.0;
        double discountAmount = price * discountPercentage / 100.0;
        double finalPrice = price - discountAmount;

        Console.WriteLine($"Original price: {price:F2}");
        Console.WriteLine($"Discount: {discountPercentage:F2}%");
        Console.WriteLine($"Final price: {finalPrice:F2}");
    }
}
