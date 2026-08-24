using System;

class Program
{
    static void Main()
    {
        char again;

        do
        {
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            for (int multiplier = 1; multiplier <= 10; multiplier++)
                Console.WriteLine($"{number} x {multiplier} = {number * multiplier}");

            Console.Write("Try another number? (Y/N): ");
            again = Convert.ToChar(Console.ReadLine());
        } while (char.ToUpper(again) == 'Y');
    }
}
