namespace JustPOS.Application.DTOs.Request.Cart
{
    // The id of the cart line, as returned by get cart
    public record RemoveCartItemRequestDto(Guid CartItemId);
}