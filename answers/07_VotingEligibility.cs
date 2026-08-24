using System;

class Program
{
    static void Main()
    {
        for (int person = 1; person <= 5; person++)
        {
            Console.Write($"Enter age for person {person}: ");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age >= 18)
                Console.WriteLine("Eligible to Vote");
            else
                Console.WriteLine("Not Eligible");
        }
    }
}
