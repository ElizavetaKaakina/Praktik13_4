using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            VideoCourse v = new VideoCourse("C# для новичков", "Иванов", 1999, 25, 300);
            v.Study();

            TextCourse t = new TextCourse("История вычислительной техники", "Петров", 999, 10);
            t.Study();

            InteractiveCourse i = new InteractiveCourse("Алгоритмы на практике", "Сидоров", 1499, 50);
            i.Study();
        }
    }
}
