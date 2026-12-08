
using System;

// Cada canción tiene dos cadenas de texto y un número entero.
public struct Cancion
{
    public string Artista;
    public string Titulo;
    public int DuracionSeg;
}

public class Program
{
   
    // El array puede almacenar un máximo de 50 canciones.
    const int CAPACIDAD = 50;

    // Array que almacena las canciones introducidas por el usuario.
    static Cancion[] canciones = new Cancion[CAPACIDAD];

    // Indica cuántas canciones hay guardadas realmente.
    static int cantidad = 0;

    public static void Main()
    {
        int opcion;

        // 3. MENÚ INTERACTIVO
        // El menú se repite hasta que el usuario elige salir.
        do
        {
            Console.WriteLine("\n===== GESTOR DE CANCIONES =====");
            Console.WriteLine("1. Añadir canción");
            Console.WriteLine("2. Mostrar listado");
            Console.WriteLine("3. Buscar por título o artista");
            Console.WriteLine("4. Mostrar canción de mayor duración");
            Console.WriteLine("5. Mostrar canciones que superen una duración");
            Console.WriteLine("0. Salir");
            Console.Write("Elige una opción: ");

            // TryParse comprueba que la opción sea un número entero.
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Debes introducir un número válido.");
                opcion = -1;
                continue;
            }

            // Según la opción, se llama a una función diferente.
            switch (opcion)
            {
                case 1:
                    AnadirCancion();
                    break;

                case 2:
                    MostrarListado();
                    break;

                case 3:
                    BuscarCancion();
                    break;

                case 4:
                    MostrarMayorDuracion();
                    break;

                case 5:
                    MostrarCancionesLargas();
                    break;

                case 0:
                    Console.WriteLine("Saliendo del gestor...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

        } while (opcion != 0);
    }

    // 4. FUNCIÓN PARA AÑADIR UNA CANCIÓN
    static void AnadirCancion()
    {
        // Evita superar la capacidad máxima del array.
        if (cantidad >= CAPACIDAD)
        {
            Console.WriteLine("El catálogo está lleno.");
            return;
        }

        Cancion nueva = new Cancion();

        // Se solicitan los datos de la nueva canción.
        Console.Write("Introduce el título: ");
        nueva.Titulo = Console.ReadLine() ?? "";

        Console.Write("Introduce el artista: ");
        nueva.Artista = Console.ReadLine() ?? "";

        // La duración se guarda en segundos.
        Console.Write("Introduce la duración en segundos: ");

        if (!int.TryParse(Console.ReadLine(), out nueva.DuracionSeg)
            || nueva.DuracionSeg <= 0)
        {
            Console.WriteLine("La duración debe ser un entero positivo.");
            return;
        }

        // Se guarda la canción en la siguiente posición libre.
        canciones[cantidad] = nueva;

        // Aumenta el número de canciones almacenadas.
        cantidad++;

        Console.WriteLine("Canción añadida correctamente.");
    }

    // 5. FUNCIÓN PARA MOSTRAR EL LISTADO COMPLETO
    static void MostrarListado()
    {
        // Si no hay canciones, no se realiza el recorrido.
        if (cantidad == 0)
        {
            Console.WriteLine("No hay canciones guardadas.");
            return;
        }

        Console.WriteLine("\n===== LISTADO DE CANCIONES =====");

        // Se recorren únicamente las posiciones ocupadas del array.
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {canciones[i].Titulo} - " +
                $"{canciones[i].Artista} - " +
                $"{canciones[i].DuracionSeg / 60}m " +
                $"{canciones[i].DuracionSeg % 60}s");
        }
    }

    // 6. FUNCIÓN PARA BUSCAR POR TÍTULO O ARTISTA
    static void BuscarCancion()
    {
        if (cantidad == 0)
        {
            Console.WriteLine("No hay canciones para buscar.");
            return;
        }

        Console.Write("Introduce un título o artista: ");

        // ToLower convierte el texto a minúsculas para comparar.
        string busqueda = (Console.ReadLine() ?? "").ToLower();

        bool encontrada = false;

        // Se comprueba cada canción del catálogo.
        for (int i = 0; i < cantidad; i++)
        {
            // También se convierten a minúsculas los datos guardados.
            string titulo = canciones[i].Titulo.ToLower();
            string artista = canciones[i].Artista.ToLower();

            // Contains permite encontrar coincidencias parciales.
            if (titulo.Contains(busqueda) ||
                artista.Contains(busqueda))
            {
                Console.WriteLine(
                    $"{canciones[i].Titulo} - {canciones[i].Artista} - " +
                    $"{canciones[i].DuracionSeg / 60}m " +
                    $"{canciones[i].DuracionSeg % 60}s");

                encontrada = true;
            }
        }

        // Solo se muestra este mensaje si no hubo coincidencias.
        if (!encontrada)
        {
            Console.WriteLine("No se encontraron canciones.");
        }
    }

    // 7. FUNCIÓN PARA ENCONTRAR LA CANCIÓN MÁS LARGA
    static void MostrarMayorDuracion()
    {
        if (cantidad == 0)
        {
            Console.WriteLine("No hay canciones guardadas.");
            return;
        }

        // Inicialmente suponemos que la primera es la más larga.
        int posicionMayor = 0;

        // Se compara la duración de cada canción.
        for (int i = 1; i < cantidad; i++)
        {
            if (canciones[i].DuracionSeg >
                canciones[posicionMayor].DuracionSeg)
            {
                posicionMayor = i;
            }
        }

        // Se muestran los datos de la canción más larga.
        Cancion mayor = canciones[posicionMayor];

        Console.WriteLine("\n===== CANCIÓN MÁS LARGA =====");
        Console.WriteLine($"Título: {mayor.Titulo}");
        Console.WriteLine($"Artista: {mayor.Artista}");
        Console.WriteLine(
            $"Duración: {mayor.DuracionSeg / 60}m " +
            $"{mayor.DuracionSeg % 60}s");
    }

    // 8. FUNCIÓN PARA MOSTRAR CANCIONES MÁS LARGAS QUE UN LÍMITE
    static void MostrarCancionesLargas()
    {
        if (cantidad == 0)
        {
            Console.WriteLine("No hay canciones guardadas.");
            return;
        }

        // Se pide al usuario una duración límite en segundos.
        Console.Write("Introduce la duración mínima en segundos: ");

        if (!int.TryParse(Console.ReadLine(), out int limite)
            || limite < 0)
        {
            Console.WriteLine("Introduce una duración válida.");
            return;
        }

        bool encontrada = false;

        // Se recorren todas las canciones guardadas.
        for (int i = 0; i < cantidad; i++)
        {
            // Solo se muestran las que SUPERAN el límite.
            if (canciones[i].DuracionSeg > limite)
            {
                Console.WriteLine(
                    $"{canciones[i].Titulo} - {canciones[i].Artista} - " +
                    $"{canciones[i].DuracionSeg / 60}m " +
                    $"{canciones[i].DuracionSeg % 60}s");

                encontrada = true;
            }
        }

        // Informa si ninguna canción supera la duración indicada.
        if (!encontrada)
        {
            Console.WriteLine(
                "No hay canciones que superen esa duración.");
        }
    }
}
