using System;
using System.Collections.Generic;
using System.Text;

namespace Targil5_GayaAndElla_
{
    class LiveStream : MediaItem
    {
        public LiveStream(string title, int duration) : base(title, duration) { }

        public override void Play()
        {
            Console.WriteLine($"Streaming live: {Title}");
        }
    }
}
