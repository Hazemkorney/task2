using System;
using System.Collections.Generic;
using System.Linq;
using BookStoreConsole.Entities;
using BookStoreConsole.Extensions;
using BookStoreConsole.Repositories;
using BookStoreConsole.Services;
using BookStoreConsole.UI;

namespace BookStoreConsole
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            IRepository<Book> bookRepository = new Repository<Book>();
            IRepository<Customer> customerRepository = new Repository<Customer>();
            IRepository<Purchase> purchaseRepository = new Repository<Purchase>();

            BookStoreService service = new BookStoreService(bookRepository, customerRepository, purchaseRepository);

            SeedData(service);

            ConsoleMenu menu = new ConsoleMenu(service);
            menu.Run();
        }

        private static void SeedData(BookStoreService service)
        {
            service.RegisterCustomer(new Customer { Name = "Alice Johnson", Email = "alice@example.com" });
            service.RegisterCustomer(new Customer { Name = "Bob Smith", Email = "bob@example.com" });

            service.AddBook(new PaperbackBook
            {
                Title = "C# in Depth",
                Author = "Jon Skeet",
                Category = "Programming",
                Price = 50.00m,
                Stock = 5
            });

            service.AddBook(new PaperbackBook
            {
                Title = "Clean Code",
                Author = "Robert C. Martin",
                Category = "Programming",
                Price = 40.00m,
                Stock = 2
            });

            service.AddBook(new EBook
            {
                Title = "The Hobbit",
                Author = "J.R.R. Tolkien",
                Category = "Fantasy",
                Price = 9.99m,
                Stock = 10
            });

            service.AddBook(new AudioBook
            {
                Title = "Design Patterns",
                Author = "Gang of Four",
                Category = "Programming",
                Price = 60.00m,
                Stock = 1
            });

            var programmingBooks = service.GetAllBooks().Where(b => b.Category.Equals("Programming", StringComparison.OrdinalIgnoreCase));
            programmingBooks.ApplyRule(b => b.Price *= 0.9m);
        }
    }
}
