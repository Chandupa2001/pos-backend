using JustPOS.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace JustPOS.Infrastructure.Repository
{
    internal static class CartLock
    {
        // One change to a cart at a time, so a double click cannot lose or repeat units.
        // The lock ends with the transaction
        public static Task LockCartAsync(this JustPOSDbContext context, Guid userId)
        {
            var resource = $"Cart-{userId}";

            return context.Database.ExecuteSqlAsync(
                $"EXEC sp_getapplock @Resource = {resource}, @LockMode = 'Exclusive', @LockOwner = 'Transaction'");
        }
    }
}