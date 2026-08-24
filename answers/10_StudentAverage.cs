using System;

class Program
{
    static double CalculateAverage(int[] marks)
    {
        int total = 0;
        foreach (int mark in marks)
            total += mark;

        return (double)total / marks.Length;
    }

    static void Main()
    {
        int[] marks = new int[5];

        for (int subject = 0; subject < marks.Length; subject++)
        {
            Console.Write($"Enter marks for subject {subject + 1}: ");
            marks[subject] = Convert.ToInt32(Console.ReadLine());
        }

        double average = CalculateAverage(marks);
        Console.WriteLine($"Average: {average:F2}");
        Console.WriteLine(average >= 40 ? "Passed" : "Failed");
    }
}
