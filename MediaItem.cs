using System;
using System.Collections.Generic;
using System.Text;

namespace Targil5_GayaAndElla_
{
    abstract class MediaItem
    {
        public string Title { get; set; }
        public int Duration { get; set; }

        public MediaItem(string title, int duration)
        {
            Title = title;
            Duration = duration;
        }

        public abstract void Play();
    }
}
