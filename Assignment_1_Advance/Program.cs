using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var a = new List<int> { 5, 1, 4, 2, 8, 3 };
        BubbleSorter.Sort(a);
        Console.WriteLine(string.Join(", ", a));

        var r1 = new Range<int>(5, 12);
        Console.WriteLine(r1.IsInRange(7));
        Console.WriteLine(r1.Length());

        var r2 = new Range<double>(2.5, 10.75);
        Console.WriteLine(r2.IsInRange(3.14));
        Console.WriteLine(r2.Length());
    }
}
