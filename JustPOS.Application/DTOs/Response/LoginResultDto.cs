namespace JustPOS.Application.DTOs.Response
{
    public record LoginResultDto(
        Guid UserId,
        Guid SessionId,
        DateTime ExpiresAt,
        LoginResponseDto User);
}