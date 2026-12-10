using JustPOS.Domain.DomainEntities;

namespace JustPOS.Domain.RepositoryInterface
{
    public interface IStockRepository : IGenericRepository<StockDomain>
    {
        Task<bool> CodeExistsAsync(string code);

        // Saves the receipt with its items and adds the quantities to the products
        Task AddReceiptAsync(StockDomain stock, string actorId);

        // The receipt with its items and their product codes
        Task<StockDomain?> GetByCodeAsync(string code);

        // Returns false, saving nothing, if an item changed after it was read
        Task<bool> UpdateReceiptAsync(StockDomain stock, StockItemChanges changes, string actorId);

        // Oldest first, including sold out items
        Task<IReadOnlyList<StockItemDomain>> GetItemsByProductAsync(Guid productId);

        // Items with units left, of products that can be sold now. Oldest first
        Task<IReadOnlyList<StockItemDomain>> GetSellableItemsAsync();
    }
}