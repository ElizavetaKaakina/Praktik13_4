using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_4
{
    internal class InteractiveCourse : Course
    {
        public int ExerciseCount;

        public InteractiveCourse(string title, string author, decimal price, int exercises)
            : base(title, author, price)
        {
            ExerciseCount = exercises;
        }

        public override void Study()
        {
            Console.WriteLine("Проходим " + ExerciseCount + " интерактивных упражнений.");
        }
    }
}
