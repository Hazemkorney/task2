using System;
using System.Collections.Generic;
using System.Linq;
using BookStoreConsole.Entities;
using BookStoreConsole.Repositories;

namespace BookStoreConsole.Services
{
    public class BookStoreService
    {
        private readonly IRepository<Book> _bookRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<Purchase> _purchaseRepository;

        public BookStoreService(
            IRepository<Book> bookRepository,
            IRepository<Customer> customerRepository,
            IRepository<Purchase> purchaseRepository)
        {
            _bookRepository = bookRepository;
            _customerRepository = customerRepository;
            _purchaseRepository = purchaseRepository;
        }

        public void AddBook(Book book)
        {
            book.OutOfStock += HandleOutOfStock;
            _bookRepository.Add(book);
        }

        public bool RemoveBook(int id)
        {
            var book = _bookRepository.GetById(id);
            if (book != null)
            {
                book.OutOfStock -= HandleOutOfStock;
                return _bookRepository.Remove(id);
            }
            return false;
        }

        public IEnumerable<Book> GetAllBooks()
        {
            return _bookRepository.GetAll();
        }

        public Book? GetBookById(int id)
        {
            return _bookRepository.GetById(id);
        }

        public IEnumerable<Book> SearchBooks(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return _bookRepository.GetAll();
            }
            return _bookRepository.GetAll()
                .Where(b => b.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                            b.Author.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        public void RegisterCustomer(Customer customer)
        {
            _customerRepository.Add(customer);
        }

        public IEnumerable<Customer> GetAllCustomers()
        {
            return _customerRepository.GetAll();
        }

        public Customer? GetCustomerById(int id)
        {
            return _customerRepository.GetById(id);
        }

        public void RecordPurchase(int customerId, List<(int bookId, int quantity)> purchaseItems)
        {
            var customer = _customerRepository.GetById(customerId);
            if (customer == null)
            {
                throw new ArgumentException("Customer not found.");
            }

            if (purchaseItems == null || !purchaseItems.Any())
            {
                throw new ArgumentException("Purchase must contain at least one book.");
            }

            var itemsToBuy = new List<(Book Book, int Quantity)>();

            foreach (var item in purchaseItems)
            {
                var book = _bookRepository.GetById(item.bookId);
                if (book == null)
                {
                    throw new ArgumentException($"Book with ID {item.bookId} not found.");
                }

                if (item.quantity <= 0)
                {
                    throw new ArgumentException($"Quantity for book '{book.Title}' must be positive.");
                }

                if (book.Stock < item.quantity)
                {
                    throw new InvalidOperationException($"Not enough stock for book '{book.Title}'. Available: {book.Stock}, Requested: {item.quantity}");
                }

                itemsToBuy.Add((book, item.quantity));
            }

            var purchase = new Purchase
            {
                Customer = customer,
                PurchaseDate = DateTime.Now
            };

            decimal total = 0;
            foreach (var item in itemsToBuy)
            {
                item.Book.Stock -= item.Quantity;
                var purchaseItem = new PurchaseItem
                {
                    Book = item.Book,
                    Quantity = item.Quantity,
                    PriceAtPurchase = item.Book.Price
                };
                purchase.Items.Add(purchaseItem);
                total += item.Book.Price * item.Quantity;
            }

            purchase.TotalPrice = total;
            _purchaseRepository.Add(purchase);
        }

        public decimal GetTotalRevenue()
        {
            return _purchaseRepository.GetAll().Sum(p => p.TotalPrice);
        }

        public Book? GetBestSellingBook()
        {
            return _purchaseRepository.GetAll()
                .SelectMany(p => p.Items)
                .GroupBy(i => i.Book)
                .Select(g => new { Book = g.Key, TotalSold = g.Sum(i => i.Quantity) })
                .OrderByDescending(x => x.TotalSold)
                .Select(x => x.Book)
                .FirstOrDefault();
        }

        public Customer? GetTopCustomer()
        {
            return _purchaseRepository.GetAll()
                .GroupBy(p => p.Customer)
                .Select(g => new { Customer = g.Key, TotalSpent = g.Sum(p => p.TotalPrice) })
                .OrderByDescending(x => x.TotalSpent)
                .Select(x => x.Customer)
                .FirstOrDefault();
        }

        public IEnumerable<Book> FilterBooksByCategory(string category)
        {
            return _bookRepository.GetAll()
                .Where(b => b.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<Book> FilterBooksByAuthor(string author)
        {
            return _bookRepository.GetAll()
                .Where(b => b.Author.Equals(author, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<Book> FilterBooksByPriceRange(decimal minPrice, decimal maxPrice)
        {
            return _bookRepository.GetAll()
                .Where(b => b.Price >= minPrice && b.Price <= maxPrice);
        }

        private void HandleOutOfStock(object? sender, EventArgs e)
        {
            if (sender is Book book)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[NOTIFICATION] Book '{book.Title}' (Format: {book.Format}) is now OUT OF STOCK!");
                Console.ResetColor();
            }
        }
    }
}
