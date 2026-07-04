using System;

namespace BookStoreConsole.Entities
{
    public abstract class Book : IEntity
    {
        private int _stock;

        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public int Stock
        {
            get => _stock;
            set
            {
                int oldStock = _stock;
                _stock = value;
                if (_stock == 0 && oldStock > 0)
                {
                    OutOfStock?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public abstract string Format { get; }

        public event EventHandler? OutOfStock;
    }
}
