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

            Console.WriteLine("***Hello, Welcome to the Library!***\n\nHow can I help you?\n1. View library\n2. Exit program");

            bool menu1 = true;

            while (menu1 != false)
            {
                Console.Write("\nEnter choice: ");
                string userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1":
                        Console.WriteLine("");
                        book1.DisplayTitle(); book2.DisplayTitle(); book3.DisplayTitle(); book4.DisplayTitle(); book5.DisplayTitle();
                        menu1 = false;
                        break;

                    case "2":
                        Console.WriteLine("\nGoodbye!");
                        Environment.Exit(0);
                        break;

                    default:
                        Console.Write("\nInvalid input.\n");
                        continue;
                }
            }

            Console.WriteLine("\nWhat would you like to do?\n1. View book information\n2. Exit");

            bool menu2 = true;

            while (menu2 != false)
            {
                Console.Write("\nEnter choice: ");
                string userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1":
                        Console.WriteLine("\nWhich one? ");
                        menu2 = false;
                        break;

                    case "2": Console.WriteLine("Goodbye!");
                        Environment.Exit (0); 
                        break;
                    
                    default:
                        Console.Write("Invalid input.");
                        continue;

                }

                string bookChoice = Console.ReadLine();
            }
        }   
    }
}
