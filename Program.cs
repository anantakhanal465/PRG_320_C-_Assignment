using System;
using Week3AppLibrary.Model;
using Week3AppLibrary.Service;
using Week3AppLibrary.CustomException;

namespace Week3AppLibrary
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create service layer
            LibraryService libraryService = new LibraryService();

            bool exit = false;

            while (!exit)
            {
                Console.ResetColor();
                Console.WriteLine("\n===== Library Management System =====");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. Add Magazine");
                Console.WriteLine("3. Display All Items");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddBook(libraryService);
                            break;

                        case "2":
                            AddMagazine(libraryService);
                            break;

                        case "3":
                            DisplayItems(libraryService);
                            break;

                        case "4":
                            exit = true;
                            Console.WriteLine("Exiting application...");
                            break;

                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid choice. Please select 1–4.");
                            break;
                    }
                }
                catch (InvalidItemDataException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid Data: " + ex.Message);
                }
                catch (DuplicateEntryException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Duplicate Entry: " + ex.Message);
                }
            }
        }
        
        // ---------- ADD BOOK ----------
        static void AddBook(LibraryService service)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n--- Add New Book ---");

            Console.Write("Enter Title: ");
            string title = Console.ReadLine();

            Console.Write("Enter Publisher: ");
            string publisher = Console.ReadLine();

            Console.Write("Enter Publication Year: ");
            int year = int.Parse(Console.ReadLine());


            Book book = new Book(title, publisher, year);
            service.AddItem(book);

            Console.WriteLine("Book added successfully!");
        }

        // ---------- ADD MAGAZINE ----------
        static void AddMagazine(LibraryService service)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n--- Add New Magazine ---");

            Console.Write("Enter Title: ");
            string title = Console.ReadLine();

            Console.Write("Enter Publisher: ");
            string publisher = Console.ReadLine();

            Console.Write("Enter Publication Year: ");
            int year = int.Parse(Console.ReadLine());

            Console.Write("Enter Issue Number: ");
            int issueNumber = int.Parse(Console.ReadLine());

            Magazine magazine = new Magazine(title, publisher, year, issueNumber);
            service.AddItem(magazine);

            Console.WriteLine("Magazine added successfully!");
        }

        // ---------- DISPLAY ITEMS ----------
        static void DisplayItems(LibraryService service)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n===== Library Items =====");

            foreach (var item in service.GetAllItems())
            {
                Console.ForegroundColor = ConsoleColor.Green;
                item.DisplayInfo();
            }

            Console.ResetColor();
            Console.WriteLine("=========================");
        }
    }
}
