using System;

class Program
{
    static void Main()
    {
        bool validUsername = true;
        bool validPassword = true;

        bool loginSuccessful = validUsername && validPassword;
        bool atLeastOneValid = validUsername || validPassword;

        Console.WriteLine(loginSuccessful ? "Access Granted" : "Access Denied");
        Console.WriteLine($"At least one condition is true: {atLeastOneValid}");
        Console.WriteLine($"Opposite of login success: {!loginSuccessful}");
    }
}
