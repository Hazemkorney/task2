using System;
using System.Collections.Generic;

namespace BookStoreConsole.Entities
{
    public class Purchase : IEntity
    {
        public int Id { get; set; }
        public Customer Customer { get; set; } = null!;
        public DateTime PurchaseDate { get; set; }
        public List<PurchaseItem> Items { get; set; } = new();
        public decimal TotalPrice { get; set; }
    }
}
