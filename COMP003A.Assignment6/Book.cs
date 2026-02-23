using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace COMP003A.Assignment6
{
    //defines data and behavior of object (book)
    public class Book
    {
        public string Title;
        public int Pages;
        public bool Completed;

        //constructor that initializes object (book) fields
        public Book(string title, int pages, bool completed)
        {
            Title = title;
            Pages = pages;
            Completed = completed;
        }

        //displays title of selected book(s)
        public void DisplayTitle()
        {
            Console.Write($"{Title}");
        }

        //displays relevant information of selected book(s)
        public void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Pages: {Pages}, Completed: {Completed}\n");
        }
    }
}
