using System;
using System.Collections.Generic;
using System.Linq;
using BookStoreConsole.Entities;
using BookStoreConsole.Extensions;
using BookStoreConsole.Services;

namespace BookStoreConsole.UI
{
    public class ConsoleMenu
    {
        private readonly BookStoreService _service;

        public ConsoleMenu(BookStoreService service)
        {
            _service = service;
        }

        public void Run()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("    BOOKSTORE MANAGEMENT SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add a Book");
                Console.WriteLine("2. Remove a Book");
                Console.WriteLine("3. Search for a Book");
                Console.WriteLine("4. List All Books");
                Console.WriteLine("5. Register a Customer");
                Console.WriteLine("6. Record a Purchase (Multiple Books)");
                Console.WriteLine("7. Filter Books by Category");
                Console.WriteLine("8. Filter Books by Author");
                Console.WriteLine("9. Filter Books by Price Range");
                Console.WriteLine("10. Show Total Revenue");
                Console.WriteLine("11. Show Best-Selling Book");
                Console.WriteLine("12. Show Top Customer");
                Console.WriteLine("13. Exit");
                Console.WriteLine("========================================");

                int choice = InputValidator.ReadInt("Enter your choice (1-13): ", 1, 13);
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AddBookMenu();
                        break;
                    case 2:
                        RemoveBookMenu();
                        break;
                    case 3:
                        SearchBookMenu();
                        break;
                    case 4:
                        ListAllBooksMenu();
                        break;
                    case 5:
                        RegisterCustomerMenu();
                        break;
                    case 6:
                        RecordPurchaseMenu();
                        break;
                    case 7:
                        FilterBooksByCategoryMenu();
                        break;
                    case 8:
                        FilterBooksByAuthorMenu();
                        break;
                    case 9:
                        FilterBooksByPriceRangeMenu();
                        break;
                    case 10:
                        ShowTotalRevenueMenu();
                        break;
                    case 11:
                        ShowBestSellingBookMenu();
                        break;
                    case 12:
                        ShowTopCustomerMenu();
                        break;
                    case 13:
                        running = false;
                        Console.WriteLine("Exiting the application. Goodbye!");
                        break;
                }
            }
        }

        private void AddBookMenu()
        {
            Console.WriteLine("--- Add a Book ---");
            string title = InputValidator.ReadNonEmptyString("Enter Title: ");
            string author = InputValidator.ReadNonEmptyString("Enter Author: ");
            string category = InputValidator.ReadNonEmptyString("Enter Category: ");
            decimal price = InputValidator.ReadDecimal("Enter Price: ", 0.01m, decimal.MaxValue);
            int stock = InputValidator.ReadInt("Enter Stock Quantity: ", 0, int.MaxValue);

            Console.WriteLine("Choose Book Format:");
            Console.WriteLine("1. Paperback");
            Console.WriteLine("2. EBook");
            Console.WriteLine("3. AudioBook");
            int formatChoice = InputValidator.ReadInt("Select Format (1-3): ", 1, 3);

            Book book = formatChoice switch
            {
                1 => new PaperbackBook(),
                2 => new EBook(),
                3 => new AudioBook(),
                _ => throw new InvalidOperationException()
            };

            book.Title = title;
            book.Author = author;
            book.Category = category;
            book.Price = price;
            book.Stock = stock;

            _service.AddBook(book);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Success: Book '{book.Title}' added successfully with ID {book.Id}.");
            Console.ResetColor();
        }

        private void RemoveBookMenu()
        {
            Console.WriteLine("--- Remove a Book ---");
            int id = InputValidator.ReadInt("Enter Book ID to remove: ", 1, int.MaxValue);

            bool removed = _service.RemoveBook(id);
            if (removed)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Success: Book removed successfully.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Book ID not found.");
            }
            Console.ResetColor();
        }

        private void SearchBookMenu()
        {
            Console.WriteLine("--- Search for a Book ---");
            Console.Write("Enter search term (Title/Author, or press Enter to list all): ");
            string? term = Console.ReadLine() ?? string.Empty;

            var results = _service.SearchBooks(term);
            DisplayBooks(results);
        }

        private void ListAllBooksMenu()
        {
            Console.WriteLine("--- List All Books ---");
            var books = _service.GetAllBooks();
            DisplayBooks(books);
        }

        private void RegisterCustomerMenu()
        {
            Console.WriteLine("--- Register a Customer ---");
            string name = InputValidator.ReadNonEmptyString("Enter Name: ");
            string email = InputValidator.ReadNonEmptyString("Enter Email: ");

            var customer = new Customer { Name = name, Email = email };
            _service.RegisterCustomer(customer);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Success: Customer '{customer.Name}' registered successfully with ID {customer.Id}.");
            Console.ResetColor();
        }

        private void RecordPurchaseMenu()
        {
            Console.WriteLine("--- Record a Purchase (Multiple Books) ---");
            int customerId = InputValidator.ReadInt("Enter Customer ID: ", 1, int.MaxValue);

            var customer = _service.GetCustomerById(customerId);
            if (customer == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Customer not found.");
                Console.ResetColor();
                return;
            }

            int bookCount = InputValidator.ReadInt("How many different books do they want to purchase? ", 1, 100);
            var items = new List<(int bookId, int quantity)>();

            for (int i = 0; i < bookCount; i++)
            {
                Console.WriteLine($"\nBook Item #{i + 1}:");
                int bookId = InputValidator.ReadInt("  Enter Book ID: ", 1, int.MaxValue);

                var book = _service.GetBookById(bookId);
                if (book == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  Error: Book not found. Please try again.");
                    Console.ResetColor();
                    i--;
                    continue;
                }

                int quantity = InputValidator.ReadInt($"  Enter Quantity (Available: {book.Stock}): ", 1, int.MaxValue);
                items.Add((bookId, quantity));
            }

            try
            {
                _service.RecordPurchase(customerId, items);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nSuccess: Purchase recorded successfully.");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nError: Purchase failed - {ex.Message}");
            }
            Console.ResetColor();
        }

        private void FilterBooksByCategoryMenu()
        {
            Console.WriteLine("--- Filter Books by Category ---");
            string category = InputValidator.ReadNonEmptyString("Enter Category: ");

            var results = _service.FilterBooksByCategory(category);
            DisplayBooks(results);
        }

        private void FilterBooksByAuthorMenu()
        {
            Console.WriteLine("--- Filter Books by Author ---");
            string author = InputValidator.ReadNonEmptyString("Enter Author: ");

            var results = _service.FilterBooksByAuthor(author);
            DisplayBooks(results);
        }

        private void FilterBooksByPriceRangeMenu()
        {
            Console.WriteLine("--- Filter Books by Price Range ---");
            decimal min = InputValidator.ReadDecimal("Enter Minimum Price: ", 0, decimal.MaxValue);
            decimal max = InputValidator.ReadDecimal("Enter Maximum Price: ", min, decimal.MaxValue);

            var results = _service.FilterBooksByPriceRange(min, max);
            DisplayBooks(results);
        }

        private void ShowTotalRevenueMenu()
        {
            Console.WriteLine("--- Total Revenue ---");
            decimal totalRevenue = _service.GetTotalRevenue();
            Console.WriteLine($"Total Revenue: {totalRevenue:C}");
        }

        private void ShowBestSellingBookMenu()
        {
            Console.WriteLine("--- Best-Selling Book ---");
            var book = _service.GetBestSellingBook();
            if (book != null)
            {
                Console.WriteLine($"ID: {book.Id}");
                Console.WriteLine($"Title: {book.Title}");
                Console.WriteLine($"Author: {book.Author}");
                Console.WriteLine($"Format: {book.Format}");
                Console.WriteLine($"Price: {book.Price:C}");
            }
            else
            {
                Console.WriteLine("No purchases have been made yet.");
            }
        }

        private void ShowTopCustomerMenu()
        {
            Console.WriteLine("--- Top Customer ---");
            var customer = _service.GetTopCustomer();
            if (customer != null)
            {
                Console.WriteLine($"ID: {customer.Id}");
                Console.WriteLine($"Name: {customer.Name}");
                Console.WriteLine($"Email: {customer.Email}");
            }
            else
            {
                Console.WriteLine("No purchases have been made yet.");
            }
        }

        private void DisplayBooks(IEnumerable<Book> books)
        {
            var bookList = books.ToList();
            if (!bookList.Any())
            {
                Console.WriteLine("No books found matching the criteria.");
                return;
            }

            Console.WriteLine(string.Format("{0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-10} | {5,-8} | {6,-6}",
                "ID", "Title", "Author", "Category", "Format", "Price", "Stock"));
            Console.WriteLine(new string('-', 106));

            foreach (var book in bookList)
            {
                Console.WriteLine(string.Format("{0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-10} | {5,-8:C} | {6,-6}",
                    book.Id,
                    book.Title.Truncate(27),
                    book.Author.Truncate(17),
                    book.Category.Truncate(12),
                    book.Format,
                    book.Price,
                    book.Stock));
            }
        }
    }
}
