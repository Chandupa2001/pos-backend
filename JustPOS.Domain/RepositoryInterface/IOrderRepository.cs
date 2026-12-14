using JustPOS.Domain.DomainEntities;

namespace JustPOS.Domain.RepositoryInterface
{
    public interface IOrderRepository : IGenericRepository<OrderDomain>
    {
        Task<PlaceOrderResult> PlaceAsync(OrderDomain order, IReadOnlyList<CartItemDomain> cartLines);
    }
}