using System;
using System.Collections.Generic;
using System.Text;

namespace Targil5_GayaAndElla_
{
    class Song : MediaItem, IDownloadable
    {
        public Song(string title, int duration) : base(title, duration) { }

        public override void Play()
        {
            Console.WriteLine($"Playing song: {Title}");
        }

        public void Download()
        {
            Console.WriteLine($"Downloading song: {Title}");
        }
    }
}
