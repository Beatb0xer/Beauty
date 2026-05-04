namespace Beauty.Models
{
    public class InventoryTransaction
    {
        public int Id { get; set; }
        public int InventoryId { get; set; }
        public int Quantity { get; set; }
        public TransactionType Type { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string? Notes { get; set; }

        public Inventory? Inventory { get; set; }
    }

    public enum TransactionType
    {
        Restock,
        Usage,
        Loss,
        Adjustment
    }
}
