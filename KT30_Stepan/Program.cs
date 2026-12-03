using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var numbers = new List<int> { 1, 2, 3 };
        Console.WriteLine($"List<int> до Swap: {string.Join(", ", numbers)}");
        numbers.Swap(0, 2);
        Console.WriteLine($"List<int> после Swap(0, 2): {string.Join(", ", numbers)}");
        Console.WriteLine();

        var words = new List<string> { "альфа", "бета", "гамма" };
        Console.WriteLine($"List<string> до Swap: {string.Join(", ", words)}");
        words.Swap(0, 2);
        Console.WriteLine($"List<string> после Swap(0, 2): {string.Join(", ", words)}");
        Console.WriteLine();

        var emptyList = new List<string>();
        var filledList = new List<string> { "a" };

        Console.WriteLine($"new List<string>().IsEmpty(): {emptyList.IsEmpty()}");
        Console.WriteLine($"new List<string> {{ \"a\" }}.IsEmpty(): {filledList.IsEmpty()}");
    }
}
