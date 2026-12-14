namespace JustPOS.Application.DTOs.Request.Cart
{
    // The new quantity of a cart line. 0 removes the line
    public record UpdateCartQuantityRequestDto(Guid CartItemId, int? Quantity);
}