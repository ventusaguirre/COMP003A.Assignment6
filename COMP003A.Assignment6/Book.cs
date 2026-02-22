using System;
using System.Collections.Generic;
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
    }
}
