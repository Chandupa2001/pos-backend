namespace JustPOS.Api.Common
{
    // The body of every response that carries only a message
    public record ApiResponse(bool Success, string Message);
}