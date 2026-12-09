
using System;

class Program
{
    static void Main()
    {
        int[] numeros = new int[6];

        // Esto pide los números
        for (int i = 0; i < 6; i++)
        {
            Console.WriteLine("Introduce un numero:");
            numeros[i] = int.Parse(Console.ReadLine());
        }

        // Esto muestra los numeros al reves
        Console.WriteLine("Numeros en orden inverso:");

        for (int i = 5; i >= 0; i--)
        {
            Console.WriteLine(numeros[i]);
        }

        // Esto calcula la suma
        int suma = 0;

        for (int i = 0; i < 6; i++)
        {
            suma = suma + numeros[i];
        }

        // Y esto calcula la media
        double media = suma / 6.0;

        // Con esto se busca el mayor y el menor numero
        int mayor = numeros[0];
        int menor = numeros[0];

        for (int i = 1; i < 6; i++)
        {
            if (numeros[i] > mayor)
            {
                mayor = numeros[i];
            }

            if (numeros[i] < menor)
            {
                menor = numeros[i];
            }
        }

        Console.WriteLine("La media es: " + media);
        Console.WriteLine("El numero mayor es: " + mayor);
        Console.WriteLine("El numero menor es: " + menor);

        // Cuenta cuantos numeros superan la media
        int cantidad = 0;

        for (int i = 0; i < 6; i++)
        {
            if (numeros[i] > media)
            {
                cantidad++;
            }
        }

        // Con esto se crea un segundo array con los numeros mayores que la media
        int[] mayores = new int[cantidad];
        int posicion = 0;

        for (int i = 0; i < 6; i++)
        {
            if (numeros[i] > media)
            {
                mayores[posicion] = numeros[i];
                posicion++;
            }
        }

        // Y esto muestra los numeros mayores que la media
        Console.WriteLine("Numeros mayores que la media:");

        for (int i = 0; i < mayores.Length; i++)
        {
            Console.WriteLine(mayores[i]);
        }
    }
}
