using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik13_4
{
    abstract class Course
    {
        public string Title;
        public string Author;
        public decimal Price;

        public Course(string title, string author, decimal price)
        {
            Title = title;
            Author = author;
            Price = price;
        }

        public abstract void Study();
    }
}

