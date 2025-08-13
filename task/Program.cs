using System;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] numbers = { 5, 8, 17, 4, 20, 14, 52, 21, 3, 12, 7, 2, 10 };

        var evenNumbers =
            from n in numbers
            where n % 2 == 0
            orderby n
            select n;

        Console.WriteLine("Even numbers in ascending order:");
        foreach (var num in evenNumbers)
        {
            Console.Write(num + " ");
        }
    }
}
