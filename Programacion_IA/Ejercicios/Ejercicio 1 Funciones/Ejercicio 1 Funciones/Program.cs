
using System;

class Program
{
    static bool EsPrimo(int n)
    {
        if (n < 2)
        {
            return false;
        }

        for (int i = 2; i < n; i++)
        {
            if (n % i == 0)
            {
                return false;
            }
        }

        return true;
    }

    static int ContarPrimosEnRango(int inicio, int fin)
    {
        int contador = 0;

        for (int i = inicio; i <= fin; i++)
        {
            if (EsPrimo(i))
            {
                contador++;
            }
        }

        return contador;
    }

    static void Main()
    {
        Console.Write("Introduce el inicio del rango: ");
        int inicio = int.Parse(Console.ReadLine());

        Console.Write("Introduce el fin del rango: ");
        int fin = int.Parse(Console.ReadLine());

        int cantidad = ContarPrimosEnRango(inicio, fin);

        Console.WriteLine("Cantidad de números primos: " + cantidad);
    }
}

