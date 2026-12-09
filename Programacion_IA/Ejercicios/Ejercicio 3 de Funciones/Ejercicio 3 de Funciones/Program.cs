
using System;

class Program
{
    static long Potencia(int baseNum, int exponente)
    {
        if (exponente == 0)
        {
            return 1;
        }

        //  multiplicamos la base por la misma funcion con el exponente reducido en 1 
        return baseNum * Potencia(baseNum, exponente - 1);
    }

    static void Main()
    {
        // Pedimos la base al usuario
        Console.Write("Introduce la base: ");
        int baseNum = int.Parse(Console.ReadLine());

        // Pedimos el exponente
        Console.Write("Introduce el exponente (mayor o igual que 0): ");
        int exponente = int.Parse(Console.ReadLine());

        // Comprobamos que el exponente no sea negativo
        while (exponente < 0)
        {
            Console.Write("Error. Introduce un exponente >= 0: ");
            exponente = int.Parse(Console.ReadLine());
        }

        // Calculamos la potencia llamando a la funcion
        long resultado = Potencia(baseNum, exponente);

        // Mostramos el resultado
        Console.WriteLine($"{baseNum}^{exponente} = {resultado}");
    }
}
