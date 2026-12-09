static void Main()
{
    Console.WriteLine("Precio?");
    string precio = int.Parse(Console.ReadLine());

    Console.WriteLine("Pagado?");
    string pagado = int.Parse(Console.ReadLine());

    int cambio= pagado - precio;
    Console.WriteLine("su cambio es: " + cambio);
}


