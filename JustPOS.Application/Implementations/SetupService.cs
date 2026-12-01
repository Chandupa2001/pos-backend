using JustPOS.Application.Common;
using JustPOS.Application.Constants;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request;
using JustPOS.Application.Exceptions;
using JustPOS.Application.Validators.Setup;
using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;
using JustPOS.Domain.RepositoryInterface;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace JustPOS.Application.Implementations
{
    public class SetupService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IOptions<SetupSettings> setupOptions,
        ILogger<AuthService> logger
        ) : ISetupService
    {
        // A fixed ID, so two requests at the same moment cannot both create the first admin
        private static readonly Guid FirstAdminId = new("00000000-0000-0000-0000-000000000001");

        public async Task<bool> IsSetupRequiredAsync()
        {
            return !await users.AdminExistsAsync();
        }

        public async Task<Result> RegisterFirstAdminAsync(RegisterFirstAdminRequestDto request)
        {
            // 1. Only someone who knows the setup key may continue
            if (!IsValidKey(request.SetupKey))
            {
                return Result.Failure(ErrorConstants.Setup.InvalidKey);
            }

            // 2. Validate every input before any database query
            var validationError = SetupRequestValidator.RegisterFirstAdminValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(ErrorConstants.Setup.InvalidInput(validationError));
            }

            // 3. Setup is only allowed while there is no admin
            if (await users.AdminExistsAsync())
            {
                return Result.Failure(ErrorConstants.Setup.AlreadyCompleted);
            }

            // 4. Other users may already exist, so the email and username must be unused
            if (await users.EmailExistsAsync(request.Email))
            {
                return Result.Failure(ErrorConstants.Users.EmailExists);
            }

            if (await users.UsernameExistsAsync(request.Username))
            {
                return Result.Failure(ErrorConstants.Users.UsernameExists);
            }

            var admin = new UserDomain
            {
                Id = FirstAdminId,
                Name = request.Name,
                Username = request.Username,
                Email = request.Email,
                Role = UserRole.Admin,
                HashedPassword = passwordHasher.HashPassword(request.Password),
                IsActive = true
            };

            try
            {
                await users.AddAsync(admin);
                await users.CommitAsync();
            }
            catch (DuplicateRecordException)
            {
                return Result.Failure(ErrorConstants.Setup.AlreadyCompleted);
            }

            logger.LogInformation("First admin {TargetUserId} created during setup", admin.Id);

            return Result.Success();
        }

        private bool IsValidKey(string? key)
        {
            var expected = setupOptions.Value.Key;
            if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrEmpty(key))
            {
                return false;
            }

            // Takes the same time however much of the key is correct
            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(key),
                Encoding.UTF8.GetBytes(expected));
        }
    }
}