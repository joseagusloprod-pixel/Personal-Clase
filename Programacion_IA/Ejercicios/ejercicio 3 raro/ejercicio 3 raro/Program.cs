using System;

public class PotenciaRecursiva
{
    public static long Potencia(int baseNum, int exponente)
    {
        // Si el exponente es 0, se devuelve 1
        if (exponente == 0)
        {
            return 1;
        }

        // si el exponente es 1, se devuelve la base
        long resultadoParcial = baseNum * Potencia(baseNum, exponente - 1);

        Console.WriteLine($"{baseNum}^{exponente} -> Resultado: {resultadoParcial}");
        return resultadoParcial;
    }

    public static void Main()
    {

        Console.WriteLine("Introduce la base:");
        int baseNum = Convert.ToInt32(Console.ReadLine());

        int exponente;

        // Esto asegura que el usuario ingrese un exponente válido (mayor o igual a 0)
        do
        {
            Console.WriteLine("Introduce el exponente, debe ser mayor o igual a 0:");
            exponente = Convert.ToInt32(Console.ReadLine());

            if (exponente < 0)
            {
                Console.WriteLine("El exponente no puede ser negativo.");
            }

        } while (exponente < 0);


        // Esto calcula la potencia utilizando la función recursiva y almacena el resultado
        long resultado = Potencia(baseNum, exponente);

        Console.WriteLine($"¡Resultado final! {baseNum} elevado a {exponente} es: {resultado}");
    }
}