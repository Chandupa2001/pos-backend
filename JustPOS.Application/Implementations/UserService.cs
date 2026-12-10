using JustPOS.Application.Common;
using JustPOS.Application.Constants;
using JustPOS.Application.Contracts;
using JustPOS.Application.DTOs.Request;
using JustPOS.Application.DTOs.Request.User;
using JustPOS.Application.DTOs.Response;
using JustPOS.Application.Exceptions;
using JustPOS.Application.Validators.Users;
using JustPOS.Domain.DomainEntities;
using JustPOS.Domain.Enums;
using JustPOS.Domain.RepositoryInterface;
using Mapster;
using Microsoft.Extensions.Logging;
using static JustPOS.Application.Constants.ErrorConstants;

namespace JustPOS.Application.Implementations
{
    public class UserService(
        IUserRepository users,
        IUserSessionRepository sessions,
        IPasswordHasher passwordHasher,
        ILogger<AuthService> logger
        ) : IUserService
    {
        public async Task<Result> RegisterAsync(RegisterUserRequestDto request, string createdBy)
        {
            // 1. Validate every input before any database query
            var validationError = UserRequestValidator.RegisterUserValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Error.Validation("User.InvalidInput", validationError));
            }

            // 2. Email and username must be unused
            if (await users.EmailExistsAsync(request.Email))
            {
                return Result.Failure(Error.Conflict("User.EmailExists", "User already exists"));
            }

            if (await users.UsernameExistsAsync(request.Username))
            {
                return Result.Failure(Error.Conflict("User.UsernameExists", "Username already exists"));
            }

