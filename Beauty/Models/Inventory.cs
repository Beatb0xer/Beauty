namespace Beauty.Models
{
    public class Inventory
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int QuantityOnHand { get; set; }
        public int MinimumQuantity { get; set; }
        public decimal PricePerUnit { get; set; }
        public DateTime LastRestockDate { get; set; }
        public string? Supplier { get; set; }

        public ICollection<InventoryTransaction> Transactions { get; set; } = new List<InventoryTransaction>();
    }
}
