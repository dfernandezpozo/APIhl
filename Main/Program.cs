using APIhl.Services;

namespace APIhl.Main
{
    class Program
    {
        static void Main(string[] args)
        {
            MovieService service = new MovieService();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n--- MOVIE HIGHER OR LOWER ---");
                Console.WriteLine("1. Ver películas (GET)");
                Console.WriteLine("2. Añadir película (POST)");
                Console.WriteLine("3. Modificar película (PUT)");
                Console.WriteLine("4. Borrar película (DELETE)");
                Console.WriteLine("5. Jugar Higher or Lower");
                Console.WriteLine("0. Salir");
                Console.Write("Elige una opción: ");

                string option = Console.ReadLine()!;

                switch (option)
                {
                    case "1": service.GetMovies(); break;
                    case "2": service.AddMovie(); break;
                    case "3": service.UpdateMovie(); break;
                    case "4": service.DeleteMovie(); break;
                    case "5": service.PlayGame(); break;
                    case "0": exit = true; break;
                    default: Console.WriteLine("Opción no válida"); break;
                }
            }
        }
    }
}
