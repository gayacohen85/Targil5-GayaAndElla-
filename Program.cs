using System;
using System.Collections.Generic;
using System.Text;

namespace Targil5_GayaAndElla_
{
    class Program
    {
        static void Main(string[] args)
        {
            // מערך של כל סוגי המדיה
            MediaItem[] mediaLibrary =
            {
                new Movie("Inception", 148),
                new Song("Bohemian Rhapsody", 6),
                new LiveStream("News Live", 60)
            };

            Console.WriteLine("=== Playing all media ===");
            foreach (MediaItem item in mediaLibrary)
            {
                item.Play();
            }

            // מערך של סרטים בלבד
            Movie[] movies =
            {
                new Movie("Interstellar", 169),
                new Movie("Parasite", 132),
                new Movie("Inception", 148)
            };

            Array.Sort(movies);

            Console.WriteLine("\n=== Movies sorted by duration ===");
            foreach (Movie m in movies)
            {
                Console.WriteLine(m.Title);
            }
        }
    }
}