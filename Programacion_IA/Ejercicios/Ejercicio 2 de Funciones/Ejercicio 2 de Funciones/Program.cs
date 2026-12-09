
using System;

class Program
{
    static void Intercambiar(ref double a, ref double b)
    {
        double auxiliar = a;
        a = b;
        b = auxiliar;
    }

    static bool Dividir(int dividendo, int divisor, out int cociente, out int resto)
    {
        cociente = 0;
        resto = 0;

        if (divisor == 0)
            return false;

        cociente = dividendo / divisor;
        resto = dividendo % divisor;

        return true;
    }

    static void Main()
    {
        Console.Write("Introduce el primer número: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Introduce el segundo número: ");
        double b = double.Parse(Console.ReadLine());

        Console.WriteLine($"Antes de intercambiar: a = {a}, b = {b}");

        Intercambiar(ref a, ref b);

        Console.WriteLine($"Después de intercambiar: a = {a}, b = {b}");

        Console.Write("Introduce el dividendo: ");
        int dividendo = int.Parse(Console.ReadLine());

        Console.Write("Introduce el divisor: ");
        int divisor = int.Parse(Console.ReadLine());

        int cociente, resto;

        if (Dividir(dividendo, divisor, out cociente, out resto))
        {
            Console.WriteLine($"El cociente es {cociente} y el resto es {resto}");
        }
        else
        {
            Console.WriteLine("Error: no se puede dividir entre 0.");
        }
    }
}
