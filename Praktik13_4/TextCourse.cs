using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_4
{
    internal class TextCourse : Course
    {
        public int ChapterCount;

        public TextCourse(string title, string author, decimal price, int chapters)
            : base(title, author, price)
        {
            ChapterCount = chapters;
        }

        public override void Study()
        {
            Console.WriteLine("Читаем " + ChapterCount + " текстовых глав.");
        }
    }
}
