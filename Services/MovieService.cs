using System.Text.Json;
using APIhl.Models;

namespace APIhl.Services
{
    public class MovieService
    {
        private List<Movie> movies;
        private Random rnd = new Random();
        private string dataPath = "Data/movies.json";

        public MovieService()
        {
            movies = LoadMovies();
        }

        private List<Movie> LoadMovies()
        {
            if (!File.Exists(dataPath)) return new List<Movie>();
            string json = File.ReadAllText(dataPath);
            return JsonSerializer.Deserialize<List<Movie>>(json)!;
        }

        private void SaveMovies()
        {
            Directory.CreateDirectory("Data");
            string json = JsonSerializer.Serialize(movies, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(dataPath, json);
        }

        // GET
        public void GetMovies()
        {
            Console.WriteLine("\n--- LISTA DE PELÍCULAS ---");
            foreach (var m in movies)
                Console.WriteLine($"{m.Id} - {m.Title} ({m.Year}) - IMDb: {m.ImdbRating}");
        }

        // POST
        public void AddMovie()
        {
            Console.Write("Título: ");
            string title = Console.ReadLine()!;
            Console.Write("Rating IMDb: ");
            double rating = double.Parse(Console.ReadLine()!);
            Console.Write("Año: ");
            int year = int.Parse(Console.ReadLine()!);

            int newId = movies.Count > 0 ? movies.Max(m => m.Id) + 1 : 1;
            movies.Add(new Movie { Id = newId, Title = title, ImdbRating = rating, Year = year });
            SaveMovies();
            Console.WriteLine("Película añadida ✅");
        }

        // PUT
        public void UpdateMovie()
        {
            Console.Write("ID de la película a modificar: ");
            int id = int.Parse(Console.ReadLine()!);

            var movie = movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) { Console.WriteLine("No se encontró la película ❌"); return; }

            Console.Write("Nuevo título: ");
            movie.Title = Console.ReadLine()!;
            Console.Write("Nuevo rating IMDb: ");
            movie.ImdbRating = double.Parse(Console.ReadLine()!);
            Console.Write("Nuevo año: ");
            movie.Year = int.Parse(Console.ReadLine()!);

            SaveMovies();
            Console.WriteLine("Película modificada ✅");
        }

        // DELETE
        public void DeleteMovie()
        {
            Console.Write("ID de la película a borrar: ");
            int id = int.Parse(Console.ReadLine()!);

            var movie = movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) { Console.WriteLine("No se encontró la película ❌"); return; }

            movies.Remove(movie);
            SaveMovies();
            Console.WriteLine("Película eliminada ✅");
        }

        // Game
        public void PlayGame()
        {


            int score = 0;
            Movie movie1 = movies[rnd.Next(movies.Count)];

            while (true)
            {
                Movie movie2 = movies[rnd.Next(movies.Count)];
                while (movie2.Id == movie1.Id) movie2 = movies[rnd.Next(movies.Count)];

                Console.WriteLine($"\nA: {movie1.Title} ({movie1.Year})");
                Console.WriteLine($"B: {movie2.Title} ({movie2.Year})");
                Console.Write("¿Cuál tiene mayor rating IMDb? (A/B): ");
                string guess = Console.ReadLine()!.ToUpper();

                bool correct = false;

                if (guess == "A")
                    correct = movie1.ImdbRating >= movie2.ImdbRating;
                else if (guess == "B")
                    correct = movie2.ImdbRating >= movie1.ImdbRating;

                Console.WriteLine($"Valoraciones: A: {movie1.ImdbRating}, B: {movie2.ImdbRating}");

                if (correct)
                {
                    score++;
                    Console.WriteLine("¡Correcto! Sigamos →");
                    movie1 = movie2;
                }
                else
                {
                    Console.WriteLine("¡Incorrecto! ❌");
                    Console.WriteLine($"Puntuación final: {score}");
                    break;
                }
            }
        }

    }
}
