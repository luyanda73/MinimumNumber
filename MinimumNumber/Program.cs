using System;

class MinimumNumber
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Enter third number: ");
        int c = int.Parse(Console.ReadLine());

        int min = (a < b)
                    ? (a < c ? a : c)
                    : (b < c ? b : c);

        Console.WriteLine("The minimum number is: " + min);
    }
}