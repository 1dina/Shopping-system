namespace ShoppingSystem.Models
{
    public class AddressViewModel
    {
        public int AddressId { get; set; }
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Zip { get; set; } = string.Empty;
        public int UserId { get; set; }

        public string FullAddress => $"{Street}, {City}, {Country} {Zip}";
    }

    public class AddressListViewModel
    {
        public IEnumerable<AddressViewModel> Addresses { get; set; } = new List<AddressViewModel>();
    }
}
