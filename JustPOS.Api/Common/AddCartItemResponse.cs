namespace JustPOS.Api.Common
{
    public record AddCartItemResponse(bool Success, string Message, bool PriceChanged);
}