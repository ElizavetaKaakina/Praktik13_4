using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_4
{
    internal class VideoCourse : Course
    {
        public int VideoCount;
        public int Duration;

        public VideoCourse(string title, string author, decimal price, int videoCount, int duration)
            : base(title, author, price)
        {
            VideoCount = videoCount;
            Duration = duration;
        }

        public override void Study()
        {
            Console.WriteLine("Смотрим " + VideoCount + " видео. Общая длительность: " + Duration + " минут.");
        }
    }
}
