using System;

class Program
{
    static bool IsValidName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        foreach (char character in name)
        {
            if (!char.IsLetter(character) && !char.IsWhiteSpace(character))
                return false;
        }

        return true;
    }

    static void Main()
    {
        Console.Write("Enter a name: ");
        string name = Console.ReadLine() ?? string.Empty;

        Console.WriteLine(IsValidName(name) ? "Valid name" : "Invalid name");
    }
}
