namespace ShoppingSystem.Models
{
    public class CartViewModel
    {
        public List<CartItemViewModel> Items { get; set; } = new List<CartItemViewModel>();

        public decimal SubTotal => Items.Sum(i => i.LineTotal);
        public decimal Tax => SubTotal * 0.1m; 
        public decimal Total => SubTotal + Tax;
        public int ItemCount => Items.Sum(i => i.Quantity);
    }

    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
        public int AvailableStock { get; set; }
    }

    public class CartSessionModel
    {
        public Dictionary<int, int> Items { get; set; } = new Dictionary<int, int>(); 
    }
}
