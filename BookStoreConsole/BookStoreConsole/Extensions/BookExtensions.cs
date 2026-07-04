using System;
using System.Collections.Generic;
using BookStoreConsole.Entities;

namespace BookStoreConsole.Extensions
{
    public static class BookExtensions
    {
        public static void ApplyRule(this IEnumerable<Book> books, Action<Book> rule)
        {
            foreach (var book in books)
            {
                rule(book);
            }
        }

        public static string Truncate(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }
            return value.Length <= maxLength ? value : value.Substring(0, maxLength) + "...";
        }
    }
}
