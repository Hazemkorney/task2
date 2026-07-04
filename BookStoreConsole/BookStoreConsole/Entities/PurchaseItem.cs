namespace BookStoreConsole.Entities
{
    public class PurchaseItem
    {
        public Book Book { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal PriceAtPurchase { get; set; }
    }
}
