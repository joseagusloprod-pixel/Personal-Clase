using System;

struct Song
{
    public string artist;
    public string title;
    public int durationsec;
}


class Program
{
    static void Main()
    {
        Song[] songs = new Song[50];
        int total = 0;
        int option;

        //Esto es para que el bucle continue hasta que el usuario decida terminar
        do
        {
            Console.WriteLine();
            Console.WriteLine("1. Añadir canción ");
            Console.WriteLine("2. Mostrar listado ");
            Console.WriteLine("3. Buscar ");
            Console.WriteLine("4. Canción más larga ");
            Console.WriteLine("0. Salir ");
            Console.Write("Selecionne una opción: ");
            option = int.Parse(Console.ReadLine());

            //Esto es para realizar una opción u otra 
            switch (option)
            {
                case 1:
                    if (total == 50)
                    {
                        Console.WriteLine("---------------------");
                        Console.WriteLine("Lleno");
                        break;
                    }
                    Console.WriteLine();
                    Console.WriteLine("---------------------");
                    Console.Write("Artista: ");
                    songs[total].artist = Console.ReadLine();
                    Console.Write("Título: ");
                    songs[total].title = Console.ReadLine();
                    Console.Write("Duración (minutos): ");
                    int inMin = int.Parse(Console.ReadLine());
                    Console.Write("Duración (segundos): ");
                    int inSec = int.Parse(Console.ReadLine());
                    songs[total].durationsec = inMin * 60 + inSec;
                    total++;
                    Console.WriteLine("---------------------");
                    Console.WriteLine("Canción añadida.");
                    break;

                case 2:
                    Console.WriteLine();
                    Console.WriteLine("---------------------");
                    if (total == 0)
                    {
                        Console.WriteLine("No hay canciones.");
                    }
                    for (int i = 0; i < total; i++)
                    {
                        //En cuyo caso pongamos un solo número, esto lo divide y lo convierte a minutos
                        int min = songs[i].durationsec / 60;
                        //Y este coge el resto de la división y lo convierte a segundos
                        int sec = songs[i].durationsec % 60;
                        Console.WriteLine(songs[i].artist + " - " + songs[i].title + " (" + min + "m " + sec + "s)");
                    }
                    Console.WriteLine("---------------------");
                    break;

                case 3:
                    Console.WriteLine();
                    Console.WriteLine("---------------------");
                    Console.Write("Buscar: ");
                    string text = Console.ReadLine().ToLower();
                    Console.WriteLine("---------------------");
                    for (int i = 0; i < total; i++)
                    {
                        
                        if (songs[i].title.ToLower().Contains(text) || songs[i].artist.ToLower().Contains(text))
                        {
                            Console.WriteLine(songs[i].artist + " - " + songs[i].title);
                        }
                    }
                    Console.WriteLine("---------------------");
                    break;

                case 4:
                    Console.WriteLine();
                    Console.WriteLine("---------------------");
                    if (total == 0)
                    {
                        Console.WriteLine("No hay canciones.");
                        break;
                    }

                    //Se crea una variable par ala duración de cada canción
                    int longest = 0;
                    for (int i = 1; i < total; i++)
                    {
                        if (songs[i].durationsec > songs[longest].durationsec)
                            longest = i;
                    }

                    //Calcula cual es la cancion más larga y la muestra en pantalla
                    int minLongest = songs[longest].durationsec / 60;
                    int secLongest = songs[longest].durationsec % 60;
                    Console.WriteLine("Más larga: " + songs[longest].artist + " - " + songs[longest].title + " (" + minLongest + "m " + secLongest + "s)");
                    Console.WriteLine("---------------------");
                    break;

            }

        } while (option != 0);

    }
}

