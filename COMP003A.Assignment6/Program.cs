namespace COMP003A.Assignment6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book1 = new Book("The Hobbit", 3, true);
            Book book2 = new Book("The Fellowship of the Ring", 2, true);
            Book book3 = new Book("The Two Towers", 4, true);
            Book book4 = new Book("The Return of the King", 5, true);
            Book book5 = new Book("The Silmarillion", 1, true);

            Console.WriteLine("Hello, Welcome to the Library!\n");
            
        }
    }
}
