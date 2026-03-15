namespace ShoppingSystem.Models
{
    public class OrderViewModel
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int ShippingAddressId { get; set; }
        public int Status { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string? UserName { get; set; }
        public string? ShippingAddress { get; set; }
    }
    public class OrderDetailViewModel
    {
        public OrderViewModel Order { get; set; } = new();
        public IEnumerable<OrderItemViewModel> Items { get; set; } = new List<OrderItemViewModel>();
        public AddressViewModel? ShippingAddressDetails { get; set; }
    }

    public class OrderListViewModel
    {
        public IEnumerable<OrderViewModel> Orders { get; set; } = new List<OrderViewModel>();
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
    }

    public class OrderItemViewModel
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSKU { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
