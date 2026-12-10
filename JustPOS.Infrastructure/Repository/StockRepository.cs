using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;
using JustPOS.Domain.RepositoryInterface;
using JustPOS.Infrastructure.Persistence.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace JustPOS.Infrastructure.Repository
{
    public class StockRepository(JustPOSDbContext context) :
        GenericRepository<StockDomain, Stock>(context), IStockRepository
    {
        private readonly JustPOSDbContext _context = context;

        public Task<bool> CodeExistsAsync(string code)
        {
            return Entities.AnyAsync(x => x.Code == code);
        }

        public async Task AddReceiptAsync(StockDomain stock, string actorId)
        {
            // Everything is rolled back if any step fails
            await using var transaction = await _context.Database.BeginTransactionAsync();

            await AddAsync(stock);
            await CommitAsync();

            foreach (var lines in stock.Items.GroupBy(item => item.ProductId))
            {
                await AddToProductQuantityAsync(lines.Key, lines.Sum(item => item.QuantityReceived), actorId);
            }

            await transaction.CommitAsync();
        }

        public Task<StockDomain?> GetByCodeAsync(string code)
        {
            return Entities
                .AsNoTracking()
                .Where(x => x.Code == code)
                .ProjectToType<StockDomain>()
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateReceiptAsync(StockDomain stock, StockItemChanges changes, string actorId)
        {
            // Leaving before CommitAsync rolls everything back
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var productQuantities = new Dictionary<Guid, int>();
            void Add(Guid productId, int quantity) =>
                productQuantities[productId] = productQuantities.GetValueOrDefault(productId) + quantity;

            foreach (var (before, after) in changes.Updated)
            {
                var updated = await Unchanged(before).ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.ProductId, after.ProductId)
                    .SetProperty(x => x.QuantityReceived, after.QuantityReceived)
                    .SetProperty(x => x.QuantityRemaining, after.QuantityRemaining)
                    .SetProperty(x => x.UnitCost, after.UnitCost)
                    .SetProperty(x => x.SellingPrice, after.SellingPrice)
                    .SetProperty(x => x.UpdatedBy, actorId)
                    .SetProperty(x => x.UpdatedAt, DateTime.UtcNow));

                if (updated == 0)
                    return false;

                Add(before.ProductId, -before.QuantityRemaining);
                Add(after.ProductId, after.QuantityRemaining);
            }

            foreach (var item in changes.Removed)
            {
                if (await Unchanged(item).ExecuteDeleteAsync() == 0)
                    return false;

                Add(item.ProductId, -item.QuantityRemaining);
            }

            foreach (var item in changes.Added)
            {
                _context.StockItems.Add(item.Adapt<StockItem>());
                Add(item.ProductId, item.QuantityRemaining);
            }

            var entity = await Entities.FindAsync(stock.Id);
            if (entity is null)
                return false;

            entity.SupplierId = stock.SupplierId;
            entity.TotalPrice = stock.TotalPrice;
            entity.ReceivedDate = stock.ReceivedDate;
            entity.InvoiceNumber = stock.InvoiceNumber;
            entity.Notes = stock.Notes;

            await CommitAsync();

            foreach (var (productId, quantity) in productQuantities.Where(x => x.Value != 0))
            {
                await AddToProductQuantityAsync(productId, quantity, actorId);
            }

            await transaction.CommitAsync();
            return true;
        }

        // Matches the item only while its quantities are still the ones that were read
        private IQueryable<StockItem> Unchanged(StockItemDomain item)
        {
            return _context.StockItems.Where(x => x.Id == item.Id
                && x.QuantityReceived == item.QuantityReceived
                && x.QuantityRemaining == item.QuantityRemaining);
        }

        // Adds inside the database, so two saves at the same moment cannot overwrite each other.
        // ExecuteUpdate skips the audit config, so the audit fields are set here
        private Task<int> AddToProductQuantityAsync(Guid productId, int quantity, string actorId)
        {
            return _context.Products
                .Where(product => product.Id == productId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(product => product.QuantityInStock, product => product.QuantityInStock + quantity)
                    .SetProperty(product => product.UpdatedBy, actorId)
                    .SetProperty(product => product.UpdatedAt, DateTime.UtcNow));
        }

        public async Task<IReadOnlyList<StockItemDomain>> GetItemsByProductAsync(Guid productId)
        {
            return await _context.StockItems
                .AsNoTracking()
                .Where(x => x.ProductId == productId)
                .OrderBy(x => x.CreatedAt)
                .ProjectToType<StockItemDomain>()
                .ToListAsync();
        }

        public async Task<IReadOnlyList<StockItemDomain>> GetSellableItemsAsync()
        {
            return await _context.StockItems
                .AsNoTracking()
                .Where(x => x.QuantityRemaining > 0
                    && x.Product.IsActive
                    && x.Product.Category.IsActive
                    && x.Product.Type == ProductType.INVENTORY)
                .OrderBy(x => x.Stock.ReceivedDate)
                .ThenBy(x => x.CreatedAt)
                .ProjectToType<StockItemDomain>()
                .ToListAsync();
        }
    }
}