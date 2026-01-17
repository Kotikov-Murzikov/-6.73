
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите m: ");
        int m = int.Parse(Console.ReadLine());
        Console.Write("Введите g: ");
        int g = int.Parse(Console.ReadLine());
        Console.Write("Введите z: ");
        int z = int.Parse(Console.ReadLine());

        bool i = false;
        int c = g;
        while (c <= m && g > 0 && z > 0)
        {
            if (c == m)
            {
                i = true;
                break;
            }
            c *= z;
        }
        Console.WriteLine($"{i}");
    }
}