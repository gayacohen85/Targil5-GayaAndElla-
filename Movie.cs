using System;
using System.Collections.Generic;
using System.Text;

namespace Targil5_GayaAndElla_
{
    class Movie : MediaItem, IDownloadable, IComparable<Movie>
    {
        public Movie(string title, int duration)
            : base(title, duration)
        {
        }

        public override void Play()
        {
            Console.WriteLine("Playing movie");
        }

        public void Download()
        {
            Console.WriteLine("Downloading movie file");
        }

        public int CompareTo(Movie other)
        {
            return this.Duration.CompareTo(other.Duration);
        }
    }
}