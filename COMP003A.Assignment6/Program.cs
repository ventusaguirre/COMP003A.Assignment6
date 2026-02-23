using System.Net.NetworkInformation;

namespace COMP003A.Assignment6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book1 = new Book("The Fellowship of the Ring", 423, true);
            Book book2 = new Book("The Two Towers", 352, false);
            Book book3 = new Book("The Return of the King", 416, false);

            Console.WriteLine("***Hello, Welcome to your Library!***\n\nHow can I help you?\n1. View all\n2. Update\n3. Exit program");

            bool menu1 = true;

            while (menu1 != false)
            {
                Console.Write("\nEnter choice: ");
                string userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1":
                        Console.Write("\nBook 1 ");
                        book1.DisplayInfo();
                        Console.Write("Book 2 "); 
                        book2.DisplayInfo(); 
                        Console.Write("Book 3 ");
                        book3.DisplayInfo();
                        break;

                    case "2":
                        Console.Write("Which book? (1-3): ");
                        string bookChoice = Console.ReadLine();
                        switch (bookChoice)
                        {
                            case "1":
                                book1.Completed = true;
                                book1.DisplayTitle();
                                Console.WriteLine(" has been updated.");
                                break;

                            case "2":
                                book2.Completed = true;
                                book2.DisplayTitle();
                                Console.WriteLine(" has been updated.");
                                break;

                            case "3":
                                book3.Completed = true;
                                book3.DisplayTitle();
                                Console.WriteLine(" has been updated");
                                break;

                            default: Console.WriteLine("Invalid input.\n");
                                continue;
                        }
                        break;

                    case "3":
                        Console.WriteLine("\nGoodbye!");
                        Environment.Exit(0);
                        break;

                    default:
                        Console.Write("\nInvalid input.\n");
                        continue;
                }


            }
            
        }   
    }
}
