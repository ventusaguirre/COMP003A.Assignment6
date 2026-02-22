using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace COMP003A.Assignment6
{
    public class Book
    {
        public string Title;
        public int Quantity;
        public bool Availability;

        public Book(string title, int quantity, bool availability)
        {
            Title = title;
            Quantity = quantity;
            Availability = availability;
        }

        public void DisplayTitle()
        {
            Console.WriteLine($"{Title}");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Book title: {Title}\n Quantity: {Quantity}\nAvailable to check out: {Availability}\n");
        }

        public void DisplayMenu1() 
        {

        }
    }
}
