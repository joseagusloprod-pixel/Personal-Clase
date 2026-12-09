
using System;

class Program
{
    public static int Main(string[] args)
    {
        double numero1;
        double numero2;
        string operador;

        // Si no recibimos los 3 argumentos, los pedimos por teclado.
        if (args.Length != 3)
        {
            Console.Write("Introduce el primer número: ");
            numero1 = double.Parse(Console.ReadLine());

            Console.Write("Introduce el operador (+, -, *, /): ");
            operador = Console.ReadLine();

            Console.Write("Introduce el segundo número: ");
            numero2 = double.Parse(Console.ReadLine());
        }
        else
        {
            // Si recibimos los argumentos, los utilizamos.
            numero1 = double.Parse(args[0]);
            operador = args[1];
            numero2 = double.Parse(args[2]);
        }

        double resultado = 0;

        switch (operador)
        {
            case "+":
                resultado = numero1 + numero2;
                break;

            case "-":
                resultado = numero1 - numero2;
                break;

            case "*":
                resultado = numero1 * numero2;
                break;

            case "/":
                if (numero2 == 0)
                {
                    Console.WriteLine("Error: división por cero.");
                    return 2;
                }

                resultado = numero1 / numero2;
                break;

            default:
                Console.WriteLine("Error: operador no válido.");
                return 2;
        }

        Console.WriteLine("Resultado: " + resultado);

        return 0;
    }
}
