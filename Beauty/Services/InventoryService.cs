using Microsoft.EntityFrameworkCore;
using Beauty.Data;
using Beauty.Models;

namespace Beauty.Services
{
    public class InventoryService
    {
        private readonly BeautyContext _context;

        public InventoryService(BeautyContext context)
        {
            _context = context;
        }

        public async Task<List<Inventory>> GetAllInventoriesAsync()
        {
            return await _context.Inventories
                .OrderBy(i => i.ProductName)
                .ToListAsync();
        }

        public async Task<List<Inventory>> GetLowStockItemsAsync()
        {
            return await _context.Inventories
                .Where(i => i.QuantityOnHand <= i.MinimumQuantity)
                .ToListAsync();
        }

        public async Task<Inventory?> GetInventoryByIdAsync(int inventoryId)
        {
            return await _context.Inventories
                .Include(i => i.Transactions)
                .FirstOrDefaultAsync(i => i.Id == inventoryId);
        }

        public async Task<Inventory> AddInventoryAsync(string productName, string category, 
            int quantity, int minimumQuantity, decimal pricePerUnit, string? supplier)
        {
            var inventory = new Inventory
            {
                ProductName = productName,
                Category = category,
                QuantityOnHand = quantity,
                MinimumQuantity = minimumQuantity,
                PricePerUnit = pricePerUnit,
                Supplier = supplier,
                LastRestockDate = DateTime.Now
            };

            _context.Inventories.Add(inventory);
            await _context.SaveChangesAsync();

            return inventory;
        }

        public async Task<bool> UpdateQuantityAsync(int inventoryId, int quantityChange, TransactionType type, string? notes = null)
        {
            var inventory = await _context.Inventories.FindAsync(inventoryId);
            if (inventory == null)
                return false;

            var transaction = new InventoryTransaction
            {
                InventoryId = inventoryId,
                Quantity = quantityChange,
                Type = type,
                TransactionDate = DateTime.Now,
                Notes = notes
            };

            inventory.QuantityOnHand += type == TransactionType.Loss ? -quantityChange : quantityChange;
            
            if (type == TransactionType.Restock)
            {
                inventory.LastRestockDate = DateTime.Now;
            }

            _context.InventoryTransactions.Add(transaction);
            _context.Inventories.Update(inventory);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<InventoryTransaction>> GetTransactionHistoryAsync(int inventoryId, int days = 30)
        {
            var startDate = DateTime.Now.AddDays(-days);

            return await _context.InventoryTransactions
                .Where(t => t.InventoryId == inventoryId && t.TransactionDate >= startDate)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }
    }
}
