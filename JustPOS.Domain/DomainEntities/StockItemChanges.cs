namespace JustPOS.Domain.DomainEntities
{
    // What an edit does to the lines of a stock receipt
    public record StockItemChanges(
        IReadOnlyList<StockItemDomain> Added,
        IReadOnlyList<StockItemChange> Updated,
        IReadOnlyList<StockItemDomain> Removed);

    public record StockItemChange(StockItemDomain Before, StockItemDomain After);
}