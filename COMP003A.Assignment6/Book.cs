using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace COMP003A.Assignment6
{
    public class Book
    {
        public string Title;
        public int Pages;
        public bool Completed;

        public Book(string title, int pages, bool completed)
        {
            Title = title;
            Pages = pages;
            Completed = completed;
        }

        public void DisplayTitle()
        {
            Console.Write($"{Title}");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"title: {Title}\nPages: {Pages}\nCompleted: {Completed}");
        }
    }
}