            // 3. Build the user, storing only the password hash
            var user = new UserDomain
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Username = request.Username,
                Email = request.Email,
                Role = Enum.Parse<UserRole>(request.Role),
                HashedPassword = passwordHasher.HashPassword(request.Password),
                IsActive = true
            };

            // 4. Save. An exception means another request took the email or username first
            try
            {
                await users.AddAsync(user);
                await users.CommitAsync();
            }
            catch (DuplicateRecordException)
            {
                return Result.Failure(Error.Conflict("User.Duplicate", "User already exists"));
            }

            logger.LogInformation(
                "User {TargetUserId} registered with role {Role} by {ActorId}", user.Id, user.Role, createdBy);

            return Result.Success();
        }

        public async Task<Result> UpdateStatusAsync(UpdateUserStatusRequestDto request, string updatedBy)
        {
            // 1. Validate every input before any database query
            var validationError = UserRequestValidator.UpdateStatusValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(Error.Validation("User.InvalidInput", validationError));
            }

            var isActive = request.IsActive!.Value;

            // 2. An admin must not lock themselves out
            if (!isActive && Guid.TryParse(updatedBy, out var actorId) && actorId == request.UserId)
            {
                return Result.Failure(Error.Validation("User.SelfDeactivation", "You cannot deactivate your own account"));
            }

            // 3. Change the status. False means there is no such user
            if (!await users.UpdateIsActiveStatusAsync(request.UserId, isActive, updatedBy))
            {
                return Result.Failure(Error.NotFound("User.NotFound", "User not found"));
            }

            await users.CommitAsync();

            // A deactivated user is logged out everywhere
            if (!isActive)
            {
                await sessions.DeleteByUserAsync(request.UserId);
            }

            logger.LogInformation(
                "User {TargetUserId} active status set to {IsActive} by {ActorId}", request.UserId, isActive, updatedBy);

            return Result.Success();
        }

        public async Task<Result> EditAsync(EditUserRequestDto request, string actorId, bool actorIsAdmin)
        {
            // 1. Validate every input before any database query
            var validationError = UserRequestValidator.EditUserValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(ErrorConstants.Users.InvalidInput(validationError));
            }

            var actor = Guid.Parse(actorId);
            var targetId = request.UserId ?? actor;
            var isOwner = targetId == actor;

            // 2. Only an admin may touch another account
            if (!isOwner && !actorIsAdmin)
            {
                return Result.Failure(ErrorConstants.Users.NotProfileOwner);
            }

            var user = await users.GetByIdAsync(targetId);
            if (user is null)
            {
                return Result.Failure(ErrorConstants.Users.NotFound);
            }

            // 3. Work out the new values. A field that was not sent keeps its value
            var name = request.Name ?? user.Name;
            var username = request.Username ?? user.Username;
            var email = request.Email ?? user.Email;
            var role = request.Role is null ? user.Role : Enum.Parse<UserRole>(request.Role);

            // 4. Check permissions against what actually changes
            var profileChanged = name != user.Name || username != user.Username || email != user.Email;
            var roleChanged = role != user.Role;

            if (profileChanged && !isOwner)
            {
                return Result.Failure(ErrorConstants.Users.NotProfileOwner);
            }

            if (roleChanged && !actorIsAdmin)
            {
                return Result.Failure(ErrorConstants.Users.RoleChangeNotAllowed);
            }

            // An admin must not remove their own admin access
            if (roleChanged && isOwner)
            {
                return Result.Failure(ErrorConstants.Users.SelfRoleChange);
            }

            // 5. A new email or username must be unused. Changing only the letter case is allowed
            if (!string.Equals(email, user.Email, StringComparison.OrdinalIgnoreCase)
                && await users.EmailExistsAsync(email))
            {
                return Result.Failure(ErrorConstants.Users.EmailExists);
            }

            if (!string.Equals(username, user.Username, StringComparison.OrdinalIgnoreCase)
                && await users.UsernameExistsAsync(username))
            {
                return Result.Failure(ErrorConstants.Users.UsernameExists);
            }

            var previousRole = user.Role;

            user.Name = name;
            user.Username = username;
            user.Email = email;
            user.Role = role;

            // 6. Save. The password and status are never changed here
            try
            {
                if (!await users.UpdateAsync(user.Id, user))
                {
                    return Result.Failure(ErrorConstants.Users.NotFound);
                }

                await users.CommitAsync();
            }
            catch (DuplicateRecordException)
            {
                return Result.Failure(ErrorConstants.Users.Duplicate);
            }

            logger.LogInformation("User {TargetUserId} updated by {ActorId}", user.Id, actor);

            if (roleChanged)
            {
                logger.LogInformation(
                    "User {TargetUserId} role changed from {OldRole} to {NewRole} by {ActorId}",
                    user.Id, previousRole, role, actor);
            }

            return Result.Success();
        }

        public async Task<Result> DeleteAsync(DeleteUserRequestDto request, string updatedBy)
        {
            // 1. Validate every input before any database query
            var validationError = UserRequestValidator.DeleteValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(ErrorConstants.Users.InvalidInput(validationError));
            }

            // 2. An admin must not delete their own account
            if (Guid.TryParse(updatedBy, out var actorId) && actorId == request.UserId)
            {
                return Result.Failure(ErrorConstants.Users.SelfDeletion);
            }

            // 3. The row is kept and only deactivated. False means there is no such user
            if (!await users.UpdateIsActiveStatusAsync(request.UserId, false, updatedBy))
            {
                return Result.Failure(ErrorConstants.Users.NotFound);
            }

            await users.CommitAsync();

            await sessions.DeleteByUserAsync(request.UserId);

            logger.LogInformation("User {TargetUserId} deleted by {ActorId}", request.UserId, updatedBy);

            return Result.Success();
        }

        public async Task<Result> ChangePasswordAsync(ChangeUserPasswordRequestDto request, string userId, Guid currentSessionId)
        {
            // 1. Validate every input before any database query
            var validationError = UserRequestValidator.ChangePasswordValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(ErrorConstants.Users.InvalidInput(validationError));
            }

            // 2. Users can only change their own password, so the ID comes from the token
            var user = await users.GetByIdAsync(Guid.Parse(userId));
            if (user is null)
            {
                return Result.Failure(ErrorConstants.Users.NotFound);
            }

            // 3. The old password must be correct
            if (!passwordHasher.VerifyPassword(request.OldPassword, user.HashedPassword))
            {
                return Result.Failure(ErrorConstants.Users.WrongOldPassword);
            }

            // 4. Save only the hash of the new password
            user.HashedPassword = passwordHasher.HashPassword(request.NewPassword);

            if (!await users.UpdateAsync(user.Id, user))
            {
                return Result.Failure(ErrorConstants.Users.NotFound);
            }

            await users.CommitAsync();

            // Log out every other device. The session making this request stays
            await sessions.DeleteByUserAsync(user.Id, currentSessionId);

            logger.LogInformation("User {TargetUserId} changed their password", user.Id);

            return Result.Success();
        }

        public async Task<Result<IReadOnlyList<UserResponseDto>>> GetAllAsync()
        {
            var allUsers = await users.GetAllAsync();

            IReadOnlyList<UserResponseDto> response = allUsers
                .OrderBy(user => user.Name)
                .Select(user => user.Adapt<UserResponseDto>())
                .ToList();

            return Result.Success(response);
        }

        public async Task<Result<UserResponseDto>> GetUserById(GetUserRequestDto request)
        {
            // 1. Validate every input before any database query
            var validationError = UserRequestValidator.GetByIdValidation(request);
            if (validationError is not null)
            {
                return Result.Failure<UserResponseDto>(ErrorConstants.Users.InvalidInput(validationError));
            }

            var user = await users.GetByIdAsync(request.UserId);
            if (user is null)
            {
                return Result.Failure<UserResponseDto>(ErrorConstants.Users.NotFound);
            }

            // 2. The response type has no password field
            return Result.Success(user.Adapt<UserResponseDto>());
        }

        public async Task<Result> ResetPasswordAsync(ResetUserPasswordRequestDto request, string actorId)
        {
            // 1. Validate every input before any database query
            var validationError = UserRequestValidator.ResetPasswordValidation(request);
            if (validationError is not null)
            {
                return Result.Failure(ErrorConstants.Users.InvalidInput(validationError));
            }

            // 2. Your own password needs the old one, so it goes through change password
            if (Guid.Parse(actorId) == request.UserId)
            {
                return Result.Failure(ErrorConstants.Users.SelfPasswordReset);
            }

            var user = await users.GetByIdAsync(request.UserId);
            if (user is null)
            {
                return Result.Failure(ErrorConstants.Users.NotFound);
            }

            // 3. Save only the hash of the new password
            user.HashedPassword = passwordHasher.HashPassword(request.NewPassword);

            if (!await users.UpdateAsync(user.Id, user))
            {
                return Result.Failure(ErrorConstants.Users.NotFound);
            }

            await users.CommitAsync();

            // The user is logged out everywhere and must use the new password
            await sessions.DeleteByUserAsync(user.Id);

            logger.LogInformation("Password of user {TargetUserId} reset by {ActorId}", user.Id, actorId);

            return Result.Success();
        }
    }
}