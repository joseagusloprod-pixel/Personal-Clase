
using System;

class Program
{
    static void Main()
    {
        int[,] matriz = new int[3, 3];

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.WriteLine("Introduce un numero:");
                matriz[i, j] = int.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("La matriz es:");

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write(matriz[i, j] + " ");
            }

            Console.WriteLine();
        }

        int sumaDiagonal = 0;

        for (int i = 0; i < 3; i++)
        {
            sumaDiagonal = sumaDiagonal + matriz[i, i];
        }

        Console.WriteLine("Suma de la diagonal: " + sumaDiagonal);

        for (int j = 0; j < 3; j++)
        {
            int sumaColumna = 0;

            for (int i = 0; i < 3; i++)
            {
                sumaColumna = sumaColumna + matriz[i, j];
            }

            Console.WriteLine("Suma de la columna " + (j + 1) + ": " + sumaColumna);
        }
    }
}

