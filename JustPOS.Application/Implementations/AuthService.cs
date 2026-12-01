using JustPOS.Application.Common;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request;
using JustPOS.Application.DTOs.Response;
using JustPOS.Application.Validators.Auth;
using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.RepositoryInterface;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JustPOS.Application.Implementations
{
    public class AuthService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IUserSessionRepository sessions,
        IOptions<SessionSettings> sessionOptions,
        ILogger<AuthService> logger
        ) : IAuthService
    {
        public async Task<Result<LoginResultDto>> LoginAsync(LoginRequestDto request)
        {
            var validationError = LoginRequestValidator.Validate(request);
            if (validationError is not null)
            {
                return Result.Failure<LoginResultDto>(Error.Validation("Auth.InvalidInput", validationError));
            }

            var user = await users.GetByUsernameAsync(request.Username);
            if (user is null || !passwordHasher.VerifyPassword(request.Password, user.HashedPassword))
            {
                return Result.Failure<LoginResultDto>(Error.Unauthorized("Auth.InvalidCredentials", "Invalid username or password"));
            }

            if (!user.IsActive)
            {
                return Result.Failure<LoginResultDto>(Error.Unauthorized("Auth.Deactivated", "User is deactivated"));
            }

            await users.UpdateLastLoginAsync(user.Id, DateTime.UtcNow);
            // The session is the server's record of this login
            var now = DateTime.UtcNow;
            var session = new UserSessionDomain
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                ExpiresAt = now.AddMinutes(sessionOptions.Value.ExpiryMinutes)
            };

            await sessions.DeleteExpiredAsync(now);
            await sessions.AddAsync(session);
            await sessions.CommitAsync();

            logger.LogInformation("User {UserId} logged in with role {Role}", user.Id, user.Role);

            return Result.Success(new LoginResultDto(
                user.Id,
                session.Id,
                session.ExpiresAt,
                new LoginResponseDto(user.Username, user.Role.ToString())));
        }

        public async Task LogoutAsync(Guid sessionId)
        {
            await sessions.DeleteAsync(sessionId);

            logger.LogInformation("Session {SessionId} ended", sessionId);
        }
    }
}
