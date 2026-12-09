using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduce la altura del triángulo: ");
        int altura = int.Parse(Console.ReadLine());

        for (int i = 1; i <= altura; i++)
        {
            Console.WriteLine(new string(' ', altura - i) + new string('*', i));
        }
    }
}